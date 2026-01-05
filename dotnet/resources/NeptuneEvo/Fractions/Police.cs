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
using System.Collections.Concurrent;

namespace NeptuneEvo.Fractions
{
    class Police : Script
    {
        private static readonly nLog Log = new nLog("Fractions.Police");

        private static int PedSecretaryId = 0;


        public static Dictionary<string, (string, string)> WantedVehicles = new Dictionary<string, (string, string)>();

        public static Dictionary<ExtPlayer, ExtBlip> PoliceCalls = new Dictionary<ExtPlayer, ExtBlip>();//ToDo
        public static Dictionary<int, ExtBlip> PoliceHouseCalls = new Dictionary<int, ExtBlip>();//ToDo
        public static Dictionary<int, ExtBlip> PoliceCarsCalls = new Dictionary<int, ExtBlip>();//ToDo
        public static Dictionary<int, ExtBlip> PoliceSafesCalls = new Dictionary<int, ExtBlip>();//ToDo

        public static GTANetworkAPI.Object mj_atomic_synth = null;


        private static Vector3 ArrestPosition = new Vector3(481.40088, -1010.83453, 26.273132);
        public static Vector3 GunsPosition = new Vector3(479.0797, -996.76697, 30.69196);
        public static Vector3 CloakroomPosition = new Vector3(463.51648, -996.40875, 30.68949);
        private static Vector3 CloakroomSpecialPosition = new Vector3(463.5043, -999.32587, 30.68949);
        public static Vector3 PrisonPosition = new Vector3(480.95743, -1014.3073, 26.27313);
        public static Vector3 ExitPrisonPosition = new Vector3(477.8819, -976.16113, 27.98412);
        private static Vector3 StockPosition = new Vector3(486.9647, -995.9626, 30.68962);
        private static Vector3 VehicleBoostPosition = new Vector3(1408.2571, 183.5331, -49.280865);//463.32733, -1019.0836, 28.10166
        private static Vector3 VehicleRepairPosition = new Vector3(447.07394, -1013.2826, 28.541023); 
        private static Vector3 Repaircar1 = new Vector3(-180.58282, -1314.359, 31.188879);

        public static Vector3 ArrestPositionsaspa = new Vector3(1788.2812, 2595.7644, 45.798412);
        public static Vector3 PrisonPositionsaspa = new Vector3(1690.2166, 2635.8713, 45.564857);
        public static Vector3 ExitPrisonPositionsaspa = new Vector3(1835.3215, 2588.9805, 45.890785);
        private static Vector3 RemoveCar = new Vector3(-455.47256, -1712.0742, 18.64182);
        private static Vector3 DrellAndStart = new Vector3(9.195242, -1104.2915, 28.809788); // 
        private static Vector3 RobberyGunShopEnums = new Vector3(22.034647, -1110.1521, 29.797009); //  RobberyGunShopTakeBox
        private static Vector3 RobberyGunShopTakeBox = new Vector3(16.321844, -1104.3594, 29.301949);
        private static Vector3 ZakazPostavki = new Vector3(-542.6597, -199.85268, 47.546356);
        
        private static Vector3 MarketPlace = new Vector3(-826.89325, -758.50604, 22.221401);
        //-826.89325, -758.50604, 22.221401
        
        private static Vector3 CraftMenuCrime = new Vector3(-254.27872, -1520.1465, 31.560322);
        private static bool isPostavkaStarted = false;
        public static ColShape postavkaColShape;
        private static bool Stejemtipa = false;
        private static Dictionary<int, DateTime> Posledniyastije4ka = new Dictionary<int, DateTime>();
        private static DateTime lastPostavka;
        private static Dictionary<ExtPlayer, ExtPlayer> currentSuspects = new Dictionary<ExtPlayer, ExtPlayer>();
        private static GTANetworkAPI.Object ex_prop_crate_expl_bc;
        private static DateTime LastRobberyGunShop;
        private static bool isDrellbila = true;
        private static Dictionary<ExtPlayer, DateTime> lastCommandUse = new Dictionary<ExtPlayer, DateTime>();
        public static Vector3 SpankPosition = new Vector3(713.5741, 4093.6995, 34.727818);
        public static GTANetworkAPI.Object mj_az_box = null;
        private static Vector3 UploadTucker = new Vector3(809.24335, -3124.0635, 5.893313);
        private static Vector3 ArendaTrailer = new Vector3(812.8401, -3147.625, 6.1452947);

        private static Vector3 FractionWeaponBot = new Vector3(478.20447, -1000.62805, 30.691986);
     //   private static Vector3 DiverPed = new Vector3(-911.4685, 6138.306, 5.399228);

     //   private static Vector3 DriverOpenBox = new Vector3(-983.5713, 6236.6865, 2.9879441);


        //        private static Vector3 UnhookTrailer = new Vector3(927.5527, -3144.9143, 5.898849);
        //      bool isDroptakeboxUsed = false;

        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
              //  CreateVehicleAtCoordinates();

            

                foreach (Vector3 trailer in UnhookTrailers)
                {
                    CustomColShape.CreateSphereColShape(trailer, 5f, 0, ColShapeEnums.UnhookTrailer);
                    NAPI.Marker.CreateMarker(36, trailer + new Vector3(0, 0, 0.5f), new Vector3(), new Vector3(), 3.5f,
                        new Color(255, 255, 255, 220));
                }

                CustomColShape.CreateSphereColShape(UploadTucker, 5f, 0, ColShapeEnums.UploadTucker);
                NAPI.Marker.CreateMarker(36, UploadTucker + new Vector3(0, 0, 0.5f), new Vector3(), new Vector3(), 3.5f, new Color(255, 255, 255, 220));

          //      CustomColShape.CreateSphereColShape(DriverOpenBox, 5f, 0, ColShapeEnums.DriverOpenBox);
            //    NAPI.Marker.CreateMarker(36, DriverOpenBox + new Vector3(0, 0, 0.5f), new Vector3(), new Vector3(), 3.5f, new Color(255, 255, 255, 220));


                Main.CreateBlip(new Main.BlipData(50, "Взятие заказов для Дальнобойщиков", UploadTucker, 1, true));

                Main.CreateBlip(new Main.BlipData(479, "Взятие аренды прицепов", ArendaTrailer, 45, true));

            //    Main.CreateBlip(new Main.BlipData(729, "Дайвер", DiverPed, 4, true));

                //    CustomColShape.CreateSphereColShape(UnhookTrailer, 5f, 0, ColShapeEnums.UnhookTrailer);
                //    NAPI.Marker.CreateMarker(36, UnhookTrailer + new Vector3(0, 0, 0.5f), new Vector3(), new Vector3(), 3.5f,
                //       new Color(255, 255, 255, 220));    

                Main.CreateBlip(new Main.BlipData(526, "Police", GunsPosition, 38, true));

               // CustomColShape.CreateCylinderColShape(new Vector3(-826.89325, -758.50604, 22.221401), 30f, 2, 5, ColShapeEnums.MarketPlaceStock);
                
                CustomColShape.CreateCylinderColShape(ZakazPostavki, 6, 3, 0, ColShapeEnums.ZakazPostavki, 0);
                CustomColShape.CreateCylinderColShape(MarketPlace, 20, 3, 0, ColShapeEnums.MarketPlaceStock, 0);

                Main.CreateBlip(new Main.BlipData(557, "Склад Marketplace", MarketPlace, 38, true));
                //557
                NAPI.Marker.CreateMarker(35, ZakazPostavki, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));


                //                NAPI.Marker.CreateMarker(42, PlayerDisconnected, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));

                //                NAPI.Marker.CreateMarker(36, Postavka, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));

                Main.CreateBlip(new Main.BlipData(544, "Свалка", RemoveCar, 40, true));
                CustomColShape.CreateCylinderColShape(RemoveCar, 6, 3, 0, ColShapeEnums.RemoveCar, 0);
                NAPI.Marker.CreateMarker(36, RemoveCar, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));


                CustomColShape.CreateCylinderColShape(ArrestPosition, 6, 3, 0, ColShapeEnums.FractionPolicArrest, 0);
                CustomColShape.CreateCylinderColShape(ArrestPositionsaspa, 7, 3, 0, ColShapeEnums.FractionPolicArrestsaspa, 0);
                //CustomColShape.CreateCylinderColShape(policeCheckpoints[1], 1, 2, 0, ColShapeEnums.FractionPolic, 1);

                CustomColShape.CreateCylinderColShape(CloakroomPosition, 1, 2, 0, ColShapeEnums.FractionPolic, 2);
                CustomColShape.CreateCylinderColShape(FractionWeaponBot, 1, 2, 0, ColShapeEnums.FracPolicWeaponBot, 2);
                NAPI.Marker.CreateMarker(30, CloakroomPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(CloakroomSpecialPosition, 1, 2, 0, ColShapeEnums.FractionPolic, 3);
                NAPI.Marker.CreateMarker(30, CloakroomSpecialPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));

                //CustomColShape.CreateCylinderColShape(policeCheckpoints[7], 1, 2, 0, ColShapeEnums.FractionPolic, 4);
                CustomColShape.CreateCylinderColShape(StockPosition, 1, 2, 0, ColShapeEnums.FractionPolic, 5);
                NAPI.Marker.CreateMarker(20, StockPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(VehicleBoostPosition, 3, 5, 1, ColShapeEnums.FractionPolic, 6);
                NAPI.Marker.CreateMarker(44, VehicleBoostPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220), dimension: 1);

                Main.CreateBlip(new Main.BlipData(544, "Ремонт авто", Repaircar1, 40, true));
                CustomColShape.CreateCylinderColShape(Repaircar1, 3, 5, 0, ColShapeEnums.Repaircar1, 9); // repair
                NAPI.Marker.CreateMarker(1, new Vector3(Repaircar1.X, Repaircar1.Y, Repaircar1.Z - 1.75), new Vector3(), new Vector3(), 3f, new Color(255, 255, 255, 220));
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("~w~Ремонт наземного транспорта"), Repaircar1, 5F, 0.3F, 0, new Color(255, 255, 255));

                CustomColShape.CreateCylinderColShape(VehicleRepairPosition, 3, 5, 0, ColShapeEnums.FractionPolic, 9); // repair
                NAPI.Marker.CreateMarker(1, new Vector3(VehicleRepairPosition.X, VehicleRepairPosition.Y, VehicleRepairPosition.Z - 1.75), new Vector3(), new Vector3(), 3f, new Color(255, 255, 255, 220));
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("~w~Ремонт наземного транспорта"), VehicleRepairPosition, 5F, 0.3F, 0, new Color(255, 255, 255));

                Ped ped = PedSystem.Repository.CreateQuest("s_m_y_cop_01", new Vector3(442.6866f, -981.88605f, 30.689486f), 89.897484f, title: "~y~NPC~w~ Офицер Энтони\nДежурный", colShapeEnums: ColShapeEnums.FracPolic); // new 440.2257, -978.9015, 30.689318 old 442.6866f, -981.88605f, 30.689486f
                PedSecretaryId = ped.Value;
                ExtPed extPed2 = PedSystem.Repository.CreateQuest("ig_prolsec_02", new Vector3(1788.2812, 2595.7644, 45.798412), -166.05994f, title: "~y~NPC~w~ Надзиратель\nОтвечает за прием задержанных", colShapeEnums: ColShapeEnums.SaspaNpc);
                ExtPed extPed3 = PedSystem.Repository.CreateQuest("ig_prolsec_02", new Vector3(479.52103, -1011.6959, 26.27321), -3.5863f, title: "~y~NPC~w~ Дежурный\nОтвечает за прием задержанных", colShapeEnums: ColShapeEnums.SaspaNpc);
                PedSystem.Repository.CreateQuest("s_m_m_fibsec_01", new Vector3(480.30875, -996.65125, 30.689817), 90.246994f, title: "~y~NPC~w~ Агент Роберт\nСкладской", colShapeEnums: ColShapeEnums.FracPolicWeaponBot);
                PedSystem.Repository.CreateQuest("s_f_y_cop_01", new Vector3(442.5702, -978.62854, 30.689486), 100.0675f, title: "~y~NPC~w~ Офицер Лиса\nВызвать сотрудника", colShapeEnums: ColShapeEnums.CallPoliceMember);
                PedSystem.Repository.CreateQuest("mp_f_execpa_01", new Vector3(-539.62286, -191.81549, 47.433067), -161.53929f, title: "~y~NPC~w~ Сара\nЗаказ поставки", colShapeEnums: ColShapeEnums.OpenZakazPostavki);
                PedSystem.Repository.CreateQuest("s_m_y_dealer_01", new Vector3(2456.2676, 4980.8623, 46.822346), 170.06003f, title: "~y~NPC~w~ Сиплый\nЗаказ ограбления", colShapeEnums: ColShapeEnums.OpenZakazGunShop);

                
             //   PedSystem.Repository.CreateQuest("ig_old_man2", new Vector3(-911.4685, 6138.306, 5.399228), 8.153606f, title: "~y~NPC~w~ Дайвер\n", colShapeEnums: ColShapeEnums.DiverNpc);
                
        //        Vector3 position = new Vector3(811.6294f, -3145.4248f, 6.531924f);
               // TextLabel startLabel = NAPI.TextLabel.CreateTextLabel("~y~Доска объявлений~w~\n ~y~За AC~w~ \ntanker | tr4 | tr2 \n~y~За RB~w~ \n docktrailer | tanker | tanker2 \n~y~За $~w~ \n trailerlarge | trailerlogs | trailers2 | trailers3 | trailers4 | tvtrailer", position, 7, 1, 0, new Color(255, 255, 255));
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }


//[Command("openphomebymarket2")]
public static void CMD_getInfoPlayer242(ExtPlayer player, string number)
{
    try
    {
        Trigger.ClientEvent(player, "client.phone.call", number);
        Trigger.ClientEvent(player, "client.phone.open");
    }
    catch (Exception e)
    {
        Log.Write($"CMD_getInfoPlayer24 Exception: {e.ToString()}");
    }
}

[Command("openphomebymarket243")]
public static void CMD_getInfoPlayer24652(ExtPlayer player)
{
    try
    {
        Trigger.ClientEvent(player, "AttachNearestVehicle");
    }
    catch (Exception e)
    {
        Log.Write($"CMD_getInfoPlayer24 Exception: {e.ToString()}");
    }
}

[Command("openphomebymarket2435")]
public static void CMD_getInfoPlayer246525(ExtPlayer player)
{
    try
    {
        Trigger.ClientEvent(player, "DetachVehicle");
    }
    catch (Exception e)
    {
        Log.Write($"CMD_getInfoPlayer24 Exception: {e.ToString()}");
    }
}



        public static void CMD_getInfoPlayer(ExtPlayer player, int uuid)
        {
            try
            {
                NeptuneEvo.GUI.Docs.CheckStatsPlayer(player, Main.GetPlayerByUUID(uuid));
            }
            catch (Exception e)
            {
                Log.Write($"CMD_sendTargetToDemorgan Exception: {e.ToString()}");
            }
        }

       // [Command("getinfoplayerjail")]
        public static void CMD_getInfoPlayerJail(ExtPlayer player, bool Unjail)
        {
            try
            {
                var uuid = player.GetUUID();
                Admin.CMD_GetDemorganInfo(player, Main.GetPlayerByUUID(uuid), Unjail);
            }
            catch (Exception e)
            {
                Log.Write($"CMD_sendTargetToDemorgan Exception: {e.ToString()}");
            }
        }

// public class Color
// {
//     public int Red { get; set; }
//     public int Green { get; set; }
//     public int Blue { get; set; }
//     public int Alpha { get; set; }

//     public override string ToString()
//     {
//         return $"rgb({Red}, {Green}, {Blue})";
//     }
// }

public static async Task CheckOrganizationColor(ExtPlayer player)
{
    var organizationData = player.GetOrganizationData();
    if (organizationData == null)
    {
        Console.WriteLine("Player is not part of any organization.");
        return;
    }

    try
    {
        await using var db = new ServerBD("MainDB");

        // Получаем значение цвета в формате JSON из базы данных
        var colorJson = await db.Organizations
                                .Where(o => o.Organization == organizationData.Id)
                                .Select(o => o.Color)
                                .FirstOrDefaultAsync();

        if (!string.IsNullOrEmpty(colorJson))
        {
            // Выводим JSON-строку, представляющую цвет, в консоль
            Console.WriteLine($"Organization Color: {colorJson}");

            // Десериализуем JSON-строку в объект Color с использованием Newtonsoft.Json
            var color = JsonConvert.DeserializeObject<Color>(colorJson);

            // Устанавливаем цвет семьи в shared data
           // player.SetSharedData("FAMILY_COLOR", new[] { color.Red, color.Green, color.Blue });
            player.SetSharedData("FAMILY_COLOR", new { color.Red, color.Green, color.Blue, color.Alpha });


            Console.WriteLine($"Family color set to rgb({color.Red}, {color.Green}, {color.Blue}) for player {player.Name}.");
        }
        else
        {
            Console.WriteLine("Organization does not have a color set.");
        }
    }
    catch (Exception e)
    {
        Log.Write($"CheckOrganizationColor Exception: {e}");
    }
}

//[Command("checkfemily")]
public static void CMD_CheckFemily(ExtPlayer player)
{
    try
    {
        var organizationMemberData = player.GetOrganizationData();

        if (organizationMemberData != null && !string.IsNullOrEmpty(organizationMemberData.Name))
        {
            // Проверяем, есть ли улучшение у семьи (NameUP == 1)
            if (organizationMemberData.NameUP == 1)
            {
                // Сохраняем название семьи в shared data
                player.SetSharedData("FAMILY_NAME", organizationMemberData.Name);

                // Вызов метода для установки цвета семьи
                NAPI.Task.Run(() =>
                {
                    CheckOrganizationColor(player).GetAwaiter().GetResult();
                });

                

                Console.WriteLine($"Player {player.Name} in family {organizationMemberData.Name} with upgraded name.");
            }
            else
            {
                Console.WriteLine($"{organizationMemberData.NameUP}");
                Console.WriteLine($"Player {player.Name} in family {organizationMemberData.Name}, but family upgrade not applied.");
            }
        }
        else
        {
            // Если игрок не состоит в семье, удаляем shared data
            player.ResetSharedData("FAMILY_NAME");
            player.ResetSharedData("FAMILY_COLOR");

            Console.WriteLine($"Player {player.Name} no family.");
        }
    }
    catch (Exception e)
    {
        Log.Write($"CMD_CheckFemily Exception: {e}");
    }
}
        public static void LogCuffStatus()
        {
            foreach (var kvp in DisconnectStatusManager.GetCuffedByPlayerIdStatus())
            {
                int playerId = kvp.Key;
                var cuffInfo = kvp.Value;

                Log.Write($"PlayerId: {playerId}, CuffedByPlayerId: {cuffInfo.cuffedByPlayerId}, TargetPlayerId: {cuffInfo.targetPlayerId}");
            }
        }

        // [Command("checkcuffstatus")]
        // public void CMD_CheckCuffStatus(ExtPlayer player)
        // {
        //     LogCuffStatus();
        // }

        
    //    public static void OnPlayerLogin(ExtPlayer player)
    //     {
    //     var sessionData = player.GetSessionData();
    //     if (sessionData == null)
    //     {
    //         Log.Write("OnPlayerLogin | Session data is null for player.");
    //         return;
    //     }

    //     int playerId = player.GetUUID();
        
    //     if (DisconnectStatusManager.GetDisconnectStatus(playerId, out DateTime disconnectTime, out int? cuffedByPlayerId))
    //     {
    //         Log.Write($"OnPlayerLogin | Player {player.Name} was disconnected while cuffed. Cuffed by PlayerId: {cuffedByPlayerId}, DisconnectTime: {disconnectTime}");

    //         if (cuffedByPlayerId.HasValue)
    //         {
    //             sessionData.CuffedData.Cuffed = true;
    //             sessionData.CuffedData.CuffedByCop = true; // Укажите нужное значение, если это необходимо
    //             sessionData.CuffedData.CuffedByPlayerId = cuffedByPlayerId.Value;

    //             // Применение наручников
    //             player.PlayAnimation("mp_arresting", "idle", 39);
    //             Main.OnAntiAnim(player);
    //             Attachments.AddAttachment(player, Attachments.AttachmentsName.Cuffs);

    //             Trigger.ClientEvent(player, "CUFFED", true);
    //             Chars.Repository.ItemsClose(player, true);
    //             Trigger.ClientEvent(player, "blockMove", true);

    //             Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы вернулись в игру в наручниках.", 3000);
    //             Log.Write($"OnPlayerLogin | Player {player.Name} has been cuffed again. CuffedByPlayerId: {cuffedByPlayerId}");
    //         }
    //         else
    //         {
    //             Log.Write($"OnPlayerLogin | CuffedByPlayerId is null for Player {player.Name}");
    //         }
    //     }
    //     else
    //     {
    //         Log.Write($"OnPlayerLogin | No disconnect status found for Player {player.Name}");
    //     }
    // }


//         [Command("checkcuffsstatus")]
// public void CMD_CheckCuffsStatus(ExtPlayer player)
// {
//     var uuid = player.GetUUID();

//     if (DisconnectStatusManager.GetDisconnectStatus(uuid, out DateTime disconnectTime, out int? cuffedByPlayerId))
//     {
//         Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы были отключены в наручниках. Время отключения: {disconnectTime}", 3000);
//     }
//     else
//     {
//         Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы не были отключены в наручниках.", 3000);
//     }
// }

public static async Task CheckAndApplyCuffStatusOnLoginAsync(ExtPlayer player)
{
    // Логируем состояние наручников
    LogCuffStatus();
        
    //var playerId = player.Value;
    var playerId = player.GetUUID();
    var cuffedPlayers = DisconnectStatusManager.GetCuffedByPlayerIdStatus();

    foreach (var kvp in cuffedPlayers)
    {
        int targetPlayerId = kvp.Key;
        var cuffInfo = kvp.Value;

        if (cuffInfo.targetPlayerId == playerId) // Проверяем, совпадает ли UUID игрока
        {
            var cuffedByUUID = cuffInfo.cuffedByPlayerId;
            var cuffedByPlayer = Main.GetPlayerByUUID(cuffedByUUID); // Метод, который получает игрока по UUID

            if (cuffedByPlayer != null)
            {
                Log.Write($"Applying cuffs to player {player.Name} by player {cuffedByPlayer.Name}");
                SelfCuffCommand2(cuffedByPlayer, player);

                // Уведомление для игрока, который надел наручники
                var message = $"Игрок {player.Name} с UUID {playerId} вернулся в игру после отключения. Игрок будет телепортирован к вам или посажен в Т/С если вы находитесь в машине.";
                NeptuneEvo.Players.Phone.Messages.Repository.AddSystemMessage(cuffedByPlayer, (int)DefaultNumber.ATB, message, DateTime.Now);

             //   await Task.Delay(3000); // Задержка в 3 секунды
                // Проверяем, находится ли cuffedByPlayer в машине
                if (cuffedByPlayer.IsInVehicle)
                {

                    await Task.Run(() =>
                    {
                        CMD_teleport(player, cuffedByUUID); // Вызов команды телепортации
                    });
                     
                   // await Task.Delay(800);

                    // Посадить игрока в машину к cuffedByPlayer
                    await Task.Run(() => FractionCommands.playerInCarByServer(cuffedByPlayer, player));
                    Console.WriteLine("v car");
                }
                else
                {
                    // Телепортируем игрока к cuffedByPlayer
                   // await Task.Delay(6000); // Задержка в 6 секунд
                    await Task.Run(() =>
                    {
                        CMD_teleport(player, cuffedByUUID); // Вызов команды телепортации
                    });
                    FractionCommands.targetFollowPlayerServer(cuffedByPlayer, player);
                    Console.WriteLine("ne car");
                }
            }
            else
            {
                Log.Write($"CuffedByPlayer with UUID: {cuffedByUUID} is not found online.");
            }
        }
    }
}


[CustomEvent("server.clothes.fraction")]
public static void ClothesUpdate(ExtPlayer player)
{
    try
    {
        var sessionData = player.GetSessionData();
        if (sessionData == null) return;

        var characterData = player.GetCharacterData();
        if (characterData == null) return;

        var fractionData = player.GetFractionData();
        if (fractionData == null) return;

        // if (characterData.AdminLVL < 5)
        // {
        //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("У вас недостаточно прав"), 3000);
        //     return;
        // }

        if (!player.IsFractionAccess(RankToAccess.ClothesEdit)) return;

        if (!FractionClothingSets.FractionMainCloakrooms.ContainsKey(fractionData.Id) && !FractionClothingSets.FractionSecondCloakrooms.ContainsKey(fractionData.Id))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouCantEditForm), 3000);
            return;
        }

        var fracId = fractionData.Id;
        if (fracId == 0) return;

        if (FractionClothingSets.FractionMainCloakrooms.ContainsKey(fracId) && player.Position.DistanceTo(FractionClothingSets.FractionMainCloakrooms[fracId]) < 10 ||
            FractionClothingSets.FractionSecondCloakrooms.ContainsKey(fracId) && player.Position.DistanceTo(FractionClothingSets.FractionSecondCloakrooms[fracId]) < 10)
        {
            var gender = characterData.Gender;
            
            sessionData.TempClothingData.Gender = gender;

            Trigger.Dimension(player, 10);

            if (gender != characterData.Gender)
                        player.setSkin((gender) ? PedHash.FreemodeMale01 : PedHash.FreemodeFemale01); // true (1) = male -> FreemodeMale01            FractionClothingSets.SetPlayerFactionClothingSet(player, fracId, null, gender, isDutySet: false);
            sessionData.WorkData.OnDuty = false;
            sessionData.WorkData.OnDutyName = String.Empty;

            var realClothes = new List<string>();
            var clothesPriceList = FractionClothingSets.FractionAvailableSets[gender][(Models.Fractions)fracId].ToList();
            var dataJson = new Dictionary<string, List<List<object>>>();

            foreach (var components in clothesPriceList)
            {
                var name = components.Key.ToString();
                var clothesData = new List<List<object>>();
                foreach (var componentData in components.Value)
                {
                    clothesData.Add(new List<object>
                    {
                        componentData.DrawableId,
                        componentData.Textures
                    });
                }

                dataJson[name] = clothesData;
                realClothes.Add(name);
            }

            Trigger.ClientEvent(player, "client.shop.open", "clothes", characterData.Gender, JsonConvert.SerializeObject(realClothes), JsonConvert.SerializeObject(dataJson), 2);
            return;
        }

        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFar), 3000);
    }
    catch (Exception e)
    {
        Debugs.Repository.Exception(e);
    }
}



//[Command("tpuuuid")]
        public static void CMD_teleport(ExtPlayer player, int UUID)
        {
            try
            {


                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;

                ExtPlayer target = Main.GetPlayerByUUID(UUID);
                var targetCharacterData = target.GetCharacterData();
                if (targetCharacterData == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantFindPlayerWithId), 3000);
                    return;
                }
            

                NAPI.Entity.SetEntityPosition(player, target.Position + new Vector3(2.5f, 2.5f, 0f));
                Trigger.Dimension(player, NAPI.Entity.GetEntityDimension(target));
            }
            catch (Exception e)
            {
                Log.Write($"CMD_teleport Exception: {e.ToString()}");
            }
        }

public static void SelfCuffCommand2(ExtPlayer player, ExtPlayer targetPlayer = null)
{
    var sessionData = player.GetSessionData();
    if (sessionData == null)
    {
        Log.Write("SelfCuffCommand2 | Session data is null for player.");
        return;
    }

    if (targetPlayer == null)
    {
        targetPlayer = player;
    }

    var targetSessionData = targetPlayer.GetSessionData();
    if (targetSessionData == null)
    {
        Log.Write("SelfCuffCommand2 | Target session data is null.");
        return;
    }

    var targetCharacterData = targetPlayer.GetCharacterData();
    if (targetCharacterData == null)
    {
        Log.Write("SelfCuffCommand2 | Target character data is null.");
        return;
    }

    CuffedData cdata = targetSessionData.CuffedData;

    if (!cdata.Cuffed)
    {
        ItemId Bags = Chars.Repository.GetItemData(player, "accessories", 8).ItemId;
        if (Bags == ItemId.BagWithMoney || Bags == ItemId.BagWithDrill)
        {
            Chars.Repository.ItemsDropToIndex(player, "accessories", 8);
        }

        cdata.Cuffed = true;
        cdata.CuffedByCop = true;
        cdata.CuffedByPlayerId = player.GetUUID();

        Players.Phone.Call.Repository.OnPut(targetPlayer);
        targetSessionData.IsHicjacking = false;
        Trigger.ClientEvent(targetPlayer, "dial", "close");
        Trigger.ClientEvent(targetPlayer, "fullblockMove", false);
        Trigger.ClientEvent(targetPlayer, "freeze", false);

        if (!sessionData.DeathData.InDeath)
        {
            Animations.AnimationStop(targetPlayer);
        }

        targetPlayer.PlayAnimation("mp_arresting", "idle", 39);
        Main.OnAntiAnim(targetPlayer);
        Attachments.AddAttachment(targetPlayer, Attachments.AttachmentsName.Cuffs);

        Trigger.ClientEvent(targetPlayer, "CUFFED", true);
        Chars.Repository.ItemsClose(targetPlayer, true);
        Trigger.ClientEvent(targetPlayer, "blockMove", true);

        Notify.Send(targetPlayer, NotifyType.Success, NotifyPosition.BottomCenter, "Вы были надеты в наручники.", 3000);
        Notify.Send(targetPlayer, NotifyType.Warning, NotifyPosition.BottomCenter, "Вы в наручниках.", 3000);

        // Устанавливаем статус наручников
        DisconnectStatusManager.SetDisconnectStatus(targetPlayer.GetUUID(), DateTime.Now, player.GetUUID(), targetPlayer.GetUUID());
        Log.Write($"SelfCuffCommand2 | Player {player.Name} has cuffed {targetPlayer.Name}. CuffedByPlayerId: {cdata.CuffedByPlayerId}");
    }
    else
    {
        FractionCommands.unCuffPlayer(targetPlayer);
        cdata.Cuffed = false;
        cdata.CuffedByCop = false;
        cdata.CuffedByMafia = false;
        cdata.CuffedByPlayerId = null;

        // Очищаем статус наручников
        DisconnectStatusManager.ClearCuffStatus(targetPlayer.GetUUID());

        Notify.Send(targetPlayer, NotifyType.Success, NotifyPosition.BottomCenter, "Наручники сняты.", 3000);
        Notify.Send(targetPlayer, NotifyType.Warning, NotifyPosition.BottomCenter, "Вы больше не в наручниках.", 3000);

        Log.Write($"SelfCuffCommand2 | Player {targetPlayer.Name} has been uncuffed.");
    }
}


// [Command("checkcuffedby2")]
// public void CMD_CheckCuffedBy2(ExtPlayer player, string funcName, int index)
// {
//     Trigger.ClientEvent(player, "client.circle.select", funcName, index);
// }

// [Command("checkcuffedby253")]
// public void CMD_OpenMenuForNearestPlayer(ExtPlayer player)
// {
//     // Найти ближайшего игрока
//     ExtPlayer nearestPlayer = Main.GetNearestPlayer(player, 5);

//     if (nearestPlayer != null)
//     {
//     Selecting.playerSelected(player, nearestPlayer, "search");
//     }
//     else
//     {
//         Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Не найдено ближайших игроков.", 3000);
//     }
// }

[CustomEvent("playerPressSearch")]
public void CMD_OpenMenuForNearestPlayer2(ExtPlayer player)
{
    // Найти ближайшего игрока
    ExtPlayer nearestPlayer = Main.GetNearestPlayer(player, 1);

    if (nearestPlayer != null)
    {
    FractionCommands.playersearh(player, nearestPlayer);
    }
    else
    {
        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Не найдено ближайших игроков.", 3000);
    }
}

// [Command("checkcuffedby3")]
// public void CMD_CheckCuffedBy3(ExtPlayer player, int index)
// {
//     string func = "Игрок"; // Имя категории, которую вы хотите вызвать
//     Trigger.ClientEvent(player, "client.circle.events", func, index);
// }

// [Command("checkcuffedby")]
// public void CMD_CheckCuffedBy(ExtPlayer player)
// {
//     CheckCuffedBy(player);
// }

public void CheckCuffedBy(ExtPlayer player)
{
    var sessionData = player.GetSessionData();
    if (sessionData == null) return;

    var cdata = sessionData.CuffedData;
    var playerId = player.GetUUID(); // Получение UUID игрока

    if (cdata.Cuffed)
    {
        Log.Write($"CheckCuffedBy | Player {player.Name} is cuffed. CuffedByPlayerId: {cdata.CuffedByPlayerId}");

        if (cdata.CuffedByPlayerId != null)
        {
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы были в наручниках, надетых игроком: {cdata.CuffedByPlayerId}", 3000);
        }
        else
        {
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы были в наручниках, но информация о том, кто надел наручники, отсутствует.", 3000);
        }
    }
    else
    {
        Log.Write($"CheckCuffedBy | Player {player.Name} is not cuffed.");
        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы не в наручниках.", 3000);
    }

    // Дополнительная проверка информации о наручниках из DisconnectStatusManager
    if (DisconnectStatusManager.GetDisconnectStatus(playerId, out DateTime disconnectTime, out var cuffInfo))
    {
        Log.Write($"CheckCuffedBy | Additional info: Player {player.Name} was cuffed by player with ID: {cuffInfo?.cuffedByPlayerId}, target player ID: {cuffInfo?.targetPlayerId}");
        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Дополнительная информация: вы были в наручниках, надетых игроком с ID: {cuffInfo?.cuffedByPlayerId}", 3000);
    }
}


                public void CheckCuffedBy2(ExtPlayer player)
{
    var sessionData = player.GetSessionData();
    if (sessionData == null) return;

    var cdata = sessionData.CuffedData;
    if (cdata.Cuffed)
    {
        // Проверяем, задан ли CuffedByPlayerId
        if (cdata.CuffedByPlayerId.HasValue)
        {
            // Получаем игрока по UUID
            var cuffedByPlayer = PlayerManager.GetPlayerByUuid(cdata.CuffedByPlayerId.Value);

            if (cuffedByPlayer != null)
            {
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы были в наручниках, надетых игроком: {cuffedByPlayer.Name}", 3000);
            }
            else
            {
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы были в наручниках, но информация о том, кто надел наручники, отсутствует.", 3000);
            }
        }
        else
        {
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы были в наручниках, но информация о том, кто надел наручники, отсутствует.", 3000);
        }
    }
    else
    {
        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы не в наручниках.", 3000);
    }
}


        private static Vector3[] UnhookTrailers = new Vector3[]
        {
            new Vector3(-2013.0604, 3386.2556, 31.265984),
            new Vector3(-541.5215, 5377.4614, 70.54486),
            new Vector3(-117.49658, 6215.7573, 31.198702),

            // добавьте здесь другие координаты
        };

        private static Dictionary<ExtPlayer, int> playerCounts = new Dictionary<ExtPlayer, int>();

        /*
        public void CreateVehicleAtCoordinates()
        {
            // Используйте эти координаты
            Vector3 position = new Vector3(867.14343f, -3139.7646f, 6.4712195f);

            // Замените VehicleHash.Adder на желаемую модель автомобиля
            NAPI.Vehicle.CreateVehicle(VehicleHash.Trailerlogs, position, 0f, 0, 0, "34", 225, false, true, 0);

         if ((job == (int)JobsId.Bus || job == (int)JobsId.Trucker || job == (int)JobsId.TruckerTrailer || job == (int)JobsId.CashCollector) && !characterData.Licenses[2])
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.JobLicC), 10000);
                        return;
                    }
        }*/

    //    [Command("add500rubles")]
    //    public static void Add500rubs(ExtPlayer player)
    //    {
    //                 var sessionData = player.GetSessionData();
    //         if (sessionData == null)
    //             return;

    //         var characterData = player.GetCharacterData();
    //         if (characterData == null)
    //             return;

    //     player.SetData("ReplenishedMin350", true);
    //    }

        public static void StartWork(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;

            var gender = characterData.Gender;
            if (characterData.Gender)
            {
                 ClothesComponents.SetSpecialClothes(player, 8, 151, 0);
                // clothesupd(player);
                Commands.CMD_setClothes(player, 8, 151, 0);
                Commands.CMD_setClothes(player, 4, 93, 0);
                Commands.CMD_setClothes(player, 11, 243, 0);
                Commands.CMD_setClothes(player, 6, 67, 0);
            }
            else
            {
                //clothesupd(player);
                Commands.CMD_setClothes(player, 8, 151, 0);
                Commands.CMD_setClothes(player, 4, 93, 0);
                Commands.CMD_setClothes(player, 11, 243, 0);
                Commands.CMD_setClothes(player, 6, 67, 0);
            }
          //  Chars.Repository.LoadAccessories(player);
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("Отправтесь в порт для взятие заказа на прицеп, для выполненния заказов вам понадобится Фура"), 30000);
            Trigger.ClientEvent(player, "openDialog", "OpenShopCar", "Для работы дальнобойщиком вам потребуется свой тягач, открыть меню покупки авто?");
          //  Trigger.ClientEvent(player, "createWaypoint", Police.ArendaTrailer.X, Police.ArendaTrailer.Y);
        }

       [Command("notifyanimation")]
        public static void NotifyAnimation(ExtPlayer player, double timer, int typetimer)
        {
            try
            {
                Console.WriteLine($" timer: {timer} typetimer: {typetimer}");
                Trigger.ClientEvent(player, "notify.animation", timer, typetimer);
            }
            catch (Exception e)
            {
                Log.Write($"NotifyAnimation Exception: {e.ToString()}");
            }
        }


        //[Command("checktrailer")]
        public static void CheckTrailer(ExtPlayer player)
        {
            try
            {
                // Проверяем, находится ли игрок в машине
                if (player.Vehicle == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны находиться в машине для использования этой функции.", 3000);
                    return;
                }

                // Получаем ближайший прицеп
                var trailer = NAPI.Pools.GetAllVehicles().FirstOrDefault(v => v.Position.DistanceTo(player.Position) < 20 && IsVehicleATrailer(v.Model));

                if (trailer != null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Прицем прикриплен", 3000);

                }
                else
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Прицем НЕ прикриплен", 3000);
                }
            }
            catch (Exception e)
            {
                Log.Write($"CheckTrailer Exception: {e.ToString()}");
            }
        }
        
        public static bool IsVehicleATrailer(uint model)
        {
            List<uint> trailerModels = new List<uint>
        {
            NAPI.Util.GetHashKey("tanker"),
            NAPI.Util.GetHashKey("tr4"),
            NAPI.Util.GetHashKey("tr2"),
            NAPI.Util.GetHashKey("docktrailer"),
         //   NAPI.Util.GetHashKey("tanker2"),
           // NAPI.Util.GetHashKey("tr3"),
            NAPI.Util.GetHashKey("trailerlarge"),
            NAPI.Util.GetHashKey("trailerlogs"),
            NAPI.Util.GetHashKey("trailers2"),
       //     NAPI.Util.GetHashKey("trailers3"),
            NAPI.Util.GetHashKey("trailers4"),
            NAPI.Util.GetHashKey("tvtrailer"),
        };

            return trailerModels.Contains(model);
        }

        public static bool IsVehicleATrailerRB(uint model)
        {
            List<uint> trailerModels = new List<uint>
        {
            NAPI.Util.GetHashKey("docktrailer"),
            NAPI.Util.GetHashKey("tanker"),
            NAPI.Util.GetHashKey("tvtrailer"),
        };

            return trailerModels.Contains(model);
        }

        public static bool IsVehicleATrailerAC(uint model)
        {
            List<uint> trailerModels = new List<uint>
        {
            NAPI.Util.GetHashKey("trailers4"),
            NAPI.Util.GetHashKey("tr4"),
            NAPI.Util.GetHashKey("tr2"),
        };

            return trailerModels.Contains(model);
        }

        public static bool IsVehicleATrailerDollar(uint model)
        {
            List<uint> trailerModels = new List<uint>
        {
            NAPI.Util.GetHashKey("trailerlarge"),
            NAPI.Util.GetHashKey("trailerlogs"),
            NAPI.Util.GetHashKey("trailers2"),
        };

            return trailerModels.Contains(model);
        }

        [Interaction(ColShapeEnums.UploadTucker, In: true)]
        public static void UploadTuckers(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                var accountData = player.GetAccountData();
                if (accountData == null)
                    return;

                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return;

                if (player.Vehicle == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны находиться в машине для использования этой функции.", 3000);
                    return;
                }

                // Получаем ближайший прицеп
                var trailer = NAPI.Pools.GetAllVehicles().FirstOrDefault(v => v.Position.DistanceTo(player.Position) < 10 && IsVehicleATrailer(v.Model));

                if (trailer != null)
                {
                  //  Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Прицем прикриплен", 3000);

                    Trigger.ClientEvent(player, "client.sm.exit");
                    Trigger.ClientEvent(player, "openDialog", "TakePointTailer", "Вы действительно хотите взять заказ на отвозку груза?");
                }
                else
                {
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "У вас отсутствует прицеп для взятие заказа!", 5000);
                }
            }
            catch (Exception e)
            {
                Log.Write($"Interaction Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.UnhookTrailer, In: true)]
        public static void UnhookTrailerss(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                var accountData = player.GetAccountData();
                if (accountData == null)
                    return;

                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return;
                bool hasOrder = player.GetData<bool>("HasOrder");
                if (hasOrder)
                {
                    if (player.Vehicle == null)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны находиться в машине для использования этой функции.", 3000);
                        return;
                    }
                    
                    var trailer = NAPI.Pools.GetAllVehicles().FirstOrDefault(v => v.Position.DistanceTo(player.Position) < 10 && IsVehicleATrailer(v.Model));

                    if (trailer != null)
                    {
                    // продолжаем код
                    }
                    else
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас отсутствует груз", 5000);
                        return;
                    }

                    if (DateTime.Now - player.OrderTakenTime < TimeSpan.FromMinutes(5))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не можете сдать заказ, свяжитесь с администрацией.", 3000);
                        Trigger.SendToAdmins(5, LangFunc.GetText(LangType.Ru, DataName.TruckTrailerTrigger, player.Name, player.Value, characterData.LVL));

                        return;
                    }

                    if (trailer != null)
                    {
                        Trigger.ClientEvent(player, "client.sm.exit");
                        Trigger.ClientEvent(player, "openDialog", "UnhookTrailer", "Вы действительно хотите сдать груз?");
                    }
                    else
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас отсутствует груз", 5000);
                    }
                }
                else
                {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не брали заказ на сдачу груза", 5000);
                return;
                }

                
            }
            catch (Exception e)
            {
                Log.Write($"Interaction Exception: {e.ToString()}");
            }
        }

        public static void TakePoinsTrailers(ExtPlayer player)
        {
            try
            {
                Random random = new Random();
                int index = random.Next(Police.UnhookTrailers.Length);
                Vector3 target3 = Police.UnhookTrailers[index];
                Trigger.ClientEvent(player, "create.blip.truck", target3.X, target3.Y);
                Trigger.ClientEvent(player, "createWaypoint", target3.X, target3.Y);
                player.SetData("HasOrder", true);
                player.OrderTakenTime = DateTime.Now;
            }
            catch (Exception e)
            {
                Log.Write($"Interaction Exception: {e.ToString()}");
            }
        }

        //         [Command("adad350rub")]
        //         public static void TakePoinsTrailers123(ExtPlayer player)
        //         {
        //             try
        //             {
        //                 player.SetData("ReplenishedMin350", true);
        //     }
        //     catch (Exception e)
        //     {
        //         Log.Write($"Interaction Exception: {e.ToString()}");
        //     }
        // }

        

        [CustomEvent("server.addverts.reward")]
        private static void AddvertsReward(ExtPlayer player, bool stateadverts, int timeadverts)
        {
            try
            {
                if (!playerCounts.ContainsKey(player))
                {
                    playerCounts[player] = 0;
                }

                if (playerCounts[player] >= 3)
                {
                    Console.WriteLine("123123");
                    return;
                }
               
                if (!stateadverts) return;
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                // Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "В", 3000);
                UpdateData.Aquacoins(player, 25, $"За просмотр рекламы!");
                NeptuneEvo.Players.Phone.Messages.Repository.AddSystemMessage(player, (int)DefaultNumber.Addwerts, LangFunc.GetText(LangType.Ru, DataName.PhoneInfoAddverts), DateTime.Now);
                playerCounts[player]++;
                Console.WriteLine("SUCCES VIDEO");
            }
            catch (Exception ex) { Log.Write("Addvetrs: " + ex.ToString()); }
        }
        
       // [Command("arrestnew")]
        

        [Command(AdminCommands.SpawnBoxDiver)]
        public static void JoinJobDiver12223(ExtPlayer player)
        {

            if (!CommandsAccess.CanUseCmd(player, AdminCommands.SpawnBoxDiver)) return;
             
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;
            
          NeptuneEvo.Events.HeliCrash.Repository.Create();
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("Отправтесь к дайверу, что бы взять гидрокостюм и начать работу"), 5000);
          //  Trigger.ClientEvent(player, "createWaypoint", DiverPed.X, DiverPed.Y);
        }

        [Command(AdminCommands.Addanimdonate)]
        public static void GiveAnimationToPlayer(ExtPlayer player, string animName)
        {
            if (!CommandsAccess.CanUseCmd(player, AdminCommands.Addanimdonate)) return;

            var uuid = player.GetUUID();
            if (NeptuneEvo.Na4.PlayerAnimationsManager.PlayerAnimations.ContainsKey(uuid) && NeptuneEvo.Na4.PlayerAnimationsManager.PlayerAnimations[uuid].ContainsKey(animName))
            {
                // Анимация уже существует для этого игрока
                Console.WriteLine($"Animation '{animName}' already exists for player with UUID {uuid}.");
                return;
            }

            // Добавление новой анимации
            NeptuneEvo.Na4.PlayerAnimationsManager.SaveAnimation(uuid, animName);
            Console.WriteLine($"Animation '{animName}' added for player with UUID {uuid}.");
            GameLog.Admin($"{player.Name}", $"Addanimdonate", $"{animName}");
        }

        

        public static void onPlayerDeathHandler(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                if (!player.IsCharacterData()) return;
                // if (sessionData.CuffedData.Cuffed)
                // {
                //     unCuffPlayer(player);
                //     sessionData.CuffedData.CuffedByCop = false;
                //     sessionData.CuffedData.CuffedByMafia = false;
                // }
      
                if (sessionData.Follower != null)
                {
                    ExtPlayer target = sessionData.Follower;
                    if (!target.IsCharacterData()) return;
                    FractionCommands.unFollow(player, target);
                    Console.WriteLine("asdasd2");
                }
                if (sessionData.Following != null)
                {
                    ExtPlayer target = sessionData.Following;
                    if (!target.IsCharacterData()) return;
                    FractionCommands.unFollow(target, player);
                    Console.WriteLine("1asdasd");
                }
            }
            catch (Exception e)
            {
                Log.Write($"onPlayerDeathHandler Exception: {e.ToString()}");
            }
        }

        public static List<ExtPlayer> GetNearbyPlayers(Vector3 position, float radius)
{
    var nearbyPlayers = new List<ExtPlayer>();

    foreach (var player in Character.Repository.GetPlayers())
    {
        if (player.Position.DistanceTo(position) <= radius)
        {
            nearbyPlayers.Add(player);
        }
    }

    return nearbyPlayers;
}

        public static void onPlayerDeathHandler1(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                if (!player.IsCharacterData()) return;

                // Find nearby players within 5 meters of the player
                var nearbyPlayers = GetNearbyPlayers(player.Position, 5f);

                foreach (var nearbyPlayer in nearbyPlayers)
                {
                    if (nearbyPlayer == player) continue; // Skip the player who died

                    var nearbySessionData = nearbyPlayer.GetSessionData();
                    if (nearbySessionData == null) continue;
                    if (!nearbyPlayer.IsCharacterData()) continue;

                    if (nearbySessionData.Follower == player)
                    {
                        FractionCommands.unFollow(nearbyPlayer, player);
                     //   Console.WriteLine("Unfollowing player");
                    }
                    if (nearbySessionData.Following == player)
                    {
                        FractionCommands.unFollow(player, nearbyPlayer);
                      //  Console.WriteLine("Player is followed");
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"onPlayerDeathHandler Exception: {e.ToString()}");
            }
        }


        public static void SaspaArrestNpc(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                Trigger.ClientEvent(player, "openInput", "Укажите UUID задержанного", "Откроеться бланк ареста с указаннным UUID", 40, "arrest_completed");
            }
            catch (Exception e)
            {
                Log.Write($"CMD_arrest Exception: {e.ToString()}");
            }
        }

        [CustomEvent("Lockpixexit")]
        private static void Lockpixexitminigames(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                sessionData.IsHicjacking = false;               
                Trigger.ClientEvent(player, "fullblockMove", false);
                Trigger.ClientEvent(player, "freeze", false);

                Trigger.StopAnimation(player);
            }
            catch (Exception ex) { Log.Write("StartMinigame: " + ex.ToString()); }
        }

        [CustomEvent("Lockpickbroken")]
        public static void Resetygon(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                sessionData.IsHicjacking = false;
                Chars.Repository.Remove(player, $"char_{characterData.UUID}", "inventory", ItemId.Lockpick, 1);
                Trigger.ClientEvent(player, "fullblockMove", false);
                Trigger.ClientEvent(player, "freeze", false);

                Trigger.StopAnimation(player);

            }
            catch (Exception ex) { Log.Write("OnDead: " + ex.ToString()); }
        }

        public static NeptuneEvo.Handles.ExtVehicle GetClosestVehicle123(ExtPlayer player, float distance)
        {
            NeptuneEvo.Handles.ExtVehicle closestVehicle = null;
            float closestDistance = float.MaxValue;

            foreach (NeptuneEvo.Handles.ExtVehicle vehicle in NAPI.Pools.GetAllVehicles())
            {
                float distanceToVehicle = player.Position.DistanceTo(vehicle.Position);
                if (distanceToVehicle < closestDistance && distanceToVehicle <= distance)
                {
                    closestVehicle = vehicle;
                    closestDistance = distanceToVehicle;
                }
            }

            return closestVehicle;
        }


        [CustomEvent("LockpickOpen")]
        public static void Resetygon1(ExtPlayer player)
        {
            try
            {
                // Chars.Repository.Remove(player, $"char_{characterData.UUID}", "inventory", ItemId.Lockpick, 1);
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                // Получаем данные персонажа игрока
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                // Получаем ближайший к игроку автомобиль
                var vehicle = GetClosestVehicle123(player, 10.0f);

                // Если автомобиль не найден, то выходим
                if (vehicle == null) return;

                // Если игрок в наручниках или мертв, то выходим
                if (sessionData.CuffedData.Cuffed || sessionData.DeathData.InDeath) return;

                // Получаем локальные данные автомобиля
                var vehicleLocalData = vehicle.GetVehicleLocalData();
                if (vehicleLocalData != null)
                {
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы взломали транспорт", 3000);
                    Trigger.StopAnimation(player);
                    Trigger.ClientEvent(player, "fullblockMove", false);
                    Trigger.ClientEvent(player, "freeze", false);
                    sessionData.IsHicjacking = false;
//                    Console.WriteLine("workkkkk");
                    VehicleStreaming.SetEngineState(vehicle, true);
                    VehicleStreaming.SetLockStatus(vehicle, false);
                    VehicleStreaming.SetEngineState(vehicle, true);
                    VehicleStreaming.SetLockStatus(vehicle, false);
                    player.AddTableScore(TableTaskId.Item28);
                }
            }
            catch (Exception ex)
            {
                // Обработка исключений
                Console.WriteLine(ex.Message);
            }
        }


        public static bool ProverkaNaTransport(ExtPlayer player)
        {
            try
            {
                Vehicle vehicle = player.Vehicle;
                if (vehicle is null) return false;

                if (vehicle.Class == 8 || vehicle.Class == 13 || vehicle.Class == 14 || vehicle.Class == 15 || vehicle.Class == 16 || vehicle.Class == 21)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У данного вида транспорта нет Megafon!", 3000);
                    return false;
                }

                if (NAPI.Vehicle.GetVehicleDriver(player.Vehicle) != player)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны сидеть за водительским местом!", 3000);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Write("Open: " + ex.ToString());
                return false;
            }

            return true;
        }

        [Interaction(ColShapeEnums.Repaircar1)]
        public void repaircars(ExtPlayer player)
        {

            if (!player.IsInVehicle)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustInCar), 3000);
                return;
            }
            if (player.Vehicle.Class == 15 || player.Vehicle.Class == 16)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.RepairFlatVeh), 3000);
                return;
            }
            if (DateTime.Now < Main.NextFixcarPoliceVeh)
            {
                long ticks = Main.NextFixcarPoliceVeh.Ticks - DateTime.Now.Ticks;
                if (ticks <= 0) return;
                DateTime g = new DateTime(ticks);
                if (g.Hour >= 1) Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NextRepair1h, g.Hour, g.Minute, g.Second), 3000);
                else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NextRepair, g.Minute, g.Second), 3000);
                return;
            }
            var vehicle = (ExtVehicle)player.Vehicle;
            var vehicleLocalData = vehicle.GetVehicleLocalData();
            {
                if (vehicleLocalData != null)
                {
                    Trigger.ClientEvent(player, "client.sm.exit");
                    Trigger.ClientEvent(player, "openDialog", "REPAIR_CARS", "Вы действительно хотите починить транспорт за 100.000$");
                }
            }
        }

        //   NAPI.ClientEvent.TriggerClientEventInRange(foreachPlayer.Position, 100, "StartDangerButtonSound_client", "sounds/icq.mp3");

        /*
                        if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Armybox))
                {
                    NAPI.Util.ConsoleOutput("Attempting to remove box...");
                    Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Armybox);

                    // Добавляем 100 материалов в транспортное средство
                    Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.Material, 2500);

                    // Повторно прикрепляем и удаляем ящик
                    Attachments.AddAttachment(player, Attachments.AttachmentsName.Armybox);
                    Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Armybox);
                    Main.OffAntiAnim(player);
                    Trigger.StopAnimation(player);
         */

        //        [Command("bald")]
        [CustomEvent("bald")]
        public static async void bald(ExtPlayer player, int id, int dist = 10)
        {
            try
            {

                var targetPlayer = Main.GetPlayerByID(id);
                var custom = targetPlayer.GetCustomization();
                var sessionData = targetPlayer.GetSessionData();
                CuffedData cufdata = sessionData.CuffedData;

                ItemStruct hairClipper = Chars.Repository.isItem(player, "inventory", ItemId.HairClipper);
                if (hairClipper == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас нет машинки для стрижки волос.", 6000);
                    return;
                }


                if (Stejemtipa)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы уже стрижете другого игрока.", 3000);
                    return;
                }

                if (Posledniyastije4ka.ContainsKey(player.Id) && (DateTime.Now - Posledniyastije4ka[player.Id]).TotalHours < 1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не можете стричь слишком часто.", 3000);
                    return;
                }


                if (custom.Hair.Hair == 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок уже и так лысый.", 3000);
                    return;
                }

                var targetPlayerCuffedData = targetPlayer.GetSessionData().CuffedData;

                if (!targetPlayerCuffedData.Cuffed || (!targetPlayerCuffedData.CuffedByMafia && !targetPlayerCuffedData.CuffedByCop))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок, которого вы пытаетесь подстричь, должен быть в наручниках или стяжках.", 3000);
                    return;
                }


                Stejemtipa = true;
                Main.OnAntiAnim(player);
                Attachments.AddAttachment(player, Attachments.AttachmentsName.HairClippers);
                Trigger.PlayAnimation(player, "amb@prop_human_movie_studio_light@base", "base", 39);
                //                Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/zvukstijki.mp3");
                Sounds.Play3d(player.Position, 10, "heliCrash", "sounds/zvukstijki.mp3", new SoundData
                {
                    maxDistance = 10,
                    fade = 1000,
                    volume = 1f
                });

                await Task.Delay(3000);
                {
                    if (Attachments.HasAttachment(player, Attachments.AttachmentsName.HairClippers))
                    {
                        Attachments.RemoveAttachment(player, Attachments.AttachmentsName.HairClippers);
                        Trigger.StopAnimation(player);
                        Main.OffAntiAnim(player);
                        custom.Hair = new HairData(0, 0, 0);
                        ClothesComponents.SetSpecialClothes(targetPlayer, 2, custom.Hair.Hair, 0);
                        ClothesComponents.UpdateClothes(targetPlayer);
                        Commands.RPChat("sme", player, "подстриг налысо человека");
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы постригли игрока {targetPlayer.Name} налысо.", 3000);
                    }
                }

                Posledniyastije4ka[player.Id] = DateTime.Now;
            }
            catch (Exception e)
            {
                Log.Write($"CMD_bald Exception: {e.ToString()}");
            }
            finally
            {
                Stejemtipa = false;
            }
        }
        //                 Trigger.ClientEvent(player, "openInput", "Укажите UUID игрока", "UUID", 50, "suspecete_lspd");
        //  player.SetData("_carmarket.targetPlayerUUID", targetPlayerUUID);

        [CustomEvent("HitSounds")]
        public static void HitSounds(ExtPlayer player)
        {
        //Console.WriteLine("123");
       // Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/notification_success.ogg");
        Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/hitmarker.ogg");
        }

        [Command(AdminCommands.StartVzhEvents)]
        public static void TestVzhStart(ExtPlayer player)
        {
           // Console.WriteLine("Command testvzhstart called with player: " + player.ToString());
           if (!CommandsAccess.CanUseCmd(player, AdminCommands.StartVzhEvents)) return;
            // Check if Vzh event is already started
            if (Vzh.GlobalVzh.isVzhStarted)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"В данный момент уже проходит ВЗХ!", 3000);
              //  Console.WriteLine("Vzh event is already started. Cannot start again.");
                return;
            }

            // Start the Vzh event
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы запустили ВЗХ!", 3000);
            Vzh.GlobalVzh.StartVzhEvent(true);
        }

// [Command("unloadmats")]
public static void TestVzhStart1(ExtPlayer player, int where, string action, int amount)
{
    var sessionData = player.GetSessionData();
    if (sessionData == null) return;
    var characterData = player.GetCharacterData();
    if (characterData == null) return;
    var fractionData = player.GetFractionData();
    var memberOrganizationData = player.GetOrganizationMemberData();
    if (fractionData == null || (memberOrganizationData != null && sessionData.IsOrgStockActive))
    {
        if (where == 0)
            Organizations.Manager.inputStocks(player, action, amount);
        return;
    }

    var fractionId = sessionData.OnFracStock;
    var stockFractionData = Manager.GetFractionData(fractionId);
    if (stockFractionData == null)
        return;

    var vehicle = (ExtVehicle)player.Vehicle;
    var vehicleLocalData = vehicle.GetVehicleLocalData();
    var vehicleInventory = VehicleManager.GetVehicleToInventory(vehicle.NumberPlate);

    int countMaterials = Chars.Repository.getCountToLacationItem(vehicleInventory, "vehicle", ItemId.Material);
  //  Console.WriteLine($"count materials: {countMaterials}");

    if (countMaterials > 0)
    {
        amount = countMaterials;
        if (countMaterials < amount)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.InCarMats, countMaterials), 3000);
            return;
        }

        int maxstock = NeptuneEvo.Fractions.Stocks.GetMaxStock(fractionData.Id);
        if (stockFractionData.Materials + amount > maxstock)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseTooMuch), 3000);
            return;
        }
        if (vehicle.Model == (uint)VehicleHash.Cargobob && fractionId != (int)Models.Fractions.ARMY && vehicleLocalData.Access == NeptuneEvo.VehicleData.LocalData.Models.VehicleAccess.Vzh)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.OnlyZankudo), 3000);
            return;
        }
        Chars.Repository.Remove(null, vehicleInventory, "vehicle", ItemId.Material, amount);
        stockFractionData.Materials += amount;
        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouLoadedMats), 3000);
        stockFractionData.UpdateLabel();
        GameLog.Stock(fractionData.Id, characterData.UUID, player.Name, "mats", amount, "in");
        Fractions.Table.Logs.Repository.AddLogs(player, FractionLogsType.TakeMedkits, LangFunc.GetText(LangType.Ru, DataName.LoadedMats, Manager.GetName(fractionId), amount));                                   
        Manager.sendFractionMessage(fractionData.Id, $"!{{#FFBB00}}[F] {LangFunc.GetText($"Разгрузил {player.Name}, с хамера материалов: {amount}")}", true);

        
    }

    // Проверяем и обрабатываем другие предметы
    ItemId[] specialItems = { 
        ItemId.Defibrillator, 
        ItemId.Spank, 
        ItemId.CombatMG, 
        ItemId.HeavySniper, 
        ItemId.Analgetic, 
        ItemId.Ibyprofen,
        ItemId.HeavyShotgun, 
        ItemId.RevolverMk2, 
    };

    foreach (var itemId in specialItems)
    {
        int count = Chars.Repository.getCountToLacationItem(vehicleInventory, "vehicle", itemId);
        if (count > 0)
        {
          //  Console.WriteLine($"count {itemId}: {count}");

       // Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Вы не можете сдать хамер пока не опустошите багажник машины!"), 3000);
        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText($"Вы не можете сдать хамер пока не опустошите багажник машины! {itemId}"), 3000);
        return;
        // break;
       // stockFractionData.UpdateLabel();
        }
    }
    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText($"Вы успешно доставили хамер!"), 3000);
    Manager.sendFractionMessage(fractionData.Id, $"!{{#FFBB00}}[F] {LangFunc.GetText($"Сдал {player.Name}, хамер и дополнительно на счет фракции начисленно 10.000 [M]")}", true);
    stockFractionData.Materials += 10000;
    stockFractionData.UpdateLabel();
    VehicleStreaming.DeleteVehicle(vehicle);
}






       // [Command("ejectscars")]
        
        public void ejectscars(ExtPlayer player)
        {
        var sessionData = player.GetSessionData();
        if (sessionData == null) return;
        var characterData = player.GetCharacterData();
        if (characterData == null) return;
            VehicleManager.WarpPlayerOutOfVehicle(player);
        }

        [Command("suspect")]
        public void Suspects(ExtPlayer player, int UUID)
        {
            var targetPlayer = Main.GetPlayerByUUID(UUID);
            var fractionData = player.GetFractionData();

            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.POLICE)
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.FIB)
                    if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.ARMY)
                        if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF)
                            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.CITY)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoPolice), 3000);
                                return;
                            }

            ExtPlayer suspect = NAPI.Pools.GetAllPlayers().OfType<ExtPlayer>().FirstOrDefault(p => p.GetUUID() == UUID);

            if (suspect == null)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок с таким UUID не найден.", 3000);
                return;
            }

            if (player.Position.DistanceTo(suspect.Position) > 100)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок находится слишком далеко.", 3000);
                return;
            }

            if (currentSuspects.ContainsKey(player))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Уже идет преследование игрока {currentSuspects[player].Name}. Нельзя начать новое, пока текущее не завершено.", 3000);
                return;
            }

            targetPlayer.Suspect = true;
            currentSuspects[player] = targetPlayer;
            Trigger.ClientEvent(targetPlayer, "StartDangerButtonSound_client", "sounds/suspect.mp3");
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Игрок {targetPlayer.Name} теперь в режиме преследования.", 3000);

            Trigger.ClientEvent(player, "suspectModeChanged", targetPlayer.Suspect);

            RemoveSuspectAfterDelay(player, targetPlayer, 10);

        }

        public static void Suspects2(ExtPlayer player, int UUID)
        {
             var targetPlayer = Main.GetPlayerByUUID(UUID);
            var fractionData = player.GetFractionData();

            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.POLICE)
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.FIB)
                    if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.ARMY)
                        if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF)
                            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.CITY)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoPolice), 3000);
                                return;
                            }

            ExtPlayer suspect = NAPI.Pools.GetAllPlayers().OfType<ExtPlayer>().FirstOrDefault(p => p.GetUUID() == UUID);

            if (suspect == null)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок с таким UUID не найден.", 3000);
                return;
            }

            if (player.Position.DistanceTo(suspect.Position) > 100)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок находится слишком далеко.", 3000);
                return;
            }

            if (currentSuspects.ContainsKey(player))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Уже идет преследование игрока {currentSuspects[player].Name}. Нельзя начать новое, пока текущее не завершено.", 3000);
                return;
            }

            targetPlayer.Suspect = true;
            currentSuspects[player] = targetPlayer;
            Trigger.ClientEvent(targetPlayer, "StartDangerButtonSound_client", "sounds/suspect.mp3");
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Игрок {targetPlayer.Name} теперь в режиме преследования.", 3000);

            Trigger.ClientEvent(player, "suspectModeChanged", targetPlayer.Suspect);

            RemoveSuspectAfterDelay(player, targetPlayer, 10);
        }

        private static async void RemoveSuspectAfterDelay(ExtPlayer player, ExtPlayer targetPlayer, int delayInMinutes)
        {
            await Task.Delay(TimeSpan.FromMinutes(delayInMinutes));

            targetPlayer.Suspect = false;
            currentSuspects.Remove(player);

            Notify.Send(targetPlayer, NotifyType.Success, NotifyPosition.BottomCenter, $"Режим преследования игрока {targetPlayer.Name} завершен.", 3000);

            Trigger.ClientEvent(targetPlayer, "suspectModeChanged", targetPlayer.Suspect);
        }

        [CustomEvent("SUSPECT")]
        public static void OnCallbackSuspects(ExtPlayer player, int UUID)
        {
            try
            {
//                player.SendChatMessage("/suspect 0");
                string numberUUID = Convert.ToString(UUID);
                if (String.IsNullOrEmpty(numberUUID)) return;

                // Trigger.ClientEvent(player, "openInput", "Укажите UUID", "UUID", 50, "lspd_suspects");
                Trigger.ClientEvent(player, "openInput", "INPUTMENU.SUSPECT.TITLE^^ХУЙ", "UUID", 50, "lspd_suspects");

                player.SetData("_suspects.numberUUID", numberUUID);
            }
            catch (Exception ex) { Log.Write("OnCallbackFrame: " + ex.ToString()); }
        }

       
        public static void Perform(ExtPlayer player)
        {
            // Получаем текущее время на сервере
            DateTime serverTime = DateTime.Now;

            // Проверяем, что текущее время на сервере находится в диапазоне от 12:00 до 22:00
            if (serverTime.Hour < 12 || serverTime.Hour >= 22)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Заказ поставки доступен с 12:00 до 22:00.", 3000);
                return;
            }

            if (GlobalVariables.isPostavkaStarted)
            {
 //               Console.WriteLine("Postavka already started");
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PostavkaTrue), 3000);
                return;
            }

            if ((DateTime.Now - lastPostavka).TotalHours < 1)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Нельзя слишком часто вызывать поставку.", 3000);
                return;
            }

            if (!player.IsFractionAccess(RankToAccess.ZAKAZ_POSTAVO4KI))
            {
                //               Console.WriteLine("Player does not have fraction access");
                return;
            }
//            Console.WriteLine("Starting postavka command30k");
            GlobalVariables.StartPostavkaCommand(player);
            lastPostavka = DateTime.Now;
        }



        /*
        [Interaction(ColShapeEnums.ZakazPostavki)]
        public static void OpenBonus(ExtPlayer player)
        {
            try
            {
                Console.WriteLine("OpenBonus method started"); // Добавлено логирование

                // Если поставка уже начата, прерываем выполнение метода
                if (GlobalVariables.isPostavkaStarted)
                {
                    Console.WriteLine("Postavka already started"); // Добавлено логирование
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PostavkaTrue), 3000);
                    return;
                }

                if (!player.IsFractionAccess(RankToAccess.ZAKAZ_POSTAVO4KI))
                {
                    Console.WriteLine("Player does not have fraction access"); // Добавлено логирование
                    return;
                }
                Console.WriteLine("Starting postavka command"); // Добавлено логирование
                GlobalVariables.StartPostavkaCommand(player);

                // Trigger.ClientEvent(player, "openInput", "Заказ материалов", "10000", "start_select_material");
                // Trigger.ClientEvent(player, "client.sm.exit");
                // Trigger.ClientEvent(player, "openDialog", "ZAKAZ_POSTAVO4KI", "Вы действительно хотите заказать поставку материалов?");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception caught: {e.ToString()}"); // Добавлено логирование
                Log.Write($"RemoveCars Exception: {e.ToString()}");
            }
            Console.WriteLine("OpenBonus method ended"); // Добавлено логирование
        }

        */

        [Interaction(ColShapeEnums.OpenZakazGunShop)]
        public static void OpenZakazGunShop(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;

            var fractionData = player.GetFractionData();
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.LCN)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.FAMILY)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.VAGOS)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.MARABUNTA)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.BALLAS)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.BLOOD)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.YAKUZA)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.RUSSIAN)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.ARMENIAN)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не состоите в криминальной фракции", 3000);
                return;
            }


            if (PedSecretaryId == index)
            {
                player.SelectQuest(new PlayerQuestModel("npc_robberygunshop", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_robberygunshop", 0, 0, 0);
            }
            else
            {  /*
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.CITY)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotGOV), 3000);
                    return;
                }*/
                player.SelectQuest(new PlayerQuestModel("npc_robberygunshop", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_robberygunshop", 0, 0, 0);
                return;
            }
        }

        [Interaction(ColShapeEnums.OpenZakazPostavki)]
        public static void OpenZakasPostavki(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;


            if (PedSecretaryId == index)
            {
                player.SelectQuest(new PlayerQuestModel("npc_zakazpostavki", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_zakazpostavki", 0, 0, 0);
            }
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || (fractionData.Id != (int)Models.Fractions.CITY && fractionData.Id != (int)Models.Fractions.ARMY))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Доступ к заказу поставки есть только у SANG / GOV"), 3000);
                    return;
                }
                player.SelectQuest(new PlayerQuestModel("npc_zakazpostavki", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_zakazpostavki", 0, 0, 0);
                return;
            }
        }

        [Interaction(ColShapeEnums.SaspaNpc)]
        public static void OpenNpcSapsa(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            var fractionData = player.GetFractionData();
            if (sessionData == null) return;

            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.FIB)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.POLICE)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.ARMY)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.CITY)
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.MERRYWEATHER)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не сотрудник", 5000);
                return;
            }

            if (PedSecretaryId == index)
            {
                player.SelectQuest(new PlayerQuestModel("npc_fracsaspa", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_fracsaspa", 0, 0, 0);
            }
            else
            {
                player.SelectQuest(new PlayerQuestModel("npc_fracsaspa", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_fracsaspa", 0, 0, 0);
                return;
            }
        }

        public Vehicle GetClosestVehicle(ExtPlayer player, string vehicleModel)
        {
            Vehicle closestVehicle = null;
            float closestDistance = float.MaxValue;

            foreach (Vehicle vehicle in NAPI.Pools.GetAllVehicles())
            {
                if (vehicle.Model == NAPI.Util.GetHashKey(vehicleModel))
                {
                    float distanceToVehicle = player.Position.DistanceTo(vehicle.Position);
//                    NAPI.Util.ConsoleOutput($"Distance to vehicle: {distanceToVehicle}");
                    if (distanceToVehicle < closestDistance)
                    {
                        closestVehicle = vehicle;
                        closestDistance = distanceToVehicle;
                    }
                }
            }

            if (closestVehicle == null)
            {
//                NAPI.Util.ConsoleOutput("No Brickade found nearby.");
            }

            return closestVehicle;
        }

        [CustomEvent("server.remove.box")]
        public void RemoveBoxCommand(ExtPlayer player)
        {
            float maxDistance = 10.0f;
            List<string> allowedVehicles = new List<string> { "brickade", "barracks", "barracks2", "barracks3", "burrito", "burrito2", "burrito3", "burrito4", "burrito5", "youga" };
            foreach (string vehicleType in allowedVehicles)
            {
                Vehicle vehicle = GetClosestVehicle(player, vehicleType);

                if (vehicle != null && player.Position.DistanceTo2D(vehicle.Position) <= maxDistance)
                {
//                    NAPI.Util.ConsoleOutput($"{vehicleType} found. Removing box...");
                    RemoveBox(player, vehicle);  // Передаем транспортное средство в функцию RemoveBox
                    Trigger.ClientEvent(player, "OffShowTextPostavka");
                    return;
                }
            }
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Данный транспорт не поддерживает перевозку ящиков.", 3000);
        }

        public void Neverstarted()
        {
            try
            {
                Manager.sendFractionMessage((int)Models.Fractions.FAMILY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.VAGOS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.MARABUNTA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.BALLAS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.BLOOD, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.YAKUZA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.RUSSIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.ARMENIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.LCN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaCrime), true); // SendStartPostavkaCrime
                Manager.sendFractionMessage((int)Models.Fractions.POLICE, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaGOS), true);
                Manager.sendFractionMessage((int)Models.Fractions.SHERIFF, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaGOS), true);
                Manager.sendFractionMessage((int)Models.Fractions.FIB, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaGOS), true);
                Manager.sendFractionMessage((int)Models.Fractions.ARMY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaGOS), true);
                Manager.sendFractionMessage((int)Models.Fractions.EMS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaGOS), true);
                Manager.sendFractionMessage((int)Models.Fractions.CITY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendNeverStartedPostavkaGOS), true);
                return;
            }
            catch (Exception e)
            {
                NAPI.Util.ConsoleOutput($"PostavkaStop Exception: {e.ToString()}");
            }
        }

        public void PostavkaStop() 
        {
            try
            {
                Manager.sendFractionMessage((int)Models.Fractions.FAMILY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.VAGOS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.MARABUNTA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.BALLAS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.BLOOD, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.YAKUZA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.RUSSIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.ARMENIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaCrime), true);
                Manager.sendFractionMessage((int)Models.Fractions.LCN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaCrime), true); // SendStartPostavkaCrime
                Manager.sendFractionMessage((int)Models.Fractions.POLICE, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaGOS), true);
                Manager.sendFractionMessage((int)Models.Fractions.SHERIFF, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaGOS), true);
                Manager.sendFractionMessage((int)Models.Fractions.FIB, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaGOS), true);
                Manager.sendFractionMessage((int)Models.Fractions.ARMY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaGOS), true);
                Manager.sendFractionMessage((int)Models.Fractions.EMS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaGOS), true);
                Manager.sendFractionMessage((int)Models.Fractions.CITY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaGOS), true);
                return;
            }
            catch (Exception e)
            {
                NAPI.Util.ConsoleOutput($"PostavkaStop Exception: {e.ToString()}");
            }
        }
        public void RemoveBox(ExtPlayer player, Vehicle vehicle)
        {
            try
            {
                bool addWithDate = player.HasSharedData("PostavkaColshape") && player.GetSharedData<bool>("PostavkaColshape");
                

                if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Armybox))
                {

                    if (!vehicle.HasSharedData("MATERIAL_COUNT"))
                    {
                        // Если переменная не существует, то устанавливаем начальное значение
                        vehicle.SetSharedData("MATERIAL_COUNT", 0);
                    }
                    
                    var materialCount = vehicle.GetSharedData<int>("MATERIAL_COUNT"); // Используем GetSharedData для получения данных

                    // Проверяем, можно ли добавить материалы без превышения лимита 50,000
                    if (materialCount + 5000 > 50000)
                    {
                        // Если добавление материалов превысит лимит, выводим ошибку
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Невозможно добавить материалы. Лимит в 50.000 материалов уже достигнут.", 3000);
                        return;
                    }

                    if (addWithDate)
                    {
               //         NAPI.Util.ConsoleOutput($"Player {player.Name} is adding materials with date to vehicle {vehicle.NumberPlate}.");
                        Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.Material, 5000, "FARMY6789");
                    }
                    else
                    {
                  //      NAPI.Util.ConsoleOutput($"Player {player.Name} is adding materials without date to vehicle {vehicle.NumberPlate}.");
                        Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.Material, 5000);
                    }
                    UpdateMaterialCountInVehicle(vehicle);
                    Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Armybox);
                    Main.OffAntiAnim(player);
                    //Trigger.StopAnimation(player);
                    player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
                }
                else if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Medboxaz))
                {
                    if (addWithDate)
                    {
                       // NAPI.Util.ConsoleOutput($"Player {player.Name} is adding analgesics with date to vehicle {vehicle.NumberPlate}.");
                        Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.Analgetic, 5, "FARMY6789");
                    }
                    else
                    {
                      //  NAPI.Util.ConsoleOutput($"Player {player.Name} is adding analgesics without date to vehicle {vehicle.NumberPlate}.");
                        Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.Analgetic, 5);
                    }

                    Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Medboxaz);
                    Main.OffAntiAnim(player);
                    // Trigger.StopAnimation(player);
                    player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
                }
                else if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Medbox))
                {
                    if (addWithDate)
                    {
                       // NAPI.Util.ConsoleOutput($"Player {player.Name} is adding health kits with date to vehicle {vehicle.NumberPlate}.");
                        Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.HealthKit, 25, "FARMY6789");
                    }
                    else
                    {
                       // NAPI.Util.ConsoleOutput($"Player {player.Name} is adding health kits without date to vehicle {vehicle.NumberPlate}.");
                        Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.HealthKit, 25);
                    }

                    Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Medbox);
                    Main.OffAntiAnim(player);
                  //  Trigger.StopAnimation(player);
                  player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
                }
                else if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Heavysnipermk2box))
                {
                    if (addWithDate)
                    {
                       // NAPI.Util.ConsoleOutput($"Player {player.Name} is adding heavy sniper with date to vehicle {vehicle.NumberPlate}.");
                        Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.HeavySniperMk2, 1, "FARMY56789_1_4");
                    }
                    else
                    {
                      //  NAPI.Util.ConsoleOutput($"Player {player.Name} is adding heavy sniper without date to vehicle {vehicle.NumberPlate}.");
                        Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.HeavySniperMk2, 1);
                    }

                    Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Heavysnipermk2box);
                    Main.OffAntiAnim(player);
                  //  Trigger.StopAnimation(player);
                  player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
                }
                else
                {
                  // NAPI.Util.ConsoleOutput($"Player {player.Name} tried to remove a box, but no valid box was found.");
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас в руках нет ящика", 3000);
                    return;
                }
            }
            catch (Exception e)
            {
                NAPI.Util.ConsoleOutput($"RemoveBox Exception: {e}");
            }
        }

        public static void UpdateMaterialCountInVehicle(Vehicle vehicle)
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



//Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.HeavySniperMk2, 1, "FARMY56789_1_4");

        public GTANetworkAPI.Object GetClosestObjectOfType(Vector3 position, float radius, uint model)
        {
            GTANetworkAPI.Object closestObject = null;
            float closestDistance = radius;

            foreach (var obj in NAPI.Pools.GetAllObjects())
            {
                float distance = Vector3.Distance(position, obj.Position);
                if (distance < closestDistance && obj.Model == model)
                {
                    closestDistance = distance;
                    closestObject = obj;
                }
            }

            return closestObject;
        }


        // //      [Interaction(ColShapeEnums.droptakebox)]
private void TakeBox(ExtPlayer player)
{
    // Находим ближайший ящик среди различных типов
    var closestBox = GetClosestObjectOfType(player.Position, 1.5f, NAPI.Util.GetHashKey("prop_box_ammo03a"));
    if (closestBox == null)
    {
        closestBox = GetClosestObjectOfType(player.Position, 1.5f, NAPI.Util.GetHashKey("mj_az_box"));
    }
    if (closestBox == null)
    {
        closestBox = GetClosestObjectOfType(player.Position, 1.5f, NAPI.Util.GetHashKey("mj_heavy_sniper_mk2_box"));
    }
    if (closestBox == null)
    {
        closestBox = GetClosestObjectOfType(player.Position, 1.5f, NAPI.Util.GetHashKey("mj_prop_addon_medbox"));
    }

    // Проверяем, нашелся ли ящик
    if (closestBox == null)
    {
      //  Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы слишком далеко от ящика", 3000);
        return;
    }

    // Определяем тип ящика
    uint boxType;
    uint armyboxModel = NAPI.Util.GetHashKey("prop_box_ammo03a");
    uint medboxazModel = NAPI.Util.GetHashKey("mj_az_box");
    uint heavySniperMk2BoxModel = NAPI.Util.GetHashKey("mj_heavy_sniper_mk2_box");
    uint medBoxModel = NAPI.Util.GetHashKey("mj_prop_addon_medbox");

    if (closestBox.Model == armyboxModel)
    {
        boxType = Attachments.AttachmentsName.Armybox;
    }
    else if (closestBox.Model == medboxazModel)
    {
        boxType = Attachments.AttachmentsName.Medboxaz;
    }
    else if (closestBox.Model == heavySniperMk2BoxModel)
    {
        boxType = Attachments.AttachmentsName.Heavysnipermk2box;
    }
    else if (closestBox.Model == medBoxModel)
    {
        boxType = Attachments.AttachmentsName.Medbox;
    }
    else
    {
        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Ящик не подходит для транспортировки", 3000);
        return;
    }

    // Удаляем ящик с мира и добавляем его как аттачмент игроку
    NAPI.Entity.DeleteEntity(closestBox);
    Attachments.AddAttachment(player, boxType);
    //Trigger.PlayAnimation(player, "anim@heists@box_carry@", "idle", 49);
    player.PlayAnimation("anim@heists@box_carry@", "idle", 49);
    Commands.RPChat("sme", player, "взял(а) ящик");
    Trigger.ClientEvent(player, "ShowTextPostavka");
}





        [Interaction(ColShapeEnums.Postavka)]
        public void Postavo4ka(ExtPlayer player)
        {
            try
            {
                // Проверяем, была ли запущена поставка
                if (!GlobalVariables.isPostavkaStarted)
                {
                    return;
                }

                // Проверяем, прикреплен ли уже ящик
                if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Armybox) || Attachments.HasAttachment(player, Attachments.AttachmentsName.Medboxaz))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас в руках уже есть ящик", 3000);
                    return;
                }

                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.ARMY)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotArmy), 3000);
                    return;
                }
                
                Attachments.AddAttachment(player, Attachments.AttachmentsName.Armybox);
                Trigger.PlayAnimation(player, "anim@heists@box_carry@", "idle", 49);
                //    isDroptakeboxUsed = true;
                // Удаляем ящик с сцены
                if (GlobalVariables.containers.Count > 0)
                {
                    var container = GlobalVariables.containers[0]; // Получаем первый контейнер
                    container.RemoveBox(); // Удаляем ящик из контейнера
                }

                GlobalVariables.totalBoxCount++; // увеличиваем общий счетчик ящиков

                // Проверяем, не превысило ли общее количество взятых ящиков максимальное значение
                if (GlobalVariables.totalBoxCount >= GlobalVariables.maxTotalBoxCount)
                {
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.LastTakeBox), 3000);
                    GlobalVariables.isPostavkaStarted = false; // завершаем поставку

                    if (GlobalVariables.xm_prop_x17_sub != null)
                    {
                        GlobalVariables.xm_prop_x17_sub.Delete();
                        GlobalVariables.xm_prop_x17_sub = null;
                    }

                    // Удаляем ящики
                    foreach (var container in GlobalVariables.containers)
                    {
                        container.RemoveAllBoxes();
                        PostavkaStop();
                    }
                    GlobalVariables.containers.Clear();
                }
            }
            catch (Exception e)
            {
                Log.Write($"Postavo4ka Exception: {e.ToString()}");
            }
        }

        public static async void Performsss(ExtPlayer player)
        {
            // Получаем текущее время на сервере
            DateTime serverTime = DateTime.Now;

            // Проверяем, что текущее время на сервере находится в диапазоне от 12:00 до 22:00
            /*            if (serverTime.Hour < 12 || serverTime.Hour >= 22)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Заказ ограбления доступен с 12:00 до 22:00.", 3000);
                            return;
                        }
            */

            if (RobberyGunShopList.isRobberyGunShop)
            {
//               Console.WriteLine("Postavka already started");
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "В данный момент ограбление уже проходит.", 3000);
                return;
            }

            if ((DateTime.Now - LastRobberyGunShop).TotalHours < 1)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Нельзя слишком часто заказывать ограбление.", 3000);
                return;
            }

            if (!player.IsFractionAccess(RankToAccess.ZAKAZ_GUNSHOP))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас нет доступа к заказу ограбления.", 3000);
                return;
            }

//            Console.WriteLine("Starting RobberyGunShop");
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы успешно заказали информацию, вам пришло уведомление на телефон изучите.", 10000);
            NeptuneEvo.Players.Phone.Messages.Repository.AddSystemMessage(player, (int)DefaultNumber.Informer, LangFunc.GetText(LangType.Ru, DataName.PhoneInfoGunShop), DateTime.Now);
            RobberyGunShopList.isRobberyGunShop = true;
            CustomColShape.CreateCylinderColShape(DrellAndStart, 6, 3, 0, ColShapeEnums.DrellAndStart, 0);
            //        Trigger.ClientEvent(player, "client.sm.exit");
            //        Trigger.ClientEvent(player, "openDialog", "REMOVE_CARS", "Вы действительно хотите отправить ваш транспорт на свалку?");
            //            GlobalVariables.StartPostavkaCommand(player);
            Vector3 position = new Vector3(9.195242, -1104.2915, 28.809788); // Замените x, y, z на фактические координаты
            uint model = NAPI.Util.GetHashKey("ex_prop_crate_expl_bc"); //mj_prop_addon_weapbox ex_prop_crate_expl_bc
            ex_prop_crate_expl_bc = NAPI.Object.CreateObject(model, position, new Vector3(), 255, 0);
            CustomColShape.CreateCylinderColShape(RobberyGunShopTakeBox, 1, 2, 0, ColShapeEnums.RobberyGunShopTakeBox, 2);
            NAPI.Marker.CreateMarker(27, RobberyGunShopTakeBox, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));
            LastRobberyGunShop = DateTime.Now;
            await Task.Delay(12000);
            NeptuneEvo.Players.Phone.Messages.Repository.AddSystemMessage(player, (int)DefaultNumber.Informer, LangFunc.GetText(LangType.Ru, DataName.PhoneInfoGunShop2), DateTime.Now);
            return;
        }

        [Interaction(ColShapeEnums.DrellAndStart)]
        public async Task DrellAndStartsAsync(ExtPlayer player)
        {
            try
            {
                if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Drell))
                {
                    return;
                }

                if (!isDrellbila)
                {
//                    Console.WriteLine("Postavka already started");
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "В данный момент вы не можете использовать дрель.", 3000);
                    return;
                }

                ItemStruct BagWithDrill = Chars.Repository.isItem(player, "inventory", ItemId.BagWithDrill);
                if (BagWithDrill == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас нет Сумки с дрелью", 6000);
                    return;
                }

                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.LCN)
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.FAMILY)
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.VAGOS)
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.MARABUNTA)
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.BALLAS)
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.BLOOD)
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.YAKUZA)
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.RUSSIAN)
                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.ARMENIAN)
                  {
                      Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не состоите в криминальной фракции", 3000);
                      return;
                  }
                RobberyGunShopList.isRobberyGunShop = true;
                Main.OffAntiAnim(player);
                Attachments.AddAttachment(player, Attachments.AttachmentsName.Drell);
//                Trigger.PlayAnimation(player, "missheistdocksprep1", "drill_straight_idle", 49);
//                Trigger.PlayAnimation(player, "amb@world_human_const_drill@male@drill@base", "base", 49);
                Trigger.ClientEvent(player, "freeze", true); 
                Sounds.Play3d(RobberyGunShopEnums, 30, "heliCrash", "sounds/drell.mp3", new SoundData
                {
                    maxDistance = 30,
                    fade = 1000,
                    volume = 1f
                });


                await Task.Delay(7000);
                Trigger.ClientEvent(player, "freeze", false);
                Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Drell);
                Main.OffAntiAnim(player);
                Trigger.StopAnimation(player);
                RobberyGunShopList.RobberyGunShopStart(player);
                isDrellbila = false;
            }
            catch (Exception e)
            {
                Log.Write($"Postavo4ka Exception: {e.ToString()}");
            }
        }

            [Command("checkgunban")]
            public static void CMD_CheckGunBanTime(ExtPlayer player)
            {
                try
                {
                    var characterData = player.GetCharacterData();

                    if (characterData != null)
                    {
                        int gunBanTimeRemaining = characterData.GunDemorganTime / 60; // Переводим секунды в минуты

                        if (gunBanTimeRemaining > 0)
                        {
                            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Осталось времени до окончания GunBan: {gunBanTimeRemaining} минут", 3000);
                        }
                        else
                        {
                            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"У вас нет активного GunBan", 3000);
                        }
                    }
                    else
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Ошибка: данные персонажа не найдены", 3000);
                    }
                }
                catch (Exception e)
                {
                    Log.Write($"CMD_CheckGunBanTime Exception: {e.ToString()}");
                }
            }

        [Interaction(ColShapeEnums.RobberyGunShopTakeBox)]
        public void RobberyGunShop(ExtPlayer player)
        {
            try
            {
                if (isDrellbila)
                {
                    //                    Console.WriteLine("Postavka already started");
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Взломайте замок дрелью", 3000);
                    return;
                }

                if (!RobberyGunShopList.isRobberyGunShop)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "В данный момент ограбление завершено", 3000);
                    return;
                }

                if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Armybox) || Attachments.HasAttachment(player, Attachments.AttachmentsName.Medboxaz))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас в руках уже есть ящик", 3000);
                    return;
                }

                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.ARMY)
                    if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.LCN)
                        if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.FAMILY)
                            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.VAGOS)
                                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.MARABUNTA)
                                    if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.BALLAS)
                                        if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.BLOOD)
                                            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.YAKUZA)
                                                if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.RUSSIAN)
                                                    if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.ARMENIAN)
                                                    {
                                                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не состоите в криминальной организации", 3000);
                                                        return;
                                                    }

                Attachments.AddAttachment(player, Attachments.AttachmentsName.Armybox);
                Trigger.PlayAnimation(player, "anim@heists@box_carry@", "idle", 49);
                RobberyGunShopList.totalBoxCount++; // увеличиваем общий счетчик ящиков

                // Проверяем, не превысило ли общее количество взятых ящиков максимальное значение
                if (RobberyGunShopList.totalBoxCount >= RobberyGunShopList.maxTotalBoxCount)
                {
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.LastTakeBox), 3000);
                    ex_prop_crate_expl_bc.Delete();
                    ex_prop_crate_expl_bc = null;
                    RobberyGunShopList.isRobberyGunShop = false;
                }

            }
            catch (Exception e)
            {
                Log.Write($"Postavo4ka Exception: {e.ToString()}");
            }
        }

    [CustomEvent("TakeOrDropBox")]
    public void TakeOrDropBox(ExtPlayer player)
    {
        try
        {
            // Проверяем, есть ли у игрока ящик
            if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Armybox) || 
                Attachments.HasAttachment(player, Attachments.AttachmentsName.Medboxaz) ||
                Attachments.HasAttachment(player, Attachments.AttachmentsName.Heavysnipermk2box) ||
                Attachments.HasAttachment(player, Attachments.AttachmentsName.Medbox))
            {
                // Если есть, дропаем его
                DropBox(player);
            }
            else
            {
                // Если нет, подбираем ближайший ящик
                TakeBox(player);
            }
        }
        catch (Exception e)
        {
            Log.Write($"TakeOrDropBox Exception: {e.ToString()}");
        }
    }

        [Interaction(ColShapeEnums.RemoveCar)]
        public static void RemoveCars(ExtPlayer player, int _)
        {
            try
            {
                // Проверяем, находится ли игрок в машине
                if (player.Vehicle == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны находиться в машине для использования этой функции.", 3000);
                    return;
                }

                // Получаем номер текущей машины, на которой сидит игрок
                var currentCarNumber = player.Vehicle.NumberPlate;

                // Получаем список номеров машин, которые принадлежат игроку
                var vehicles = VehicleManager.GetVehiclesCarNumberToPlayer(player.Name);

                // Проверяем, владеет ли игрок текущей машиной
                if (!vehicles.Contains(currentCarNumber))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не владеете этой машиной.", 3000);
                    return;
                }

                Trigger.ClientEvent(player, "client.sm.exit");
                Trigger.ClientEvent(player, "openDialog", "REMOVE_CARS", "Вы действительно хотите отправить ваш транспорт на свалку?");

                // Удаляем машину из вашей системы управления машинами
                //                VehicleManager.Remove(currentCarNumber);

                // Возможно, вы хотите отправить игроку сообщение о успешном удалении машины
                //                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно отправили свою машину с номером {currentCarNumber} на свалку.", 3000);
            }
            catch (Exception e)
            {
                Log.Write($"RemoveCars Exception: {e.ToString()}");
            }
        }


        public void DropBox(ExtPlayer player, uint boxType, string boxModel)
        {
            try
            {
                if (!Attachments.HasAttachment(player, boxType))
                {
                  //  Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас нет ящика", 2000);
                    return;
                }
                Attachments.RemoveAttachment(player, boxType);
                Main.OffAntiAnim(player);
                //Trigger.StopAnimation(player);
                player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);

                Vector3 boxPosition = player.Position;
                boxPosition.Z -= 1;
                var newBox = NAPI.Object.CreateObject(NAPI.Util.GetHashKey(boxModel), boxPosition, new Vector3(), 255, 0);
                GlobalVariables.singleBoxes.Add(newBox);
                Vector3 containerRotation = new Vector3();
                Commands.RPChat("sme", player, "бросил(а) ящик");
            }
            catch (Exception e)
            {
                Log.Write($"DropBox Exception: {e.ToString()}");
            }
        }

      ///  [Command("dropbox1")]
        private void DropBox(ExtPlayer player)
        {
            // Если у игрока есть ящик, дропаем его
            if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Armybox))
            {
                DropBox(player, Attachments.AttachmentsName.Armybox, "prop_box_ammo03a");
            }
            else if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Medboxaz))
            {
                DropBox(player, Attachments.AttachmentsName.Medboxaz, "mj_az_box");
            }
            else if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Heavysnipermk2box))
            {
                DropBox(player, Attachments.AttachmentsName.Heavysnipermk2box, "mj_heavy_sniper_mk2_box");
            }
            else if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Medbox))
            {
                DropBox(player, Attachments.AttachmentsName.Medbox, "mj_prop_addon_medbox");
            }
            else
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас нет ящика", 2000);
            }

            Trigger.ClientEvent(player, "OffShowTextPostavka");
        }

        
        [CustomEvent("IpadAdd")]
        public void IpadAdd(ExtPlayer player)
        {
            player.PlayAnimation("amb@code_human_in_bus_passenger_idles@female@tablet@base", "base", 49);
            Attachments.AddAttachment(player, Attachments.AttachmentsName.Tablet);
        }

       [CustomEvent("IpadRemove")]
        public void IpadRemove(ExtPlayer player)
        {
            Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Tablet);
            player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
        }


        // [Command("tazertesatas123123")]
        // public void IpadRemove123(ExtPlayer player)
        // {
        //     player.TriggerEvent("setToRagdoll");
        // }

      //  [Command("tazerasdasf")]
        [CustomEvent("server.exute.svist")]
        public void ServerExuteSvist(ExtPlayer player)
        {
            player.PlayAnimation("rcmnigel1c", "hailing_whistle_waive_a", 49);

             NAPI.Task.Run(() =>
                        {
                            try
                            {
                                if (player is null) return;
                                player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
//                                Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/spank.mp3");
                            }
                            catch (Exception ex) { Log.Write("StopAnimation.Task: " + ex.ToString()); }
                        }, 1700);
        }

        // [Command("tazertesatas1231232222")]
        // public void IpadRemove12333(ExtPlayer player)
        // {
        //     Trigger.ClientEvent(player, "setToRagdoll");
        // }


       //  [Command("tazertesatas123123333")]
        public void BuyHouseCommand(ExtPlayer player)
        {

                Console.WriteLine("suces");
                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;
                
                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;

                if (sessionData.HouseID == -1)
                        return;

                var house = HouseManager.Houses.FirstOrDefault(h => h.ID == sessionData.HouseID);

                if (house == null || house.GarageID == 0)
                    return;

                if (!string.IsNullOrEmpty(house.Owner))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У недвижимости уже имеется хозяин", 3000);
                    return;
                }
                if (house.IsAuction)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете зайти в дом, так как он выставлен на торги на аукционе.", 7000);
                    return;
                }
                if (Players.Phone.Auction.Repository.IsBet(characterData.UUID, NeptuneEvo.Players.Phone.Auction.Models.AuctionType.House))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете приобрести недвижимость, так как ваш дом находится на аукционе.", 6000);
                    return;
                }
                if (house.Price == 0 && characterData.AdminLVL <= 5)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Дом недоступен для покупки.", 3000);
                    return;
                }
                if (house.Price > characterData.Money)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У Вас не хватает средств для покупки", 3000);
                    return;
                }
                if (HouseManager.Houses.Count(h => h.Owner == player.Name) >= 1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете купить больше одной недвижимости", 3000);
                    return;
                }

                // Специальная строка для присвоения дома с ID 1637
                var specialHouse = HouseManager.Houses.FirstOrDefault(h => h.ID == 1637);
                if (specialHouse != null)
                {
                    specialHouse.SetOwner(player.Name);
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы купили специальный дом с ID 1637", 3000);

                    // Выполните необходимые действия для обновления баланса и логирования
                    var specialHouseBalance = MoneySystem.Bank.Accounts[specialHouse.BankID];
                    specialHouseBalance.Balance = Convert.ToInt64(specialHouse.Price / 100f * HouseManager.HouseTax) * 2;
                    specialHouseBalance.IsSave = true;

                    MoneySystem.Wallet.Change(player, -specialHouse.Price);
                    GameLog.Money($"player({characterData.UUID})", $"server", specialHouse.Price, $"specialHouseBuy({specialHouse.ID})");

                    specialHouse.UpdateLabel();
                }
        }


        [Interaction(ColShapeEnums.CallPoliceMember)]
        public static void OpenCallPoliceMemberDialog(ExtPlayer player, int _)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                if (sessionData.CuffedData.Cuffed)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsCuffed), 3000);
                    return;
                }
                else if (sessionData.DeathData.InDeath)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsDying), 3000);
                    return;
                }
                else if (Main.IHaveDemorgan(player, true)) return;

                Trigger.ClientEvent(player, "openDialog", "CallPoliceMemberDialog", LangFunc.GetText(LangType.Ru, DataName.AreYouWantToCallGov));
            }
            catch (Exception e)
            {
                Log.Write($"OpenCallPoliceMemberDialog Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.FracPolic)]
        public static void Open(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;
            if (PedSecretaryId == index)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoPolice), 3000);
                player.SelectQuest(new PlayerQuestModel("npc_fracpolic", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_fracpolic", 0, 0, 0);
            }
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.POLICE)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoPolice), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                if (!sessionData.WorkData.OnDuty)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                    return;
                }
                OpenPoliceGunMenu(player);
                return;
            }
        }

        [Interaction(ColShapeEnums.FracPolicWeaponBot)]
        public static void OpenWeaponBot(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;


            if (PedSecretaryId == index)
            {
                player.SelectQuest(new PlayerQuestModel("npc_fracpolicweapon", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_fracpolicweapon", 0, 0, 0);
            }
            else
            {
                // var fractionData = player.GetFractionData();
                // if (fractionData == null || (fractionData.Id != (int)Models.Fractions.CITY && fractionData.Id != (int)Models.Fractions.ARMY))
                // {
                //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Доступ к заказу поставки есть только у SANG / GOV"), 3000);
                //     return;
                // }
                player.SelectQuest(new PlayerQuestModel("npc_fracpolicweapon", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_fracpolicweapon", 0, 0, 0);
                return;
            }
        }

        //FracPolicWeaponBot



        public static void Performs(ExtPlayer player)
        {
            var characterData = player.GetCharacterData();
            if (characterData == null) return;
            InventoryItemData Bags = Chars.Repository.GetItemData(player, "accessories", 8);
            if (Bags.ItemId != ItemId.BagWithDrill && Bags.ItemId != ItemId.BagWithMoney)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoBagDrillMoney), 3000);
                return;
            }
            Chars.Repository.RemoveIndex(player, "accessories", 8);
            MoneySystem.Wallet.Change(player, Main.PoliceAward);
            GameLog.Money($"server", $"player({characterData.UUID})", Main.PoliceAward, $"policeAward");
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.Reward, Main.PoliceAward), 3000);
            return;
        }

        public static void OpenMenuDisposal(ExtPlayer player)
        {
            NeptuneEvo.Chars.Repository.LogAllPlayerItems(player);
        }

        [ServerEvent(Event.PlayerExitVehicle)]
        public void Event_OnPlayerExitVehicle(ExtPlayer player, Vehicle vehicle)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (player.VehicleSeat != (int)VehicleSeat.Driver || player.VehicleSeat != (int)VehicleSeat.RightFront) return;
                if (!Configs.IsFractionPolic(player.GetFractionId())) return;
                Trigger.ClientEvent(player, "closePc");
            }
            catch (Exception e)
            {
                Log.Write($"Event_OnPlayerExitVehicle Exception: {e.ToString()}");
            }
        }

        public static string OnCallPolice(ExtPlayer player, string reason)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null)
                    return "Что то не так :-(";
                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return "Что то не так :-(";
                if (PoliceCalls.ContainsKey(player))
                    return "Вы уже сделали вызов";

                if (Manager.FractionMembersCount(new[] { (int)Models.Fractions.POLICE, (int)Models.Fractions.FIB, (int)Models.Fractions.SHERIFF }) == 0)
                    return LangFunc.GetText(LangType.Ru, DataName.NoPoliceNear);

                if (characterData.AdminLVL == 0 && DateTime.Now < sessionData.TimingsData.NextCallPolice)
                    return LangFunc.GetText(LangType.Ru, DataName.AlreadyCallPolice);

                if (characterData.Unmute > 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouMutedMins, characterData.Unmute / 60), 3000);
                    return "К сожалению, мы не можем принять ваш вызов :(";
                }

                sessionData.TimingsData.NextCallPolice = DateTime.Now.AddMinutes(7);

                var blip = (ExtBlip)NAPI.Blip.CreateBlip(0, player.Position, 1, 70, $"Police Call from {player.Name.Replace('_', ' ')} [{player.Value}]", 0, 0, true, 0, 0);
                blip.Transparency = 0;
                PoliceCalls.Add(player, blip);

                NAPI.Task.Run(() =>
                {
                    try
                    {
                        Selecting.onPlayerDisconnectedhandler(player);
                    }
                    catch (Exception e)
                    {
                        Log.Write($"OnCallPolice Task Exception: {e.ToString()}");
                    }
                }, 60000);

                foreach (var foreachPlayer in Character.Repository.GetPlayers())
                {
                    var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                    if (foreachMemberFractionData == null)
                        continue;

                    if (!Configs.IsFractionPolic(foreachMemberFractionData.Id))
                        continue;

                    Trigger.ClientEvent(foreachPlayer, "changeBlipAlpha", blip, 255);
                }
                //Manager.sendFractionMessage((int) Models.Fractions.Models.Fractions.POLICE, $"Поступил вызов от ({player.Value}) - {reason}");
                Manager.sendFractionMessage((int)Models.Fractions.POLICE, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceCallFrom, player.Name, player.Value, reason), true);
                //Manager.sendFractionMessage(9, $"Поступил вызов от ({player.Value}) - {reason}");
                Manager.sendFractionMessage((int)Models.Fractions.FIB, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceCallFrom, player.Name, player.Value, reason), true);
                Manager.sendFractionMessage((int)Models.Fractions.SHERIFF, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceCallFrom, player.Name, player.Value, reason), true);

                if (characterData.Gender)
                    Commands.RPChat("sme", player, LangFunc.GetText(LangType.Ru, DataName.HeCallPolice));
                else
                    Commands.RPChat("sme", player, LangFunc.GetText(LangType.Ru, DataName.SheCallPolice));

                return "Вызов принят";
            }
            catch (Exception e)
            {
                Log.Write($"OnCallPolice Exception: {e.ToString()}");
            }
            return "Что то не так :-(";
        }

        public static void acceptCall(ExtPlayer player, int id)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                var fracId = player.GetFractionId();

                if (!sessionData.WorkData.OnDuty && Manager.FractionTypes[fracId] == FractionsType.Gov)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                    return;
                }

                ExtPlayer target = Main.GetPlayerByID(id);

                if (target != null && target.IsCharacterData() && PoliceCalls.ContainsKey(target))
                {
                    Blip blip = PoliceCalls[target];
                    if (blip != null && blip.Exists) Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, LangFunc.GetText(LangType.Ru, DataName.CallAccept, player.Name.Replace("_", " "), target.Value));
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.CallAccept, player.Name.Replace("_", " "), target.Value), true);
                        player.AddTableScore(TableTaskId.Item5);
                    }

                    Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouCallAccepted, player.Value), 3000);
                }
                else if (PoliceHouseCalls.ContainsKey(id))
                {
                    Blip blip = PoliceHouseCalls[id];

                    if (blip != null && blip.Exists)
                    {
                        Trigger.ClientEvent(player, "changeBlipAlpha", blip, 255);
                        Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);
                    }

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, $"{player.Name.Replace('_', ' ')} принял вызов из дома №{id}.");
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + $"{player.Name.Replace('_', ' ')} принял вызов из дома №{id}", true);
                        player.AddTableScore(TableTaskId.Item5);
                    }
                }
                else if (PoliceCarsCalls.ContainsKey(id))
                {
                    Blip blip = PoliceCarsCalls[id];

                    if (blip != null && blip.Exists)
                    {
                        Trigger.ClientEvent(player, "changeBlipAlpha", blip, 255);
                        Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);
                    }

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, $"{player.Name.Replace('_', ' ')} принял вызов сигнализации машины №{id}.");
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + $"{player.Name.Replace('_', ' ')} принял вызов сигнализации машины №{id}", true);
                        player.AddTableScore(TableTaskId.Item5);
                        player.AddTableScore(TableTaskId.Item8);
                    }
                }
                else if (PoliceSafesCalls.ContainsKey(id))
                {
                    Blip blip = PoliceSafesCalls[id];

                    if (blip != null && blip.Exists)
                    {
                        Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);
                    }

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, $"{player.Name.Replace('_', ' ')} принял вызов по ограблению сейфа.");
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + $"{player.Name.Replace('_', ' ')} принял вызов по ограблению сейфа.", true);
                        player.AddTableScore(TableTaskId.Item5);
                        player.AddTableScore(TableTaskId.Item7);
                    }
                }
                else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantFindCall), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"acceptCall Exception: {e.ToString()}");
            }
        }

        [CustomEvent("clearWantedLvl")]
        public static void clearWantedLvl(ExtPlayer sender, params object[] arguments)
        {
            try
            {
                if (!sender.IsCharacterData()) return;
                string target = (string)arguments[0];
                string vehiclenumb = "null";
                ExtPlayer player = null;
                try
                {
                    int pasport = Convert.ToInt32(target);
                    if (!Main.PlayerNames.ContainsKey(pasport))
                    {
                        Notify.Send(sender, NotifyType.Error, NotifyPosition.BottomRight, LangFunc.GetText(LangType.Ru, DataName.PassNumberDoesnt), 3000);
                        return;
                    }
                    player = (ExtPlayer)NAPI.Player.GetPlayerFromName(Main.PlayerNames[pasport]);
                    target = Main.PlayerNames[pasport];
                }
                catch
                {
                    target.Replace(' ', '_');
                    if (!Main.PlayerNames.Values.Contains(target))
                    {
                        if (VehicleManager.IsVehicleToNumber(target))
                        {
                            vehiclenumb = target;
                        }
                        else
                        {
                            Notify.Send(sender, NotifyType.Error, NotifyPosition.BottomRight, LangFunc.GetText(LangType.Ru, DataName.CantFindPlayerOrVeh), 3000);
                            return;
                        }
                    }
                    player = (ExtPlayer)NAPI.Player.GetPlayerFromName(target);
                }
                if (vehiclenumb.Equals("null"))
                {
                    if (!Main.PlayerUUIDs.ContainsKey(target))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantFindMan), 3000);
                        return;
                    }
                    int tauuid = Main.PlayerUUIDs[target];

                    Trigger.SetTask(async () =>
                    {
                        try
                        {
                            await using var db = new ServerBD("MainDB");//В отдельном потоке

                            await db.Characters
                                .Where(v => v.Uuid == tauuid)
                                .Set(v => v.Wanted, (string)null)
                                .UpdateAsync();
                        }
                        catch (Exception e)
                        {
                            Debugs.Repository.Exception(e);
                        }
                    });

                    setPlayerWantedLevel(player, null);
                    Notify.Send(sender, NotifyType.Success, NotifyPosition.TopCenter, LangFunc.GetText(LangType.Ru, DataName.YouRemoveWantedPass, target), 3000);
                    Fractions.Table.Logs.Repository.AddLogs(sender, FractionLogsType.Su, $"Снял розыск с {target} ({tauuid})");

                    foreach (var foreachPlayer in Character.Repository.GetPlayers())
                    {
                        var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                        if (foreachMemberFractionData == null)
                            continue;

                        if (foreachMemberFractionData.Id == (int)Models.Fractions.POLICE || foreachMemberFractionData.Id == (int)Models.Fractions.FIB)
                            Trigger.SendChatMessage(foreachPlayer, "!{#FF8C00}" + LangFunc.GetText(LangType.Ru, DataName.RemoveWantedFrom, sender.Name, target));
                    }
                }
                else
                {
                    if (WantedVehicles.ContainsKey(vehiclenumb))
                    {
                        WantedVehicles.Remove(vehiclenumb);
                        foreach (var foreachPlayer in Character.Repository.GetPlayers())
                        {
                            var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                            if (foreachMemberFractionData == null)
                                continue;

                            if (Configs.IsFractionPolic(foreachMemberFractionData.Id))
                                Trigger.ClientEvent(foreachPlayer, "clearVehicleWanted", vehiclenumb);
                        }
                        Notify.Send(sender, NotifyType.Success, NotifyPosition.TopCenter, LangFunc.GetText(LangType.Ru, DataName.YouRemoveWantedVeh, vehiclenumb), 3000);
                        Fractions.Table.Logs.Repository.AddLogs(sender, FractionLogsType.Su, $"Снял розыск с т/с ({vehiclenumb})");
                    }
                    else
                    {
                        Notify.Send(sender, NotifyType.Error, NotifyPosition.BottomRight, LangFunc.GetText(LangType.Ru, DataName.PersonalVehWanted), 3000);
                        return;
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"clearWantedLvl Exception: {e.ToString()}");
            }
        }

        [CustomEvent("checkNumber")]
        public static void checkNumber(ExtPlayer sender, params object[] arguments)
        {
            try
            {
                if (!sender.IsCharacterData()) return;
                string number = (string)arguments[0];
                var vehicleData = VehicleManager.GetVehicleToNumber(number);
                if (vehicleData == null)
                {
                    Notify.Send(sender, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoCarWithThisNumber), 3000);
                    return;
                }
                Trigger.ClientEvent(sender, "executeCarInfo", Convert.ToString(vehicleData.Model), vehicleData.Holder.Replace('_', ' '));
            }
            catch (Exception e)
            {
                Log.Write($"checkNumber Exception: {e.ToString()}");
            }
        }

        [CustomEvent("OnPutMilitaryBox")]
        public void OnPutMilitaryBox(ExtPlayer player)
        {
            // Вызываем команду "removebox"
            RemoveBoxCommand(player);
        }



        [CustomEvent("checkPerson")]
        public static void checkPerson(ExtPlayer player, params object[] arguments)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                string data = (string)arguments[0];
                ExtPlayer target = null;
                try
                {
                    int pasport = Convert.ToInt32(data);
                    if (!Main.PlayerNames.ContainsKey(pasport))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomRight, LangFunc.GetText(LangType.Ru, DataName.PassNumberDoesnt), 3000);
                        return;
                    }
                    target = (ExtPlayer)NAPI.Player.GetPlayerFromName(Main.PlayerNames[pasport]);
                    data = Main.PlayerNames[pasport];
                }
                catch
                {
                    data.Replace(' ', '_');
                    if (!Main.PlayerNames.Values.Contains(data))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomRight, LangFunc.GetText(LangType.Ru, DataName.CantFindPlayer), 3000);
                        return;
                    }
                    target = (ExtPlayer)NAPI.Player.GetPlayerFromName(data);
                }

                try
                {
                    var targetCharacterData = target.GetCharacterData();
                    var fraction_name = target.GetFractionName();
                    fraction_name = fraction_name == String.Empty ? "Отсутствует" : fraction_name;

                    string numberInfo = targetCharacterData.Sim == -1 ? "Отсутствует" : targetCharacterData.Sim.ToString();

                    int wantedLvl = (targetCharacterData.WantedLVL == null) ? 0 : targetCharacterData.WantedLVL.Level;
                    string gender = (targetCharacterData.Gender) ? LangFunc.GetText(LangType.Ru, DataName.Mans) : LangFunc.GetText(LangType.Ru, DataName.Womens);

                    string lic = "";
                    for (int i = 0; i < targetCharacterData.Licenses.Count; i++) if (targetCharacterData.Licenses[i]) lic += $"{Main.LicWords[i]} / ";
                    if (lic == "") lic = LangFunc.GetText(LangType.Ru, DataName.Nothing);

                    string houseInfo = "-";
                    House house = HouseManager.GetHouse($"{targetCharacterData.FirstName}_{targetCharacterData.LastName}", true);
                    if (house != null) houseInfo = $"#{house.ID}";

                    Trigger.ClientEvent(player, "executePersonInfo", $"{targetCharacterData.FirstName}", $"{targetCharacterData.LastName}", $"{targetCharacterData.UUID}", $"{fraction_name}", $"{numberInfo}", $"{gender}", $"{wantedLvl}", $"{lic}", $"{houseInfo}");
                }
                catch
                {
                    if (!Main.PlayerUUIDs.ContainsKey(data))
                    {
                        Notify.Send(target, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantFindMan), 3000);
                        return;
                    }
                    int targetuuid = Main.PlayerUUIDs[data];

                    Trigger.SetTask(async () =>
                    {
                        try
                        {
                            await using var db = new ServerBD("MainDB");//В отдельном потоке

                            var character = await db.Characters
                                .Select(c => new
                                {
                                    c.Uuid,
                                    c.Firstname,
                                    c.Lastname,
                                    c.Adminlvl,
                                    c.Gender,
                                    c.Sim,
                                    c.Wanted,
                                    c.Licenses,
                                })
                                .Where(v => v.Uuid == targetuuid)
                                .FirstOrDefaultAsync();

                            if (character == null)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человек не найден", 3000);
                                return;
                            }

                            var genderBool = Convert.ToBoolean(character.Gender);
                            var gender = (genderBool) ? LangFunc.GetText(LangType.Ru, DataName.Mans) : LangFunc.GetText(LangType.Ru, DataName.Womens);

                            var fraction_name = "Отсутствует";

                            var memberFractionData = Fractions.Manager.GetFractionMemberData(character.Uuid);
                            if (memberFractionData != null)
                                fraction_name = Manager.FractionNames[memberFractionData.Id];

                            var sim = Convert.ToInt32(character.Sim);

                            var numberInfo = sim == -1 ? "Отсутствует" : sim.ToString();

                            var wanted = JsonConvert.DeserializeObject<WantedLevel>(character.Wanted);
                            var wantedLvl = (wanted == null) ? 0 : wanted.Level;

                            var licenses = JsonConvert.DeserializeObject<List<bool>>(character.Licenses);
                            var lic = "";
                            for (var i = 0; i < licenses.Count; i++)
                                if (licenses[i])
                                    lic += $"{Main.LicWords[i]} / ";
                            if (lic == "") lic = LangFunc.GetText(LangType.Ru, DataName.Nothing);

                            var houseInfo = "-";
                            var house = HouseManager.GetHouse($"{character.Firstname}_{character.Lastname}", true);
                            if (house != null)
                                houseInfo = $"#{house.ID}";

                            Trigger.ClientEvent(player, "executePersonInfo", $"{character.Firstname}", $"{character.Lastname}", $"{character.Uuid}", $"{fraction_name}", $"{numberInfo}", $"{gender}", $"{wantedLvl}", $"{lic}", $"{houseInfo}");

                        }
                        catch
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человек не найден", 3000);
                        }
                    });
                }
            }
            catch (Exception e)
            {
                Log.Write($"checkPerson Exception: {e.ToString()}");
            }
        }

        [CustomEvent("checkWantedList")]
        public static void checkWantedList(ExtPlayer sender)
        {
            try
            {
                if (!sender.IsCharacterData() || !NAPI.Player.IsPlayerInAnyVehicle(sender)) return;
                var vehicle = (ExtVehicle)sender.Vehicle;
                var vehicleLocalData = vehicle.GetVehicleLocalData();
                if (vehicleLocalData != null)
                {
                    if (vehicleLocalData.Access == VehicleAccess.Fraction &&
                        Configs.IsFractionPolic(vehicleLocalData.Fraction) &&
                        sender.VehicleSeat == (int)VehicleSeat.Driver)
                    {
                        List<string> _WantedList = new List<string>();
                        foreach (var foreachPlayer in Character.Repository.GetPlayers())
                        {
                            var foreachCharacterData = foreachPlayer.GetCharacterData();
                            if (foreachCharacterData == null) continue;
                            int wantedLvl = (foreachCharacterData.WantedLVL == null) ? 0 : foreachCharacterData.WantedLVL.Level;
                            if (wantedLvl != 0) _WantedList.Add($"{foreachCharacterData.FirstName} {foreachCharacterData.LastName} - {wantedLvl}*");
                        }
                        lock (WantedVehicles)
                        {
                            if (WantedVehicles.Count >= 1)
                            {
                                foreach (KeyValuePair<string, (string, string)> p in WantedVehicles) _WantedList.Add($"{p.Value.Item2} [{p.Key}]");
                            }
                        }
                        string json = JsonConvert.SerializeObject(_WantedList);
                        Log.Debug(json);
                        Trigger.ClientEvent(sender, "executeWantedList", json);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"checkWantedList Exception: {e.ToString()}");
            }
        }

        [CustomEvent("openCopCarMenu")]
        public static void openCopcarmenu(ExtPlayer sender)
        {
            try
            {
                var characterData = sender.GetCharacterData();
                if (characterData == null) return;
                
                if (!NAPI.Player.IsPlayerInAnyVehicle(sender)) return;
                
                // Check if player is in police fraction first
                if (!Configs.IsFractionPolic(sender.GetFractionId())) return;
                
                // Check if player is driver
                if (sender.VehicleSeat != (int)VehicleSeat.Driver) return;
                
                var vehicle = (ExtVehicle)sender.Vehicle;
                var vehicleLocalData = vehicle.GetVehicleLocalData();
                
                bool isPoliceVehicle = false;
                
                // Method 1: Check if vehicle has proper VehicleLocalData with Fraction access
                if (vehicleLocalData != null && 
                    vehicleLocalData.Access == VehicleAccess.Fraction &&
                    Configs.IsFractionPolic(vehicleLocalData.Fraction))
                {
                    isPoliceVehicle = true;
                }
                // Method 2: Fallback - Check by vehicle model for vehicles without proper VehicleLocalData
                else if (vehicle.Model == NAPI.Util.GetHashKey("police") || 
                         vehicle.Model == NAPI.Util.GetHashKey("police2") || 
                         vehicle.Model == NAPI.Util.GetHashKey("police3") || 
                         vehicle.Model == NAPI.Util.GetHashKey("police4") ||
                         vehicle.Model == NAPI.Util.GetHashKey("fbi") ||
                         vehicle.Model == NAPI.Util.GetHashKey("fbi2") ||
                         vehicle.Model == NAPI.Util.GetHashKey("sheriff") ||
                         vehicle.Model == NAPI.Util.GetHashKey("sheriff2"))
                {
                    isPoliceVehicle = true;
                }
                
                if (isPoliceVehicle)
                {
                    Trigger.ClientEvent(sender, "openPc");
                    if (characterData.Gender) Commands.RPChat("sme", sender, LangFunc.GetText(LangType.Ru, DataName.HeOnComputer));
                    else Commands.RPChat("sme", sender, LangFunc.GetText(LangType.Ru, DataName.SheOnComputer));
                }
            }
            catch (Exception e)
            {
                Log.Write($"openCopcarmenu Exception: {e.ToString()}");
            }
        }

        public static void PlayerSoloArrest(ExtPlayer player)
        {
            try
            {
                if (!FunctionsAccess.IsWorking("PlayerSoloArrest"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (characterData.ArrestTime != 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouAlreadyInPrison), 3000);
                    return;
                }
                else if (characterData.WantedLVL == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouNotWanted), 3000);
                    return;
                }
                else if (Main.IHaveDemorgan(player, true)) return;

                player.Eval($"mp.game.audio.playSoundFrontend(-1, \"Mission_Pass_Notify\", \"DLC_HEISTS_GENERAL_FRONTEND_SOUNDS\", true);");

                characterData.ArrestTime = Convert.ToInt32(((characterData.WantedLVL.Level >= 5) ? 3600 : (characterData.WantedLVL.Level * 10 * 60)) / 2);

                characterData.ArrestType = 1;
                if (player.Position.DistanceTo(Sheriff.FirstPrisonPosition) <= 150) characterData.ArrestType = 1;
                else if (player.Position.DistanceTo(Sheriff.SecondPrisonPosition) <= 150) characterData.ArrestType = 2;
                else characterData.ArrestType = 0;

                int minutes = Convert.ToInt32(characterData.ArrestTime / 60);
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouArrested, minutes), 3000);

                FractionCommands.arrestPlayer(player);

                Manager.sendFractionMessage((int)Models.Fractions.POLICE, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceSdalsya, player.Name, minutes), true);
                Manager.sendFractionMessage((int)Models.Fractions.SHERIFF, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceSdalsya, player.Name, minutes), true);
                Manager.sendFractionMessage((int)Models.Fractions.FIB, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceSdalsya, player.Name, minutes), true);
                Fractions.Table.Logs.Repository.AddLogs(player, FractionLogsType.Arrest, $"{player.Name} ({characterData.UUID}) сдался с поличным и был посажен в КПЗ на {minutes} минут.");
            }
            catch (Exception e)
            {
                Log.Write($"PlayerSoloArrest Exception: {e.ToString()}");
            }
        }

        public static readonly Dictionary<ItemId, int> IllegalsItems = new Dictionary<ItemId, int>
        {
            { ItemId.Drugs, 2 },
            { ItemId.BagWithDrill, 1000 },
            { ItemId.Lockpick, 15 },
            { ItemId.ArmyLockpick, 75 },
            { ItemId.Cuffs, 25 },
            { ItemId.Pocket, 25 },
            { ItemId.Pistol, 36 },
            { ItemId.SNSPistol, 34 },
            { ItemId.CeramicPistol, 38 },
            { ItemId.HeavyPistol, 72 },
            { ItemId.VintagePistol, 40 },
            { ItemId.Pistol50, 55 },
            { ItemId.DoubleBarrelShotgun, 91 },
            { ItemId.SawnOffShotgun, 99 },
            { ItemId.PumpShotgun, 122 },
            { ItemId.MicroSMG, 115 },
            { ItemId.SMGMk2, 190 },
            { ItemId.MachinePistol, 108 },
            { ItemId.MiniSMG, 122 },
            { ItemId.CombatPDW, 180 },
            { ItemId.CompactRifle, 207 },
            { ItemId.AssaultRifle, 215 },
            { ItemId.PistolMk2, 41 },
            { ItemId.SNSPistolMk2, 38 },
            { ItemId.PumpShotgunMk2, 148 },
            { ItemId.SweeperShotgun, 76 },
            { ItemId.Gusenberg, 495 },
            { ItemId.AssaultRifleMk2, 247 },
            { ItemId.BullpupRifle, 400 },
            { ItemId.CombatPistol, 45 },
            { ItemId.CarbineRifle, 220 },
            { ItemId.CombatRifle, 220 },
            { ItemId.StunGun, 99 },
            { ItemId.APPistol, 305 },
            { ItemId.BullpupShotgun, 144 },
            { ItemId.AssaultShotgun, 495 },
            { ItemId.SMG, 160 },
            { ItemId.AssaultSMG, 190 },
            { ItemId.AdvancedRifle, 300 },
            { ItemId.CarbineRifleMk2, 280 },
            { ItemId.MilitaryRifle, 280 },
            { ItemId.TacticalRifle, 280 },
            { ItemId.HeavyRifle, 280 },
            { ItemId.PrecisionRifle, 280 },
            { ItemId.CombatShotgun, 280 },
            { ItemId.Nightstick, 10 },
            { ItemId.HeavyShotgun, 550 },
            { ItemId.CombatMGMk2, 1000 },
            { ItemId.BullpupRifleMk2, 250 },
            { ItemId.HeavySniper, 2500 },
            { ItemId.MarksmanRifleMk2, 3000 },
            { ItemId.CombatMG, 1000 },
            { ItemId.SpecialCarbine, 330 },
            { ItemId.SpecialCarbineMk2, 350 },
            { ItemId.SniperRifle, 9000 },
            { ItemId.Revolver, 223 },
            { ItemId.MarksmanRifle, 10000 },
            { ItemId.DoubleAction, 5000 },
            { ItemId.Musket, 5000 },
            { ItemId.NavyRevolver, 7500 },
            { ItemId.HeavySniperMk2, 12500 },
            { ItemId.RevolverMk2, 4500 },
            { ItemId.MG, 5000 },
            { ItemId.BodyArmor, 50 },
            { ItemId.Handcuffs, 50 },
            //{ ItemId.PistolAmmo, 1 },
            //{ ItemId.SMGAmmo, 1 },
            //{ ItemId.RiflesAmmo, 1 },
            //{ ItemId.SniperAmmo, 1 },
            //{ ItemId.ShotgunsAmmo, 1 }
        };

        public static readonly Dictionary<int, int> WeaponsMaxHP = new Dictionary<int, int>
        {
            /* Pistols */
            { 100, 300 },
            { 101, 300 },
            { 102, 300 },
            { 103, 300 },
            { 104, 300 },
            { 105, 300 },
            { 106, 300 },
            { 107, 300 },
            { 108, 300 },
            { 109, 300 },
            { 110, 300 },
            { 111, 300 },
            { 112, 400 },
            { 113, 400 },
            { 114, 400 },
            /* SMG */
            { 115, 1000 },
            { 116, 1000 },
            { 117, 1000 },
            { 118, 1000 },
            { 119, 1000 },
            { 120, 1000 },
            { 121, 1000 },
            { 122, 1000 },
            { 123, 1000 },
            { 124, 1200 },
            { 125, 1500 },
            /* Rifles */
            { 126,  2000},
            { 127,  2000},
            { 128,  2000},
            { 129,  2000},
            { 130,  2000},
            { 131,  2000},
            { 132,  3000},
            { 133,  3000},
            { 134,  3000},
            { 135,  3000},
            { 266,  3000},
            /* Sniper */
            { 136,  150},
            { 137,  150},
            { 138,  150},
            { 139,  300},
            { 140,  300},
            /* Shotguns */
            { 141, 300},
            { 142, 300},
            { 143, 300},
            { 144, 300},
            { 145, 300},
            { 146, 300},
            { 147, 300},
            { 148, 300},
            { 149, 400},
            /* NEW WEAPONS */
            { 150, 9999},
            { 151, 9999},
            { 152, 9999},
            { 153, 9999},
            { 154, 9999},
            { 155, 9999},
            { 156, 9999},
            { 157, 9999},
            { 158, 9999},
            { 159, 9999},
            { 160, 9999},
            { 161, 9999},
            { 162, 9999}
        };

        public static void TakeIllegalStuff(ExtPlayer player)
        {
            try
            {
                if (!FunctionsAccess.IsWorking("TakeIllegalStuff"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                string locationName = $"char_{characterData.UUID}";
                int rewardSumm = 0;

                if (Chars.Repository.ItemsData.ContainsKey(locationName))
                {
                    foreach (string Location in Chars.Repository.ItemsData[locationName].Keys)
                    {
                        //if (Location == "fastSlots") continue;
                        foreach (KeyValuePair<int, InventoryItemData> itemData in Chars.Repository.ItemsData[locationName][Location])
                        {
                            if (Location == "inventory" || Location == "fastSlots")
                            {
                                if (itemData.Value.ItemId == ItemId.Debug || itemData.Value.ItemId == ItemId.Wrench || itemData.Value.ItemId == ItemId.Flashlight || itemData.Value.ItemId == ItemId.Ball || itemData.Value.ItemId == ItemId.Bag) continue;

                                if (itemData.Value.Data.Contains("_") && WeaponsMaxHP.ContainsKey((int)itemData.Value.ItemId))
                                {
                                    int weaponHP = Convert.ToInt32(itemData.Value.Data.Split("_")[1]);
                                    int condition = Convert.ToInt32(((double)weaponHP / WeaponsMaxHP[(int)itemData.Value.ItemId]) * 100);
                                    if (condition < 20) continue;
                                }

                                InventoryItemData item = itemData.Value;
                                if (IllegalsItems.ContainsKey(item.ItemId))
                                {
                                    if (item.ItemId == ItemId.PistolAmmo || item.ItemId == ItemId.SMGAmmo || item.ItemId == ItemId.RiflesAmmo || item.ItemId == ItemId.SniperAmmo || item.ItemId == ItemId.ShotgunsAmmo) rewardSumm += IllegalsItems[item.ItemId] * item.Count;
                                    else if (item.ItemId == ItemId.Drugs)
                                    {
                                        int dCount = Chars.Repository.getCountItem($"char_{characterData.UUID}", ItemId.Drugs, bagsToggled: false);
                                        rewardSumm += IllegalsItems[item.ItemId] * dCount;
                                    }
                                    else rewardSumm += IllegalsItems[item.ItemId];
                                }
                            }
                        }
                    }
                }

                if (rewardSumm > 0)
                {
                    Chars.Repository.RemoveAllIllegalStuff(player, IsRemoveBag: false);
                    MoneySystem.Wallet.Change(player, rewardSumm);
                    GameLog.Money($"server", $"player({characterData.UUID})", rewardSumm, $"TakeIllegalStuff({rewardSumm})");
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucSdalNelegal, rewardSumm), 3000);
                    Manager.sendFractionMessage((int)Models.Fractions.POLICE, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.SdalNelegal, player.Name, rewardSumm), true);
                    Manager.sendFractionMessage((int)Models.Fractions.SHERIFF, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.SdalNelegal, player.Name, rewardSumm), true);
                    Manager.sendFractionMessage((int)Models.Fractions.FIB, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.SdalNelegal, player.Name, rewardSumm), true);
                }
                else
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoNelegal), 3000);
                }
            }
            catch (Exception e)
            {
                Log.Write($"TakeIllegalStuff Exception: {e.ToString()}");
            }
        }

        public static void Event_PlayerDeath(ExtPlayer player, ExtPlayer killer, uint reason)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (sessionData.WorkData.OnDuty && sessionData.InCpMode)
                {
                    Manager.SetSkin(player);
                    sessionData.InCpMode = false;
                }
            }
            catch (Exception e)
            {
                Log.Write($"Event_PlayerDeath Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.FractionPolic)]
        public static void OnFractionPolic(ExtPlayer player, int interact)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;


                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.POLICE)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoPolice), 3000);
                    return;
                }

                switch (interact)
                {
                    case 2:
                        FractionClothingSets.OpenFractionClothingSetsMenu(player);
                        return;
                    case 3:
                        if (!sessionData.WorkData.OnDuty)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                            return;
                        }
                        if (!is_warg)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoEmergency), 3000);
                            return;
                        }
                        OpenSpecialPoliceMenu(player);
                        return;
                    /*case 5:
                        if (characterData.Licenses[6])
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У Вас уже есть лицензия на оружие", 3000);
                            return;
                        }
                        if (!MoneySystem.Wallet.Change(player, -30000))
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У Вас недостаточно средств.", 3000);
                            return;
                        }
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы купили лицензию на оружие", 3000);
                        characterData.Licenses[6] = true;
                        //Chars.Repository.PlayerStats(player);
                        return;*/
                    case 5:
                        if (!sessionData.WorkData.OnDuty)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                            return;
                        }
                        if (!fractionData.IsOpenGunStock)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.Warehouse2Closed), 3000);
                            return;
                        }
                        if (!player.IsFractionAccess(RankToAccess.OpenWeaponStock)) return;
                        sessionData.OnFracStock = 7;
                        Chars.Repository.LoadOtherItemsData(player, "Fraction", "7", 5, Chars.Repository.InventoryMaxSlots["Fraction"], MaxWeight: Chars.Repository.InventoryMaxWeight["Fraction"]);
                        return;
                    case 6:
                        if (!sessionData.WorkData.OnDuty)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                            return;
                        }
                        if (!player.IsInVehicle || (player.Vehicle.Model != NAPI.Util.GetHashKey("police") &&
                            player.Vehicle.Model != NAPI.Util.GetHashKey("police2") && player.Vehicle.Model != NAPI.Util.GetHashKey("police3") && player.Vehicle.Model != NAPI.Util.GetHashKey("police4")))
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustCarPolice), 3000);
                            return;
                        }
                        player.Vehicle.SetSharedData("BOOST", 20);
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CarBoost), 3000);
                        return;

                    case 9:
                        if (!sessionData.WorkData.OnDuty)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                            return;
                        }
                        if (!player.IsInVehicle)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustInCar), 3000);
                            return;
                        }
                        if (player.Vehicle.Class == 15 || player.Vehicle.Class == 16)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.RepairFlatVeh), 3000);
                            return;
                        }
                        if (DateTime.Now < Main.NextFixcarPoliceVeh)
                        {
                            long ticks = Main.NextFixcarPoliceVeh.Ticks - DateTime.Now.Ticks;
                            if (ticks <= 0) return;
                            DateTime g = new DateTime(ticks);
                            if (g.Hour >= 1) Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NextRepair1h, g.Hour, g.Minute, g.Second), 3000);
                            else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NextRepair, g.Minute, g.Second), 3000);
                            return;
                        }

                        var vehicle = (ExtVehicle)player.Vehicle;
                        var vehicleLocalData = vehicle.GetVehicleLocalData();
                        if (vehicleLocalData != null)
                        {
                            if (vehicleLocalData.Access == VehicleAccess.Fraction && vehicleLocalData.Fraction == (int)Models.Fractions.POLICE)
                            {
                                Main.NextFixcarPoliceVeh = DateTime.Now.AddMinutes(3);
                                VehicleManager.RepairCar(vehicle);
                                Commands.RPChat("sme", player, LangFunc.GetText(LangType.Ru, DataName.RepairedVeh));
                                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucRepairVeh), 3000);
                            }
                            else
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustCarPolice), 3000);
                                return;
                            }
                        }
                        return;
                    default:
                        // Not supposed to end up here. 
                        break;
                }
            }
            catch (Exception e)
            {
                Log.Write($"OnFractionPolic Exception: {e.ToString()}");
            }
        }

        #region shapes
        [Interaction(ColShapeEnums.FractionPolicArrest, In: true)]
        public static void InFractionPolicArrest(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                sessionData.InArrestArea = index;
            }
            catch (Exception e)
            {
                Log.Write($"InFractionPolicArrest Exception: {e.ToString()}");
            }
        }


        [Interaction(ColShapeEnums.FractionPolicArrestsaspa, In: true)]
        public static void InFractionPolicArrestsaspa(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                sessionData.InArrestArea = index;
            }
            catch (Exception e)
            {
                Log.Write($"InFractionPolicArrestsaspa Exception: {e.ToString()}");
            }
        }
        #endregion

        public static void onPlayerDisconnectedhandler(ExtPlayer player, DisconnectionType type, string reason)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                if (!player.IsCharacterData()) return;
                if (sessionData.TimersData.ArrestTimer != null)
                {
                //    Console.Write("Stop timer");
                    TimersData.StopPlayerMovementRestriction(player);
                    Timers.Stop(sessionData.TimersData.ArrestTimer);
                    sessionData.TimersData.ArrestTimer = null;
                }
                
                if (sessionData.Following != null)
                {
                    var target = sessionData.Following;
                    var targetSessionData = target.GetSessionData();
                    if (targetSessionData != null) targetSessionData.Follower = null;
                }
                if (sessionData.Follower != null)
                {
                    var target = sessionData.Follower;
                    var targetSessionData = target.GetSessionData();
                    if (targetSessionData != null)
                    {
                        targetSessionData.Following = null;
                        Trigger.ClientEvent(target, "follow", false);
                    }

                                    
                }
            }
            catch (Exception e)
            {
                Log.Write($"onPlayerDisconnectedhandler Exception: {e.ToString()}");
            }
        }

        public static void setPlayerWantedLevel(ExtPlayer player, WantedLevel wantedlevel)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                characterData.WantedLVL = wantedlevel;
                if (wantedlevel != null)
                    Trigger.ClientEvent(player, "client.charStore.Wanted", wantedlevel.Level);
                else
                    Trigger.ClientEvent(player, "client.charStore.Wanted", 0);
            }
            catch (Exception e)
            {
                Log.Write($"setPlayerWantedLevel Exception: {e.ToString()}");
            }
        }

        public static bool is_warg = false;
        private int value;

        #region menus
        public static void OpenPoliceGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Manager.OpenFractionSM(player, "polic");
            }
            catch (Exception e)
            {
                Log.Write($"OpenPoliceGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenSpecialPoliceMenu(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (!is_warg)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Не включен режим ЧП", 3000);
                    return;
                }
                if (player.Position.DistanceTo(CloakroomSpecialPosition) >= 5)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFarFromVidacha), 3000);
                    return;
                }
                if (player.GetFractionId() != (int)Models.Fractions.POLICE) return;

                if (!sessionData.InCpMode)
                {
                    bool gender = characterData.Gender;
                    //Customization.ApplyCharacter(player);
                    //ClothesComponents.ClearClothes(player, gender);
                    if (gender)
                    {
                        ClothesComponents.SetSpecialClothes(player, 0, 39, 0);
                        //ClothesComponents.SetSpecialClothes(player, 1, 52, 0);
                        ClothesComponents.SetSpecialClothes(player, 11, 53, 0);
                        ClothesComponents.SetSpecialClothes(player, 4, 31, 0);
                        ClothesComponents.SetSpecialClothes(player, 6, 25, 0);
                        ClothesComponents.SetSpecialClothes(player, 3, 49, 0);
                    }
                    else
                    {
                        ClothesComponents.SetSpecialClothes(player, 0, 38, 0);
                        //ClothesComponents.SetSpecialClothes(player, 1, 57, 0);
                        ClothesComponents.SetSpecialClothes(player, 11, 46, 0);
                        ClothesComponents.SetSpecialClothes(player, 4, 30, 0);
                        ClothesComponents.SetSpecialClothes(player, 6, 25, 0);
                        ClothesComponents.SetSpecialClothes(player, 3, 49, 0);
                    }
                    Chars.Repository.LoadAccessories(player);
                    sessionData.InCpMode = true;
                    return;
                }
                Manager.SetSkin(player);
                sessionData.InCpMode = false;
            }
            catch (Exception e)
            {
                Log.Write($"OpenSpecialPoliceMenu Exception: {e.ToString()}");
            }
        }
        #endregion
    }


public static class PlayerManager
{
    private static readonly ConcurrentDictionary<int, ExtPlayer> players = new ConcurrentDictionary<int, ExtPlayer>();

    public static void AddPlayer(ExtPlayer player)
    {
        players[player.GetUUID()] = player; // Сохраняем игрока
    }

    public static ExtPlayer GetPlayerByUuid(int uuid)
    {
        players.TryGetValue(uuid, out ExtPlayer player);
        return player;
    }
}


public class DisconnectStatus
{
    public DateTime DisconnectTime { get; set; }
    public ulong CuffedByPlayerId { get; set; }
}

    public static class DisconnectStatusManager
    {
        private static readonly ConcurrentDictionary<int, DateTime> playerDisconnectStatus = new ConcurrentDictionary<int, DateTime>();
        private static readonly ConcurrentDictionary<int, (int cuffedByPlayerId, int targetPlayerId)> cuffedByPlayerIdStatus = new ConcurrentDictionary<int, (int cuffedByPlayerId, int targetPlayerId)>();

        public static void SetDisconnectStatus(int playerId, DateTime disconnectTime, int? cuffedByPlayerId, int? targetPlayerId)
        {
            playerDisconnectStatus[playerId] = disconnectTime;
            if (cuffedByPlayerId.HasValue && targetPlayerId.HasValue)
            {
                cuffedByPlayerIdStatus[playerId] = (cuffedByPlayerId.Value, targetPlayerId.Value);
            }
        }

        public static bool GetDisconnectStatus(int playerId, out DateTime disconnectTime, out (int cuffedByPlayerId, int targetPlayerId)? cuffInfo)
        {
            if (playerDisconnectStatus.TryGetValue(playerId, out disconnectTime) && cuffedByPlayerIdStatus.TryGetValue(playerId, out var value))
            {
                cuffInfo = value;
                return true;
            }

            cuffInfo = null;
            return false;
        }

        // Метод для получения содержимого cuffedByPlayerIdStatus
        public static IDictionary<int, (int cuffedByPlayerId, int targetPlayerId)> GetCuffedByPlayerIdStatus()
        {
            return new Dictionary<int, (int cuffedByPlayerId, int targetPlayerId)>(cuffedByPlayerIdStatus);
        }

        // Метод для удаления статуса отключения
        public static void RemoveDisconnectStatus(int playerId)
        {
            playerDisconnectStatus.TryRemove(playerId, out _);
            cuffedByPlayerIdStatus.TryRemove(playerId, out _);
        }

        // Метод для очистки статуса наручников
        public static void ClearCuffStatus(int targetPlayerId)
        {
            cuffedByPlayerIdStatus.TryRemove(targetPlayerId, out _);
        }

        // Метод для установки статуса наручников
        public static void SetCuffStatus(int cuffedByPlayerId, int targetPlayerId)
        {
            cuffedByPlayerIdStatus[targetPlayerId] = (cuffedByPlayerId, targetPlayerId);
        }

        public static void ClearSpecificCuffStatus(int cuffedByPlayerId, int targetPlayerId)
    {
        foreach (var entry in cuffedByPlayerIdStatus)
        {
            if (entry.Value.cuffedByPlayerId == cuffedByPlayerId && entry.Value.targetPlayerId == targetPlayerId)
            {
                cuffedByPlayerIdStatus.TryRemove(entry.Key, out _);
                break; // Exit loop once the specific entry is removed
            }
        }
    }

      public static void ClearCuffStatusByTarget(int targetPlayerId)
    {
        foreach (var entry in cuffedByPlayerIdStatus)
        {
            if (entry.Value.targetPlayerId == targetPlayerId)
            {
                cuffedByPlayerIdStatus.TryRemove(entry.Key, out _);
            }
        }
    }

        // Метод для получения информации о наручниках
        public static (int cuffedByPlayerId, int targetPlayerId)? GetCuffStatus(int targetPlayerId)
        {
            if (cuffedByPlayerIdStatus.TryGetValue(targetPlayerId, out var cuffInfo))
            {
                return cuffInfo;
            }

            return null;
        }
    }
}