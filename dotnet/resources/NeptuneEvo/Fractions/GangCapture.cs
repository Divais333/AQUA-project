using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Database;
using GTANetworkAPI;
using LinqToDB;
using Localization;
using NeptuneEvo.Handles;
using NeptuneEvo.Core;
using Redage.SDK;
using NeptuneEvo.Functions;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Table.Models;
using NeptuneEvo.World.War.Models;
using Newtonsoft.Json;
using System.Timers;


namespace NeptuneEvo.Fractions
{
    public class GangsCapture : Script
    {
        private static readonly nLog _nLog = new nLog("Fractions.GangCapture");

        public static Dictionary<int, GangPoint> GangPoints = new Dictionary<int, GangPoint>();

        public static Dictionary<int, int> GangPointsColor { get; } = new Dictionary<int, int>
        {
            { (int) Models.Fractions.FAMILY, 52 },
            { (int) Models.Fractions.BALLAS, 58 },
            { (int) Models.Fractions.VAGOS, 70 },
            { (int) Models.Fractions.MARABUNTA, 77 },
            { (int) Models.Fractions.BLOOD, 59 },
        };

        private static Dictionary<int, DateTime> _nextCaptDate = new Dictionary<int, DateTime>
        {
            { (int) Models.Fractions.FAMILY, DateTime.Now },
            { (int) Models.Fractions.BALLAS, DateTime.Now },
            { (int) Models.Fractions.VAGOS, DateTime.Now },
            { (int) Models.Fractions.MARABUNTA, DateTime.Now },
            { (int) Models.Fractions.BLOOD, DateTime.Now },
        };

        private static Dictionary<int, DateTime> _protectDate = new Dictionary<int, DateTime>
        {
            { (int) Models.Fractions.FAMILY, DateTime.Now },
            { (int) Models.Fractions.BALLAS, DateTime.Now },
            { (int) Models.Fractions.VAGOS, DateTime.Now },
            { (int) Models.Fractions.MARABUNTA, DateTime.Now },
            { (int) Models.Fractions.BLOOD, DateTime.Now },
        };

        private static Vector3[] _gangZones = new Vector3[90]
        {
            // left side
            new Vector3(-200.34653, -1432.2444, 33.444862), //saves1
            new Vector3(-100.30789, -1428.9663, 33.581825), //saves2 
            new Vector3(-0.53913313, -1422.2346, 31.80245), //saves3 
            new Vector3(99.1603, -1431.556, 30.18104), //1 
            new Vector3(-201.02089, -1530.9845, 33.62628), //saves4 
            new Vector3(-100.8397, -1531.556, 32.74613), //saves5 
            new Vector3(-100.95414, -1531.3363, 35.03559), //saves6 
            new Vector3(99.1603, -1531.556, 30.18104), //1
            new Vector3(187.2995, -1542.7429, 30.87068), //saves7
            new Vector3(299.1603, -1531.556, 30.18104), //1
            new Vector3(399.1603, -1531.556, 30.18104), //1 
            new Vector3(501.26343, -1526.9316, 30.116974), //saves8
            new Vector3(-199.36661, -1633.5596, 33.910168), //saves9
            new Vector3(-103.79682, -1630.1875, 33.736897), //saves10
            new Vector3(-0.8397, -1631.556, 30.18104), //1
            new Vector3(99.1603, -1631.556, 30.18104), //1
            new Vector3(199.1603, -1631.556, 30.18104), //1 
            new Vector3(298.40836, -1630.9822, 34.02554), //saves11
            new Vector3(399.1603, -1631.556, 30.18104), //1 
            new Vector3(496.43823, -1629.0074, 31.058409), //saves12 
            new Vector3(599.0184, -1631.4237, 26.265858), //saves13 
            new Vector3(-100.8397, -1731.556, 30.18104), //1
            new Vector3(-0.8397, -1731.556, 30.18104), //1 
            new Vector3(99.1603, -1731.556, 30.18104), //1
            new Vector3(199.1603, -1731.556, 30.18104), //1
            new Vector3(299.1603, -1731.556, 30.18104), //1
            new Vector3(399.1603, -1731.556, 30.18104), //1
            new Vector3(499.1603, -1731.556, 30.18104), //1
            new Vector3(599.1603, -1731.556, 30.18104), //1 
            new Vector3(-0.9756813, -1831.4194, 26.296726), //saves14
            new Vector3(99.01127, -1831.464, 27.028355), //saves15
            new Vector3(205.24893, -1825.2363, 29.291702), //saves16
            new Vector3(299.1603, -1831.556, 30.18104), //1 
            new Vector3(399.1603, -1831.556, 30.18104), //1
            new Vector3(499.1603, -1831.556, 30.18104), //1
            new Vector3(599.3352, -1831.6377, 27.314194), //saves17
            new Vector3(100.752075, -1931.6119, 22.487782), //saves18
            new Vector3(200.672, -1931.1168, 24.35159), //saves19 
            new Vector3(299.1603, -1931.556, 30.18104), //1
            new Vector3(408.28256, -1933.6285, 26.320234), //saves20 
            new Vector3(496.38812, -1926.2136, 27.566982), //saves21
            new Vector3(598.5952, -1933.1144, 21.521814), //saves22
            new Vector3(197.62854, -2032.0511, 19.522318), //saves23 
            new Vector3(299.6724, -2028.913, 22.2959), //saves24 
            new Vector3(400.46805, -2031.6696, 24.393938), //saves25 
            new Vector3(499.1603, -2031.556, 30.18104), //1
            new Vector3(297.37314, -2135.6929, 17.396288), //saves26
            new Vector3(398.47623, -2132.2727, 19.226816), //saves27
            //right side
            new Vector3(1368.2137, -1501.6274, 59.58425), //saves28
            new Vector3(1268.1627, -1501.3007, 40.50173), //saves29 
            new Vector3(1368.3352, -1601.3292, 55.167404), //saves30
            new Vector3(1267.769, -1602.4445, 53.64671), //saves31
            new Vector3(1168.0468, -1601.1835, 35.953545), //saves32
            new Vector3(868.95416, -1600.2941, 31.626207), //saves33 
            new Vector3(770.4335, -1603.892, 33.734196), //saves34
            new Vector3(1369.2476, -1701.5543, 64.858536), //saves35 
            new Vector3(1268.734, -1700.4081, 55.736553), //saves36
            new Vector3(1168.894, -1701.543, 36.437576), //saves37
            new Vector3(968.1996, -1701.5211, 30.42911), //saves38
            new Vector3(867.98425, -1701.5167, 31.034782), //saves39
            new Vector3(755.8125, -1678.4713, 30.45723), //saves40
            new Vector3(1268.8442, -1801.5608, 43.69383), //saves41
            new Vector3(1168.9064, -1801.5424, 38.749264), //saves42
            new Vector3(985.2682, -1799.139, 32.03967), //saves43
            new Vector3(869.2496, -1803.664, 31.58673), //saves44 
            new Vector3(741.4326, -1815.2705, 30.552612), //saves45
            new Vector3(1069.1776, -1900.4403, 32.244736), //saves46
            new Vector3(969.38007, -1900.6711, 32.407585), //saves47
            new Vector3(884.0391, -1903.0234, 31.426268), //saves48
            new Vector3(769.3418, -1899.8353, 30.086794), //saves49
            new Vector3(1061.0155, -2003.1008, 32.269753), //saves50
            new Vector3(956.50385, -2002.572, 30.648806), //saves51
            new Vector3(869.211, -2001.9706, 30.66834), //saves52
            new Vector3(768.8814, -2001.5557, 30.11461), //saves53 
            new Vector3(1068.7625, -2101.5898, 35.331875), //saves54 
            new Vector3(970.7362, -2098.2703, 31.724407), //saves55
            new Vector3(867.9133, -2101.448, 31.224813), //saves56
            new Vector3(764.6924, -2101.2415, 29.97958), //saves57
            new Vector3(763.6318, -2100.793, 30.477255), //saves58
            new Vector3(968.78845, -2203.14, 31.81454), //saves59 
            new Vector3(873.80597, -2198.2395, 31.780352), //saves60 
            new Vector3(771.6764, -2202.4768, 30.454975), //saves61 
            new Vector3(1092.369, -2300.2576, 31.387394), //saves62
            new Vector3(993.59045, -2302.2358, 32.659702), //saves63
            new Vector3(850.1508, -2300.6567, 31.59305), //saves64
            new Vector3(768.8984, -2301.556, 28.17772), //1 
            new Vector3(1059.6733, -2409.6272, 31.642391), //saves65
            new Vector3(984.2882, -2402.6165, 32.200947), //saves66
            new Vector3(879.0677, -2402.2615, 28.670645), //saves68
            new Vector3(768.70374, -2401.5374, 21.812632), //saves67 
        };

        private static Vector3[] _tpCaptureCoords = new Vector3[90]
        {
            new Vector3(-200.8397, -1431.556, 31.58104),
            new Vector3(-92.435104, -1420.9907, 29.644262),
            new Vector3(-5.3002477, -1412.8955, 29.287712),
            new Vector3(99.1603, -1431.556, 30.18104),
            new Vector3(-200.8397, -1531.556, 33.78104),
            new Vector3(-100.8397, -1531.556, 33.98104),
            new Vector3(-0.8397, -1531.556, 30.18104),
            new Vector3(99.1603, -1531.556, 30.18104),
            new Vector3(223.01283, -1515.8212, 29.291681),
            new Vector3(299.1603, -1531.556, 30.18104),
            new Vector3(399.1603, -1531.556, 30.18104),
            new Vector3(502.19296, -1536.3683, 29.248728),
            new Vector3(-200.77438, -1633.441, 33.6612),
            new Vector3(-86.67318, -1655.2671, 29.33629),
            new Vector3(-0.8397, -1631.556, 30.18104),
            new Vector3(99.1603, -1631.556, 30.18104),
            new Vector3(199.1603, -1631.556, 30.18104),
            new Vector3(300.8472, -1632.7241, 32.516785),
            new Vector3(399.1603, -1631.556, 30.18104),
            new Vector3(497.1187, -1630.1417, 29.375402),
            new Vector3(599.1603, -1631.556, 25.18104),
            new Vector3(-100.8397, -1731.556, 30.18104),
            new Vector3(-0.8397, -1731.556, 30.18104),
            new Vector3(99.1603, -1731.556, 30.18104),
            new Vector3(199.76115, -1733.3491, 29.16118),
            new Vector3(299.1603, -1731.556, 30.18104),
            new Vector3(399.1603, -1731.556, 30.18104),
            new Vector3(499.1603, -1731.556, 30.18104),
            new Vector3(599.1603, -1731.556, 30.18104),
            new Vector3(-0.8397, -1831.556, 25.18104),
            new Vector3(99.1603, -1831.556, 26.18104),
            new Vector3(193.4253, -1845.384, 27.146263),
            new Vector3(299.1603, -1831.556, 27.18104),
            new Vector3(395.85574, -1829.1324, 28.229649),
            new Vector3(492.4637, -1838.8887, 27.49535),
            new Vector3(599.1603, -1831.556, 25.18104),
            new Vector3(99.1603, -1931.556, 21.18104),
            new Vector3(199.1603, -1931.556, 22.18104),
            new Vector3(299.1603, -1931.556, 26.18104),
            new Vector3(393.26226, -1936.4803, 24.56807),
            new Vector3(488.4064, -1923.7424, 25.242794),
            new Vector3(599.1603, -1931.556, 21.18104),
            new Vector3(199.1603, -2031.556, 19.18104),
            new Vector3(291.71225, -2021.907, 19.655933),
            new Vector3(405.5024, -2037.1438, 22.370207),
            new Vector3(499.1603, -2031.556, 26.18104),
            new Vector3(299.1603, -2131.556, 16.18104),
            new Vector3(399.1603, -2131.556, 19.18104),
            new Vector3(768.8984, -2401.556, 21.17772),
            new Vector3(894.2473, -2408.1538, 29.385946),
            new Vector3(976.2924, -2405.001, 30.509533),
            new Vector3(1048.0906, -2394.8113, 30.183367),
            new Vector3(768.8984, -2301.556, 28.17772),
            new Vector3(855.897, -2306.1804, 30.345802),
            new Vector3(926.09955, -2301.0046, 30.516901),
            new Vector3(1053.4723, -2306.1409, 30.590824),
            new Vector3(770.6354, -2201.574, 29.140207),
            new Vector3(868.8984, -2201.556, 28.17772),
            new Vector3(968.8984, -2201.556, 31.17772),
            new Vector3(1068.8984, -2201.556, 31.17772),
            new Vector3(768.8984, -2101.556, 30.17772),
            new Vector3(868.8984, -2101.556, 31.17772),
            new Vector3(967.56067, -2099.8726, 30.833656),
            new Vector3(1068.8984, -2101.556, 33.17772),
            new Vector3(768.8984, -2001.556, 30.17772),
            new Vector3(868.8984, -2001.556, 31.17772),
            new Vector3(949.22186, -2000.7246, 30.115568),
            new Vector3(1060.9913, -2002.5533, 31.016212),
            new Vector3(768.8984, -1901.556, 30.17772),
            new Vector3(881.3785, -1906.5698, 30.655567),
            new Vector3(969.41516, -1894.0066, 31.144627),
            new Vector3(1068.8984, -1901.556, 32.17772),
            new Vector3(793.1398, -1807.5277, 29.203436),
            new Vector3(868.8984, -1801.556, 30.17772),
            new Vector3(960.30194, -1801.2676, 31.06433),
            new Vector3(1168.8984, -1801.556, 37.17772),
            new Vector3(1268.8984, -1801.556, 43.17772),
            new Vector3(770.3192, -1726.1405, 29.48708),
            new Vector3(853.3811, -1704.9241, 29.25864),
            new Vector3(968.8984, -1701.556, 30.17772),
            new Vector3(1168.8984, -1701.556, 36.17772),
            new Vector3(1268.8984, -1701.556, 56.17772),
            new Vector3(1368.8984, -1701.556, 62.17772),
            new Vector3(770.2724, -1603.4686, 31.10974),
            new Vector3(868.8984, -1601.556, 31.17772),
            new Vector3(1168.8984, -1601.556, 35.17772),
            new Vector3(1268.8984, -1601.556, 54.17772),
            new Vector3(1368.8984, -1601.556, 54.17772),
            new Vector3(1268.8984, -1501.556, 40.17772),
            new Vector3(1368.8984, -1501.556, 58.17772),
        };

        private const float RANGE = 100f;

        private static readonly List<HistoryDTO> _historyCaptures = new List<HistoryDTO>();

        [ServerEvent(Event.ResourceStart)]
        public static void OnResourceStart()
        {
            try
            {
                using DataTable result = MySQL.QueryRead("SELECT * FROM `gangspoints`");

                if (result == null || result.Rows.Count == 0)
                    return;

                foreach (DataRow Row in result.Rows)
                {
                    GangPoint region = new GangPoint();

                    region.ID = Convert.ToInt32(Row["id"]);
                    region.GangOwner = Convert.ToInt32(Row["gangid"]);

                    if (region.ID >= 90)
                        break;

                    GangPoints.Add(region.ID, region);
                }

                foreach (var region in GangPoints.Values)
                {
                    CustomColShape.Create2DColShape(_gangZones[region.ID].X, _gangZones[region.ID].Y, 100, 100, NAPI.GlobalDimension, ColShapeEnums.GangZone, region.ID);
                    CustomColShape.Create2DColShape(_gangZones[region.ID].X, _gangZones[region.ID].Y, 100, 100, NAPI.GlobalDimension, ColShapeEnums.WarGangZone, region.ID);
                }
            }
            catch (Exception e)
            {
                _nLog.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }

        public static void UpdateZone(byte id, int fractionId, ushort attackingId, ushort protectingId)
        {
            try
            {
                _protectDate[protectingId] = DateTime.Now.AddMinutes(20);
                _protectDate[attackingId] = DateTime.Now.AddMinutes(20);

                var nextCapt = DateTime.Now.AddMinutes(Main.ServerSettings.CaptureNextTimeMinutes);

                _nextCaptDate[attackingId] = nextCapt;

                if (!GangPoints.TryGetValue(id, out var region))
                    return;

                if (region.GangOwner == fractionId)
                    return;

                region.CaptureWarData.InWar = false;
                region.GangOwner = fractionId;
                region.Save();

                Trigger.ClientEventForAll("setZoneFlash", region.ID, false);
                Trigger.ClientEventForAll("setZoneColor", region.ID, GangPointsColor[region.GangOwner]);
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }

        public static void LoadBlips(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData())
                    return;

                var colors = new List<int>();

                foreach (var g in GangPoints.Values)
                    colors.Add(GangPointsColor[g.GangOwner]);

                Trigger.ClientEvent(player, "client.capture.loadBlips", JsonConvert.SerializeObject(colors));

                var wars = World.War.Repository.Wars.Values.FirstOrDefault(w => w.Type == WarType.Gangs);

                if (wars != null)
                    Trigger.ClientEvent(player, "setZoneFlash", wars.ObjectId, true);
            }
            catch (Exception e)
            {
                _nLog.Write($"LoadBlips Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.WarGangZone, In: true)]
        public void InWarGangZone(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                
                if (sessionData.WarData.ObjectId != index)
                    return;

                if (sessionData.TimersData.GangTimer != null)
                {
                    Timers.Stop(sessionData.TimersData.GangTimer);
                    sessionData.TimersData.GangTimer = null;
                }
            }
            catch (Exception e)
            {
                _nLog.Write($"InWarGangZone Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.WarGangZone, Out: true)]
        public void OutWarGangZone(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData?.WarData?.IsWarZone is false)
                return;

            if (sessionData.WarData.ObjectId != index)
                return;

            if (sessionData.TimersData.GangTimer != null)
                Timers.Stop(sessionData.TimersData.GangTimer);

            sessionData.TimersData.GangTimer = Timers.Start(10000, () =>
            {
                NAPI.Task.Run(() =>
                {
                    player.Health -= 10;
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вернитесь в зону капта", 5000);
                });
            });
        }

        [CustomEvent("server.capture.getMembers")]
        private static void GetMembers(ExtPlayer player, int squareId)
        {
            var square = GangPoints[squareId];

            List<object> result = new List<object>();

            foreach (var member in Manager.AllMembers[player.GetFractionId()])
            {
                int uuid = member.UUID;

                result.Add(new
                {
                    nickname = Main.PlayerNames[uuid],
                    uuid = uuid,
                    status = Main.GetPlayerByUUID(uuid) != null ? "Онлайн" : member.LastLoginDate.ToString("dd.MM HH:mm")
                });
            }

            Trigger.ClientEvent(player, "client.capture.getMembers", JsonConvert.SerializeObject(result));
        }
        [CustomEvent("server.capture.cancel")]
        public static void CaptureCancel(ExtPlayer player, int squareId)
        {
            if (!GangPoints.ContainsKey(squareId)) return;
            var square = GangPoints[squareId];
            int fractionId = player.GetFractionId();

            if (fractionId == (int)Models.Fractions.None)
                return;

            if (!FunctionsAccess.IsWorking("CMD_capture"))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                return;
            }

            if (!player.IsFractionAccess(RankToAccess.Capture))
                return;

            var sessionData = player.GetSessionData();
            var characterData = player.GetCharacterData();

            if (sessionData == null || characterData == null)
                return;

            if (characterData.IsBannedCrime)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вам ограничили доступ к системам capture и bizwar. Причина: {characterData.BanCrimeReason}.", 5000);
                return;
            }

            if (!square.CaptureWarData.InWar)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "За эту территорию не назначена война", 5000);
                return;
            }

            // Проверка времени начала капта
            DateTime now = DateTime.Now;
            DateTime startDate = square.CaptureWarData.StartDate;

            if (now >= startDate)
            {
                // Капт уже начался, отмена невозможна
                Notify.Send(player, NotifyType.Error, NotifyPosition.Center, "Капт уже начался, отмена невозможна.", 5000);
                return;
            }

            // Логика отмены капта
            var war = World.War.Repository.Wars.Values.FirstOrDefault(el => el.ObjectId == square.ID);
            if (war != null)
            {
                World.War.Repository.EndWar(war.Id);
                war.Delete();
            }
            
            Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) из {Manager.GetName(fractionId)} отменил capture за территорию #{square.ID}.");
            GameLog.FracLog(fractionId, player.GetUUID(), -1, player.Name, "-1", $"cancel capture({square.ID}, {Manager.FractionNames[square.GangOwner]})");

            // Сбрасываем данные капта
            //square.CaptureWarData = new CaptureWarData();
            CaptureList.RemoveAll(capture => capture.SquareId == squareId);

            Notify.Send(player, NotifyType.Success, NotifyPosition.Center, $"Вы отменили капт", 5000);
            CaptureTabletLoad(player);
        }


        [CustomEvent("server.capture.getInfoCapture")]
        private static void GetInfoCapture(ExtPlayer player, int squareId)
        {
            var square = GangPoints[squareId];

            List<object> selectedMembers = new List<object>();
            List<object> nonSelectedMembers = new List<object>();

            foreach (var uuid in square.CaptureWarData.SelectedMembers)
            {
                selectedMembers.Add(new
                {
                    nickname = Main.PlayerNames[uuid],
                    uuid = uuid,
                    status = Main.GetPlayerByUUID(uuid) != null ? "Онлайн" : Manager.AllMembers[player.GetFractionId()].Find(m => m.UUID == uuid).LastLoginDate.ToString("dd.MM HH:mm")
                });
            }

            foreach (var member in Manager.AllMembers[player.GetFractionId()].FindAll(m => !square.CaptureWarData.SelectedMembers.Contains(m.UUID)))
            {
                int uuid = member.UUID;

                nonSelectedMembers.Add(new
                {
                    nickname = Main.PlayerNames[uuid],
                    uuid = uuid,
                    status = Main.GetPlayerByUUID(uuid) != null ? "Онлайн" : member.LastLoginDate.ToString("dd.MM HH:mm")
                });
            }

            string formattedHour = square.CaptureWarData.StartDate.Hour.ToString("D2");
            string formattedMinute = square.CaptureWarData.StartDate.Minute.ToString("D2");

            // Создаем объект для отправки
            var info = new
            {
                index = squareId,
                fractionName = Manager.GetName(square.GangOwner),
                hour = formattedHour,
                minute = formattedMinute,
                countMembers = square.CaptureWarData.CountMembers,
                armor = square.CaptureWarData.Armor,
                resist = square.CaptureWarData.Resist,
                calibreIndex = square.CaptureWarData.CalibreIndex,
                selectedMembers = selectedMembers,
                nonSelectedMembers = nonSelectedMembers
            };

            Trigger.ClientEvent(player, "client.capture.getInfoCapture", JsonConvert.SerializeObject(info));
        }

        [CustomEvent("server.capture.getNotifications")]
        private static void GetNotifications(ExtPlayer player)
        {
            Models.Fractions fractionPlayer = (Models.Fractions)player.GetFractionId();

            List<object> history = new List<object>();

            foreach (var h in _historyCaptures.FindAll(x => x.Defenders == fractionPlayer || x.Attacker == fractionPlayer))
            {
                if (h.Defenders == fractionPlayer)
                {
                    history.Add(new
                    {
                        text = $"На вас напала банда {h.Attacker}, назначил атаку {h.NicknameAttacker}",
                        receiver = Manager.FractionNames[Convert.ToInt32(h.Defenders)],
                        date = h.GetFormattedTime()
                    });
                }
                else
                {
                    history.Add(new
                    {
                        text = $"Вы атаковали банду {h.Defenders}, назначил атаку {h.NicknameAttacker}",
                        receiver = Manager.FractionNames[Convert.ToInt32(h.Defenders)],
                        date = h.GetFormattedTime()
                    });
                }
            }

            Trigger.ClientEvent(player, "client.capture.getNotifications", JsonConvert.SerializeObject(history));
        }

      // [Command("getcalibregangzone")]
        public static ItemId GetCalibreInfo(ExtPlayer player, int squareId)
        {
            if (!GangPoints.ContainsKey(squareId))
            {
                _nLog.Write($"[GetCalibreInfo] Square ID {squareId} not found.");
                return ItemId.PistolAmmo; // Возвращаем неизвестный ItemId, если Square не найден.
            }

            var square = GangPoints[squareId];
            var calibreIndex = square.CaptureWarData.CalibreIndex;
            ItemId calibre = Calibres[calibreIndex];

            _nLog.Write($"[GetCalibreInfo] Square ID: {squareId}");
            _nLog.Write($"[GetCalibreInfo] Calibre Index: {calibreIndex}");
            _nLog.Write($"[GetCalibreInfo] Calibre Name: {calibre}");

            return calibre; // Возвращаем найденный калибр
        }


        private static (int calibreIndex, string calibreName) GetCalibreInfo(int squareId)
        {
            if (GangPoints.TryGetValue(squareId, out var square))
            {
                var calibreIndex = square.CaptureWarData.CalibreIndex;

                // Проверяем, что индекс находится в допустимом диапазоне
                if (calibreIndex >= 0 && calibreIndex < Calibres.Count)
                {
                    ItemId calibre = Calibres[calibreIndex];
                    return (calibreIndex, calibre.ToString());
                }
            }

            // Возвращаем значения по умолчанию, если данные не найдены
            return (-1, "Unknown");
        }




        [CustomEvent("server.capture.beatCapture")]
        private static void BeatCapture(ExtPlayer player, int squareId, int countMembers, int startHour, int startMinute, string calibreName, string selectedMembersStr, bool armor, bool resist, ushort calibreIndex)
        {
            var selectedMembers = JsonConvert.DeserializeObject<List<int>>(selectedMembersStr);
            var square = GangPoints[squareId];
            int fractionId = player.GetFractionId();

            // Логируем значения для отладки
          //  _nLog.Write($"[BeatCapture] Square ID: {squareId}");
          //  _nLog.Write($"[BeatCapture] CalibreIndex received: {calibreIndex}");
          //  _nLog.Write($"[BeatCapture] CalibreName received: {calibreName}");

          //  Console.WriteLine($"{squareId}");

            if (fractionId == (int)Models.Fractions.None)
                return;

            if (!player.IsFractionAccess(RankToAccess.Capture))
                return;

            var sessionData = player.GetSessionData();
            var characterData = player.GetCharacterData();

            if (sessionData == null || characterData == null)
                return;

            if (characterData.IsBannedCrime == true)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вам ограничили доступ к системам capture и bizwar. Причина: {characterData.BanCrimeReason}.", 5000);
                return;
            }

            //if (square.CaptureWarData.InWar == true)
            //{
            //    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "За эту территорию уже забита война", 5000);
            //    return;
            //}

            //if (countMembers > selectedMembers.Count)
            //{
            //    Notify.Send(player, NotifyType.Error, NotifyPosition.Center, $"Недостаточно человек назначено на капт", 5000);
            //    return;
            //}

            var myFractionName = Manager.GetName(fractionId);
            var myAttacks = GangPoints.Values.Where(el =>
                el.CaptureWarData.InWar == true &&
                el.CaptureWarData.AttackGangName == myFractionName
            ).ToList();

            if (myAttacks.Count > 2)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.Center, $"У вас закончился лимит захватов", 5000);
                return;
            }

            var defends = GangPoints.Values.Where(el => el.CaptureWarData.InWar == true && el.GangOwner == square.GangOwner).ToList();
            if (defends.Count > 2)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.Center, $"У банды закончился лимит защит", 5000);
                return;
            }

            DateTime now = DateTime.Now;

            DateTime startDate = new DateTime(now.Year, now.Month, now.Day, startHour, startMinute, 0);
            if (startDate < now)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.Center, $"Нельзя создать капт в прошлом", 5000);
                return;
            }

            if (square.GangOwner == fractionId)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.Center, "Вы не можете захватить территорию своей фракции.", 5000);
                return;
            }

            //есть ли капты в этот момент
            //ищем защиты своих территорий в диапазоне 60 минут
            var myDefendsByTime = GangPoints.Values.Where(el =>
                el.CaptureWarData.InWar == true &&
                el.GangOwner == fractionId &&
                Math.Abs(el.CaptureWarData.StartDate.Subtract(startDate).TotalMinutes) < 60
            ).ToList();
            if (myDefendsByTime.Count > 0)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.Center, $"В это время у вас будет капт", 5000);
                return;
            }
            //ищем атаки на своего врага в диапазоне 60 минут
            var myAttacksByTime = GangPoints.Values.Where(el =>
                el.CaptureWarData.InWar == true &&
                el.GangOwner == square.GangOwner &&
                Math.Abs(el.CaptureWarData.StartDate.Subtract(startDate).TotalMinutes) < 60
                ).ToList();
            if (myAttacksByTime.Count > 0)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.Center, $"В это время у вражеской банды будет капт", 5000);
                return;
            }
           // _nLog.Write($"[BeatCapture] Starting capture with CalibreIndex: {calibreIndex}");

            _historyCaptures.Add(new HistoryDTO((Models.Fractions)fractionId, (Models.Fractions)square.GangOwner, player.GetName()));

            Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) из {myFractionName} спровоцировал capture за территорию {square.CaptureWarData.DefendGangName}.");
            GameLog.FracLog(fractionId, player.GetUUID(), -1, player.Name, "-1", $"capture({square.ID}, {Manager.FractionNames[square.GangOwner]})");

            square.CaptureWarData = new CaptureWarData(true, startDate, countMembers, myFractionName, fractionId,
                                                       Manager.GetName(square.GangOwner), selectedMembers, armor, resist, calibreIndex);

           // Console.WriteLine($"{square.ID}");
            // TODO: (int)Math.Round(startDate.Subtract(now).TotalSeconds) * 1000
            Timers.StartOnce((int)Math.Round(startDate.Subtract(now).TotalSeconds) * 1000, () =>
            {
                StartCapture(square.ID);
            });
            
            //Console.WriteLine($"{square.ID}");
            string message = GetMessage(false, startHour, startMinute, countMembers, square.CaptureWarData.GetAmmoType().ToString(), armor, resist);

            foreach (var m in Manager.AllMembers[fractionId])
            {
                ExtPlayer p = Main.GetPlayerByUUID(m.UUID);

                if (p != null)
                    Notify.SendBanner(p, "Война за территорию", message);
            }

            string messageEnemy = GetMessage(true, startHour, startMinute, countMembers, square.CaptureWarData.GetAmmoType().ToString(), armor, resist);

            foreach (var m in Manager.AllMembers[square.GangOwner])
            {
                ExtPlayer p = Main.GetPlayerByUUID(m.UUID);

                if (p != null)
                    Notify.SendBanner(p, "Война за территорию", messageEnemy);
            }

            // var captureData = new CaptureData
            //     {
            //         StartTime = DateTime.Now
            //     };

            Notify.Send(player, NotifyType.Success, NotifyPosition.Center, $"Вы успешно забили капт на {startHour}:{startMinute}", 5000);
            CaptureTabletLoad(player);
        }

        private static string GetMessage(bool forDefenders, int startHour, int startMinute, int countMembers, string ammoType, bool armor, bool resist)
        {
            string result = string.Empty;

            result += $"{(forDefenders ? "Вам" : "Вы")} назначили войну на {startHour}:{startMinute}, {countMembers}x{countMembers} на {ammoType}. ";

            if (armor && resist)
                result += "Броня, резист разрешены";
            else if (armor)
                result += "Броня разрешена";
            else if (resist)
                result += "Резит разрешен";

            return result;
        }

    //    [Command("tablet")]
        [CustomEvent("server.tablet.load")]
        public static void OpenTablet(ExtPlayer player)
        {

        var fracId = player.GetFractionId();
        if (Manager.FractionTypes[fracId] != NeptuneEvo.Fractions.Models.FractionsType.Gangs && Manager.FractionTypes[fracId] != NeptuneEvo.Fractions.Models.FractionsType.Bikers)
                            {
                          //      Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Доступно только для банд", 5000);
                                return;
                            }


            int countYourSquares = GangPoints.Values.Where(p => p.GangOwner == player.GetFractionId()).Count();


            var squares = JsonConvert.SerializeObject(GetSquares());
            var name = Manager.GetName(player.GetFractionId());

            //Console.WriteLine(countYourSquares);
            //Console.WriteLine(squares);
            //Console.WriteLine(name);


            Trigger.ClientEvent(player, "client.capture.open", countYourSquares, squares, name);
        }

        [CustomEvent("server.capture.load")]
        public static void CaptureTabletLoad(ExtPlayer player)
        {
            int countYourSquares = GangPoints.Values.Where(p => p.GangOwner == player.GetFractionId()).Count();
            var squares = JsonConvert.SerializeObject(GetSquares());
            var name = Manager.GetName(player.GetFractionId());
            Trigger.ClientEvent(player, "client.capture.load", countYourSquares, squares, name);
        }

        private static List<object> GetSquares()
        {
            List<object> squares = new List<object>();

            foreach (var square in GangPoints.Values)
            {
                squares.Add(new
                {
                    index = square.ID,
                    color = GetFractionColor(square.GangOwner),
                    fractionName = Manager.GetName(square.GangOwner),
                    attackGangName = square.CaptureWarData.AttackGangName,
                    defendGangName = square.CaptureWarData.DefendGangName,
                    countMembers = square.CaptureWarData.CountMembers,
                    calibreIndex = square.CaptureWarData.CalibreIndex,
                    startDate = square.CaptureWarData.GetFormattedTime(),
                    inWar = square.CaptureWarData.InWar
                });
            }

            return squares;
        }

        private static string GetFractionColor(int fractionId)
        {
            return fractionId switch
            {
                (int)Models.Fractions.FAMILY => "families",
                (int)Models.Fractions.BALLAS => "ballas",
                (int)Models.Fractions.VAGOS => "vagos",
                (int)Models.Fractions.MARABUNTA => "marabunta",
                (int)Models.Fractions.BLOOD => "bloods",
                _ => "",
            };
        }

        public static void StartCapture(int squareId)
        {
            try
            {
                // Проверяем, существует ли точка захвата
                if (!GangPoints.ContainsKey(squareId)) 
                {
                    Console.WriteLine($"Точка захвата с ID {squareId} не найдена.");
                    return;
                }

                // Получаем данные точки захвата
                var square = GangPoints[squareId];
                var fracId = square.CaptureWarData.AttackingId;

                // Логируем информацию о атакующей фракции
                Console.WriteLine($"Атакующая фракция: {fracId}");

                // Добавьте установку времени начала капта
                var warData = new Players.Models.WarData
                {
                    ObjectId = (ushort)square.ID,
                    Type = WarType.Gangs,
                    MapName = String.Empty,
                    MapId = (ushort)square.ID,
                    Position = _gangZones[square.ID],
                    Range = RANGE,
                    AttackingId = (ushort)fracId,
                    ProtectingId = (ushort)square.GangOwner,
                };

                // var captureData = new CaptureData
                // {
                //     StartTime = DateTime.Now
                // };

                // Логируем информацию о войне: кто атакует и кто защищается
                Console.WriteLine($"Начало войны: ObjectId: {warData.ObjectId}, AttackingId: {warData.AttackingId}, ProtectingId: {warData.ProtectingId}");

                // Запуск войны и получение ID войны
                ushort warId = World.War.Repository.WarGang(warData, (sbyte)WarGripType.LastSurvivor, 0, 0);
                if (warId == 0) 
                {
                    Console.WriteLine("Ошибка при запуске войны: warId = 0");
                  //  return;
                }

                // Добавляем информацию о захвате в массив
                CaptureList.Add(new CaptureInfo
                {
                    SquareId = squareId,
                    StartTime = DateTime.Now
                });

                // Триггер на клиенте для всех игроков: включение мигания зоны
                Trigger.ClientEventForAll("setZoneFlash", warData.ObjectId, true, GangPointsColor[warData.ProtectingId]);

                // Отправка уведомления защищающейся фракции
                Manager.SendCoolFractionMsg(
                    square.GangOwner, 
                    "Капт", 
                    "На вас напали!", 
                    LangFunc.GetText(LangType.Ru, DataName.CaptureAlertDefend, Manager.GetName(fracId)), 
                    "", 
                    10000
                );
          //      Console.WriteLine($"Уведомление отправлено защищающейся фракции ID: {square.GangOwner}");

                // Отправка уведомления атакующей фракции
                Manager.SendCoolFractionMsg(
                    fracId, 
                    "Капт", 
                    "Нападение", 
                    LangFunc.GetText(LangType.Ru, DataName.CaptureAlertAttack), 
                    "", 
                    10000
                );
             //   Console.WriteLine($"Уведомление отправлено атакующей фракции ID: {fracId}");
            }
            catch (Exception e)
            {
                // Логируем возможные исключения
                _nLog.Write($"StartCapture Exception: {e}");
            }
        }


        // Массив для хранения данных о запущенных захватах
        public static List<CaptureInfo> CaptureList = new List<CaptureInfo>();

        public class CaptureInfo
        {
            public int SquareId { get; set; }
            public DateTime StartTime { get; set; }
        }


        [Command("tpcapture")]
        public static void CMD_tpcapture(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                var characterData = player.GetCharacterData();

                if (sessionData == null || characterData == null)
                    return;

                if (characterData.IsBannedCrime)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вам ограничили доступ к системам capture и bizwar. Причина: {characterData.BanCrimeReason}.", 5000);
                    return;
                }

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

                if (Main.IHaveDemorgan(player, true) || !player.IsFractionAccess(RankToAccess.CaptureJoin))
                    return;

                var fracId = player.GetFractionId();
                var playerPosition = player.Position;

                // Ищем именно свой капт (либо нападение, либо защита)
                var war = World.War.Repository.Wars.Values.FirstOrDefault(w =>
                    w.Type == WarType.Gangs &&
                    (w.AttackingId == fracId || w.ProtectingId == fracId)
                );

                if (war == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Не найдено активной войны для вашей фракции.", 3000);
                    return;
                }

                // Получаем координаты капта
                Vector3 warPosition = war.Position;

                // Определяем squareId по координатам
                int squareId = GetSquareIdFromPosition(warPosition); 

                if (squareId == -1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Не удалось определить squareId для текущих координат.", 3000);
                    return;
                }

                // Вызов метода для получения информации о калибре
                var calibre = GangsCapture.GetCalibreInfo(player, squareId); // Предположим, что GetCalibreInfo возвращает ItemId.

                // Проверьте наличие патронов, которые не соответствуют необходимому калибру
                List<ItemId> CalibresNew = new List<ItemId> {
                    ItemId.PistolAmmo,
                    ItemId.RiflesAmmo,
                    ItemId.ShotgunsAmmo,
                    ItemId.SMGAmmo,
                    ItemId.SniperAmmo
                };

                // Удаляем текущий калибр из списка для проверки
                CalibresNew.Remove(calibre); 

                // Проверяем инвентарь на наличие запрещенных типов патронов
                foreach (ItemId item in CalibresNew)
                {
                    if (Chars.Repository.isItem(player, "inventory", item) != null)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Выбросите все оружие и патроны, которые не подходят", 3000);
                        return;
                    }
                }

                if (sessionData.UsedTPOnCaptureOrBizwar > 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, GetUsedTPErrorMessage(sessionData.UsedTPOnCaptureOrBizwar), 3000);
                    return;
                }

                if (sessionData.WarData.IsWarZone)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouAlreadyInClaimRegion), 3000);
                    return;
                }

                var captureInfo = CaptureList.FirstOrDefault(c => c.SquareId == squareId);

                if (captureInfo == null)
                {
                    Console.WriteLine($"Захват с ID {squareId} не найден.");
                    return;
                }

                // Получаем текущее время на сервере
                DateTime currentTime = DateTime.Now;

                // Рассчитываем разницу во времени
                TimeSpan timeSinceCaptureStarted = currentTime - captureInfo.StartTime;

                // Проверяем, прошло ли более 2 минут
                if (timeSinceCaptureStarted.TotalMinutes >= 2)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Прошло 2 минуты с момента начала захвата на квадрате {squareId}", 3000);
                  //  Console.WriteLine($"Прошло 2 минуты с момента начала захвата на квадрате {squareId}.");
                    return;
                }
                else
                {
                  //  Console.WriteLine($"Прошло {timeSinceCaptureStarted.TotalMinutes:F2} минут с начала захвата на квадрате {squareId}.");
                }
                 
                // Продолжаем выполнение команды
                TeleportPlayerToWarZone(player, war, fracId, sessionData);
            }
            catch (Exception e)
            {
                _nLog.Write($"CMD_tpcapture Exception: {e}");
            }
        }

    //    [Command("showcaptures")]
    //    public static void CMD_showCaptures(ExtPlayer player)
    //     {
    //         try
    //         {
    //             var sessionData = player.GetSessionData();
    //             var characterData = player.GetCharacterData();

    //             if (sessionData == null || characterData == null)
    //                 return;
    //             // Проверяем, есть ли записи в массиве
    //             if (CaptureList.Count == 0)
    //             {
    //                 Console.WriteLine("v masive 0 zapisey.");
    //                 return;
    //             }

    //             // Перебираем все записи в массиве
    //             Console.WriteLine("Activniy zahvati:");
    //             foreach (var capture in CaptureList)
    //             {
    //                 // Выводим информацию о каждом захвате
    //                 Console.WriteLine($"SquareId: {capture.SquareId}, Time start: {capture.StartTime}");
    //             }
    //         }
    //         catch (Exception e)
    //         {
    //             // Логируем возможные исключения
    //             Console.WriteLine($"CMD_showCaptures Exception: {e}");
    //         }
    //     }


        private static int GetSquareIdFromPosition(Vector3 position)
        {
            // Предполагаем, что у нас есть массив или список с зонами
            for (int i = 0; i < _gangZones.Length; i++)
            {
                var zone = _gangZones[i];
                if (Vector3.Distance(position, zone) < 50) // Используйте подходящее расстояние для проверки
                {
                    return i; // Возвращаем идентификатор зоны
                }
            }
            return -1; // Если не найдена зона
        }



        public static List<ItemId> Calibres = new List<ItemId> {
            ItemId.PistolAmmo,
            ItemId.RiflesAmmo,
            ItemId.ShotgunsAmmo,
            ItemId.SMGAmmo,
            ItemId.SniperAmmo
        };

        private static string GetUsedTPErrorMessage(int usedTP)
        {
            return usedTP switch
            {
                1 => LangFunc.GetText(LangType.Ru, DataName.AlreadyTpToClaimRegion),
                2 => LangFunc.GetText(LangType.Ru, DataName.YouWasInClaimRegion),
                _ => string.Empty
            };
        }

        private static System.Timers.Timer unfreezeTimer = null;
        private static DateTime unfreezeStartTime; // To track when the timer started.
        private static List<ExtPlayer> frozenPlayers = new List<ExtPlayer>(); // List of frozen players.


        public static void StartUnfreezeTimer()
    {
        if (unfreezeTimer != null) return;

        unfreezeTimer = new Timer(1000); // Обновление каждую секунду.
        unfreezeTimer.Elapsed += (sender, e) => UpdateUnfreezeTimer();
        unfreezeTimer.AutoReset = true; // Повторение таймера.
        unfreezeStartTime = DateTime.Now;
        unfreezeTimer.Start();

        Console.WriteLine("[INFO] Unfreeze timer activated. Unfreeze will occur in 120 seconds.");
    }

    private static void UpdateUnfreezeTimer()
    {
        foreach (var player in frozenPlayers.ToList())
        {
            if (player != null)
            {
                TimeSpan timeRemaining = unfreezeStartTime.AddMinutes(2) - DateTime.Now;
                int secondsRemaining = (int)timeRemaining.TotalSeconds;

                if (secondsRemaining > 0)
                {
                    // Отправляем оставшееся время на клиент.
                    Trigger.ClientEvent(player, "updateUnfreezeTimer", secondsRemaining);
                }
                else
                {
                    UnfreezePlayers();
                    break;
                }
            }
        }
    }

    private static void UnfreezePlayers()
    {
        Console.WriteLine("[INFO] UnfreezePlayers.");

        foreach (var player in frozenPlayers)
        {
            if (player != null)
            {
                Trigger.ClientEvent(player, "freeze", false);
                Console.WriteLine($"[INFO] Player with UUID: {player.GetUUID()} unfrozen.");
            }
        }

        frozenPlayers.Clear();
        unfreezeTimer.Stop();
        unfreezeTimer.Dispose();
        unfreezeTimer = null;

        Console.WriteLine("[INFO] All players unfrozen and timer disposed.");
    }

    public static void FreezePlayer(ExtPlayer player)
    {
        if (!frozenPlayers.Contains(player))
        {
            frozenPlayers.Add(player);
            Trigger.ClientEvent(player, "freeze", true); // Отправляем команду заморозки на клиент.
            StartUnfreezeTimer(); // Запускаем таймер при добавлении первого игрока.
        }
    }


        [Command("checkfreeze")]
        private static void CheckFreezeStatus(ExtPlayer admin)
        {
            if (unfreezeTimer != null)
            {
                // Calculate remaining time until unfreeze.
                double remainingTime = unfreezeTimer.Interval - (DateTime.Now - unfreezeStartTime).TotalMilliseconds;
                Console.WriteLine($"[INFO] Timer is active. {remainingTime / 1000:F1} seconds remaining until unfreeze.");
            }
            else
            {
                Console.WriteLine($"[INFO] Timer is not active.");
            }

            // Display the list of frozen players.
            if (frozenPlayers.Count > 0)
            {
                Console.WriteLine($"[INFO] Frozen players ({frozenPlayers.Count}):");
                foreach (var player in frozenPlayers)
                {
                    Console.WriteLine($"- UUID: {player.GetUUID()}");
                }
            }
            else
            {
                Console.WriteLine($"[INFO] No frozen players.");
            }
        }

        private static void TeleportPlayerToWarZone(ExtPlayer player, World.War.Models.WarData war, int fracId, SessionData sessionData)
        {
            if (fracId != war.ProtectingId)
            {
                player.Position = war.Position;
                sessionData.PositionCaptureOrBizwar = player.GetPosition();
                sessionData.UsedTPOnCaptureOrBizwar = 1;
                World.War.Repository.EntryZone(player, war.Id);
                Trigger.ClientEvent(player, "freeze", true); // Заморозка игрока при телепортации.

                // Добавляем игрока в список замороженных.
                if (!frozenPlayers.Contains(player))
                {
                    frozenPlayers.Add(player);
                }

                EventSys.SendCoolMsg(player, "Капт", "Телепорт", LangFunc.GetText(LangType.Ru, DataName.YouWasTpCenterClaimRegion), "", 5000);
            }
            else
            {
                var nearestCaptureCoord = GetNearestCaptureCoord(war.Position);

                if (nearestCaptureCoord != null)
                {
                    player.Position = nearestCaptureCoord;
                    sessionData.PositionCaptureOrBizwar = player.GetPosition();
                    sessionData.UsedTPOnCaptureOrBizwar = 1;
                    World.War.Repository.EntryZone(player, war.Id);
                    Trigger.ClientEvent(player, "freeze", true); // Заморозка игрока при телепортации.

                    // Добавляем игрока в список замороженных.
                    if (!frozenPlayers.Contains(player))
                    {
                        frozenPlayers.Add(player);
                    }

                    EventSys.SendCoolMsg(player, "Капт", "Телепорт", LangFunc.GetText(LangType.Ru, DataName.YouWasTpNearClaimRegion), "", 5000);
                }
                else
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantFindNearClaimRegion), 3000);
                }
            }

            // Запуск таймера разморозки, если он еще не запущен.
            StartUnfreezeTimer();
        }


        private static Vector3 GetNearestCaptureCoord(Vector3 warPosition)
        {
            Vector3 nearestCaptureCoord = null;

            foreach (var captureCoord in _tpCaptureCoords)
            {
                if (warPosition.DistanceTo(captureCoord) <= 150)
                    continue;

                if (nearestCaptureCoord == null || warPosition.DistanceTo(captureCoord) < warPosition.DistanceTo(nearestCaptureCoord))
                {
                    nearestCaptureCoord = captureCoord;
                }
            }

            return nearestCaptureCoord;
        }

    // public class CaptureData
    // {
    //     public DateTime StartTime { get; set; }
    // }


        public class GangPoint
        {
            public int ID { get; set; }
            public int GangOwner { get; set; }
            public CaptureWarData CaptureWarData { get; set; } = new CaptureWarData();

            public void Save()
            {
                Trigger.SetTask(async () =>
                {
                    try
                    {
                        await using var db = new ServerBD("MainDB");

                        await db.Gangspoints
                            .Where(g => g.Id == ID)
                            .Set(g => g.Gangid, (sbyte)GangOwner)
                            .UpdateAsync();
                    }
                    catch (Exception e)
                    {
                        _nLog.Write($"Gangspoints Save Exception: {e.ToString()}");
                    }

                });
            }
        }

        public class CaptureWarData
        {
            public bool InWar { get; set; } = false;
            public DateTime StartDate { get; set; } = DateTime.Now;
            public int CountMembers { get; set; } = 3;
            public string AttackGangName { get; set; } = string.Empty;
            public int AttackingId { get; set; }
            public string DefendGangName { get; set; } = string.Empty;
            public bool Armor { get; set; } = false;
            public bool Resist { get; set; } = false;
            public ushort CalibreIndex { get; set; } = 0;
            public List<int> SelectedMembers { get; set; } = new List<int>();

           public static List<string> _calibres = new List<string>() {
                "PistolAmmo",
                "RiflesAmmo",
                "ShotgunsAmmo",
                "SMGAmmo",
                "SniperAmmo",
            };



            public CaptureWarData(bool inWar, DateTime startDate, int countMembers, string attackGangName, int attackingId, string defendGangName,
                List<int> selectedMembers, bool armor = false, bool resist = false, ushort calibreIndex = 0)
            {
                InWar = inWar;
                StartDate = startDate;
                CountMembers = countMembers;
                AttackGangName = attackGangName;
                AttackingId = attackingId;
                DefendGangName = defendGangName;
                SelectedMembers = selectedMembers;
                Armor = armor;
                Resist = resist;
                CalibreIndex = calibreIndex;
            }

            public CaptureWarData()
            {

            }

            public ItemId GetAmmoType()
            {
                return Enum.Parse<ItemId>(_calibres[CalibreIndex]);
            }

            public string GetFormattedTime()
            {
                return $"{StartDate.Day}, {StartDate.Month} {StartDate.Hour}:{StartDate.Minute}";
            }
        }

        private class HistoryDTO
        {
            public DateTime DateTime { get; set; }
            public Models.Fractions Attacker { get; set; }
            public Models.Fractions Defenders { get; set; }
            public string NicknameAttacker { get; set; }

            public HistoryDTO(Models.Fractions attacker, Models.Fractions defenders, string nicknameAttacker)
            {
                Attacker = attacker;
                Defenders = defenders;
                NicknameAttacker = nicknameAttacker;

                DateTime = DateTime.Now;
            }

            public string GetFormattedTime()
            {
                return $"{DateTime.ToString("dd.MM HH:mm")}";
            }
        }
    }
}