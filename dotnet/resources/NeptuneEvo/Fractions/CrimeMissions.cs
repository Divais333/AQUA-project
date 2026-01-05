using System;
using System.Collections.Generic;
using GTANetworkAPI;
using Localization;
using NeptuneEvo.Handles;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using NeptuneEvo.Core;
using NeptuneEvo.Fractions.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Functions;
using NeptuneEvo.Table.Tasks.Models;
using NeptuneEvo.Table.Tasks.Player;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.VehicleData.LocalData.Models;
using Redage.SDK;
using System.Threading.Tasks;


namespace NeptuneEvo.Fractions
{
    class CarDelivery : Script
    {
        private static readonly nLog Log = new nLog("Fractions.CrimeMissions");

        private static uint[] GangsVehiclesHashes = new uint[15] {
            (uint)VehicleHash.Emperor,
            (uint)VehicleHash.Ingot,
            (uint)VehicleHash.Asterope,
            (uint)VehicleHash.Blista2,
            (uint)VehicleHash.Seminole,
            (uint)VehicleHash.Fugitive,
            (uint)VehicleHash.Tailgater,
            (uint)VehicleHash.Cog55,
            (uint)VehicleHash.Serrano,
            (uint)VehicleHash.Dominator,
            (uint)VehicleHash.Baller2,
            (uint)VehicleHash.Cavalcade2,
            (uint)VehicleHash.Dubsta2,
            (uint)VehicleHash.Schafter2,
            (uint)VehicleHash.Buffalo2 
        };

        private static Color[] GangsVehiclesColors = new Color[15] { new Color(0, 0, 0), new Color(0, 0, 0), new Color(250, 250, 250), new Color(200, 0, 0), new Color(250, 250, 250), new Color(250, 250, 250), new Color(0, 0, 200), new Color(80, 80, 80), new Color(0, 0, 0), new Color(230, 90, 0), new Color(250, 250, 250), new Color(0, 0, 250), new Color(80, 80, 80), new Color(250, 250, 250), new Color(0, 200, 0) };

        private static uint[] MafiaVehiclesHashes = new uint[3] {
            (uint) VehicleHash.Pounder,
            (uint) VehicleHash.Boxville3,
            (uint) VehicleHash.Mule 
        };

        private static uint[] BikerVehiclesHashes = new uint[3] {
            (uint) VehicleHash.Pounder,
            (uint) VehicleHash.Boxville3,
            (uint) VehicleHash.Mule 
        };

        private static Dictionary<int, DateTime> NextDelivery = new Dictionary<int, DateTime>()
        {
            { (int) Models.Fractions.FAMILY, DateTime.Now },
            { (int) Models.Fractions.BALLAS, DateTime.Now },
            { (int) Models.Fractions.VAGOS, DateTime.Now },
            { (int) Models.Fractions.MARABUNTA, DateTime.Now },
            { (int) Models.Fractions.BLOOD, DateTime.Now },
            { (int) Models.Fractions.LCN, DateTime.Now },
            { (int) Models.Fractions.RUSSIAN, DateTime.Now },
            { (int) Models.Fractions.YAKUZA, DateTime.Now },
            { (int) Models.Fractions.ARMENIAN, DateTime.Now },
            { (int) Models.Fractions.THELOST, DateTime.Now },
        };

        private static Vector3 GangStartDelivery = new Vector3(480.9385, -1302.576, 28.12353);

        public static Vector3[] GangSpawnAutos = new Vector3[16]
        {
            new Vector3(814.4807, -747.8201, 26.8163),
            new Vector3(711.6686, -895.5933, 23.6463),
            new Vector3(731.1492, -1291.567, 26.3728),
            new Vector3(-451.0398, -1691.584, 19.04522),
            new Vector3(-559.7632, -1802.013, 22.71108),
            new Vector3(-702.673, -1138.601, 10.7008),
            new Vector3(331.2978, -996.9423, 29.30805),
            new Vector3(295.5413, -1203.21, 29.24488),
            new Vector3(198.8274, -1244.367, 29.34067),
            new Vector3(-478.4023, -757.7425, 35.46944),
            new Vector3(-313.0926, -771.1686, 34.05299),
            new Vector3(-151.8391, -1030.047, 27.3617),
            new Vector3(1000.476, -1532.942, 29.95521),
            new Vector3(969.8792, -1647.465, 29.93223),
            new Vector3(987.3099, -1832.049, 31.16065),
            new Vector3(1265.665, -2563.195, 42.91005),
        };

        public static Vector3[] SpawnAutosVzh = new Vector3[5]
        {
            new Vector3(2738.181, 1642.2802, 24.803595),
            new Vector3(2666.599, 1672.3317, 24.717716),
            new Vector3(2675.0366, 1456.5896, 24.730764),
            new Vector3(2808.3887, 1478.6533, 24.785017),
            new Vector3(2725.7124, 1457.981, 24.731665),
        };


        public static Vector3[] GangSpawnAutosRot = new Vector3[16]
        {
            new Vector3(-0.1028762, -6.507742E-05, 185.9321),
            new Vector3(-0.03887018, 4.864606, 267.9159),
            new Vector3(0.001559988, 0.06757163, 88.61029),
            new Vector3(-0.4639261, 0.1743369, 164.3215),
            new Vector3(0.1674757, -0.3905835, 331.478),
            new Vector3(0.03815498, 0.0097493, 43.03497),
            new Vector3(-2.474918, 0.1015807, 181.4881),
            new Vector3(0.6146746, 1.624031, 177.8676),
            new Vector3(0.197663, 0.6434172, 85.07928),
            new Vector3(0.02163176, 0.1697985, 88.46164),
            new Vector3(-0.1381722, 0.07952184, 160.3685),
            new Vector3(-0.01273972, 0.0547189, 165.6741),
            new Vector3(0.002720123, -6.338181, 86.91882),
            new Vector3(-5.582367, -0.02341981, 179.5117),
            new Vector3(-0.353688, -1.634855, 354.2626),
            new Vector3(1.573582, 3.525663, 284.0478),
        };

        public static Dictionary<int, Vector3> MafiaStartDelivery = new Dictionary<int, Vector3>()
        {
            { (int) Models.Fractions.LCN, new Vector3(1463.797, 1128.923, 114.3969) },
            { (int) Models.Fractions.RUSSIAN, new Vector3(-128.5574, 994.9902, 235.8243) },
            // { (int) Models.Fractions.YAKUZA, new Vector3(-1454.1617, -56.422596, 52.7) },
            { (int) Models.Fractions.YAKUZA, new Vector3(-1062.0275, 301.28552, 65.354485) },// -1062.0275, 301.28552, 65.354485 // -1450.6471, -54.422596, 52.55
            { (int) Models.Fractions.ARMENIAN, new Vector3(-1795.539, 399.2474, 112.8691) },
        };
        private static Dictionary<int, Vector3> MafiaStartDeliveryRot = new Dictionary<int, Vector3>()
        {
            { (int) Models.Fractions.LCN, new Vector3(1.19556, 0.2941337, 91.12183) },
            { (int) Models.Fractions.RUSSIAN, new Vector3(-0.02024388, 0.4382547, 198.8489) },
            { (int) Models.Fractions.YAKUZA, new Vector3(0.0, 0.0, 177.61) },
            { (int) Models.Fractions.ARMENIAN, new Vector3(-0.3686997, -0.2600957, 286.0435) },
        };

        //public static Dictionary<int, Vector3> BikerStartDelivery = new Dictionary<int, Vector3>()
        //{
        //    { (int) Models.Fractions.THELOST, new Vector3(980.2203, -118.9507, 74.07727) },
        //};
        //private static Dictionary<int, Vector3> BikerStartDeliveryRot = new Dictionary<int, Vector3>()
        //{
        //    { (int) Models.Fractions.THELOST, new Vector3(-1.311226, -2.088267, 148.5165) },
        //};

        public static Vector3[] GangEndDelivery = new Vector3[7]
        {
            new Vector3(434.46304, 6464.778, 28.536808),
            new Vector3(1684.5238, 6438.444, 32.063187),
            new Vector3(2984.8882, 3499.2812, 71.16567),
            new Vector3(2926.8525, 4636.716, 48.328415),
            new Vector3(1979.0564, 5172.4346, 47.422024),
            new Vector3(2194.6252, 5598.1943, 53.51276),
            new Vector3(2523.9756, 4985.881, 44.45535),
        };

        //         public static Vector3[] GangEndDelivery = new Vector3[7]
        // {
        //     new Vector3(434.46304, 6464.778, 28.536808),
        //     new Vector3(1684.5238, 6438.444, 32.063187),
        //     new Vector3(2984.8882, 3499.2812, 71.16567),
        //     new Vector3(2926.8525, 4636.716, 48.328415),
        //     new Vector3(1979.0564, 5172.4346, 47.422024),
        //     new Vector3(2194.6252, 5598.1943, 53.51276),
        //     new Vector3(2523.9756, 4985.881, 44.45535),
        // };


        public static Vector3[] MafiaEndDelivery = new Vector3[12]
        {
            new Vector3(-1834.286, 4692.507, 0.6031599),
            new Vector3(-2658.842, 2533.021, 1.898514),
            new Vector3(3304.526, 5401.26, 13.62714),
            new Vector3(2834.238, -724.9515, 0.6343195),
            new Vector3(1413.24, 3647.831, 33.24832),
            new Vector3(-1132.995, 2697.909, 18.37682),
            new Vector3(828.0319, -3206.071, 4.78082),
            new Vector3(-337.131, -2462.448, 4.880634),
            new Vector3(1642.278, 4837.864, 40.90576),
            new Vector3(616.3151, 2799.022, 40.80243),
            new Vector3(-1237.381, -1403.953, 3.844509),
            new Vector3(1378.693, -2077.05, 50.87856),
        };
        private static Vector3 PoliceEndDelivery = new Vector3(479.2215, -1024.153, 26.91038);

        [ServerEvent(Event.ResourceStart)]
        public void Event_ResourceStart()
        {
            try
            {

                CustomColShape.CreateCylinderColShape(GangStartDelivery, 2, 3, NAPI.GlobalDimension, ColShapeEnums.CrimeGang);

                NAPI.TextLabel.CreateTextLabel("~w~Carter Scott", GangStartDelivery + new Vector3(0, 0, 2.5), 5f, 0.4f, 0, new Color(255, 255, 255), true, NAPI.GlobalDimension);

                #region MafiaStartDelivery
                int i = 0;
                foreach (KeyValuePair<int, Vector3> pos in MafiaStartDelivery)
                {
                    CustomColShape.CreateCylinderColShape(pos.Value, 3, 3, NAPI.GlobalDimension, ColShapeEnums.CrimeMafia, pos.Key);
                    NAPI.Marker.CreateMarker(1, pos.Value - new Vector3(0, 0, 2.7), new Vector3(), new Vector3(), 3, new Color(255, 0, 0, 220), false, NAPI.GlobalDimension);
                    NAPI.TextLabel.CreateTextLabel("~w~Взять миссию по доставке", pos.Value, 5f, 0.4f, 0, new Color(255, 255, 255));
                }
                #endregion

                #region BikerStartDelivery
                //i = 0;
                //foreach (KeyValuePair<int, Vector3> pos in BikerStartDelivery)
                //{
                //    CustomColShape.CreateCylinderColShape(pos.Value, 3, 3, NAPI.GlobalDimension, ColShapeEnums.CrimeBiker, pos.Key);
                //
                //    NAPI.Marker.CreateMarker(1, pos.Value - new Vector3(0, 0, 2.7), new Vector3(), new Vector3(), 3, new Color(255, 0, 0, 220), false, NAPI.GlobalDimension);
                //    NAPI.TextLabel.CreateTextLabel("~w~Взять миссию по доставке", pos.Value, 5f, 0.4f, 0, new Color(255, 255, 255));
                //}
                #endregion

                #region PoliceDropDelivery
                CustomColShape.CreateCylinderColShape(PoliceEndDelivery, 3, 4, NAPI.GlobalDimension, ColShapeEnums.PoliceDropDelivery);
                NAPI.Marker.CreateMarker(1, PoliceEndDelivery - new Vector3(0, 0, 2.5), new Vector3(), new Vector3(), 3, new Color(255, 0, 0, 220), false, NAPI.GlobalDimension);
                #endregion

                #region GangsDropDelivery
                i = 0;
                foreach (Vector3 pos in GangEndDelivery)
                {
                    CustomColShape.CreateCylinderColShape(pos, 5, 3, NAPI.GlobalDimension, ColShapeEnums.GangEndDelivery, i);
     
                    NAPI.Marker.CreateMarker(1, pos - new Vector3(0, 0, 3.5), new Vector3(), new Vector3(), 4, new Color(255, 0, 0, 220), false, NAPI.GlobalDimension);
                    i++;
                }
                #endregion

                #region MafiaDropDelivery
                i = 0;
                foreach (Vector3 pos in MafiaEndDelivery)
                {
                    CustomColShape.CreateCylinderColShape(pos, 5, 3, NAPI.GlobalDimension, ColShapeEnums.MafiaEndDelivery, i);

                    NAPI.Marker.CreateMarker(1, pos - new Vector3(0, 0, 3.5), new Vector3(), new Vector3(), 4, new Color(255, 0, 0, 220), false, NAPI.GlobalDimension);
                    i++;
                }
                #endregion
            }
            catch (Exception e)
            {
                Log.Write($"Event_ResourceStart Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.PoliceDropDelivery, In: true)]
        public static void InPoliceDropDelivery(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                else if (!player.IsInVehicle) return;
                var vehicleDelivery = (ExtVehicle) player.Vehicle;
                var vehicleLocalData = vehicleDelivery.GetVehicleLocalData();
                if (vehicleLocalData != null)
                {
                    if (vehicleLocalData.Access != VehicleAccess.DeliveryGang && vehicleLocalData.Access != VehicleAccess.DeliveryMafia && vehicleLocalData.Access != VehicleAccess.DeliveryBike) return;
                    ExtPlayer target = vehicleLocalData.DeliveryData.WhosVeh;
                    var targetSessionData = target.GetSessionData();
                    if (targetSessionData == null) return;
                    VehicleStreaming.DeleteVehicle(vehicleDelivery);
                    targetSessionData.DeliveryData.Vehicle = null;
                    MoneySystem.Wallet.Change(player, 25);
                    GameLog.Money($"server", $"player({characterData.UUID})", 25, $"arrestCar");
                    Trigger.ClientEvent(player, "remove.blip.delivery");

                    foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                    {
                    var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                    if (foreachMemberFractionData == null) 
                    continue;

                    if (foreachMemberFractionData.Id == (int)NeptuneEvo.Fractions.Models.Fractions.POLICE || foreachMemberFractionData.Id ==  (int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF || foreachMemberFractionData.Id ==  (int)NeptuneEvo.Fractions.Models.Fractions.FIB)
                    {
                        Trigger.ClientEvent(foreachPlayer, "remove.blip.delivery");
                    }
                    }

                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы арестовали машину", 3000);
                    UpdateData.Aquacoins(player, +20, $"Угонка");
                    Players.Phone.Messages.Repository.AddSystemMessage(player, (int)NeptuneEvo.Players.Phone.Messages.Models.DefaultNumber.Polic, LangFunc.GetText("Вижу ты доставил угнанное авто в полицейский участок, в скором времени тебе прейдет на счет 20 Aquacoins!"), DateTime.Now);
                    Players.Phone.Messages.Repository.AddSystemMessage(player, (int)NeptuneEvo.Players.Phone.Messages.Models.DefaultNumber.Bank, LangFunc.GetText("Вам былы начисленны AC: 20"), DateTime.Now);
                }
            }
            catch (Exception e)
            {
                Log.Write($"InPoliceDropDelivery Exception: {e.ToString()}");
            }
        }


        [Interaction(ColShapeEnums.GangEndDelivery, In: true)]
        public static void InGangEndDelivery(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;
                var fractionData = player.GetFractionData();
                if (fractionData == null)
                    return;
                if (!player.IsInVehicle) return;

                
                var vehicleDelivery = (ExtVehicle) player.Vehicle;
                var vehicleLocalData = vehicleDelivery.GetVehicleLocalData();
                if (vehicleLocalData != null)
                {
                    if (vehicleLocalData.Access != VehicleAccess.DeliveryGang) return;
                    if (vehicleLocalData.DeliveryData.End != index) return;
                    if (DateTime.Now < vehicleLocalData.DeliveryData.DataEnd)
                    {
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Попробуйте чуть позже", 3000);
                        return;
                    }
                    VehicleStreaming.DeleteVehicle(vehicleDelivery);
                    sessionData.DeliveryData.Point = -1;
                    sessionData.DeliveryData.Vehicle = null;
                    int halfof = Convert.ToInt32(Main.GangCarDelivery / 2);
                    MoneySystem.Wallet.Change(player, halfof);
                    fractionData.Money += halfof;
                    GameLog.Money($"server", $"frac({fractionData.Id})", halfof, "dropCar");
                    GameLog.Money($"server", $"player({player})", +25, "GangDelivery");
                    Players.Phone.Messages.Repository.AddSystemMessage(player, (int)NeptuneEvo.Players.Phone.Messages.Models.DefaultNumber.Informer, LangFunc.GetText("Вижу ты доставил авто, в скором времени тебе прейдет на счет 30 Aquacoins!"), DateTime.Now);
                    Players.Phone.Messages.Repository.AddSystemMessage(player, (int)NeptuneEvo.Players.Phone.Messages.Models.DefaultNumber.Bank, LangFunc.GetText("Вам былы начисленны AC: 30"), DateTime.Now);

                    UpdateData.Aquacoins(player, +30, $"Угонка");
                    Trigger.SendChatMessage(player, "Сдача машины: !{#00FF00}" + halfof + "$ ~w~были отправлены в общак банды и еще столько же тебе в карман. (" + $"{DateTime.Now.ToShortDateString()} {DateTime.Now.ToShortTimeString()}" + ")");
                    player.AddTableScore(TableTaskId.Item27);
                }
            }
            catch (Exception e)
            {
                Log.Write($"InGangEndDelivery Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.MafiaEndDelivery, In: true)]
        public static void InMafiaEndDelivery(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;
                var fractionData = player.GetFractionData();
                if (fractionData == null)
                    return;
                
                if (!player.IsInVehicle) return;
                var vehicleDelivery = (ExtVehicle) player.Vehicle;
                var vehicleLocalData = vehicleDelivery.GetVehicleLocalData();
                if (vehicleLocalData != null)
                {
                    if (vehicleLocalData.Access != VehicleAccess.DeliveryMafia && vehicleLocalData.Access != VehicleAccess.DeliveryBike) return;
                    if (vehicleLocalData.DeliveryData.End != index) return;
                    if (DateTime.Now < vehicleLocalData.DeliveryData.DataEnd)
                    {
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Попробуйте чуть позже", 3000);
                        return;
                    }
                    VehicleStreaming.DeleteVehicle(vehicleDelivery);
                    sessionData.DeliveryData.Point = -1;
                    sessionData.DeliveryData.Vehicle = null;
                    int halfof = Convert.ToInt32(Main.MafiaCarDelivery / 2);
                    MoneySystem.Wallet.Change(player, halfof);
                    fractionData.Money += halfof;
                    GameLog.Money($"server", $"frac({fractionData.Id})", halfof, "dropCar");
                    Trigger.SendChatMessage(player, "Сдача фургона: !{#00FF00}" + halfof + "$ ~w~были отправлены в общак группировки и еще столько же тебе в карман. (" + $"{DateTime.Now.ToShortDateString()} {DateTime.Now.ToShortTimeString()})");
                    player.AddTableScore(TableTaskId.Item27);
                }
            }
            catch (Exception e)
            {
                Log.Write($"AddNewItemWarehouse Exception: {e.ToString()}");
            }
        }


        [ServerEvent(Event.PlayerEnterVehicle)]
public void Event_PlayerEnterVehicle(ExtPlayer player, ExtVehicle vehicle, sbyte seat)
{
    try
    {
        var sessionData = player.GetSessionData();
        if (sessionData == null) return;
        var characterData = player.GetCharacterData();
        if (characterData == null) return;
        var vehicleLocalData = vehicle.GetVehicleLocalData();
        if (vehicleLocalData != null)
        {
            var fracId = player.GetFractionId();
            switch (vehicleLocalData.Access)
            {
                case VehicleAccess.DeliveryGang:
                    if (Configs.IsFractionPolic(fracId))
                    {
                        Trigger.ClientEvent(player, "createWaypoint", PoliceEndDelivery.X, PoliceEndDelivery.Y);
                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Отвезите машину в полицейский участок", 3000);

                        var deliveryData = vehicleLocalData.DeliveryData;
                        var hijacker = deliveryData.WhosVeh;
                        if (hijacker != null)
                        {
                            Trigger.ClientEvent(hijacker, "client.delivery.gangzone.remove");
                        }

                        foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                        {
                            var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                            if (foreachMemberFractionData == null) 
                                continue;

                            if (foreachMemberFractionData.Id == (int)NeptuneEvo.Fractions.Models.Fractions.POLICE || foreachMemberFractionData.Id ==  (int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF || foreachMemberFractionData.Id ==  (int)NeptuneEvo.Fractions.Models.Fractions.FIB)
                            {
                                UpdateVehicleBlipAsync(foreachPlayer, vehicle);

                                if (vehicle.GetVehicleLocalData().Access == VehicleAccess.DeliveryGang)
                                {
                                    vehicle.SetSharedData("isTicket", true);
                                    sessionData.IsTicketRender = true;
                                    Trigger.ClientEvent(foreachPlayer, "client.ticket.addRender");
                                }
                            }
                        }
                    }
                    else if (fracId != vehicleLocalData.DeliveryData.Fraction)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoDostup), 3000);
                        VehicleManager.WarpPlayerOutOfVehicle(player);
                    }
                    else
                    {
                        int end = vehicleLocalData.DeliveryData.End;
                        vehicleLocalData.DeliveryData.JStage = true;
                        Trigger.ClientEvent(player, "createWaypoint", GangEndDelivery[end].X, GangEndDelivery[end].Y);
                        sessionData.DeliveryData.Point = end;
                        Trigger.SendChatMessage(player, "Если вдруг Вы сбили точку доставки, то напишите в чат /mypoint");
                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Доставьте машину в точку, отмеченную на карте", 3000);

                        foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                        {
                            var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                            if (foreachMemberFractionData == null) 
                                continue;

                            if (foreachMemberFractionData.Id == (int)NeptuneEvo.Fractions.Models.Fractions.POLICE || foreachMemberFractionData.Id ==  (int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF || foreachMemberFractionData.Id ==  (int)NeptuneEvo.Fractions.Models.Fractions.FIB)
                            {
                                UpdateVehicleBlipAsync(foreachPlayer, vehicle);

                                if (vehicle.GetVehicleLocalData().Access == VehicleAccess.DeliveryGang)
                                {
                                    vehicle.SetSharedData("isTicket", true);
                                    sessionData.IsTicketRender = true;
                                    Trigger.ClientEvent(foreachPlayer, "client.ticket.addRender");
                                }
                            }
                        }
                        Trigger.ClientEvent(player, "client.delivery.gangzone.remove");
                        }
                            return;
                                case VehicleAccess.DeliveryMafia:
                                case VehicleAccess.Vzh:
                                var fracIdvzh = player.GetFractionId();
                                if (!Configs.IsFractionVzh(fracIdvzh)) return; // Exit if not in a relevant fraction
                                if (!Stocks.matsCoords.ContainsKey(fracIdvzh))
                                {
                                  //  Log.Write($"Fraction ID {fracIdvzh} does not have a defined storage location.");
                                    return;
                                }
                                
                                var storageLocation = Stocks.matsCoords[fracIdvzh];
                                
                                // Create waypoint for the storage location
                                Trigger.ClientEvent(player, "createWaypoint", storageLocation.X, storageLocation.Y);
                                
                                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Доставьте это авто на склад фракции", 3000);
                                break;
                                case VehicleAccess.DeliveryBike:
                                    if (Configs.IsFractionPolic(fracId))
                                    {
                                        Trigger.ClientEvent(player, "createWaypoint", PoliceEndDelivery.X, PoliceEndDelivery.Y);
                                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Отвезите машину в полицейский участок", 3000);
                                    }
                                    else if (fracId != vehicleLocalData.DeliveryData.Fraction)
                                    {
                                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoDostup), 3000);
                                        VehicleManager.WarpPlayerOutOfVehicle(player);
                                    }
                                    else
                                    {
                                        int end = vehicleLocalData.DeliveryData.End;
                                        vehicleLocalData.DeliveryData.JStage = true;
                                        Trigger.ClientEvent(player, "createWaypoint", MafiaEndDelivery[end].X, MafiaEndDelivery[end].Y);
                                        sessionData.DeliveryData.Point = end;
                                        Trigger.SendChatMessage(player, "Если вдруг Вы сбили точку доставки, то напишите в чат /mypoint");
                                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Доставьте машину в точку, отмеченную на карте", 3000);
                                    }
                                    return;
                                default:
                                    // Not supposed to end up here. 
                                    break;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Write($"Event_PlayerEnterVehicle Exception: {e.ToString()}");
                    }
                }

        // [ServerEvent(Event.PlayerEnterVehicle)]
        // public void Event_PlayerEnterVehicleVzh(ExtPlayer player, ExtVehicle vehicle)
        // {
        //     try
        //     {
        //         var sessionData = player.GetSessionData();
        //         if (sessionData == null) return;
                
        //         var characterData = player.GetCharacterData();
        //         if (characterData == null) return;
                
        //         var vehicleLocalData = vehicle.GetVehicleLocalData();
        //         if (vehicleLocalData == null) return;
                
        //         var fracId = player.GetFractionId();
        //         //if (!Configs.IsFractionVzh(fracId)) return; // Exit if not in a relevant fraction
                
        //         // switch (vehicleLocalData.Access)
        //         // {
                //     case VehicleAccess.Vzh:
                //         if (!Stocks.matsCoords.ContainsKey(fracId))
                //         {
                //             Log.Write($"Fraction ID {fracId} does not have a defined storage location.");
                //             return;
                //         }
                        
                //         var storageLocation = Stocks.matsCoords[fracId];
                        
                //         // Create waypoint for the storage location
                //         Trigger.ClientEvent(player, "createWaypoint", storageLocation.X, storageLocation.Y);
                        
                //         Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Доставьте это авто на склад фракции", 3000);
                //         break;
                    
        //         //     // Add other cases for different vehicle accesses if needed
                    
        //         //     default:
        //         //         break;
        //         // }
        //     }
        //     catch (Exception e)
        //     {
        //         Log.Write($"Event_PlayerEnterVehicleVzh Exception: {e}");
        //     }
        // }
  
                
        public static void Event_PlayerDisconnected(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                if (!player.IsCharacterData()) return;
                var vehicleDelivery = sessionData.DeliveryData.Vehicle;
                if (vehicleDelivery != null)
                {
                    VehicleStreaming.DeleteVehicle(vehicleDelivery);
                    sessionData.DeliveryData.Vehicle = null;
                }
            }
            catch (Exception e)
            {
                Log.Write($"Event_PlayerDisconnected Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.CrimeGang)]
        public static void OnCrimeGang(ExtPlayer player)
        {
            try
            {
                var fracId = player.GetFractionId();
                if (Manager.FractionTypes[fracId] != FractionsType.Gangs) return;
                Manager.OpenFractionSM(player, "gang");
                return;
            }
            catch (Exception e)
            {
                Log.Write($"OnCrimeGang Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.CrimeMafia)]
        public static void OnCrimeMafia(ExtPlayer player, int id)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                
                if (player.IsInVehicle) return;
                var fracId = player.GetFractionId();
                if (fracId != id) return;
                sessionData.OnMafiaID = id;
                Manager.OpenFractionSM(player, "mafia");
                return;
            }
            catch (Exception e)
            {
                Log.Write($"OnCrimeMafia Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.CrimeBiker)]
        public static void OnCrimeBiker(ExtPlayer player, int id)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                if (player.IsInVehicle) return;
                var fracId = player.GetFractionId();
                if (fracId != id) return;
                sessionData.OnBikerID = id;
                Manager.OpenFractionSM(player, "biker");
                return;
            }
            catch (Exception e)
            {
                Log.Write($"OnCrimeBiker Exception: {e.ToString()}");
            }
        }

        private static int LastGangSpawn = 0;

        // [Command("eventgangmi123213")]
        // public static void Event_gangMission(ExtPlayer player)
        //  {
        //     try
        //     {
        //         var sessionData = player.GetSessionData();
        //         if (sessionData == null) return;
                

        //         Trigger.ClientEvent(player, "client.delivery.gangzone.remove");
        //         Trigger.ClientEvent(player, "remove.blip.delivery");
        //     }
        //     catch (Exception e)
        //     {
        //         Log.Write($"Event_gangMission Exception: {e.ToString()}");
        //     }
        // }
        
       // [Command("eventgangmis")]
        public static void Event_gangMission(ExtPlayer player, int id)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                //if (player.IsInVehicle || player.Position.DistanceTo(GangStartDelivery) > 5) return;
                int fracId = player.GetFractionId();

                // Проверяем, существует ли ключ fracId в словаре NextDelivery
                if (!NextDelivery.ContainsKey(fracId))
                {
                    NextDelivery[fracId] = DateTime.MinValue; // Инициализируем ключ со значением DateTime.MinValue
                }

                switch (id)
                {
                    case 0:
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Недоступно на данный момент", 3000);
                        return;
                    case 1:
                         if (DateTime.Now < NextDelivery[fracId])
                        {
                             Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Попробуйте позже", 3000);
                             return;
                        }
                         if (sessionData.DeliveryData.Vehicle != null)
                        {
                             Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны сначала доставить предыдущую машину", 3000);
                             return;
                        }

                                var characterData = player.GetCharacterData();
                                if (characterData == null) return;

                    if (characterData.AdminLVL >= 1 && characterData.AdminLVL <= 126)
                    {
                        Trigger.SendToAdmins(3, $"{NeptuneEvo.Chars.Models.ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой безопасности за использование функций для игроков являясь администратором");
                        Character.BindConfig.Repository.DeleteAdmin(player);
                        return;
                    }

                        
                        CreateAndTrackDeliveryVehicle(player, sessionData);
                        return;
                    default:
                        // Not supposed to end up here.
                        break;
                }
            }
            catch (Exception e)
            {
                Log.Write($"Event_gangMission Exception: {e.ToString()}");
            }
        }

    private static ExtVehicle CreateAndTrackDeliveryVehicle(ExtPlayer player, SessionData sessionData)
    {
        Random rnd = new Random();
        int fracId = player.GetFractionId();


        // Заранее определенные цвета
        Color[] predefinedColors = new Color[]
        {
            new Color(255, 255, 0),   // Желтый
            new Color(0, 255, 0),     // Зеленый
            new Color(0, 0, 255),     // Синий
            // Добавьте другие цвета по необходимости
        };

        // Генерируем случайную модель машины
        var vehicleNum = rnd.Next(0, GangsVehiclesHashes.Length);
        var vehicleModelHash = GangsVehiclesHashes[vehicleNum];

        // Получаем имя модели машины по хешу
        var vehicleModelName = NAPI.Vehicle.GetVehicleDisplayName((VehicleHash)vehicleModelHash);

        string vehicleNumberPlate = "XXXXXX";

        // Получаем случайную позицию спавна
        Vector3 spawnPosition = GetRandomSpawnPosition(rnd);

        // Создание транспортного средства с использованием CreateVehicle
        var vehicle = (ExtVehicle)VehicleStreaming.CreateVehicle(
            vehicleModelHash,
            new Vector3(spawnPosition.X, spawnPosition.Y, spawnPosition.Z),
            0, // Угол поворота по умолчанию (можно настроить)
            0, // Время появления (можно настроить)
            0, // Время ухода (можно настроить)
            vehicleNumberPlate,
            alpha: 255,
            locked: true,
            engine: false,
            dimension: 0,
            petrol: 100,
            acc: VehicleAccess.DeliveryGang
        );

        if (vehicle == null || !vehicle.Exists)
        {
            Log.Write("Failed to create vehicle for delivery.");
            return null;
        }

        sessionData.DeliveryData.Vehicle = vehicle;

        // Выбираем случайный цвет из заранее определенных
        var chosenColor = predefinedColors[rnd.Next(0, predefinedColors.Length)];

        // Устанавливаем кастомные цвета для машины
        vehicle.CustomPrimaryColor = chosenColor;
        vehicle.CustomSecondaryColor = chosenColor; // Можно установить одинаковый цвет для вторичного цвета

        var gangZonePosition = new
        {
            x = vehicle.Position.X,
            y = vehicle.Position.Y,
            z = vehicle.Position.Z
        };

        Trigger.ClientEvent(player, "client.delivery.gangzone.create", gangZonePosition, 145, 1);
        Trigger.ClientEvent(player, "createWaypoint", spawnPosition.X, spawnPosition.Y);

        // Добавляем дополнительные данные для доставки
        var vehicleLocalData = vehicle.GetVehicleLocalData();
        var data = vehicleLocalData.DeliveryData;
        data.End = rnd.Next(0, 7); // Пример: генерация случайного числа
        data.Fraction = fracId;
        data.DataEnd = DateTime.Now.AddSeconds(vehicle.Position.DistanceTo(GangEndDelivery[data.End]) / 100 * 2);
        data.JStage = false;
        data.WhosVeh = player; // Сохраняем игрока-угонщика

        sessionData.DeliveryData.Vehicle = vehicle;
        NextDelivery[fracId] = DateTime.Now.AddMinutes(5);

        // Получаем цвет машины в формате Hex
        var vehicleColor = ColorToHex(chosenColor);

        // Получаем название цвета
        var vehicleColorName = GetColorNameFromHex(vehicleColor);

        // Формируем сообщение
        var vehicleInfoMessage = $"модель машины: {vehicleModelName}, цвет: {vehicleColorName}, номерные знаки: {vehicle.NumberPlate}";

        string additionalText = "Привет, вот некая информация которая тебе поможет для угона авто, для того что бы взломать авто вам понадобится Отмычка для замков. Найти транспортное средство можно по синему кругу на карте. Информация о транспортном средстве: ";
        string finalMessage = additionalText + vehicleInfoMessage;
        NeptuneEvo.Players.Phone.Messages.Repository.AddSystemMessage(player, (int)NeptuneEvo.Players.Phone.Messages.Models.DefaultNumber.Informer, LangFunc.GetText(finalMessage), DateTime.Now);

        return vehicle;
    }


       // [Command("createvzhzar")]
public static ExtVehicle CreateVzrCar(ExtPlayer player)
{
    Random rnd = new Random();

    // Заранее определенные цвета
    Color[] predefinedColors = new Color[]
    {
        new Color(0, 0, 0),         // Черный (#000000) - Военный Хамер
        new Color(255, 255, 255),   // Белый (#FFFFFF) - Химический Хамер
        new Color(255, 0, 0),       // Красный (#FF0000) - Медицинский Хамер Хамер
        new Color(0, 0, 255),       // Синий (#0000FF) - Государственный Хамер
    };

    // Указываем конкретную модель машины
    VehicleHash vehicleModelHash = VehicleHash.Patriot; // Используйте VehicleHash для модели Patriot

    // Получаем имя модели машины по хешу
    var vehicleModelName = NAPI.Vehicle.GetVehicleDisplayName(vehicleModelHash);

    string vehicleNumberPlate = "VZH" + rnd.Next(1000, 9999); // Генерация уникального номера

    // Получаем случайную позицию спавна
    Vector3 spawnPosition = GetRandomSpawnPositionVzh(rnd);

    // Создание транспортного средства с использованием CreateVehicle
    var vehicle = (ExtVehicle)VehicleStreaming.CreateVehicle(
        (uint)vehicleModelHash, // Преобразуем VehicleHash в uint здесь
        new Vector3(spawnPosition.X, spawnPosition.Y, spawnPosition.Z),
        0, // Угол поворота по умолчанию (можно настроить)
        0, // Время появления (можно настроить)
        0, // Время ухода (можно настроить)
        vehicleNumberPlate,
        alpha: 255,
        locked: true,
        engine: false,
        dimension: 0,
        petrol: 100,
        acc: VehicleAccess.Vzh
    );

    if (vehicle == null || !vehicle.Exists)
    {
        Log.Write("Failed to create vehicle for delivery.");
        return null;
    }

    // Выбираем случайный цвет из заранее определенных
    var chosenColor = predefinedColors[rnd.Next(0, predefinedColors.Length)];

    // Устанавливаем кастомные цвета для машины
    vehicle.CustomPrimaryColor = chosenColor;
    vehicle.CustomSecondaryColor = chosenColor; // Можно установить одинаковый цвет для вторичного цвета

    // Получаем цвет машины в формате Hex
    var vehicleColor = ColorToHex(chosenColor);

    // Получаем название Хамера по цвету
    var vehicleColorName = GetColorNameFromHexVzh(vehicleColor);

    // Формируем сообщение с информацией о машине
    var vehicleInfoMessage = $"Тип Хамера: {vehicleColorName}, Номерные знаки: {vehicle.NumberPlate}, был заспавнен на одном из случайных мест спавна";
    
    foreach (ExtPlayer foreachPlayer in NeptuneEvo.Character.Repository.GetPlayers())
            {
                var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                if (foreachMemberFractionData == null) 
                    continue;

                var fracId = foreachPlayer.GetFractionId(); // Используем foreachPlayer вместо player
                if (Configs.IsFractionVzh(fracId))
                {
                    NAPI.Chat.SendChatMessageToAll("!{#FFD900}" + $"[ВЗХ] {vehicleInfoMessage} ");
                    break; // Выходим из цикла после отправки сообщения
                }
            }

   // NeptuneEvo.Players.Phone.Messages.Repository.AddSystemMessage(player, (int)NeptuneEvo.Players.Phone.Messages.Models.DefaultNumber.Informer, LangFunc.GetText(vehicleInfoMessage), DateTime.Now);
    var rand = new Random();
    // Проверяем существование машины перед добавлением предметов
    if (vehicle.Exists)
    {
        // Добавляем предметы в багажник созданной машины в зависимости от типа Хамера
        switch (vehicleColorName)
        {
            case "Военный Хамер":
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.Material, 30000);
                if (rand.Next(1, 101) <= 20) // Генерируем число от 1 до 100, и если оно меньше или равно 20, то выполняем действие
                {
                    Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.CombatMG, 1);  
                }
                if (rand.Next(0, 100) >= 50)
                    Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.RevolverMk2, 1);      
                if (rand.Next(1, 101) <= 20) // Генерируем число от 1 до 100, и если оно меньше или равно 20, то выполняем действие
                {
                    Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.HeavySniper, 1);      
                }
                break;
            case "Химический Хамер":
            Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.Material, 5000);
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.Spank, 10);
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.Spank, 10);
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.Spank, 10);
                break;
            case "Медицинский Хамер":
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.Analgetic, 20);
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.Ibyprofen, 50);
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.HealthKit, 10);
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.HealthKit, 10);
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.HealthKit, 10);

                if (rand.Next(0, 100) >= 15)
                    Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.Defibrillator, 1);    
                break;
            case "Государственный Хамер":
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.Material, 15000);
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.AssaultRifleMk2, 1);
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.CarbineRifleMk2, 1);
                if (rand.Next(0, 100) >= 50)
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.HeavyShotgun, 1);
                Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", NeptuneEvo.Chars.Models.ItemId.SniperRifle, 1);
                break;
            default:
                break;
        }
    }

    return vehicle;
}





// Функция для конвертации Color в Hex-строку
public static string ColorToHex(GTANetworkAPI.Color color)
{
    return $"#{color.Red:X2}{color.Green:X2}{color.Blue:X2}";
}

public static string GetColorNameFromHexVzh(string hexColor)
{
    string colorName = "Неизвестный цвет";

    switch (hexColor.ToUpper())
    {
        case "#000000": 
            colorName = "Военный Хамер";
            break;
        case "#FFFFFF":
            colorName = "Химический Хамер";
            break;
        case "#FF0000":
            colorName = "Медицинский Хамер";
            break;
        case "#0000FF":
            colorName = "Государственный Хамер";
            break;
        // Добавьте другие цвета по необходимости
        default:
            break;
    }

    return colorName;
}

public static string GetColorNameFromHex(string hexColor)
{
    string colorName = "Неизвестный цвет";

    switch (hexColor.ToUpper())
    {
        case "#000000": 
            colorName = "Черный";
            break;
        case "#FFFFFF":
            colorName = "Белый";
            break;
        case "#FF0000":
            colorName = "Красный";
            break;
        case "#00FF00":
            colorName = "Зеленый";
            break;
        case "#0000FF":
            colorName = "Синий";
            break;
        case "#FFFF00":
            colorName = "Желтый";
            break;
        case "#FF00FF":
            colorName = "Фиолетовый";
            break;
        case "#00FFFF":
            colorName = "Голубой";
            break;
        case "#800000":
            colorName = "Темно-красный";
            break;
        case "#808080":
            colorName = "Серый";
            break;
        // Добавьте другие цвета по необходимости
        default:
            break;
    }

    return colorName;
}

        static List<int> usedSpawnIndexes = new List<int>();

        // Функция для получения случайной позиции спавна из массива GangSpawnAutos
        private static Vector3 GetRandomSpawnPosition(Random rnd)
        {
            // Проверяем, что массив GangSpawnAutos существует и не пустой
            if (GangSpawnAutos == null || GangSpawnAutos.Length == 0)
            {
                throw new Exception("GangSpawnAutos array is not initialized or empty.");
            }

            int randomIndex = rnd.Next(0, GangSpawnAutos.Length);

            // Проверяем, что случайный индекс не совпадает с последним использованным
            while (usedSpawnIndexes.Contains(randomIndex))
            {
                randomIndex = rnd.Next(0, GangSpawnAutos.Length);
            }

            // Добавляем использованный индекс в список
            usedSpawnIndexes.Add(randomIndex);

            // Если список использованных индексов стал слишком большим, можно его очистить или управлять размером по мере необходимости
            if (usedSpawnIndexes.Count > GangSpawnAutos.Length / 2)
            {
                usedSpawnIndexes.Clear(); // Очищаем список, чтобы избежать переполнения
            }

            return GangSpawnAutos[randomIndex];
        }

        static List<int> usedSpawnIndexesVzh = new List<int>();

        // Функция для получения случайной позиции спавна из массива GangSpawnAutos
        private static Vector3 GetRandomSpawnPositionVzh(Random rnd)
            {
                // Проверяем, что массив GangSpawnAutos существует и не пустой
                if (SpawnAutosVzh == null || SpawnAutosVzh.Length == 0)
                {
                    throw new Exception("GangSpawnAutos array is not initialized or empty.");
                }

                // Если все позиции использованы, очищаем список
                if (usedSpawnIndexesVzh.Count >= SpawnAutosVzh.Length)
                {
                    usedSpawnIndexesVzh.Clear();
                }

                int randomIndex = rnd.Next(0, SpawnAutosVzh.Length);

                // Проверяем, что случайный индекс не совпадает с последним использованным
                while (usedSpawnIndexesVzh.Contains(randomIndex))
                {
                    randomIndex = rnd.Next(0, SpawnAutosVzh.Length);
                }

                // Добавляем использованный индекс в список
                usedSpawnIndexesVzh.Add(randomIndex);

                return SpawnAutosVzh[randomIndex];
            }


        private static async void UpdateVehicleBlipAsync(ExtPlayer player, ExtVehicle vehicle)
        {
            const float radius = 100.0f;
            bool blipCreated = false;

            while (vehicle != null && vehicle.Exists)
            {
                var playerPosition = player.Position;
                var vehiclePosition = vehicle.Position;
                var distance = playerPosition.DistanceTo(vehiclePosition);

                if (distance <= radius)
                {
                    if (!blipCreated)
                    {
                        Trigger.ClientEvent(player, "create.blip.delivery", vehiclePosition.X, vehiclePosition.Y, vehiclePosition.Z);
                        blipCreated = true;
                    }
                    else
                    {
                        Trigger.ClientEvent(player, "update.blip.delivery", vehiclePosition.X, vehiclePosition.Y, vehiclePosition.Z);
                    }
                }
                else
                {
                    if (blipCreated)
                    {
                        Trigger.ClientEvent(player, "remove.blip.delivery");
                        blipCreated = false;
                    }
                }

                await Task.Delay(1000); // Обновление позиции раз в секунду
            }

            if (blipCreated)
            {
                Trigger.ClientEvent(player, "remove.blip.delivery");
            }
        }


        public static void Event_mafiaMission(ExtPlayer player, int id)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                if (player.IsInVehicle) return;
                int i = sessionData.OnMafiaID;
                if (i == -1 || player.Position.DistanceTo(MafiaStartDelivery[i]) > 6) return;
                int fracId = player.GetFractionId();
                if (!NextDelivery.ContainsKey(fracId) || DateTime.Now < NextDelivery[fracId])
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Попробуйте позже", 3000);
                    return;
                }
                if (sessionData.DeliveryData.Vehicle != null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны сначала доставить предыдущую машину", 3000);
                    return;
                }
                Random rnd = new Random();
                var vehicleHash = MafiaVehiclesHashes[0];
                string text = "";
                switch (id)
                {
                    case 0:
                        text = "оружием";
                        break;
                    case 1:
                        text = "деньгами";
                        vehicleHash = MafiaVehiclesHashes[1];
                        break;
                    case 2:
                        text = "трупами";
                        vehicleHash = MafiaVehiclesHashes[2];
                        break;
                    default:
                        // Not supposed to end up here. 
                        break;
                }
                var vehicle = (ExtVehicle) VehicleStreaming.CreateVehicle(vehicleHash, MafiaStartDelivery[i] + new Vector3(0, 0, 1), MafiaStartDeliveryRot[i].Z, 0, 0, "xxxxx", acc: VehicleAccess.DeliveryMafia, petrol: 100);
                vehicle.CustomPrimaryColor = new Color(0, 0, 0);
                vehicle.CustomSecondaryColor = new Color(0, 0, 0);
                int end = rnd.Next(0, 12);
                var vehicleLocalData = vehicle.GetVehicleLocalData();
                var data = vehicleLocalData.DeliveryData;
                data.End = end;
                data.Fraction = fracId;
                data.DataEnd = DateTime.Now.AddSeconds(vehicle.Position.DistanceTo(MafiaEndDelivery[end]) / 100 * 2);
                data.JStage = false;
                data.WhosVeh = player;
                sessionData.DeliveryData.Point = end;
                sessionData.DeliveryData.Vehicle = vehicle;
                VehicleStreaming.SetEngineState(vehicle, true);
                NextDelivery[fracId] = DateTime.Now.AddMinutes(5);
                Trigger.SendChatMessage(player, "Если вдруг Вы сбили координаты машины, то напишите в чат /mypoint");
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы получили фургон с {text} для транспортировки. Отвезите его в указанное на карте место", 3000);
                player.AddTableScore(TableTaskId.Item27);
                Trigger.ClientEvent(player, "createWaypoint", MafiaEndDelivery[end].X, MafiaEndDelivery[end].Y);
                player.SetIntoVehicle(vehicle, (int)VehicleSeat.Driver);
            }
            catch (Exception e)
            {
                Log.Write($"Event_mafiaMission Exception: {e.ToString()}");
            }
        }

        /*public static void Event_bikerMission(Player player, int id)
        {
            try
            {
                if (!player.IsCharacterData() || player.IsInVehicle) return;
                var sessionData = player.GetSessionData();
                int i = sessionData.OnBikerID;
                if (i == -1 || player.Position.DistanceTo(BikerStartDelivery[i]) > 6) return;
                int fraction = memberFractionData.Id;
                if (!NextDelivery.ContainsKey(fraction) || DateTime.Now < NextDelivery[fraction])
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Попробуйте позже", 3000);
                    return;
                }
                if (sessionData.DeliveryData.Vehicle != null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны сначала доставить предыдущую машину", 3000);
                    return;
                }
                Random rnd = new Random();
                VehicleHash vehicleHash = BikerVehiclesHashes[0];
                string text = "";
                switch (id)
                {
                    case 0:
                        text = "оружием";
                        break;
                    case 1:
                        text = "деньгами";
                        vehicleHash = BikerVehiclesHashes[1];
                        break;
                    case 2:
                        text = "трупами";
                        vehicleHash = BikerVehiclesHashes[2];
                        break;
                }
                Vehicle vehicle = VehicleStreaming.CreateVehicle(vehicleHash, BikerStartDelivery[i] + new Vector3(0, 0, 1), BikerStartDeliveryRot[i], 0, 0, "xxxxx", acc: "BIKERDELIVERY", petrol: 100);
                vehicle.CustomPrimaryColor = new Color(0, 0, 0);
                vehicle.CustomSecondaryColor = new Color(0, 0, 0);
                int end = rnd.Next(0, 12);
                VehicleStreaming.DeliveryData data = vehicleLocalData.DeliveryData;
                data.End = end;
                data.Fraction = fraction;
                data.DataEnd = DateTime.Now.AddSeconds(vehicle.Position.DistanceTo(MafiaEndDelivery[end]) / 100 * 2);
                data.JStage = false;
                data.WhosVeh = player;
                sessionData.DeliveryData.Point = end;
                sessionData.DeliveryData.Vehicle = vehicle;
                VehicleStreaming.SetEngineState(vehicle, true);
                NextDelivery[fraction] = DateTime.Now.AddMinutes(5);
                Trigger.SendChatMessage(player, "Если вдруг Вы сбили координаты машины, то напишите в чат /mypoint");
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы получили фургон с {text} для транспортировки. Отвезите его в указанное на карте место", 3000);
                Trigger.ClientEvent(player, "createWaypoint", MafiaEndDelivery[end].X, MafiaEndDelivery[end].Y);
                player.SetIntoVehicle(vehicle, (int)VehicleSeat.Driver);
            }
            catch (Exception e)
            {
                Log.Write($"Event_bikerMission Exception: {e.ToString()}");
            }
        }*/
    }
}
