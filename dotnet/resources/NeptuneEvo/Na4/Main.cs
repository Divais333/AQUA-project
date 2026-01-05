using System;
using System.Collections.Generic;
using System.Data;
using GTANetworkAPI;
using NeptuneEvo.Core;
using Redage.SDK;
using NeptuneEvo.GUI;

using Newtonsoft.Json;
using MySqlConnector;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Chars;
using System.Linq;
using Database;
using LinqToDB;
using Localization;
using NeptuneEvo.Functions;
using NeptuneEvo.Quests;
using NeptuneEvo.Houses;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Fractions.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Handles;
using NeptuneEvo.Quests.Models;
using NeptuneEvo.Table.Models;
using NeptuneEvo.Table.Tasks.Models;
using NeptuneEvo.Table.Tasks.Player;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.VehicleData.LocalData.Models;
using NeptuneEvo.VehicleModel;
using static ContainerSpawn;
using static ContainerBoxesSpawner;
using System.Timers;
using NeptuneEvo.Organizations.Player;
using System.Threading.Tasks;
using NeptuneEvo.BattlePass.Models;
using static NeptuneEvo.Core.ReportSys;
using Google.Protobuf.WellKnownTypes;
using Org.BouncyCastle.Asn1.X509;
using NeptuneEvo.Players.Phone.Messages.Models;
using static GlobalRobberyGunShop;
using NeptuneEvo;
using System.Reflection;
using NeptuneEvo.Organizations.Models;
using NeptuneEvo.VehicleModel.Carmarket.Models;
using NeptuneEvo.Jobs.Models;


namespace NeptuneEvo.Na4
{
    public class CraftingRecipe2
    {
        
    }

    public class PlayerAnimationsManager : Script
    {

        private static readonly nLog Log = new nLog(nameof(PlayerAnimationsManager));
        public static readonly string DatabaseName = "player_animations";
        public static Dictionary<int, Dictionary<string, bool>> PlayerAnimations = new Dictionary<int, Dictionary<string, bool>>();

        public static List<string> VerifiedAnimations = new List<string> { "in_da_party", "manera", "pull_up", "take_the_l", "atomic_synth_player", "hit_it", "jabba_switchway", "bim_bam_boom", "reanimated", "savor_the_w", "rollie", "say_so", "renegade", "stuck", "my_world", "wake_up", "gridy", "mufasa", "crossbounce", "lit_dance" };

        public static List<string> PropAnimation = new List<string> { "atomic_synth_player" };

    [ServerEvent(Event.ResourceStart)]
    public void onResourceStart()
    {
        DataTable data = MySQL.QueryRead($"SELECT * FROM `{DatabaseName}`");
        if (data != null && data.Rows.Count != 0)
        {
            foreach (DataRow row in data.Rows)
            {
                int uuid = Convert.ToInt32(row["uuid"]);
                Dictionary<string, bool> list = JsonConvert.DeserializeObject<Dictionary<string, bool>>(row["list"].ToString());

                PlayerAnimations[uuid] = list;
            }
        }

        Log.Write($"Loaded animations for {PlayerAnimations.Count} players.");
    }


public static void SaveAnimation(int uuid, string animName)
{
    // Создаем словарь для игрока, если его нет
    if (!PlayerAnimations.ContainsKey(uuid))
    {
        PlayerAnimations[uuid] = new Dictionary<string, bool>();
    }

    // Проверяем, не содержится ли уже анимация в списке
    if (!PlayerAnimations[uuid].ContainsKey(animName))
    {
        PlayerAnimations[uuid][animName] = true;

        string json = JsonConvert.SerializeObject(PlayerAnimations[uuid]);
        MySQL.Query($"REPLACE INTO `{DatabaseName}` (`uuid`, `list`) VALUES ({uuid}, '{json}')");

        // Логируем сохранение данных
        Console.WriteLine($"Saved animations for player {uuid}: {json}");
    }
}

    public static void UseAnimationItem(ExtPlayer player, InventoryItemData inventoryItem, string arrayName, int index)
    {
        try
        {
            string animName = inventoryItem.Data; // Предполагаем, что animName хранится в поле Data
            if (string.IsNullOrEmpty(animName))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Ошибка в анимации предмета!", 3000);
                return;
            }

            var uuid = player.GetUUID();
            if (NeptuneEvo.Na4.PlayerAnimationsManager.HasAnimation(uuid, animName))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас уже есть {animName} анимация!", 3000);
                return;
            }

            NeptuneEvo.Na4.PlayerAnimationsManager.SaveAnimation(uuid, animName);
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы получили новую анимацию: {animName}!", 3000);

            // Удаляем использованный предмет из инвентаря
            Chars.Repository.RemoveIndex(player, arrayName, index, 1);
        }
        catch (Exception ex)
        {
            Log.Write("UseAnimationItem: " + ex.ToString());
        }
    }

    public static bool HasAnimation(int playerId, string animName)
    {
        return PlayerAnimations.ContainsKey(playerId) && PlayerAnimations[playerId].ContainsKey(animName) && PlayerAnimations[playerId][animName];
    }
}
}
