using GTANetworkAPI;
using NeptuneEvo.Handles;
using System;
using System.Collections.Generic;
using NeptuneEvo.Core;
using Redage.SDK;
using System.Linq;
using Localization;
using NeptuneEvo.Functions;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Jobs.Models;
using NeptuneEvo.Quests;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.Fractions.Player;
using System.Threading.Tasks;
using System.Timers;

namespace NeptuneEvo.Jobs
{
    class Smuggling : Script
    {
        private static int PedSecretaryId = 0;

        private static Timer timer;
        private const int MaxSmugglingACReward = 25; // Максимальное значение для SmugglingACReward

        

        private static Vector3 OpenSmugglingPedPos = new Vector3(436.53613, 3572.3037, 33.23862);


            public class Bot
            {
                public int Id { get; set; }
                public Vector3 Position { get; set; }
                public float Rotation { get; set; }
                public int SmugglingACReward { get; set; }
                public int SmugglingRBReward { get; set; } 
                public int SmugglingDollarReward { get; set; } 

                public int MinSmugglingACReward { get; } = 10; // Минимальное значение для SmugglingACReward

                

                public Bot(int id, Vector3 position, float rotation, int smugglingACReward, int smugglingRBReward, int smugglingDollarReward)
                {
                    Id = id;
                    Position = position;
                    Rotation = rotation;
                    SmugglingACReward = smugglingACReward;
                    SmugglingRBReward = smugglingRBReward;
                    SmugglingDollarReward = smugglingDollarReward;
                }
            }
            private static Timer increaseRewardTimer;
            public static List<Bot> Bots = new List<Bot>();

            private static void CreateBot(int id, Vector3 position, float rotation, int smugglingACReward, int smugglingRBReward, int smugglingDollarReward)
            {
            var bot = new Bot(id, position, rotation, smugglingACReward, smugglingRBReward, smugglingDollarReward);
            Bots.Add(bot);

                var blip = NAPI.Blip.CreateBlip(501, position, 1.2f, 37, name: "Контрабандист", shortRange: true);
                PedSystem.Repository.CreateQuest("s_m_y_dealer_01", position, rotation, 0, "npc_smuggling", ColShapeEnums.OpenSmugglingPed, "~y~NPC~w~ Странный человек\n", false);
            }
            
            public static class SmugglingCooldownManager
            {
                private static Dictionary<int, DateTime> lastSmugglingUseTimes = new Dictionary<int, DateTime>();

                public static DateTime GetLastSmugglingUseTime(int playerUUID)
                {
                    if (lastSmugglingUseTimes.TryGetValue(playerUUID, out var lastUseTime))
                    {
                        return lastUseTime;
                    }

                    return DateTime.MinValue;
                }

                public static void SetLastSmugglingUseTime(int playerUUID, DateTime lastUseTime)
                {
                    lastSmugglingUseTimes[playerUUID] = lastUseTime;
                }
            }

            [ServerEvent(Event.ResourceStart)]
            public void onResourceStart()
            {
               // Main.CreateBlip(new Main.BlipData(501, "", OpenSmugglingPedPos, 37, true, 1.2f));
                // Создаем ботов с разными наградами и ценами
                CreateBot(0, new Vector3(436.53613, 3572.3037, 33.23862), -16.489305f, 25, 3000, 5000000); 
                CreateBot(1, new Vector3(2527.6252, 2584.321, 37.94492), -80.81528f, 25, 3000, 5000000);
                CreateBot(2, new Vector3(2984.7395, 3482.952, 71.44185), -16.621086f, 25, 3000, 5000000); 
                CreateBot(3, new Vector3(2566.03, 4682.16, 34.127354), -58.384823f, 25, 3000, 5000000); 
                CreateBot(4, new Vector3(-2220.26, 4221.4585, 46.954906), -63.237755f, 25, 3000, 5000000);
                CreateBot(5, new Vector3(-678.4214, 5833.16, 17.331316), 147.60007f, 25, 3000, 5000000); 

                increaseRewardTimer = new Timer(600000); // 600000 миллисекунд = 10 минут
                increaseRewardTimer.Elapsed += OnIncreaseRewardTimerElapsed;
                increaseRewardTimer.AutoReset = true;
                increaseRewardTimer.Start();

                // Добавьте больше ботов, если нужно
            }

            [Interaction(ColShapeEnums.OpenSmugglingPed)]
            public static void OpenDiverNpc(ExtPlayer player, int index)
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                var fractionData = player.GetFractionData();
                if (fractionData == null || !IsPlayerInCriminalFaction(fractionData.Id))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не состоите в криминальной фракции", 3000);
                    return;
                }

                // Используем позицию игрока для определения ближайшего бота
                var closestBot = GetClosestBot(player.Position);
                if (closestBot == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Бот не найден", 3000);
                    return;
                }

                sessionData.CurrentBotId = closestBot.Id; // Сохраняем ID бота в данных сессии игрока
                player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_smuggling", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_smuggling", 0, 0, 0);
            }

            private static bool IsPlayerInCriminalFaction(int fractionId)
            {
                var criminalFactions = new List<int>
            {
                (int)NeptuneEvo.Fractions.Models.Fractions.LCN,
                (int)NeptuneEvo.Fractions.Models.Fractions.FAMILY,
                (int)NeptuneEvo.Fractions.Models.Fractions.VAGOS,
                (int)NeptuneEvo.Fractions.Models.Fractions.MARABUNTA,
                (int)NeptuneEvo.Fractions.Models.Fractions.BALLAS,
                (int)NeptuneEvo.Fractions.Models.Fractions.BLOOD,
                (int)NeptuneEvo.Fractions.Models.Fractions.YAKUZA,
                (int)NeptuneEvo.Fractions.Models.Fractions.RUSSIAN,
                (int)NeptuneEvo.Fractions.Models.Fractions.ARMENIAN
            };
                return criminalFactions.Contains(fractionId);
            }

            private static Bot GetClosestBot(Vector3 playerPosition)
            {
                Bot closestBot = null;
                float closestDistance = float.MaxValue;

                foreach (var bot in Bots)
                {
                    var distance = Vector3.Distance(playerPosition, bot.Position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestBot = bot;
                    }
                }

                return closestBot;
            }

            // Команда для изменения цены контрабанды AC для конкретного бота
           //[Command("setbotsmugglingacprice")]
        // private static void CMD_SetBotSmugglingACPrice(ExtPlayer player, int botId, int newPrice)
        // {
        //     var bot = Smuggling.Bots.FirstOrDefault(b => b.Id == botId);
        //     if (bot != null)
        //     {
        //         bot.SmugglingACReward = newPrice; // Обновляем цену контрабанды для бота
        //         Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Цена на контрабанду AC для бота {botId} изменена на {newPrice} AC", 3000);
        //     }
        //     else
        //     {
        //         Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Бот с ID {botId} не найден", 3000);
        //     }
        // }
        
        private static void OnIncreaseRewardTimerElapsed(object sender, ElapsedEventArgs e)
        {
            IncreaseSmugglingACReward();
        }

        // Метод для увеличения цены SmugglingACReward на 2, но не более MaxSmugglingACReward
        private static void IncreaseSmugglingACReward()
        {
            try
            {
                foreach (var bot in Bots)
                {
                    bot.SmugglingACReward = Math.Min(bot.SmugglingACReward + 2, MaxSmugglingACReward);
                   // Console.WriteLine($"Bot {bot.Id} new price SmugglingACReward: {bot.SmugglingACReward}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error for up price: {ex.Message}");
            }
        }


    }
}
