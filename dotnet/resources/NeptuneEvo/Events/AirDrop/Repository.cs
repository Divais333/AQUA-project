using GTANetworkAPI;
using NeptuneEvo.Handles;
using Redage.SDK;
using System;
using System.Collections.Generic;
using NeptuneEvo.Core;
using System.Linq;
using Localization;
using NeptuneEvo.Chars;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Functions;
using NeptuneEvo.Quests;
using NeptuneEvo.MoneySystem;
using NeptuneEvo.Fractions;
using Newtonsoft.Json;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Events.AirDrop.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Organizations.Player;
using NeptuneEvo.Players.Phone.Messages.Models;
using NeptuneEvo.Quests.Models;
using NeptuneEvo.VehicleData.LocalData.Models;

namespace NeptuneEvo.Events.AirDrop
{
    public class Repository : Script
    {
        private static readonly nLog Log = new nLog("Events.AirDrop");

        private static Dictionary<string, TeamData> TeamsInfo = new Dictionary<string, TeamData>();
        private static List<AirDropData> AirDropsData = new List<AirDropData>();
        private static byte AirDropEventStatus = 0;
        private static DateTime AirDropEndEventTime = DateTime.Now;

        private static string AirdropEndTimer = null;

        private static List<Vector3> AirDropsCentralPosition = new List<Vector3>()
        {
            new Vector3(1345.685f, 3115.8538f, 41.431446f), //0
            new Vector3(2626.4534f, 3660.3462f, 101.41646f), //1
            new Vector3(-1336.3906f, -3044.14f, 13.944441f), //2
        };

        private static IReadOnlyDictionary<int, Vector3[]> AirDropsPosition = new Dictionary<int, Vector3[]>()
        {
           { 
                0,
                new Vector3[] {
                    new Vector3(1345.685f, 3115.8538f, 41.431446f),
                    new Vector3(1345.685f, 3115.8538f, 41.431446f),
                    new Vector3(1345.685f, 3115.8538f, 41.431446f),
                    new Vector3(1345.685f, 3115.8538f, 41.431446f),
                    new Vector3(1345.685f, 3115.8538f, 41.431446f),
                    new Vector3(1345.685f, 3115.8538f, 41.431446f),
                    new Vector3(1345.685f, 3115.8538f, 41.431446f),
                    new Vector3(1345.685f, 3115.8538f, 41.431446f),
                    new Vector3(1345.685f, 3115.8538f, 41.431446f),
                    new Vector3(1345.685f, 3115.8538f, 41.431446f)
                }
            },
            {
                1,
                new Vector3[] {
                new Vector3(2626.4534f, 3660.3462f, 101.41646f),
                new Vector3(2626.4534f, 3660.3462f, 101.41646f),
                new Vector3(2626.4534f, 3660.3462f, 101.41646f),
                new Vector3(2626.4534f, 3660.3462f, 101.41646f),
                new Vector3(2626.4534f, 3660.3462f, 101.41646f),
                new Vector3(2626.4534f, 3660.3462f, 101.41646f),
                new Vector3(2626.4534f, 3660.3462f, 101.41646f),
                new Vector3(2626.4534f, 3660.3462f, 101.41646f),
                new Vector3(2626.4534f, 3660.3462f, 101.41646f),
                new Vector3(2626.4534f, 3660.3462f, 101.41646f),  
                }
            },
            {
                2,
                new Vector3[] {
                    new Vector3(-1336.3906f, -3044.14f, 13.944441f),
                    new Vector3(-1336.3906f, -3044.14f, 13.944441f),
                    new Vector3(-1336.3906f, -3044.14f, 13.944441f),
                    new Vector3(-1336.3906f, -3044.14f, 13.944441f),
                    new Vector3(-1336.3906f, -3044.14f, 13.944441f),
                    new Vector3(-1336.3906f, -3044.14f, 13.944441f),
                    new Vector3(-1336.3906f, -3044.14f, 13.944441f),
                    new Vector3(-1336.3906f, -3044.14f, 13.944441f),
                    new Vector3(-1336.3906f, -3044.14f, 13.944441f),
                    new Vector3(-1336.3906f, -3044.14f, 13.944441f), 
                }
            },
        };

        private static int minMinutes = 2;
        private static int maxMinutes = 5;
        private static int notificationMinutes = 1;

        [ServerEvent(Event.ResourceStart)]
        public void Event_ResourceStart()
        {
         //   PedSystem.Repository.CreateQuest("g_m_m_cartelguards_01", new Vector3(-270.5263, -2033.0068, 30.14558), 270.80f, title: "~y~NPC~w~ Дядя Саша\nПродавец AirDrop", colShapeEnums: ColShapeEnums.PedAirDrop);
        }


        public static void StartEvent(bool needStart = false, bool needStop = false)
        {
            try
            {
                var hour = DateTime.Now.Hour;

                //if (hour == 11 || hour == 18 || hour == 0 || isComands)
                if (needStop) 
                    StopAirDropEvent();

                
                
                    AirDropsData = new List<AirDropData>();
                    AirDropEventStatus = 1;

                    var rand = new Random();

                    var dropCount = 1;
                    var location = rand.Next(0, 2);
                    var dropLocation = new List<int>() { 0, 1, 2 };

                    foreach (var foreachPlayer in Character.Repository.GetPlayers())
                    {
                        Trigger.SendChatMessage(foreachPlayer, "~o~" + LangFunc.GetText(LangType.Ru, DataName.AirDropZakazan));
                        EventSys.SendCoolMsg(foreachPlayer,"AirDrop", $"Скоро начнётся!", LangFunc.GetText(LangType.Ru, DataName.AirDropZakazan), "", 10000);

                        //Notify.Send(foreachPlayer, NotifyType.Info, NotifyPosition.BottomCenter, $"[AirDrop] В течение 20 минут ожидается сброс {dropCount} " + (dropCount == 1 ? "ящика. " : "ящиков. ") + "Введи /airdrop.", 30000); 
                        //EventSys.SendCoolMsg(foreachPlayer,"AirDrop", $"Внимание!", $"В течение 20 минут ожидается сброс {dropCount} " + (dropCount == 1 ? "ящика. " : "ящиков. ") + "Введи /airdrop, чтобы поставить метку на карте.", "", 10000);//??)
                        Trigger.ClientEvent(foreachPlayer, "phone.notify", (int)DefaultNumber.Informer, $"Гринго!!! В течение 20 минут ожидается сброс ящиков, их будет: {dropCount}. Пиши /airdrop, если туго доходит.", 20);
                    }

                    for (var i = 0; i < dropCount; i++)
                    {
                        var airDropData = new AirDropData(i);

                        var minute = rand.Next(minMinutes, maxMinutes);
                        airDropData.DateTime = DateTime.Now.AddMinutes(minute);
                        airDropData.DateTimeNotification = DateTime.Now.AddMinutes(minute - notificationMinutes);

                        var randLocationNumber = rand.Next(0, dropLocation.Count);
                        airDropData.Position = AirDropsPosition[location][dropLocation[randLocationNumber]];
                        dropLocation.Remove(dropLocation[randLocationNumber]);

                        airDropData.CentralPosition = AirDropsCentralPosition[location];
                        
                        AirDropsData.Add(airDropData);

                       // Main.CreateBlip(new Main.BlipData(550, "Airdrop", airDropData.Position, 42, true));

                        CreateItems($"airdrop_{i}", "airdrop");
                    

                    if (AirdropEndTimer != null) Timers.Stop(AirdropEndTimer);
                    AirdropEndTimer = Timers.StartOnce("AirdropEndTimer", 10 * 60000, () => StopAirDropEvent(), true);

                    AirDropEndEventTime = DateTime.Now.AddMinutes(10);
                }
            }
            catch (Exception e)
            {
                Log.Write($"StartEvent Exception: {e.ToString()}");
            }
        }

        public static void Payday(bool needStart = false, bool needStop = false)
        {
            try
            {
                var hour = DateTime.Now.Hour;

                if (hour == 9 || hour == 12 || hour == 15 || hour == 18 || hour == 21 || hour == 0)
                {
                  //  CMD_starttestairdrop(player)
                    StartEvent(true, true);
                }

                //if (hour == 11 || hour == 18 || hour == 0 || isComands)
                if (needStop)
                    StopAirDropEvent();

                if (needStart)
                   {
                    AirDropsData = new List<AirDropData>();
                    AirDropEventStatus = 1;

                    var rand = new Random();

                    var dropCount = 1;
                    var location = rand.Next(0, 2);
                    var dropLocation = new List<int>() { 0, 1, 2 };

                    foreach (var foreachPlayer in Character.Repository.GetPlayers())
                    {
                        Trigger.SendChatMessage(foreachPlayer, "~o~" + LangFunc.GetText(LangType.Ru, DataName.AirDropZakazan));
                        EventSys.SendCoolMsg(foreachPlayer, "AirDrop", $"Скоро начнётся!", LangFunc.GetText(LangType.Ru, DataName.AirDropZakazan), "", 10000);

                        //Notify.Send(foreachPlayer, NotifyType.Info, NotifyPosition.BottomCenter, $"[AirDrop] В течение 20 минут ожидается сброс {dropCount} " + (dropCount == 1 ? "ящика. " : "ящиков. ") + "Введи /airdrop.", 30000); 
                        //EventSys.SendCoolMsg(foreachPlayer,"AirDrop", $"Внимание!", $"В течение 20 минут ожидается сброс {dropCount} " + (dropCount == 1 ? "ящика. " : "ящиков. ") + "Введи /airdrop, чтобы поставить метку на карте.", "", 10000);//??)
                        Trigger.ClientEvent(foreachPlayer, "phone.notify", (int)DefaultNumber.Informer, $"Гринго!!! В течение 20 минут ожидается сброс ящиков, их будет: {dropCount}. Пиши /airdrop, если туго доходит.", 20);
                    }

                    for (var i = 0; i < dropCount; i++)
                    {
                        var airDropData = new AirDropData(i);

                        var minute = rand.Next(minMinutes, maxMinutes);
                        airDropData.DateTime = DateTime.Now.AddMinutes(minute);
                        airDropData.DateTimeNotification = DateTime.Now.AddMinutes(minute - notificationMinutes);

                        var randLocationNumber = rand.Next(0, dropLocation.Count);
                        airDropData.Position = AirDropsPosition[location][dropLocation[randLocationNumber]];
                        dropLocation.Remove(dropLocation[randLocationNumber]);

                        airDropData.CentralPosition = AirDropsCentralPosition[location];

                        

                        CreateItems($"airdrop_{i}", "airdrop");
                    }

                    if (AirdropEndTimer != null) Timers.Stop(AirdropEndTimer);
                    AirdropEndTimer = Timers.StartOnce("AirdropEndTimer", 10 * 60000, () => StopAirDropEvent(), true);

                    AirDropEndEventTime = DateTime.Now.AddMinutes(10);
                }
            }
            catch (Exception e)
            {
                Log.Write($"StartEvent Exception: {e.ToString()}");
            }
        }
        private static void CreateItems(string locationName, string location)
        {
            var rand = new Random();
            // 100%:
            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Revolver, rand.Next(1, 3), WeaponRepository.GetAirdropSerial(), true, 100);
            Chars.Repository.AddNewItem(null, locationName, location, ItemId.AssaultRifleMk2, rand.Next(1, 3), WeaponRepository.GetAirdropSerial(), true, 100);
            Chars.Repository.AddNewItem(null, locationName, location, ItemId.BodyArmor, rand.Next(40, 60), $"75_False", true, 100);

            for (int item = 0; item < rand.Next(5, 10); item++)
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.Drugs, 50);
            
            // Рандом:
            int item_chance = rand.Next(1, 101);
            
            if (item_chance >= 80)
            {
                for (int item = 0; item < rand.Next(5, 10); item++)
                {
                    Clothes maskRand = Customization.Masks[rand.Next(0, Customization.Masks.Count)];
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.Mask, 1, $"{maskRand.Variation}_{maskRand.Colors[0]}_True");
                }
            }
            else if (item_chance >= 70) Chars.Repository.AddNewItem(null, locationName, location, ItemId.APPistol, rand.Next(5, 10), WeaponRepository.GetAirdropSerial(), true, 100);
            else if (item_chance >= 60)
            {
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.SweeperShotgun, rand.Next(1, 3), WeaponRepository.GetAirdropSerial(), true, 100);
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.CarbineRifleMk2, rand.Next(1, 3), WeaponRepository.GetAirdropSerial(), true, 100);
            }
            else if (item_chance >= 50) Chars.Repository.AddNewItem(null, locationName, location, ItemId.Gusenberg, rand.Next(1, 3), WeaponRepository.GetAirdropSerial(), true, 100);
            else if (item_chance >= 40)
            {
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.SniperRifle, rand.Next(1, 5), WeaponRepository.GetAirdropSerial(), true, 100);
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.AssaultShotgun, rand.Next(2, 5), WeaponRepository.GetAirdropSerial(), true, 100);
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.TacticalRifle, rand.Next(2, 4), WeaponRepository.GetAirdropSerial(), true, 100);

            }
            else if (item_chance >= 18)
            {
                if (item_chance >= 30)
                {
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.MarksmanRifle, rand.Next(1, 3), WeaponRepository.GetAirdropSerial(), true, 100);
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.Wrench, rand.Next(1, 3), WeaponRepository.GetAirdropSerial(), true, 100);
                }
                
                for (var item = 0; item < rand.Next(10, 20); item++)
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.Material, 250);

                for (var item = 0; item < rand.Next(10, 30); item++)
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.HealthKit, 10);
            }
            else if (item_chance >= 15) Chars.Repository.AddNewItem(null, locationName, location, ItemId.CarCoupon, 1, "Phoenix");
            else if (item_chance >= 3)
            {
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.CombatMG, rand.Next(1, 3), WeaponRepository.GetAirdropSerial(), true, 100);
                
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.HeavyShotgun, rand.Next(2, 4), WeaponRepository.GetAirdropSerial(), true, 100);
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.HeavyShotgun, rand.Next(2, 4), WeaponRepository.GetAirdropSerial(), true, 100);

                if (item_chance >= 7)
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.MarksmanPistol, rand.Next(1, 2), WeaponRepository.GetAirdropSerial(), true, 100);
                
                if (item_chance >= 8 && item_chance < 10) Chars.Repository.AddNewItem(null, locationName, location, ItemId.CarCoupon, 1, "Neon");
                else if (item_chance >= 6 && item_chance < 8) Chars.Repository.AddNewItem(null, locationName, location, ItemId.Mask, rand.Next(1, 2), "197_8_True");
            }
            else if (item_chance == 2) Chars.Repository.AddNewItem(null, locationName, location, ItemId.CarCoupon, 1, "Rapidgt3");
            else if (item_chance == 1) Chars.Repository.AddNewItem(null, locationName, location, ItemId.CarCoupon, 1, "Ferrari488");
        }

        public static void StopAirDropEvent()
        {
            try
            {
                foreach (var airDropData in AirDropsData)
                    Chars.Repository.RemoveAll($"airdrop_{airDropData.DropId}");

                foreach (var foreachPlayer in Character.Repository.GetPlayers())
                {
                    try
                    {
                        var foreachSessionData = foreachPlayer.GetSessionData();
                        if (foreachSessionData == null) continue;

                        foreach (var airDropData in AirDropsData)
                        Trigger.ClientEvent(foreachPlayer, "client.fight.dell", airDropData.DropId);

                        Trigger.ClientEvent(foreachPlayer, "client.blipZone.remove");
                        Trigger.ClientEvent(foreachPlayer, "remove.blip.aidrop");
                        Trigger.ClientEvent(foreachPlayer, "phone.notify", (int) DefaultNumber.Informer, $"Хола! По моим каналам прошла инфа, что AirDrop закончился. Надеюсь, у тебя всё чики-пуки, до новых встреч!", 15);
                        /*if (foreachPlayer.Dmension == 100)
                        {
                            Trigger.Dmension(foreachPlayer);
                            foreachSessionData.IsInAirDropZone = false;
                            Trigger.ClientEvent(foreachPlayer, "client.AirDrop.isZone", false);
                        }*/
                        foreachSessionData.IsInAirDropZone = false;
                        Trigger.ClientEvent(foreachPlayer, "client.AirDrop.isZone", false);
                        
                    }
                    catch (Exception e)
                    {
                        Log.Write($"StopAirDropEvent Players-foreach Exception: {e.ToString()}");
                    }
                }

                AirDropsData.Clear();
                TeamsInfo.Clear();
                AirDropEventStatus = 0;
            }
            catch (Exception e)
            {
                Log.Write($"StopAirDropEvent Exception: {e.ToString()}");
            }
        }

        public static void CreateEvent()
        {
            try
            {
                foreach (var airDropData in AirDropsData)
                {
                    if (airDropData.Status == 2) 
                        continue;
                    
                    if (airDropData.Status == 0 && airDropData.DateTimeNotification > DateTime.Now) 
                        continue;
                    
                    if (airDropData.Status == 1 && airDropData.DateTime > DateTime.Now) 
                        continue;

                    airDropData.Status++;
                    
                    foreach (var foreachPlayer in Character.Repository.GetPlayers())
                    {
                        
                        if (airDropData.Status == 1) 
                           Trigger.ClientEvent(foreachPlayer, "client.airdropZone.create", airDropData.CentralPosition, 300, 1, notificationMinutes);
                        else 
                           Trigger.ClientEvent(foreachPlayer, "client.fight.create", airDropData.DropId, 0, airDropData.Position, 2);

                           Trigger.ClientEvent(foreachPlayer, "create.blip.airdrop", airDropData.CentralPosition.X, airDropData.CentralPosition.Y, airDropData.CentralPosition.Z);
                        
                        Trigger.ClientEvent(foreachPlayer, "createWaypoint", airDropData.CentralPosition.X, airDropData.CentralPosition.Y);
                        
                    }

                    if (airDropData.Status == 2 && AirDropEventStatus < 2) 
                        AirDropEventStatus = 2;
                }
            }
            catch (Exception e)
            {
                Log.Write($"CreateEvent Exception: {e.ToString()}");
            }
        }

        public static bool IsPlayerToEvents(ExtPlayer player)
        {
            try
            {
                if (!TeamsInfo.ContainsKey(Manager.GetName(player.GetFractionId())))
                {
                    var organizationName = player.GetOrganizationName();
                    if (organizationName != String.Empty && !TeamsInfo.ContainsKey(organizationName))
                        return false;
                    
                    return false;
                }

                return true;
            }
            catch (Exception e)
            {
                Log.Write($"IsPlayerToEvents Exception: {e.ToString()}");
                return false;
            }
        }

        [CustomEvent("AirdropChangePlayerDimension")]
        public static void AirdropChangePlayerDimension(ExtPlayer player, int state)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (player.IsInVehicle)
                {
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("Запрещено находится в транспорте в радиуесе мереприятия AirDrop! / Наказание: jail/ban"), 15000);
                    VehicleManager.WarpPlayerOutOfVehicle(player);
                }

                if (state == 1)
                {
                    // Trigger.Dmension(player, 100);

                    sessionData.IsInAirDropZone = true;
                    Trigger.ClientEvent(player, "client.AirDrop.isZone", true);
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirGo), 15000);

                    foreach (var airDropData in AirDropsData)
                    {
                        if (airDropData.Status == 1)
                        {
                            Console.WriteLine("Status 1");
                            return;
                        }

                        if (airDropData.Status == 2)
                        {
                            Trigger.ClientEvent(player, "client.airdropZone.create", airDropData.CentralPosition, 300, 1, notificationMinutes);
                            Trigger.ClientEvent(player, "client.fight.create", airDropData.DropId, 0, airDropData.Position, 0);
                            Trigger.ClientEvent(player, "createWaypoint", airDropData.CentralPosition.X, airDropData.CentralPosition.Y);
                            Console.WriteLine("Status 2 | TRIGER ZONE");
                        }

                        if (TeamsInfo.ContainsKey(player.GetFractionName()))
                            TeamsInfo[player.GetFractionName()].TeammatesInZone += 1;
                        else
                        {
                            var organizationName = player.GetOrganizationName();
                            if (organizationName != String.Empty && TeamsInfo.ContainsKey(organizationName))
                                TeamsInfo[organizationName].TeammatesInZone += 1;
                        }

                        foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                        {
                            Trigger.ClientEvent(foreachPlayer, "airdrop.updateTeamsInfo", JsonConvert.SerializeObject(TeamsInfo.OrderBy(u => u.Value.TeamFrags).Reverse()));
                        }
                    }
                }
                else if (state == 2)
                {
                    sessionData.IsInAirDropZone = true;
                    Trigger.ClientEvent(player, "client.AirDrop.isZone", true);

                    if (TeamsInfo.ContainsKey(player.GetFractionName()))
                        TeamsInfo[player.GetFractionName()].TeammatesInZone -= 1;
                    else
                    {
                        var organizationName = player.GetOrganizationName();
                        if (organizationName != String.Empty && TeamsInfo.ContainsKey(organizationName))
                            TeamsInfo[organizationName].TeammatesInZone -= 1;
                    }

                    foreach (var foreachPlayer in Character.Repository.GetPlayers())
                    {
                        Trigger.ClientEvent(foreachPlayer, "airdrop.updateTeamsInfo", JsonConvert.SerializeObject(TeamsInfo.OrderBy(u => u.Value.TeamFrags).Reverse()));
                    }

                    if (AirDropEventStatus > 0)
                    {
                        foreach (var airDropData in AirDropsData)
                        {
                           // Trigger.ClientEvent(player, "client.fight.dell", airDropData.DropId);
                           // Trigger.ClientEvent(player, "client.blipZone.remove");
                        }

                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.LeaveAirTer), 3000);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"AirdropChangePlayerDmension Exception: {e.ToString()}");
            }
        }


        /// <summary>
        /// Когда вошел в зону
        /// </summary>
        /// <param name="player"></param>
        /// <param name="ShapeId"></param>

        [CustomEvent("CheckAirdropLockStatus")]
        public static void CheckAirdropLockStatus(ExtPlayer player, int ShapeId)
        {
            try
            {
                foreach (AirDropData airDropData in AirDropsData)
                {
                    if (airDropData.DropId == ShapeId)
                    {
                        if (airDropData.AirdropLockHealth > 0)
                        {
                            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PressEtoLockPick), 3000);
                            Trigger.ClientEvent(player, "client.updateAirdropHackStatus", true, airDropData.AirdropLockHealth);
                        }
                        else Trigger.ClientEvent(player, "client.updateAirdropHackStatus", false, 0);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"CheckAirdropLockStatus Exception: {e.ToString()}");
            }
        }

        [CustomEvent("AirdropChangeLockStatus")]
        public static void AirdropChangeLockStatus(ExtPlayer player, int ShapeId, int health)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (!sessionData.IsAirDropHacking) return;
                Trigger.StopAnimation(player);
                foreach (AirDropData airDropData in AirDropsData)
                {
                    if (airDropData.DropId == ShapeId)
                    {
                        airDropData.AirdropLockHealth = health;
                        airDropData.AirdropHackPlayerInfo = null;
                        sessionData.IsAirDropHacking = false;

                        if (airDropData.AirdropLockHealth <= 0)
                        {
                            int hack_chance = new Random().Next(1, 101);

                            if (hack_chance <= 50)
                            {
                                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucZamok), 3000);
                                var position = airDropData.Position;
                                ParticleFx.PlayFXonPos(position, 300f, position.X, position.Y, position.Z, "scr_indep_fireworks", "scr_indep_firework_shotburst", 5000);
                                Trigger.ClientEventInRange(position, 2.5f, "client.updateAirdropHackStatus", false, 0);
                            }
                            else
                            {
                                airDropData.AirdropLockHealth = 20;
                                Trigger.ClientEvent(player, "client.updateAirdropHackStatus", true, airDropData.AirdropLockHealth);
                                Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FailZamok), 3000);
                            }

                            ItemStruct armylockpick = Chars.Repository.isItem(player, "inventory", ItemId.ArmyLockpick);
                            int count = (armylockpick == null) ? 0 : armylockpick.Item.Count;
                            if (count > 0) Chars.Repository.Remove(player, $"char_{characterData.UUID}", "inventory", ItemId.ArmyLockpick, 1);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"AirdropChangeLockStatus Exception: {e.ToString()}");
            }
        }

        [CustomEvent("server.fight.open")]
        public static void OpenInventory(ExtPlayer player, int ShapeId)
        {
            try
            {

                foreach (AirDropData airDropData in AirDropsData)
                {
                    if (airDropData.DropId == ShapeId)
                    {
                        if (airDropData.AirdropLockHealth > 0)
                        {
                            if (airDropData.AirdropHackPlayerInfo != null)
                            {
                                var targetSessionData = airDropData.AirdropHackPlayerInfo.GetSessionData();
                                if (targetSessionData == null || !targetSessionData.IsAirDropHacking) airDropData.AirdropHackPlayerInfo = null;
                                else if (airDropData.Position.DistanceTo(airDropData.AirdropHackPlayerInfo.Position) > 3) airDropData.AirdropHackPlayerInfo = null;
                                else
                                {
                                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomebodyHacking), 3000);
                                    return;
                                }
                            }
                                
                            Trigger.ClientEvent(player, "client.updateAirdropHackStatus", true, airDropData.AirdropLockHealth);
                        }
                        else
                        {
                            Trigger.ClientEvent(player, "client.updateAirdropHackStatus", false, 0);
                            Chars.Repository.LoadOtherItemsData(player, "airdrop", ShapeId.ToString(), 10);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"OpenInventory Exception: {e.ToString()}");
            }
        }

        [CustomEvent("server.fight.player.start.hack")]
        public static void StartedHack(ExtPlayer player, int ShapeId)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (!FunctionsAccess.IsWorking("AirDrop_StartedHack"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }

                if (characterData.AdminLVL >= 1 && characterData.AdminLVL <= 5)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.RestrictedForAdmin), 3000);
                    return;
                }

                ItemStruct armylockpick = Chars.Repository.isItem(player, "inventory", ItemId.ArmyLockpick);
                int count = (armylockpick == null) ? 0 : armylockpick.Item.Count;

                if (count == 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoArmyLockpick), 3000);
                    return;
                }

                foreach (AirDropData airDropData in AirDropsData)
                {
                    if (airDropData.DropId == ShapeId)
                    {
                        if (airDropData.AirdropLockHealth > 0)
                        {
                            if (airDropData.AirdropHackPlayerInfo != null)
                            {
                                var targetSessionData = airDropData.AirdropHackPlayerInfo.GetSessionData();
                                if (targetSessionData == null || !targetSessionData.IsAirDropHacking) airDropData.AirdropHackPlayerInfo = null;
                                else if (airDropData.Position.DistanceTo(airDropData.AirdropHackPlayerInfo.Position) > 3) airDropData.AirdropHackPlayerInfo = null;
                                else
                                {
                                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomebodyHacking), 3000);
                                    return;
                                }
                            }

                            Trigger.PlayAnimation(player, "mp_weapons_deal_sting", "crackhead_bag_loop", 39);
                            // Trigger.ClientEventInRange(player.Position, 250f, "PlayAnimToKey", player, false, "airdropvzlom");
                            Trigger.ClientEvent(player, "airdrop_hackStatus", 1);

                            airDropData.AirdropHackPlayerInfo = player;
                            sessionData.IsAirDropHacking = true;
                        }
                        else
                        {
                            Trigger.ClientEvent(player, "client.updateAirdropHackStatus", false, 0);
                            Chars.Repository.LoadOtherItemsData(player, "airdrop", ShapeId.ToString(), 10);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"StartedHack Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.PedAirDrop)]
        public static void Open(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (sessionData.CuffedData.Cuffed)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsCuffed), 3000);
                    return;
                }
                if (sessionData.DeathData.InDeath)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsDying), 3000);
                    return;
                }
                if (Main.IHaveDemorgan(player, true)) return;
                if (!FunctionsAccess.IsWorking("PedAirDrop_Open"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }

                if (player.IsFractionMemberData())
                {
                    int random_dialog = new Random().Next(0, 2);
                    player.SelectQuest(new PlayerQuestModel("npc_airdrop", random_dialog, 0, false, DateTime.Now));
                    Trigger.ClientEvent(player, "client.quest.open", index, "npc_airdrop", random_dialog, 0, 0);
                }
                else
                {
                    if (player.IsOrganizationMemberData())
                    {
                        int random_dialog = new Random().Next(0, 2);
                        player.SelectQuest(new PlayerQuestModel("npc_airdrop", random_dialog, 0, false, DateTime.Now));
                        Trigger.ClientEvent(player, "client.quest.open", index, "npc_airdrop", random_dialog, 0, 0);
                    }
                    else
                    {
                        player.SelectQuest(new PlayerQuestModel("npc_airdrop", -1, 0, false, DateTime.Now));
                        Trigger.ClientEvent(player, "client.quest.open", index, "npc_airdrop", -1, 0, 0);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"Open Exception: {e.ToString()}");
            }
        }
        public static void BuyInfo(ExtPlayer player)
        {
            try
            {

                if (!player.IsCharacterData()) return;
                else if (!FunctionsAccess.IsWorking("PedAirDrop_BuyInfo"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }
                else if (IsPlayerToEvents(player))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirdropBuyed), 3000);
                    return;
                }
                else if (AirDropEventStatus == 2)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirdropAlready), 3000);
                    return;
                }
            //    else if (UpdateData.CanIChange(player, Main.PricesSettings.AirdropInfoPrice, true) != 255) return;

                if (DateTime.Now.Hour >= 1 && DateTime.Now.Hour <= 23 || DateTime.Now.Hour == 0 && DateTime.Now.Minute <= 10)
                    Trigger.ClientEvent(player, "openDialog", "PAY_AIRDROP_INFO", LangFunc.GetText(LangType.Ru, DataName.AidropOffer, Main.PricesSettings.AirdropInfoPrice));
                else
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AidropTime), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"Perform Exception: {e.ToString()}");
            }
        }
        public static void Perform(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                else if (!FunctionsAccess.IsWorking("PedAirDrop_Perform"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }
                else if (UpdateData.CanIChange(player, Main.PricesSettings.AirdropOrderPrice, true) != 255) return;
                else if (AirDropEventStatus > 0)
                {
                    string nextAirDropTime = "Следующий AirDrop можно будет заказать в " + (AirDropEndEventTime.Hour < 10 ? $"0{AirDropEndEventTime.Hour}" : $"{AirDropEndEventTime.Hour}") + ":" + (AirDropEndEventTime.Minute < 10 ? $"0{AirDropEndEventTime.Minute}" : $"{AirDropEndEventTime.Minute}");
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirdropWaiting, nextAirDropTime), 3000);
                    return;
                }

                if (DateTime.Now.Hour >= 1 && DateTime.Now.Hour <= 23)
                    Trigger.ClientEvent(player, "openDialog", "PAY_AIRDROP_ORDER", LangFunc.GetText(LangType.Ru, DataName.AirdropBuyingg, Main.PricesSettings.AirdropOrderPrice));
                else
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AidropTime), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"Perform Exception: {e.ToString()}");
            }
        }

        [CustomEvent("CheckAirDrop")]
        public static void HappesReload(ExtPlayer player)
        {
            try
            {
                foreach (var airDropData in AirDropsData)
                {

                    if (airDropData.Status == 1)
                    {
                        Console.WriteLine("Status 1");
                        return;
                    }

                    //    continue;

                    if (airDropData.Status == 2)
                    {
                        //    DeleteAirdropExit();
                        Trigger.ClientEvent(player, "client.airdropZone.create", airDropData.CentralPosition, 300, 1, notificationMinutes);
                        Trigger.ClientEvent(player, "client.fight.create", airDropData.DropId, 0, airDropData.Position, 0);
                        Trigger.ClientEvent(player, "createWaypoint", airDropData.CentralPosition.X, airDropData.CentralPosition.Y);
                        Trigger.ClientEvent(player, "create.blip.airdrop", airDropData.CentralPosition.X, airDropData.CentralPosition.Y, airDropData.CentralPosition.Z);
                        Console.WriteLine("Status 2");
                        return;
                    }

                    /*
                    if (airDropData.Status == 3)
                    {
                        //    DeleteAirdropExit();
                        Trigger.ClientEvent(player, "client.airdropZone.create", airDropData.CentralPosition, 500, 1, notificationMinutes);
                        Trigger.ClientEvent(player, "client.fight.create", airDropData.DropId, 0, airDropData.Position, 0);
                        Trigger.ClientEvent(player, "createWaypoint", airDropData.CentralPosition.X, airDropData.CentralPosition.Y);
                        Console.WriteLine("Status 2");
                        return;
                    }*/
                }
            }
            catch (Exception e)
            {
                Log.Write($"CreateEvent Exception: {e.ToString()}");
            }
        }

        public static void PayAirdropInfo(ExtPlayer player)
        {
            try
            {
                if (!FunctionsAccess.IsWorking("PedAirDrop_BuyInfo"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                else if (IsPlayerToEvents(player))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirdropBuyed), 3000);
                    return;
                }
                else if (AirDropEventStatus == 2)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirdropAlready), 3000);
                    return;
                }
                else if (UpdateData.CanIChange(player, Main.PricesSettings.AirdropInfoPrice, true) != 255) return;

                if (DateTime.Now.Hour >= 1 && DateTime.Now.Hour <= 23 || DateTime.Now.Hour == 0 && DateTime.Now.Minute <= 10)
                {
                    var fracId = player.GetFractionId();
                    if (fracId > (int)Fractions.Models.Fractions.None)
                    {
                        TeamsInfo.Add(player.GetFractionName(), new TeamData(0, 0));

                        foreach (AirDropData airDropData in AirDropsData)
                        {
                            if ((airDropData.Status == 0 || airDropData.Status == 1) && DateTime.Now.AddMinutes(10) > airDropData.DateTime)
                            {
                                foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                                {
                                    var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                                    if (foreachMemberFractionData == null) 
                                        continue;
                                    
                                    if (foreachMemberFractionData.Id == fracId)
                                    {
                                        Trigger.ClientEvent(foreachPlayer, "client.airdropZone.create", airDropData.CentralPosition, 300, 1, notificationMinutes);
                                        Trigger.ClientEvent(foreachPlayer, "createWaypoint", airDropData.CentralPosition.X, airDropData.CentralPosition.Y);
                                        
                                    }
                                }
                            }

                            if (airDropData.Status == 1 && AirDropEventStatus < 2) AirDropEventStatus = 2;
                        }
                    }
                    else
                    {
                        var organizationData = player.GetOrganizationData();
                        if (organizationData != null) 
                        {
                            TeamsInfo[organizationData.Name] = new TeamData(0, 0);

                            foreach (AirDropData airDropData in AirDropsData)
                            {
                                if ((airDropData.Status == 0 || airDropData.Status == 1) && DateTime.Now.AddMinutes(10) > airDropData.DateTime)
                                {
                                    foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                                    {
                                        var foreachMemberOrganizationData = foreachPlayer.GetOrganizationMemberData();
                                        if (foreachMemberOrganizationData == null) continue;
                                        if (foreachMemberOrganizationData.Id == organizationData.Id)
                                        {
                                            Trigger.ClientEvent(foreachPlayer, "client.airdropZone.create", airDropData.CentralPosition, 300, 1, notificationMinutes);
                                            Trigger.ClientEvent(foreachPlayer, "createWaypoint", airDropData.CentralPosition.X, airDropData.CentralPosition.Y);
                                        }
                                    }
                                }

                                if (airDropData.Status == 1 && AirDropEventStatus < 2) AirDropEventStatus = 2;
                            }
                        }
                        else
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirdropSub), 3000);
                            return;
                        }
                    }

                 //   Wallet.Change(player, -Main.PricesSettings.AirdropInfoPrice);
                //    GameLog.Money($"player({characterData.UUID})", $"server", Main.PricesSettings.AirdropInfoPrice, $"buyAirDropInfo");

                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirdropSubbed), 3000);

                    if (AirDropEventStatus == 1)
                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AidropFractions), 10000);
                }
                else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AidropTime), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"Perform Exception: {e.ToString()}");
            }
        }
        public static void PayAirdropOrder(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                else if (!FunctionsAccess.IsWorking("PedAirDrop_Perform"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }
                else if (UpdateData.CanIChange(player, Main.PricesSettings.AirdropOrderPrice, true) != 255) return;
                else if (AirDropEventStatus > 0)
                {
                    string nextAirDropTime = "Следующий AirDrop можно будет заказать в " + (AirDropEndEventTime.Hour < 10 ? $"0{AirDropEndEventTime.Hour}" : $"{AirDropEndEventTime.Hour}") + ":" + (AirDropEndEventTime.Minute < 10 ? $"0{AirDropEndEventTime.Minute}" : $"{AirDropEndEventTime.Minute}");
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirdropWaiting, nextAirDropTime), 3000);
                    return;
                }

                if (DateTime.Now.Hour >= 1 && DateTime.Now.Hour <= 23)
                {
                    
                    {
                        var fractionName = player.GetFractionName();
                        if (fractionName != String.Empty)
                        {
                            TeamsInfo.Add(fractionName, new TeamData(0, 0));
                        }
                        else
                        {
                            var organizationName = player.GetOrganizationName();
                            if (organizationName != String.Empty)
                            {
                                TeamsInfo[organizationName] = new TeamData(0, 0);
                            }
                            else
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirdropSub), 3000);
                                return;
                            }
                        }
                    }

                    Wallet.Change(player, -Main.PricesSettings.AirdropOrderPrice);
                    GameLog.Money($"player({characterData.UUID})", $"server", Main.PricesSettings.AirdropOrderPrice, $"buyAirDropOrder");

                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirdropZakazan), 3000);
                    
                    //Trigger.ClientEvent(player, "phone.notify", 99999999, $"Прррррриветик! Спасибо за заказ! Подготовлю для тебя AirDrop в лучшем виде. Скоро дам инфу, пока просто жди :innocent:", 13);

                    StartEvent(true, false);
                }
                else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AidropTime), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"Perform Exception: {e.ToString()}");
            }
        }

        public static void AirDropDeathHandler(ExtPlayer player, ExtPlayer entityKiller)
        {
            try
            {
                var fracId = player.GetFractionId();
                var targetFracId = entityKiller.GetFractionId();
                if (fracId != 0 && fracId == targetFracId) return;
                
                var memberOrganizationData = player.GetOrganizationMemberData();
                
                if (memberOrganizationData != null)
                {
                    var killerMemberOrganizationData = entityKiller.GetOrganizationMemberData();
                    
                    if (killerMemberOrganizationData != null && memberOrganizationData.Id == killerMemberOrganizationData.Id)
                        return;
                }

                if (TeamsInfo.ContainsKey(Manager.GetName(targetFracId))) 
                    TeamsInfo[Manager.GetName(targetFracId)].TeamFrags += 1;
                else if (memberOrganizationData != null)
                {
                    var organizationData = Organizations.Manager.GetOrganizationData(memberOrganizationData.Id);
                    if (organizationData != null && TeamsInfo.ContainsKey(organizationData.Name))
                        TeamsInfo[organizationData.Name].TeamFrags += 1;
                }

                foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                {
                    Trigger.ClientEvent(foreachPlayer, "airdrop.updateTeamsInfo", JsonConvert.SerializeObject(TeamsInfo.OrderBy(u => u.Value.TeamFrags).Reverse()));
                }
            }
            catch (Exception e)
            {
                Log.Write($"AirDropDeathHandler Exception: {e.ToString()}");
            }
        }

        public static void onPlayerDisconnectedhandler(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;



                if (TeamsInfo.ContainsKey(player.GetFractionName())) 
                    TeamsInfo[player.GetFractionName()].TeammatesInZone -= 1;
                else
                {
                    var organizationName = player.GetOrganizationName();
                    if (organizationName != String.Empty && TeamsInfo.ContainsKey(organizationName)) 
                        TeamsInfo[organizationName].TeammatesInZone -= 1;
                }

                foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                {
                    Trigger.ClientEvent(foreachPlayer, "airdrop.updateTeamsInfo", JsonConvert.SerializeObject(TeamsInfo.OrderBy(u => u.Value.TeamFrags).Reverse()));
                }

               // Trigger.Dimension(player);
            }
            catch (Exception e)
            {
                Log.Write($"onPlayerDisconnectedhandler Exception: {e.ToString()}");
            }
        }
        
        
        [Command("t2")]
        public static void CMD_t2(ExtPlayer player)
        {
            try
            {
                if (Main.ServerNumber != 0) return;
                var vehicle = player.Vehicle;
                if (vehicle == null)
                    return;
                Sounds.PlayPlayer3d(vehicle, "sounds/pd.ogg", new SoundData
                {
                    maxDistance = 35,
                    volume = 1,
                }, range: 250f);
            }
            catch (Exception e)
            {
                Log.Write($"CMD_t1 Exception: {e.ToString()}");
            }
        }
        
        
        //Trigger.ClientEvent(foreachPlayer, "client.fight.create", AirDropData.DropId, 0, AirDropData.Position, 2);
        [Command("airlist")]
        public static void CMD_airlist(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (characterData.AdminLVL < 1) return;

                if (AirDropEventStatus == 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AirNeZapushen), 3000);
                    return;
                }

                Trigger.SendChatMessage(player, "=== AIRLIST ===");

                foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                {
                    var foreachSessionData = foreachPlayer.GetSessionData();
                    if (foreachSessionData == null) continue;
                    if (!foreachSessionData.IsInAirDropZone) continue;
                    Trigger.SendChatMessage(player, $"[{foreachPlayer.Value}] {foreachPlayer.Name}");
                }

                Trigger.SendChatMessage(player, "=== AIRLIST ===");
            }
            catch (Exception e)
            {
                Log.Write($"CMD_airlist Exception: {e.ToString()}");
            }
        }
        [Command("starttestairdrop")]
        public static void CMD_starttestairdrop(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (characterData.AdminLVL < 8) return;
                StartEvent(true, true);
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.Adminstopaird), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"CMD_starttestairdrop Exception: {e.ToString()}");
            }
        }
        [Command("stopairdrop")]
        public static void CMD_stopairdrop(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (characterData.AdminLVL < 8) return;
                StopAirDropEvent();
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.Adminstopped), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"CMD_stopairdrop Exception: {e.ToString()}");
            }
        }

        [CustomEvent("airdrop.list.info")]
        public static void CMD_airdrop2(ExtPlayer player)
        {
            try
            {
                
                


                    /*{
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoUchastnik), 3000);
                        return;
                    }*/



                    Trigger.SendChatMessage(player, "=== AIRDROP TIME ===");



                    Trigger.SendChatMessage(player, LangFunc.GetText("9:00"));
                    Trigger.SendChatMessage(player, LangFunc.GetText("12:00"));
                    Trigger.SendChatMessage(player, LangFunc.GetText("15:00"));
                    Trigger.SendChatMessage(player, LangFunc.GetText("18:00"));
                    Trigger.SendChatMessage(player, LangFunc.GetText("21:00"));

                    Trigger.SendChatMessage(player, "=== AIRDROP TIME ===");
                
            }
            catch (Exception e)
            {
                Log.Write($"CMD_airdrop Exception: {e.ToString()}");
            }
        }

        [Command("airdrop")]
        public static void CMD_airdrop(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;

                
                /*{
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoUchastnik), 3000);
                    return;
                }*/

                List<DateTime> airDropsTimeInfo = new List<DateTime>();

                foreach (AirDropData airDropData in AirDropsData)
                    airDropsTimeInfo.Add(airDropData.DateTime);

                //airDropsTimeInfo.Sort((x, y) => x.Date.CompareTo(y.Date));
                airDropsTimeInfo = airDropsTimeInfo.OrderBy(x => x.TimeOfDay).ToList();

                if (airDropsTimeInfo.Count > 0)
                {
                    Trigger.SendChatMessage(player, "=== AIRDROP TIME ===");

                    for (int i = 0; i < airDropsTimeInfo.Count; i++)
                        Trigger.SendChatMessage(player, $"№{i + 1} | " + (airDropsTimeInfo[i].Hour < 10 ? $"0{airDropsTimeInfo[i].Hour}" : $"{airDropsTimeInfo[i].Hour}") + ":" + (airDropsTimeInfo[i].Minute < 10 ? $"0{airDropsTimeInfo[i].Minute}" : $"{airDropsTimeInfo[i].Minute}"));

                    Trigger.SendChatMessage(player, LangFunc.GetText(LangType.Ru, DataName.Air1));
                    Trigger.SendChatMessage(player, LangFunc.GetText(LangType.Ru, DataName.Air2));
                    Trigger.SendChatMessage(player, LangFunc.GetText(LangType.Ru, DataName.Air3));

                    Trigger.SendChatMessage(player, "=== AIRDROP TIME ===");
                }
                else Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoInfo), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"CMD_airdrop Exception: {e.ToString()}");
            }
        }
    }
}