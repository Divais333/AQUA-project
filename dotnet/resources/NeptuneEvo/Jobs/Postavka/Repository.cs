using System;
using System.Collections.Generic;
using System.Linq;
using GTANetworkAPI;
using Localization;
using NeptuneEvo.Character;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using NeptuneEvo.Players.Models;
using Newtonsoft.Json;
using Redage.SDK;
using System.Threading.Tasks;
using System.Timers;
using NeptuneEvo.Fractions;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.VehicleData.LocalData;


namespace NeptuneEvo.Events.Postavka
{
    class Repository : Script
    {

        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                CustomColShape.CreateCylinderColShape(HackChitka, 1, 2, 0, ColShapeEnums.HackChitka, 2);
                NAPI.Marker.CreateMarker(27, HackChitka, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));
            }
            catch (Exception e)
            {
                Console.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }
   //    private static readonly uint CacheObjectHash = NAPI.Util.GetHashKey("prop_box_wood01a"); // Хэш объекта для тайников
        private static readonly List<Cache> BoxList = new List<Cache>();

        public bool IsHacked { get; set; } = false; // Новое свойство

        public static Vector3 HackChitka = new Vector3(3596.7305, 3729.9695, 29.289396);
        

        private static bool isPostavkaActive = false;
        private static DateTime lastPostavkaEndTime = DateTime.MinValue;
        private static TimeSpan postavkaCooldown = TimeSpan.FromMinutes(5); // Кулдаун в 30 минут

        private int removedBoxesCount = 0; // Счётчик удалённых ящиков



        // [Command("starteventsadasd")]
        // public static void StartCarry(ExtPlayer player)
        // {
        //     Console.WriteLine($"start {player.Name}");
        //     NAPI.Task.Run(() =>
        //         {
        //             try
        //             {
        //                StartCreateScheduler();
        //                Console.WriteLine($"CreateCaches executed successfully at {DateTime.Now}");
        //             }
        //             catch (Exception ex)
        //             {
        //                 Console.WriteLine($"Error in CreateCaches: {ex.Message}");
        //             }
        //         });
        // }

        [Command("checkzonecolshape")]
        public static bool CanHackPanel(ExtPlayer player)
        {
            Dictionary<int, int> factionPlayersCount = new Dictionary<int, int>();
            
            foreach (var targetPlayer in Character.Repository.GetPlayers())
            {
                if (!targetPlayer.Exists) continue;
                if (!targetPlayer.HasSharedData("PostavkaColshape")) continue;
                if (!targetPlayer.GetSharedData<bool>("PostavkaColshape")) continue;
                
                var fractionData = targetPlayer.GetFractionData();
                if (fractionData == null) continue;

                int fractionId = fractionData.Id;
                
                if (!factionPlayersCount.ContainsKey(fractionId))
                {
                    factionPlayersCount[fractionId] = 0;
                }
                
                factionPlayersCount[fractionId]++;
            }
            
            var playerFractionData = player.GetFractionData();
            if (playerFractionData == null) return false;
            
            int playerFractionId = playerFractionData.Id;
            return factionPlayersCount.ContainsKey(playerFractionId) && factionPlayersCount[playerFractionId] >= 2;
        }



         public static async void StartCreateScheduler()
        {
            Console.WriteLine("Starting scheduler with restricted time...");

            while (true)
            {
                try
                {
                    var now = DateTime.Now;

                    if (now.Hour >= 0 && now.Hour <= 23 && !isPostavkaActive && (DateTime.Now - lastPostavkaEndTime) >= postavkaCooldown)
                    {
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                                CreateCaches();
                                isPostavkaActive = true; // Помечаем, что поставка активна
                                Console.WriteLine($"CreateCaches executed successfully at {DateTime.Now}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error in CreateCaches: {ex.Message}");
                            }
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in scheduler loop: {ex.Message}");
                }

                await Task.Delay(60000); // Проверяем каждые 60 секунд
            }
        }


       public static void CreateCaches()
        {
            try
            {
                
                var i = 1; // Начинаем с 1
                foreach (var cache in BoxList)
                {
                    KeyClamp.ClearKeyClamp(ColShapeEnums.TakeBoxPostavka, i);

                    // Удаляем объект
                    NAPI.Task.Run(() =>
                    {
                        if (cache.Obj != null && cache.Obj.Exists)
                        {
                            cache.Obj.Delete();
                        }
                    });

                    // Удаляем колшейп
                    var shape = cache.Shape;
                    NAPI.Task.Run(() => shape?.Delete());

                   // Console.WriteLine($"locationName Postavka_{i} delete item");

                    i++;
                }

                // Очищаем список кэшей
                BoxList.Clear();

                // Лог для дебага
             //   Console.WriteLine("old postavka delete and create new ");

                // Спавним новые тайники
                SpawnBox();
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }


        private static string GetBoxType()
        {
            var rand = new Random();
            var types = new[] { "Militry", "Medical"};
            return types[rand.Next(0, types.Length)];
        }

    private static uint GetCacheObjectHash(string boxType)
    {
        return boxType switch
        {
            "Militry" => NAPI.Util.GetHashKey("xm_prop_crates_weapon_mix_01a"), // Хэш для оружейного ящика
            "Medical" => NAPI.Util.GetHashKey("ex_prop_crate_med_sc"), // Хэш для медицинского ящика
            _ => NAPI.Util.GetHashKey("xm_prop_crates_weapon_mix_01a") // Хэш по умолчанию
        };
    }



public static void SpawnBox()
{
    try
    {
        ClearCaches();

        NAPI.Task.Run(() =>
        {
            var predefinedBoxTypes = new[] { "Militry", "Medical" };
            var selectedPositions = CacheCoordinates.PositionGroups[0];
            var selectedRotations = CacheCoordinates.RotationGroups[0];

            for (var i = 0; i < selectedPositions.Length; i++)
            {
                var boxType = predefinedBoxTypes[i];
                var cache = new Cache
                {
                    Obj = (ExtObject)NAPI.Object.CreateObject(
                        GetCacheObjectHash(boxType),
                        selectedPositions[i],
                        selectedRotations[i],
                        dimension: 0),
                    Shape = CustomColShape.CreateCylinderColShape(
                        selectedPositions[i],
                        1.5f,
                        5,
                        0,
                        ColShapeEnums.TakeBoxPostavka,
                        i + 1),
                    BoxType = boxType,
                    Index = i + 1,
                    Health = 100,
                    IsHacked = false
                };

                cache.Shape.SetData("BoxType", boxType);
                cache.Shape.SetData("Index", i + 1);
                BoxList.Add(cache);
            }

            // Вычисляем позицию зоны
            var gangZonePosition = CalculateGangZonePosition(selectedPositions);

            // Отправляем данные всем игрокам
            foreach (var player in Character.Repository.GetPlayers())
            {
                foreach (var cache in BoxList)
                {
                    var position = cache.Obj.Position;
                    Trigger.ClientEvent(player, "createPostavkaSprite", position.X, position.Y, position.Z, cache.BoxType, cache.Health);
                }

                // Создание блипа
                Trigger.ClientEvent(player, "create.blip.postavka", gangZonePosition.X, gangZonePosition.Y, gangZonePosition.Z);
            }

            // Оповещение всех клиентов о создании точки поставки
            Trigger.ClientEventForAll("client.postavka.create", gangZonePosition, 150, 38);
        }, delayTime: 10000);
    }
    catch (Exception e)
    {
        Debugs.Repository.Exception(e);
    }
}


    private static Vector3 CalculateGangZonePosition(Vector3[] positions)
    {
        if (positions.Length == 0)
            return new Vector3(0, 0, 0);

        float x = 0, y = 0, z = 0;

        foreach (var position in positions)
        {
            x += position.X;
            y += position.Y;
            z += position.Z;
        }

        int count = positions.Length;
        return new Vector3(x / count, y / count, z / count);
    }


       public static void ClearCaches()
    {
        try
        {
            var i = 1; // Начинаем с 1
            foreach (var cache in BoxList)
            {
                // Удаляем предметы из текущей локации
               // Chars.Repository.RemoveAll($"Tayniki_{i}");
                KeyClamp.ClearKeyClamp(ColShapeEnums.TakeBoxPostavka, i);

                // Удаляем объект
                NAPI.Task.Run(() =>
                {
                    if (cache.Obj != null && cache.Obj.Exists)
                    {
                        cache.Obj.Delete();
                    }
                });

                // Удаляем колшейп
                var shape = cache.Shape;
                NAPI.Task.Run(() => shape?.Delete());

                i++;
            }

            // Очищаем список кэшей
            BoxList.Clear();

            // Уведомляем всех клиентов о необходимости удалить спрайты
            Trigger.ClientEventForAll("clearPostavkaSprites");

            // Удаляем блиты и зоны
            Trigger.ClientEventForAll("remove.blip.postavka");
            Trigger.ClientEventForAll("client.postavka.remove", false);
            ReplaceItemDataInVehiclesWithPostavkaZone();
        }
        catch (Exception e)
        {
            Debugs.Repository.Exception(e);
        }
    }

// NeptuneEvo.Fractions.Police.NotifyAnimation(player, 10, 3);




    private static Dictionary<ExtPlayer, Timer> hackTimers = new Dictionary<ExtPlayer, Timer>();
    private static Dictionary<ExtPlayer, int> remainingTime = new Dictionary<ExtPlayer, int>();
    private static ExtPlayer currentHacker = null; // Who is currently hacking
    private static Dictionary<ExtPlayer, DateTime> lastNotifyTime = new Dictionary<ExtPlayer, DateTime>(); // Храним время последнего вызова
    private static TimeSpan notifyCooldown = TimeSpan.FromMinutes(15); // Кулдаун 15 минут

    private const int HackDuration = 30 * 1000; // 30 seconds for testing

    [Interaction(ColShapeEnums.HackChitka)]
    public void HackChitk(ExtPlayer player)
    {
        var sessionData = player.GetSessionData();
        if (sessionData == null) return;

        var characterData = player.GetCharacterData();
        if (characterData == null) return;

        if (sessionData.AnimationData.CurrentAnimation != null) return;

        if (currentHacker != null && currentHacker.Exists && currentHacker != player)
        {
            player.SendChatMessage("Someone is already hacking. Please wait.");
            return;
        }

        if (!CanHackPanel(player))
        {
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "В зоне должно быть минимум два игрока вашей фракции для взлома!", 3000);
            return;
        }

        if (isPostavkaActive)
        {
            //player.SendChatMessage("Считок уже взломан");
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Щиток уже взломан!", 3000);
            return;
        }
        var now = DateTime.Now;

        // if (now.Hour >= 0 && now.Hour <= 23)
        // {
        //   Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Щиток доступен для взлома только с 12:00 по 19:00", 3000);
        //   return;
        // }

        if ((DateTime.Now - lastPostavkaEndTime) < postavkaCooldown)
        {
            TimeSpan remainingCooldown = postavkaCooldown - (DateTime.Now - lastPostavkaEndTime);
            int minutesLeft = (int)remainingCooldown.TotalMinutes;
            int secondsLeft = remainingCooldown.Seconds;

            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, 
                $"Недавно взламывали щиток, подождите еще {minutesLeft} мин {secondsLeft} сек.", 3000);
            return;
        }

        
            if (!lastNotifyTime.ContainsKey(player) || DateTime.Now - lastNotifyTime[player] >= notifyCooldown)
            {
                Console.WriteLine("Notify Send");
                NotifyStartHacker(player);
                lastNotifyTime[player] = DateTime.Now; // Обновляем время последнего вызова
            }
            else
            {
                Console.WriteLine($"Notify skipped: cooldown active for {notifyCooldown.TotalMinutes} minutes.");
            }

        // Check if the player has remaining time from a previous attempt
        int timeLeft = remainingTime.ContainsKey(player) ? remainingTime[player] : HackDuration;
        int elapsedTime = (HackDuration - timeLeft) / 1000; // Time elapsed in seconds

        if (player.HasSharedData("HackerChitok") && player.GetSharedData<bool>("HackerChitok"))
        {
            return;
        }
        else
        {
            currentHacker = player; // Mark player as the current hacker
            player.SetSharedData("HackerChitok", true);

            // Notify animation with elapsed hacking time
            Console.WriteLine($"elapsedTime: {elapsedTime}");
            NeptuneEvo.Fractions.Police.NotifyAnimation(player, 30, 3);

            Main.OnAntiAnim(player);
            Trigger.PlayAnimation(player, "amb@prop_human_movie_studio_light@base", "base", 39);
            Trigger.ClientEvent(player, "ShowTextVzlom");
            Commands.RPChat("sme", player, LangFunc.GetText("started hacking"));
            Trigger.ClientEvent(player, "fullblockMove", true);
            Trigger.ClientEvent(player, "freeze", true);

            NAPI.Task.Run(() =>
            {
                StartHackTimer(player, timeLeft);
            });
        }
    }

    private void StartHackTimer(ExtPlayer player, int timeLeft)
    {
        Timer timer = new Timer(1000); // 1-second intervals
        int elapsed = HackDuration - timeLeft; // Time already passed if restarted
        var fractionData = player.GetFractionData();
        var fractionId = fractionData.Id;
        void SendMessageToFactions(IEnumerable<int> factionIds, string message)
        {
            foreach (var factionId in factionIds)
            {
                Manager.sendFractionMessage(factionId, $"!{{#F08080}}[F] {message}", true);
                //Console.WriteLine($"[LOG] Сообщение отправлено фракции {((NeptuneEvo.Fractions.Models.Fractions)factionId)}: {message}");
            }
        }

        timer.Elapsed += (sender, e) =>
        {
            NAPI.Task.Run(() =>
            {
                elapsed += 1000;
                int elapsedTimeSec = elapsed / 1000; // Time in seconds

                if (!player.Exists)
                {
                    CancelHackChitok(player);
                    return;
                }

                if (elapsed >= HackDuration)
                {
                    timer.Stop();
                    remainingTime.Remove(player);
                    hackTimers.Remove(player);
                    currentHacker = null; // Allow new hacking session
                    Console.WriteLine("Hacking successful!");
                    
                    Trigger.StopAnimation(player);
                    Main.OffAntiAnim(player);
                    player.SetSharedData("HackerChitok", false);
                    Trigger.ClientEvent(player, "OffShowTextVzlom");
                    Trigger.ClientEvent(player, "fullblockMove", false);
                    Trigger.ClientEvent(player, "freeze", false);
                  //  Police.NotifyAnimation(player, 1, 3);
                    isPostavkaActive = true;
                    SpawnBox();
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы успешно взломали щиток!", 3000);
                    SendMessageToFactions(new[] { fractionId }, $"Ваша фракция взлома щиток! У вас есть 30 минут что-бы погрузить ящики и отвезите их на склад своей фракции!");
                }
                else
                {
                    remainingTime[player] = HackDuration - elapsed;
                   // NeptuneEvo.Fractions.Police.NotifyAnimation(player, 30, 3); // Update animation time
                }
            });
        };

        timer.Start();
        hackTimers[player] = timer;
    }

    [CustomEvent("server.cancel.hack.chitok")]
    public void CancelHackChitok(ExtPlayer player)
    {
        try
        {
            NAPI.Task.Run(() =>
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (player.HasSharedData("HackerChitok") && player.GetSharedData<bool>("HackerChitok"))
                {
                    if (hackTimers.ContainsKey(player))
                    {
                        hackTimers[player].Stop();
                        hackTimers.Remove(player);
                    }

                    Police.NotifyAnimation(player, 0, 3);
                    Trigger.StopAnimation(player);
                    Main.OffAntiAnim(player);
                    player.SetSharedData("HackerChitok", false);
                    Trigger.ClientEvent(player, "OffShowTextVzlom");
                    Trigger.ClientEvent(player, "fullblockMove", false);
                    Trigger.ClientEvent(player, "freeze", false);
                    

                    if (remainingTime.TryGetValue(player, out int timeLeft))
                    {
                        int elapsedTime = (HackDuration - timeLeft) / 1000;
                        Console.WriteLine($"Hacking canceled. Player hacked for {elapsedTime} seconds. Remaining: {timeLeft / 1000} seconds.");
                    }
                    else
                    {
                        Console.WriteLine($"Warning: No remaining time found for player {player.Name}. Starting new hacking session.");
                        remainingTime[player] = HackDuration; // Set default time if no data found
                    }

                    currentHacker = null; // Allow new hacking session
                }
            });
        }
        catch (Exception e)
        {
            Console.WriteLine($"CancelHackChitok Exception: {e}");
        }
    }



    



    [Interaction(ColShapeEnums.TakeBoxPostavka)]
    public void OpenCaches(ExtPlayer player, int index)
    {
        var sessionData = player.GetSessionData();
        if (sessionData == null)
            return;

        var characterData = player.GetCharacterData();
        if (characterData == null)
            return;

        if (NeptuneEvo.Chars.Attachments.HasAttachment(player, NeptuneEvo.Chars.Attachments.AttachmentsName.Armybox) || 
            NeptuneEvo.Chars.Attachments.HasAttachment(player, NeptuneEvo.Chars.Attachments.AttachmentsName.Medbox) ||
            NeptuneEvo.Chars.Attachments.HasAttachment(player, NeptuneEvo.Chars.Attachments.AttachmentsName.Heavysnipermk2box))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас в руках уже есть ящик", 3000);
            return;
        }    

        // if (index < 1 || index > BoxList.Count)
        // {
        //     Console.WriteLine($"index < 1 || index > BoxList.Count");
        //     return;
        // }


        var cache = BoxList[index - 1];
        if (cache == null)
        {
            Console.WriteLine($"(cache == null)");
            return;
        }

        var boxPosition = cache.Obj.Position; // Используем позицию объекта ящика

        Vector3 playerPosition = player.Position;
        var distance = playerPosition.DistanceTo(boxPosition);

        if (distance > 5.0f) // Радиус действия (например, 5 метров)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы слишком далеко от ящика", 3000);
            return;
        }


        if (cache.Health <= 0)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Этот ящик пуст", 3000);
            return;
        }

        if (!cache.IsHacked)
        {
            StartPostavka(player, cache, BoxList.Count);
        }

        TakeBox(player, cache, index);

        // Уменьшаем запас тайника
        cache.Health -= 10;
        if (cache.Health <= 0)
        {
            removedBoxesCount++;

            cache.Health = 0;
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы забрали последний ящик!", 3000);
            NotifyDeleteBox(player, cache, index);

            // Удаляем объект и ColShape
            NAPI.Task.Run(() =>
            {
                cache.Obj.Delete();
             //   BoxList.Remove(cache);
                

                // Откладываем удаление ColShape
                NAPI.Task.Run(() =>
                {
                    cache.Shape.Delete();
                }, delayTime: 3000); // Удалить через 2 секунды
            });

          //  Console.WriteLine($"{removedBoxesCount}");

            // Отправляем всем игрокам событие для удаления спрайта
            Trigger.ClientEventForAll("removePostavkaSprite", cache.Obj.Position.X, cache.Obj.Position.Y, cache.Obj.Position.Z);

            if (removedBoxesCount >= 2)
            {
             //   Console.WriteLine($"{removedBoxesCount}");
                isPostavkaActive = false; // Помечаем, что поставка завершена
                lastPostavkaEndTime = DateTime.Now; // Фиксируем время завершения
              //  Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы забрали последний ящик !!!", 3000);

                // Сбрасываем счётчик
                removedBoxesCount = 0;
                NAPI.Task.Run(() =>
                {
                    ClearCaches();
                }, delayTime: 120000);
            }

        }
        else
        {
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Осталось {cache.Health}% от ресурсов этого ящика", 3000);

            // Обновляем клиент
            Trigger.ClientEventForAll("updatePostavkaSprite", cache.Obj.Position.X, cache.Obj.Position.Y, cache.Obj.Position.Z, cache.Health);
        }
    }

     public void NotifyDeleteBox(ExtPlayer player, Cache cache, int totalBoxes)
    {

        string boxType = cache.BoxType; // Тип ящика
        int boxIndex = cache.Index; // Порядковый номер ящика
        cache.IsHacked = true;


        string messagegos = $"Сработала сигнализация на погрузочной площадке, ящик: {boxType} № {boxIndex} был полностью разобран. Срочно прибудьте на место!";
        string messagecrime = $"Стукач проинформировал: Погрузочная площадка, силовые структуры закончили погрузку ящика: {boxType} № {boxIndex}.";
        


        var fractionData = player.GetFractionData();
        var fractionId = fractionData.Id;

        // Типы фракций
        var stateFactions = new[]
        {
            NeptuneEvo.Fractions.Models.Fractions.ARMY,
            NeptuneEvo.Fractions.Models.Fractions.CITY,
            NeptuneEvo.Fractions.Models.Fractions.SHERIFF,
            NeptuneEvo.Fractions.Models.Fractions.POLICE,
            NeptuneEvo.Fractions.Models.Fractions.FIB,
            NeptuneEvo.Fractions.Models.Fractions.EMS,
            NeptuneEvo.Fractions.Models.Fractions.MERRYWEATHER
        };

        var criminalFactions = new[]
        {
            NeptuneEvo.Fractions.Models.Fractions.FAMILY,
            NeptuneEvo.Fractions.Models.Fractions.VAGOS,
            NeptuneEvo.Fractions.Models.Fractions.MARABUNTA,
            NeptuneEvo.Fractions.Models.Fractions.BALLAS,
            NeptuneEvo.Fractions.Models.Fractions.BLOOD,
            NeptuneEvo.Fractions.Models.Fractions.YAKUZA,
            NeptuneEvo.Fractions.Models.Fractions.RUSSIAN,
            NeptuneEvo.Fractions.Models.Fractions.ARMENIAN,
            NeptuneEvo.Fractions.Models.Fractions.LCN
        };

        // Отправка сообщения фракциям
        void SendMessageToFactions(IEnumerable<int> factionIds, string message)
        {
            foreach (var factionId in factionIds)
            {
                Manager.sendFractionMessage(factionId, $"!{{#F08080}}[F] {message}", true);
                //Console.WriteLine($"[LOG] Сообщение отправлено фракции {((NeptuneEvo.Fractions.Models.Fractions)factionId)}: {message}");
            }
        }

        // Основная логика
        if (IsPlayerInCriminalFaction(fractionId))
        {
            // Сообщение госструктурам
            SendMessageToFactions(stateFactions.Cast<int>(), LangFunc.GetText(messagegos));

            // Сообщение другим краймовцам (без текущей фракции)

            var otherCrimeFactions = criminalFactions.Where(f => (int)f != fractionId);
            string updatedMessageCrime = $"Стукач проинформировал: Погрузочная площадка, {((NeptuneEvo.Fractions.Models.Fractions)fractionId).ToString()} полностью погрузила ящик: {boxType} № {boxIndex} из {totalBoxes}.";
            SendMessageToFactions(otherCrimeFactions.Cast<int>(), updatedMessageCrime);

            // Сообщение своей фракции
            SendMessageToFactions(new[] { fractionId }, $"Ваша фракция завершила погрузку ящика: {boxType} № {boxIndex} из {totalBoxes}");
        }
        else
        {
            // Если игрок из госструктуры
            SendMessageToFactions(criminalFactions.Cast<int>(), LangFunc.GetText(messagecrime));
        }
    }

    public void NotifyStartHacker(ExtPlayer player)
    {



        string messagegos = $"Сработала сигнализация на Humane Labs, срочно прибудьте на место.";
     //   string messagecrime = $"Стукач проинформировал: Humane Labs, силовые структуры закончили погрузку ящика: {boxType} № {boxIndex}.";
        


        var fractionData = player.GetFractionData();
        var fractionId = fractionData.Id;

        // Типы фракций
        var stateFactions = new[]
        {
            NeptuneEvo.Fractions.Models.Fractions.ARMY,
            NeptuneEvo.Fractions.Models.Fractions.CITY,
            NeptuneEvo.Fractions.Models.Fractions.SHERIFF,
            NeptuneEvo.Fractions.Models.Fractions.POLICE,
            NeptuneEvo.Fractions.Models.Fractions.FIB,
            NeptuneEvo.Fractions.Models.Fractions.EMS,
            NeptuneEvo.Fractions.Models.Fractions.MERRYWEATHER
        };

        var criminalFactions = new[]
        {
            NeptuneEvo.Fractions.Models.Fractions.FAMILY,
            NeptuneEvo.Fractions.Models.Fractions.VAGOS,
            NeptuneEvo.Fractions.Models.Fractions.MARABUNTA,
            NeptuneEvo.Fractions.Models.Fractions.BALLAS,
            NeptuneEvo.Fractions.Models.Fractions.BLOOD,
            NeptuneEvo.Fractions.Models.Fractions.YAKUZA,
            NeptuneEvo.Fractions.Models.Fractions.RUSSIAN,
            NeptuneEvo.Fractions.Models.Fractions.ARMENIAN,
            NeptuneEvo.Fractions.Models.Fractions.LCN
        };

        // Отправка сообщения фракциям
        void SendMessageToFactions(IEnumerable<int> factionIds, string message)
        {
            foreach (var factionId in factionIds)
            {
                Manager.sendFractionMessage(factionId, $"!{{#F08080}}[F] {message}", true);
                //Console.WriteLine($"[LOG] Сообщение отправлено фракции {((NeptuneEvo.Fractions.Models.Fractions)factionId)}: {message}");
            }
        }

        // Основная логика
        if (IsPlayerInCriminalFaction(fractionId))
        {
            // Сообщение госструктурам
            SendMessageToFactions(stateFactions.Cast<int>(), LangFunc.GetText(messagegos));

            // Сообщение другим краймовцам (без текущей фракции)

            var otherCrimeFactions = criminalFactions.Where(f => (int)f != fractionId);
            string updatedMessageCrime = $"Стукач проинформировал: Humane Labs, {((NeptuneEvo.Fractions.Models.Fractions)fractionId).ToString()} взламывают щитки.";
            SendMessageToFactions(otherCrimeFactions.Cast<int>(), updatedMessageCrime);

            // Сообщение своей фракции
            SendMessageToFactions(new[] { fractionId }, $"Ваша фракция начала взлом щитка! Продержитесь 7-минут, и сможете погрузить ящики.");
        }
        else
        {
            // Если игрок из госструктуры
           // SendMessageToFactions(criminalFactions.Cast<int>(), LangFunc.GetText(messagecrime));
        }
    }

    public void StartPostavka(ExtPlayer player, Cache cache, int totalBoxes)
    {

        string boxType = cache.BoxType; // Тип ящика
        int boxIndex = cache.Index; // Порядковый номер ящика
        cache.IsHacked = true;


        string messagegos = $"Сработала сигнализация на погрузочной площадке, ящика: {boxType} № {boxIndex} из {totalBoxes}. Срочно прибудьте на место!";
        string messagecrime = $"Стукач проинформировал: Погрузочная площадка, происодит погрузка от силовых структур ящиков: {boxType} № {boxIndex} из {totalBoxes}.";
        

        var sessionData = player.GetSessionData();
        if (sessionData == null) return;

        var fractionData = player.GetFractionData();
        var fractionId = fractionData.Id;

        // Типы фракций
        var stateFactions = new[]
        {
            NeptuneEvo.Fractions.Models.Fractions.ARMY,
            NeptuneEvo.Fractions.Models.Fractions.CITY,
            NeptuneEvo.Fractions.Models.Fractions.SHERIFF,
            NeptuneEvo.Fractions.Models.Fractions.POLICE,
            NeptuneEvo.Fractions.Models.Fractions.FIB,
            NeptuneEvo.Fractions.Models.Fractions.EMS,
            NeptuneEvo.Fractions.Models.Fractions.MERRYWEATHER
        };

        var criminalFactions = new[]
        {
            NeptuneEvo.Fractions.Models.Fractions.FAMILY,
            NeptuneEvo.Fractions.Models.Fractions.VAGOS,
            NeptuneEvo.Fractions.Models.Fractions.MARABUNTA,
            NeptuneEvo.Fractions.Models.Fractions.BALLAS,
            NeptuneEvo.Fractions.Models.Fractions.BLOOD,
            NeptuneEvo.Fractions.Models.Fractions.YAKUZA,
            NeptuneEvo.Fractions.Models.Fractions.RUSSIAN,
            NeptuneEvo.Fractions.Models.Fractions.ARMENIAN,
            NeptuneEvo.Fractions.Models.Fractions.LCN
        };

        // Отправка сообщения фракциям
        void SendMessageToFactions(IEnumerable<int> factionIds, string message)
        {
            foreach (var factionId in factionIds)
            {
                Manager.sendFractionMessage(factionId, $"!{{#F08080}}[F] {message}", true);
                //Console.WriteLine($"[LOG] Сообщение отправлено фракции {((NeptuneEvo.Fractions.Models.Fractions)factionId)}: {message}");
            }
        }

        // Основная логика
        if (IsPlayerInCriminalFaction(fractionId))
        {
            // Сообщение госструктурам
            SendMessageToFactions(stateFactions.Cast<int>(), LangFunc.GetText(messagegos));

            // Сообщение другим краймовцам (без текущей фракции)

            var otherCrimeFactions = criminalFactions.Where(f => (int)f != fractionId);
            string updatedMessageCrime = $"Стукач проинформировал: Погрузочная площадка, происодит взлом от {((NeptuneEvo.Fractions.Models.Fractions)fractionId).ToString()} ящиков: {boxType} № {boxIndex} из {totalBoxes}.";
            SendMessageToFactions(otherCrimeFactions.Cast<int>(), updatedMessageCrime);

            // Сообщение своей фракции
            SendMessageToFactions(new[] { fractionId }, $"Ваша фракция приступила ко взлому ящика: {boxType} № {boxIndex} из {totalBoxes}");
        }
        else
        {
            // Если игрок из госструктуры
            SendMessageToFactions(criminalFactions.Cast<int>(), LangFunc.GetText(messagecrime));
        }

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





    // Последнее время получения уникального ящика на сервере
    private static DateTime lastHeavySniperBoxServerTime = DateTime.MinValue;

    private void TakeBox(ExtPlayer player, Cache cache, int index)
    {
        // Проверяем, есть ли у игрока уже аттачмент с ящиком
        if (NeptuneEvo.Chars.Attachments.HasAttachment(player, NeptuneEvo.Chars.Attachments.AttachmentsName.Armybox) || 
            NeptuneEvo.Chars.Attachments.HasAttachment(player, NeptuneEvo.Chars.Attachments.AttachmentsName.Medbox) ||
            NeptuneEvo.Chars.Attachments.HasAttachment(player, NeptuneEvo.Chars.Attachments.AttachmentsName.Heavysnipermk2box))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас в руках уже есть ящик", 3000);
            return;
        }

        bool shouldShowTextAndAnimation = false;

        // Проверяем тип ящика
        if (cache.BoxType == "Militry")
        {
            DateTime now = DateTime.Now;

            // Проверяем ограничение на весь сервер (24 часа)
            if ((now - lastHeavySniperBoxServerTime).TotalHours >= 24)
            {
                if (new Random().Next(100) < 30) // 30% шанс
                {
                    lastHeavySniperBoxServerTime = now; // Обновляем время для сервера
                    NeptuneEvo.Chars.Attachments.AddAttachment(player, NeptuneEvo.Chars.Attachments.AttachmentsName.Heavysnipermk2box);
                    shouldShowTextAndAnimation = true;
                }
            }

            // Если уникальный ящик не добавлен, добавляем обычный
            if (!shouldShowTextAndAnimation)
            {
                NeptuneEvo.Chars.Attachments.AddAttachment(player, NeptuneEvo.Chars.Attachments.AttachmentsName.Armybox);
                shouldShowTextAndAnimation = true;
            }
        }
        else if (cache.BoxType == "Medical")
        {
            NeptuneEvo.Chars.Attachments.AddAttachment(player, NeptuneEvo.Chars.Attachments.AttachmentsName.Medbox);
            shouldShowTextAndAnimation = true;
        }

        // Показ анимации и отправка клиентского события только если это нужно
        if (shouldShowTextAndAnimation)
        {
            Trigger.ClientEvent(player, "ShowTextPostavka");
//            Trigger.PlayAnimation(player, "anim@heists@box_carry@", "idle", 49);
            player.PlayAnimation("anim@heists@box_carry@", "idle", 49);
        }
    }




public static void ReplaceItemDataInVehicle(ExtPlayer player)
{
    try
    {
        // Get the player's vehicle and its number plate
        var vehicle = (ExtVehicle)player.Vehicle;
        if (vehicle == null)
        {
          //  Console.WriteLine("The player is not inside a vehicle.");
            return;
        }

        var vehicleLocalData = vehicle.GetVehicleLocalData();
        string number = vehicle.NumberPlate;

        // Check if the vehicle data exists in ItemsData
        if (!Chars.Repository.ItemsData.ContainsKey($"vehicle_{number}") || 
            !Chars.Repository.ItemsData[$"vehicle_{number}"].ContainsKey("vehicle"))
        {
          //  Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Багажник пуст", 3000);
           // Console.WriteLine($"No items data found for the vehicle with plate number {number}.");
            return;
        }

        // Retrieve all items from the trunk
        var itemsData = Chars.Repository.ItemsData[$"vehicle_{number}"]["vehicle"].Values.ToList();

      //  Console.WriteLine($"Items in the vehicle with plate number {number}:");

        // Iterate through the items and replace data if necessary
        foreach (var item in itemsData)
        {
         //   Console.WriteLine($"Item Index: {item.Index}, Name: {item.ItemId}, Data: {item.Data}");

            if (!string.IsNullOrEmpty(item.Data) && item.Data.Contains("FARMY"))
            {
                // Replace "FARMY" with "ARMY"
                item.Data = item.Data.Replace("FARMY", "ARMY");

                // Save the updated item data
                Chars.Repository.SetItemData(player, "vehicle", item.Index, item, true);

             //   Console.WriteLine($"Updated: Index: {item.Index}, Name: {item.ItemId}, Data: {item.Data}");
            }
        }

    //    Console.WriteLine("Item data processing completed successfully.");
    }
    catch (Exception e)
    {
        Console.WriteLine($"ReplaceItemDataInVehicle Exception: {e}");
    }
}

public static void ReplaceItemDataInVehiclesWithPostavkaZone()
{
    try
    {
        foreach (var vehicleEntity in NAPI.Pools.GetAllVehicles())
        {
            if (vehicleEntity == null)
                continue;

            var vehicle = vehicleEntity as ExtVehicle;
            if (vehicle == null)
                continue;


            // Проверяем наличие нужной метки
            if (!vehicle.HasSharedData("IS_IN_POSTAVKA_ZONE"))
                continue;

            if (!vehicle.GetSharedData<bool>("IS_IN_POSTAVKA_ZONE"))
                continue;


            var vehicleLocalData = vehicle.GetVehicleLocalData();
            if (vehicleLocalData == null)
                continue;

            string number = vehicle.NumberPlate;

            // Проверяем наличие данных багажника
            if (!Chars.Repository.ItemsData.ContainsKey($"vehicle_{number}") ||
                !Chars.Repository.ItemsData[$"vehicle_{number}"].ContainsKey("vehicle"))
            {
              //  Console.WriteLine($"Багажник пуст для машины с номером {number}.");
                continue;
            }

            // Получаем все предметы из багажника
            var itemsData = Chars.Repository.ItemsData[$"vehicle_{number}"]["vehicle"].Values.ToList();

            // Обрабатываем предметы
            foreach (var item in itemsData)
            {
                if (!string.IsNullOrEmpty(item.Data) && item.Data.Contains("FARMY"))
                {
                    // Заменяем "FARMY" на "ARMY"
                    item.Data = item.Data.Replace("FARMY", "ARMY");

                    // Сохраняем обновлённые данные предмета
                    Chars.Repository.SetItemData(null, "vehicle", item.Index, item, true);

                   // Console.WriteLine($"Обновлено: Индекс: {item.Index}, Имя: {item.ItemId}, Данные: {item.Data}");
                }
            }
        }

     //   Console.WriteLine("Обработка данных предметов завершена.");
    }
    catch (Exception e)
    {
        Console.WriteLine($"ReplaceItemDataInVehiclesWithPostavkaZone Exception: {e}");
    }
}






[CustomEvent("server.exit.postavka.colshape")]
public void ExitColshapePostavka(ExtPlayer player)
{
    try
    {
      player.SetSharedData("PostavkaColshape", false);  
      ReplaceItemDataInVehicle(player);

      var vehicle = (ExtVehicle)player.Vehicle;
      if (vehicle == null)
      {
           // Console.WriteLine("Игрок не в транспортном средстве.");
        return;
      }

        // Получаем локальные данные автомобиля
        var vehicleLocalData = vehicle.GetVehicleLocalData();
        if (vehicleLocalData == null)
        {
           // Console.WriteLine("Локальные данные автомобиля не найдены.");
            return;
        }

        // Устанавливаем данные на автомобиль
        vehicle.SetSharedData("IS_IN_POSTAVKA_ZONE", false);
    }
    catch (Exception e)
    {
        Console.WriteLine($"ExitColshapePostavka Exception: {e}");
    }
}

[CustomEvent("server.enter.postavka.colshape")]
public void EnterColshapePostavka(ExtPlayer player)
{
    try
    {
     // Console.WriteLine("true");
      player.SetSharedData("PostavkaColshape", true);  

      var vehicle = (ExtVehicle)player.Vehicle;
        if (vehicle == null)
        {
           // Console.WriteLine("Игрок не в транспортном средстве.");
            return;
        }

        // Получаем локальные данные автомобиля
        var vehicleLocalData = vehicle.GetVehicleLocalData();
        if (vehicleLocalData == null)
        {
           // Console.WriteLine("Локальные данные автомобиля не найдены.");
            return;
        }

        // Устанавливаем данные на автомобиль
        vehicle.SetSharedData("IS_IN_POSTAVKA_ZONE", true);

        UpdateMaterialCountInVehicle(vehicle);
    }
    catch (Exception e)
    {
        Console.WriteLine($"ExitColshapePostavka Exception: {e}");
    }
}


    private void StartHacking(ExtPlayer player, Cache cache, int index)
    {
        if (!player.IsCharacterData())
            return;

        player.PlayAnimation("mini@safe_cracking", "idle_base", 49);
        Commands.RPChat("sme", player, LangFunc.GetText("открывает ящик"));
        Trigger.ClientEvent(player, "fullblockMove", true);
        Trigger.ClientEvent(player, "freeze", true);

        NeptuneEvo.Fractions.Police.NotifyAnimation(player, 10, 3);

        NAPI.Task.Run(() =>
        {
            if (!player.IsCharacterData()) return;

            cache.IsHacked = true;
            Trigger.ClientEvent(player, "fullblockMove", false);
            Trigger.ClientEvent(player, "freeze", false);
            player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);

            Trigger.ClientEventForAll("updatePostavkaSprite", cache.Obj.Position.X, cache.Obj.Position.Y, cache.Obj.Position.Z);

            Chars.Repository.LoadOtherItemsData(player, "Tayniki", index.ToString(), 12);
        }, delayTime: 10000); 

    }

public static void LoadAllActiveBoxesForPlayer(ExtPlayer player)
{
    try
    {
        if (player == null || !player.IsCharacterData()) return;

     //   Console.WriteLine("creatge shape zone");
        var selectedPositions = CacheCoordinates.PositionGroups[0];
        var gangZonePosition = CalculateGangZonePosition(selectedPositions);
        Trigger.ClientEvent(player, "client.postavka.create.only.shape", gangZonePosition, 150, 38);

        // Проверяем, что в BoxList есть элементы
        if (BoxList == null || BoxList.Count == 0)
        {
            return;
        }

        // Фильтруем активные ящики (заспавненные и с ненулевым здоровьем)
        var activeBoxes = BoxList.Where(box => box.Obj != null && box.Health > 0).ToList();

        if (activeBoxes.Count == 0)
        {
            return;
        }

        // Отправляем данные о каждом активном ящике
        foreach (var cache in activeBoxes)
        {
            var position = cache.Obj.Position;

            // Отправляем данные о спрайте (позиция, тип, здоровье)
            Trigger.ClientEvent(player, "createPostavkaSprite", position.X, position.Y, position.Z, cache.BoxType, cache.Health);
        }

        // Создаем блип для зоны поставки
       // var gangZonePosition = CalculateGangZonePosition(activeBoxes.Select(c => c.Obj.Position).ToArray());
        Trigger.ClientEvent(player, "client.postavka.create", gangZonePosition, 150, 38);
        Trigger.ClientEvent(player, "create.blip.postavka", gangZonePosition.X, gangZonePosition.Y, gangZonePosition.Z);
    }
    catch (Exception e)
    {
        Debugs.Repository.Exception(e);
    }
}

public void UpdateMaterialCountInVehicle(Vehicle vehicle)
{
    try
    {
        string numberPlate = vehicle.NumberPlate;

        // Получаем данные из инвентаря машины
        if (!Chars.Repository.ItemsData.ContainsKey($"vehicle_{numberPlate}") ||
            !Chars.Repository.ItemsData[$"vehicle_{numberPlate}"].ContainsKey("vehicle"))
        {
            return;
        }

        var itemsData = Chars.Repository.ItemsData[$"vehicle_{numberPlate}"]["vehicle"].Values.ToList();
        int materialCount = 0;

        // Подсчитываем количество материалов
        foreach (var item in itemsData)
        {
            if (item.ItemId == ItemId.Material)
            {
                materialCount += item.Count;
            }
        }

        // Обновляем количество материалов в машине
        vehicle.SetSharedData("MATERIAL_COUNT", materialCount);  // Обновление данных
    }
    catch (Exception e)
    {
        NAPI.Util.ConsoleOutput($"UpdateMaterialCountInVehicle Exception: {e}");
    }
}




public static class CacheCoordinates
{
    public static Vector3[][] PositionGroups = {
        new[] {
            new Vector3(3607.423, 3730.893, 28.6),
            new Vector3(3613.8555, 3723.508, 28.7),
            // new Vector3(844.23663, 2193.1694, 51.4),
            // new Vector3(805.3001, 2157.1204, 52.1),
            // new Vector3(825.6069, 2174.1804, 51.4),
        }
    };

    public static Vector3[][] RotationGroups = {
        new[] {
            new Vector3(0, 0, -38.62839),
            new Vector3(0, 0, -38.70288),
            // new Vector3(0, 0, -115.80581),
            // new Vector3(0, 0, -114.172874),
            // new Vector3(0, 0, -118.17213),
        }
    };
}



    public class Cache
    {
        public ExtObject Obj { get; set; } // Объект ящика
        public ExtColShape Shape { get; set; } // Используем ExtColShape для формы
        public int Health { get; set; } // Здоровье ящика
        public bool IsHacked { get; set; } // Состояние взлома
        public string BoxType { get; set; } // Тип ящика (например, Weapon или Medical)
        public int Index { get; set; } // Порядковый номер ящика
    }

    }
}






    
