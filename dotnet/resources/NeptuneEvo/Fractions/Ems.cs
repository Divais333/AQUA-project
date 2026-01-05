using System.Collections.Generic;
using GTANetworkAPI;
using NeptuneEvo.Core;
using Redage.SDK;
using System;
using NeptuneEvo.GUI;
using System.Linq;
using Localization;
using NeptuneEvo.Chars;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.VehicleModel;
using NeptuneEvo.Functions;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Fractions.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Handles;
using NeptuneEvo.Players.Phone.Messages.Models;
using NeptuneEvo.Players.Popup.List.Models;
using NeptuneEvo.Quests;
using NeptuneEvo.Quests.Models;
using NeptuneEvo.Table.Models;
using NeptuneEvo.Table.Tasks.Models;
using NeptuneEvo.Table.Tasks.Player;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.VehicleData.LocalData.Models;
using Newtonsoft.Json;
using static ContainerSpawn;
using static ContainerBoxesSpawner;
using Org.BouncyCastle.Asn1.X509;

namespace NeptuneEvo.Fractions
{
    class Ems : Script
    {
        private static readonly nLog Log = new nLog("Fractions.Ems");

        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        
        public Vector3 Position { get; set; }

        public static Dictionary<ExtPlayer, Blip> EMSCalls = new Dictionary<ExtPlayer, Blip>();//Todo

        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                NAPI.TextLabel.CreateTextLabel("~w~Donna Hart", new Vector3(322.785, -586.43, 44.35), 8f, 0.3f, 0, new Color(255, 255, 255), true, NAPI.GlobalDimension);
                NAPI.TextLabel.CreateTextLabel("~w~Gregory Parks", new Vector3(332.85, -594.66, 44.35), 8f, 0.3f, 0, new Color(255, 255, 255), true, NAPI.GlobalDimension);

                #region cols
                CustomColShape.CreateCylinderColShape(emsCheckpoints[3], 1, 2, 0, ColShapeEnums.IsOpenStock, 1); // open ho spital stock
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("~w~Открыть склад"), new Vector3(emsCheckpoints[3].X, emsCheckpoints[3].Y, emsCheckpoints[3].Z + 0.3), 5F, 0.3F, 0, new Color(255, 255, 255));

                CustomColShape.CreateCylinderColShape(emsCheckpoints[4], 1, 2, 0, ColShapeEnums.IsOpenStock, 2); // duty change
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("~w~Нажмите\n~r~'Взаимодействие'"), new Vector3(emsCheckpoints[4].X, emsCheckpoints[4].Y, emsCheckpoints[4].Z + 0.3), 5F, 0.3F, 0, new Color(255, 255, 255));



                CustomColShape.CreateCylinderColShape(emsCheckpoints[6], 1, 2, 0, ColShapeEnums.IsOpenStock, 4); // tattoo delete
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("~w~Удаление татуировки"), new Vector3(emsCheckpoints[6].X, emsCheckpoints[6].Y, emsCheckpoints[6].Z + 0.3), 5F, 0.3F, 0, new Color(255, 255, 255));

                #region Load Medkits
                CustomColShape.CreateCylinderColShape(new Vector3(-53.072685, -2416.0156, 6.000165), 4, 5, 0, ColShapeEnums.IsOpenStock, 5); // take meds
                NAPI.Marker.CreateMarker(1, new Vector3(-53.072685, -2416.0156, 3.000165), new Vector3(), new Vector3(), 4, new Color(255, 0, 0));

                CustomColShape.CreateCylinderColShape(new Vector3(-34.496403, -2419.0205, 5.994418), 4, 5, 0, ColShapeEnums.IsOpenStock, 5); // take meds
                NAPI.Marker.CreateMarker(1, new Vector3(-34.496403, -2419.0205, 2.994418), new Vector3(), new Vector3(), 4, new Color(255, 0, 0));
                Main.CreateBlip(new Main.BlipData(499, "Humane Labs", new Vector3(-53.072685, -2416.0156, 6.000165), 4, true));
                #endregion

//               CustomColShape.CreateCylinderColShape(emsCheckpoints[7], 1, 2, 0, ColShapeEnums.IsOpenStock, 6); // roof
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("~w~2 этаж"), new Vector3(emsCheckpoints[7].X, emsCheckpoints[7].Y, emsCheckpoints[7].Z + 0.3), 5F, 0.3F, 0, new Color(255, 255, 255));

                CustomColShape.CreateCylinderColShape(emsCheckpoints[8], 1, 2, 0, ColShapeEnums.IsOpenStock, 6); // to roof
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("~w~На 2 этаж"), new Vector3(emsCheckpoints[8].X, emsCheckpoints[8].Y, emsCheckpoints[8].Z + 0.3), 5F, 0.3F, 0, new Color(255, 255, 255));

                CustomColShape.CreateCylinderColShape(emsCheckpoints[9], 1, 2, 0, ColShapeEnums.IsOpenStock, 7); // roof

                CustomColShape.CreateCylinderColShape(emsCheckpoints[10], 1, 2, 0, ColShapeEnums.IsOpenStock, 7); // roof
                #endregion

                for (int i = 3; i < 11; i++)
                {
                    if (emsCheckpoints[i] == new Vector3()) continue;
                    Marker marker = NAPI.Marker.CreateMarker(1, emsCheckpoints[i] - new Vector3(0, 0, 0.7), new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));
                }

                PedSystem.Repository.CreateQuest("s_m_m_scientist_01", new Vector3(359.02747, -1414.9279, 32.50936), 47.785095f, title: "~y~NPC~w~ Ранис\nДежурный врач", colShapeEnums: ColShapeEnums.FracEms); // Main_Doc
                PedSystem.Repository.CreateQuest("s_m_y_autopsy_01", new Vector3(364.06934, -1413.4716, 32.509354), -33.90723f, title: "~y~NPC~w~ Михаил\nВетеринар", colShapeEnums: ColShapeEnums.FracEmsVeterinarian); // Tierarzt
                //PedSystem.Repository.CreateQuest("s_m_m_doctor_01", new Vector3(315.7822, -588.0856, 43.261223), 107.24092f, title: "~y~NPC~w~ Мед.брат Станислав\nВызвать сотрудника", colShapeEnums: ColShapeEnums.CallEmsMember);
                ExtPed extPed = PedSystem.Repository.CreateQuest("s_m_m_doctor_01", new Vector3(350.65128, -1428.959, 32.50936), -40.1983f, title: "~y~NPC~w~ Заведующий складом\nАндрей"); // 333.19647, -1428.2546, 32.50927
                ExtPed extPed1 = PedSystem.Repository.CreateQuest("s_m_y_autopsy_01", new Vector3(350.3498, -1415.5531, 32.509342), -124.044945f, title: "~y~NPC~w~ Хирург\nТагир");
                //             ExtPed extPed2 = PedSystem.Repository.CreateQuest("ig_prolsec_02", new Vector3(1687.8705, 2588.1404, 45.90805), -87.58191f, title: "~y~NPC~w~ Надзиратель\n/arrest id");
                PedSystem.Repository.CreateQuest("a_f_y_business_04", new Vector3(351.59402, -1408.1494, 32.50937), 45.03489f, title: "~y~NPC~w~ Сара Каримова\nВызвать сотрудника", colShapeEnums: ColShapeEnums.CallGovMember);
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }

        public static Vector3[] emsCheckpoints = new Vector3[11]
        {
            new Vector3(305.0396, -586.3671, 43.673603), // ems blip       0
            new Vector3(321.92283, -584.7489, 43.284096), // spawn after death      1
            new Vector3(311.4262, -580.0074, 43.284096), // spawn after death      2
            new Vector3(306.86856, -601.5013, 42.2841), // open hospital stock   3
            new Vector3(301.91205, -599.03033, 43.2841), // duty change            4
            new Vector3(308.36008, -595.5421, 43.284054), // start heal course      5
            new Vector3(309.9273, -564.0929, 43.28406), // tattoo delete          6
            new Vector3(339.0645, -584.0509, 73.04563), // метка на крыше для тп во внутрь 7
            new Vector3(332.2619, -595.64087, 43.284058), // to roof                8
            new Vector3(309.90167, -602.778, 43.284058), // выход на улицу к каретам 9
            new Vector3(319.4704, -559.7971, 27.62377), // метка с улицы тп назад 10
        };

        public static string OnCallEms(ExtPlayer player, bool death = false)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return "Что то не так :-(";
                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return "Что то не так :-(";
                
                if (EMSCalls.ContainsKey(player)) 
                    return "Вы уже сделали вызов";
                
                if (!death)
                {
                    if (Manager.FractionMembersCount((int) Models.Fractions.EMS) == 0)
                        return LangFunc.GetText(LangType.Ru, DataName.NoMedicsNear);
                    
                    if (characterData.AdminLVL == 0 && DateTime.Now < sessionData.TimingsData.NextCallEMS)
                        return LangFunc.GetText(LangType.Ru, DataName.AlreadyCallMedic);
                    
                    sessionData.TimingsData.NextCallEMS = DateTime.Now.AddMinutes(7);
                }
                else
                {
                    if (characterData.InsideHouseID != -1 || characterData.InsideGarageID != -1 || characterData.InsideOrganizationID != -1) 
                        return "Вы не можете вызвать сюда медиков";
                }

                Blip EMSBlip = NAPI.Blip.CreateBlip(0, player.Position, 1, 70, $"EMS Call from [{player.Value}]", 0, 0, false, 0, NAPI.GlobalDimension);
                NAPI.Blip.SetBlipTransparency(EMSBlip, 0);
                EMSCalls.Add(player, EMSBlip);
                foreach (var foreachPlayer in Character.Repository.GetPlayers())
                {
                    var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                    if (foreachMemberFractionData == null) 
                        continue;
                    
                    if (foreachMemberFractionData.Id != (int) Models.Fractions.EMS) 
                        continue;
                    
                    Trigger.ClientEvent(foreachPlayer, "changeBlipAlpha", EMSBlip, 255);
                    Notify.Send(foreachPlayer, NotifyType.Warning, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MedicCallFrom, player.Name, player.Value), 5000);
                    NAPI.Chat.SendChatMessageToPlayer(foreachPlayer, "!{#F08080}" + LangFunc.GetText(LangType.Ru, DataName.MedicCallFromDistance, player.Name, player.Value, Math.Round(player.Position.DistanceTo(foreachPlayer.Position), 2)));
                }

                return LangFunc.GetText(LangType.Ru, DataName.SuccessCallMedic);
            }
            catch (Exception e)
            {
                Log.Write($"OnCallEms Exception: {e.ToString()}");
            }
            return "Вы уже сделали вызов";
        }

        public static void acceptCall(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                if (!target.IsCharacterData()) return;
                if (!player.IsFractionAccess(RankToAccess.Ems)) return;
                if (!EMSCalls.ContainsKey(target))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.DoesntCallEmsOrAlready), 3000);
                    return;
                }
                var blip = EMSCalls[target];
                if (blip != null)
                {
                    Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);
                    if (blip.Exists) 
                        blip.Delete();
                }
                EMSCalls.Remove(target);
                Manager.sendFractionMessage((int) Models.Fractions.EMS, LangFunc.GetText(LangType.Ru, DataName.CallAccept, player.Name.Replace("_"," "), target.Value));
                Manager.sendFractionMessage((int) Models.Fractions.EMS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.CallAccept, player.Name.Replace("_"," "), target.Value), true);
                Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouCallAccepted, player.Value), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"acceptCall Exception: {e.ToString()}");
            }
        }

        public static void onPlayerDisconnectedhandler(ExtPlayer player, DisconnectionType type, string reason)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                if (!player.IsCharacterData()) return;
                if (sessionData.TimersData.HealTimer != null)
                {
                    Timers.Stop(sessionData.TimersData.HealTimer);
                    sessionData.TimersData.HealTimer = null;
                }
                if (sessionData.TimersData.DeathTimer != null)
                {
                    Timers.Stop(sessionData.TimersData.DeathTimer);
                    sessionData.TimersData.DeathTimer = null;
                }
                if (EMSCalls.ContainsKey(player))
                {
                    var blip = EMSCalls[player];
                    if (blip != null && blip.Exists) 
                        blip.Delete();
                    EMSCalls.Remove(player);
                    Manager.sendFractionMessage((int) Models.Fractions.EMS, LangFunc.GetText(LangType.Ru, DataName.CallCancel, player.Value));
                }
            }
            catch (Exception e)
            {
                Log.Write($"onPlayerDisconnectedhandler Exception: {e.ToString()}");
            }
        }
       
public static readonly Dictionary<uint, string> Weapons = new Dictionary<uint, string>
{
    // Пистолеты
    { 0xBFEFFF6D, "Assault Rifle" },
    { 0x1B06D571, "Pistol" },
    { 0x5EF9FEC4, "AP Pistol" },
    { 0x22D8FE39, "Combat Pistol" },
    { 0x3656C8C1, "Stun Gun" },
    { 0x99AEEB3B, "Pistol .50" },
    { 0xBFD21232, "SNS Pistol" },
    { 0x88374054, "SNS Pistol Mk II" },
    { 0xD205520E, "Heavy Pistol" },
    { 0x83839C4, "Vintage Pistol" },
    { 0x47757124, "Flare Gun" },
    { 0xDC4DB296, "Marksman Pistol" },
    { 0xC1B3C3D1, "Heavy Revolver" },
    { 0xCB96392F, "Heavy Revolver Mk II" },
    { 0x97EA20B8, "Double Action Revolver" },
    { 0xAF3696A1, "Up-n-Atomizer" },
    { 0x2B5EF5EC, "Ceramic Pistol" },
    { 0x917F6C8C, "Navy Revolver" },
    { 0x57A4368C, "Perico Pistol" },
    { 0x1BC4FDB9, "WM 29 Pistol" },
    
    // Пулеметы и автоматы
    { 0x13532244, "Micro SMG" },
    { 0x2BE6766B, "SMG" },
    { 0x78A97CD0, "SMG Mk II" },
    { 0xEFE7E2DF, "Assault SMG" },
    { 0x0A3D4D34, "Combat PDW" },
    { 0xDB1AA450, "Machine Pistol" },
    { 0xBD248B55, "Mini SMG" },
    { 0x476BF155, "Unholy Hellbringer" },
    { 0x14E5AFD5, "Tactical SMG" },
    { 0x9D07F764, "MG" },
    { 0x7FD62962, "Combat MG" },
    { 0xDBBD7280, "Combat MG Mk II" },
    { 0x61012683, "Gusenberg Sweeper" },
    
    // Снайперские винтовки и дробовики
    { 0x05FC3C11, "Sniper Rifle" },
    { 0x0C472FE2, "Heavy Sniper" },
    { 0x0A914799, "Heavy Sniper Mk II" },
    { 0xC734385A, "Marksman Rifle" },
    { 0x6A6C02E0, "Marksman Rifle Mk II" },
    { 0x6E7DDDEC, "Precision Rifle" },
    { 0x1D073A89, "Pump Shotgun" },
    { 0x555AF99A, "Pump Shotgun Mk II" },
    { 0x7846A318, "Sawed-Off Shotgun" },
    { 0xE284C527, "Assault Shotgun" },
    { 0x9D61E50F, "Bullpup Shotgun" },
    { 0xA89CB99E, "Musket" },
    { 0x3AABBBAA, "Heavy Shotgun" },
    { 0xEF951FBB, "Double Barrel Shotgun" },
    { 0x12E82D3D, "Sweeper Shotgun" },
    { 0x5A96BA4, "Combat Shotgun" },
    
    // Автоматы и карабины
    { 0x394F415C, "Assault Rifle Mk II" },
    { 0x83BF0278, "Carbine Rifle" },
    { 0xFAD1F1C9, "Carbine Rifle Mk II" },
    { 0xAF113F99, "Advanced Rifle" },
    { 0xC0A3098D, "Special Carbine" },
    { 0x969C3D67, "Special Carbine Mk II" },
    { 0x7F229F94, "Bullpup Rifle" },
    { 0x84D6FAFD, "Bullpup Rifle Mk II" },
    { 0x624FE830, "Compact Rifle" },
    { 0x9D1F17E6, "Military Rifle" },
    { 0xC78D71B4, "Heavy Rifle" },
    { 0xD1D5F52B, "Tactical Rifle" },
    
    // Ракетницы и гранатометы
    { 0xB1CA77B1, "RPG" },
    { 0xA284510B, "Grenade Launcher" },
    { 0x4DD2DC56, "Grenade Launcher Smoke" },
    { 0x42BF8A85, "Minigun" },
    { 0x7F7497E5, "Firework Launcher" },
    { 0x6D544C99, "Railgun" },
    { 0x63AB0442, "Homing Launcher" },
    { 0x0781FE4A, "Compact Grenade Launcher" },
    { 0xB62D1F67, "Widowmaker" },
    { 0xDB26713A, "Compact EMP Launcher" },
    
    // Оружие ближнего боя
    { 0xD05F6A1F, "Brass Knuckles" },
    { 0x8D69B4C6, "Knife" },
    { 0x9B22DBAF, "Machete" },
    { 0xBD6D5E6A, "Hatchet" },
    { 0x3E48E8F4, "Battle Axe" },
    { 0x3AAB5F4D, "Pool Cue" },
    { 0x5CFB2B08, "Wrench" },
    { 0x88A8E2E0, "Hunting Knife" },
    { 0x7B5C6F9B, "Nightstick" },
    { 0xD0A9DFA3, "Nightingale" },
    { 0xA5F84E91, "Dagger" },
    { 0xDD53CE7E, "Fist" },
    { 0x848D0B0D, "Switchblade" },
    { 0x3F14A2B7, "Crowbar" },
    { 0x6D1C0F4F, "Fire Extinguisher" },
    { 0xCB0C3C9B, "Electric Lance" }
};


    private float CalculateDistance(Vector3 pos1, Vector3 pos2)
        {
            float dx = pos2.X - pos1.X;
            float dy = pos2.Y - pos1.Y;
            float dz = pos2.Z - pos1.Z;
            return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }


       [Command("teasfswgdsfg")]
       public void TestPlayerDeath(ExtPlayer player)
        {
            // HeavySniper
            uint weapon = 0x0C472FE2;

            // killer = это я
            ExtPlayer entityKiller = player;

            OnPlayerDeathHandler(player, entityKiller, weapon);
        }

        [ServerEvent(Event.PlayerDeath)]
        public void OnPlayerDeathHandler(ExtPlayer player, ExtPlayer entityKiller, uint weapon)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                sessionData.PositionCaptureOrBizwar = null;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var playerUUID = player.GetUUID();
                
                    DisconnectStatusManager.ClearCuffStatusByTarget(playerUUID);

                if (sessionData.KilledData.Killed != null)
                {
                    entityKiller = sessionData.KilledData.Killed;
                    weapon = sessionData.KilledData.Weapon;
                    sessionData.KilledData.Killed = null;
                }
                
                Trigger.ClientEvent(player, "setToRagdoll");

                Admin.onPlayerDeathHandler(player, entityKiller, weapon, player.Position);

                if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Binoculars))
                {
                    Trigger.ClientEvent(player, "binoculars.stop");
                    Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Binoculars);
                }

                try
                {
                    if (entityKiller.IsCharacterData() && Events.AirDrop.Repository.IsPlayerToEvents(player) && Events.AirDrop.Repository.IsPlayerToEvents(entityKiller))
                    {
                        Events.AirDrop.Repository.AirDropDeathHandler(player, entityKiller);
                    }
                }
                catch (Exception e)
                {
                    Log.Write($"onPlayerDeathHandler - AirDropTeamsInfoUpdate Exception: {e.ToString()}");
                }

                var killerCharacterData = entityKiller.GetCharacterData();
                var killerSessionData = entityKiller.GetSessionData();

                try
                {
                    if (killerCharacterData != null && killerSessionData != null && !Voice.Voice.isGov(entityKiller.GetFractionId()) && player != entityKiller)
                    {
                        if ((!entityKiller.HasSharedData("IS_MASK") || !entityKiller.GetSharedData<bool>("IS_MASK")) && (killerSessionData.InAirsoftLobby == -1) && killerSessionData.InTanksLobby == -1 && !killerSessionData.WarData.IsWarZone)
                        {
                            byte correctLevel = 2;
                            if (killerCharacterData.WantedLVL != null)
                            {
                                if (killerCharacterData.WantedLVL.Level + 2 >= 6) correctLevel = 6;
                                else correctLevel = (byte)(killerCharacterData.WantedLVL.Level + 2);
                            }

                            WantedLevel wantedLevel = new WantedLevel(correctLevel, LangFunc.GetText(LangType.Ru, DataName.Police), DateTime.Now, LangFunc.GetText(LangType.Ru, DataName.Murder));
                            Police.setPlayerWantedLevel(entityKiller, wantedLevel);
                        }
                    }
                }
                catch (Exception e)
                {
                    Log.Write($"onPlayerDeathHandler - setPlayerWantedLevel Exception: {e.ToString()}");
                }

                if (sessionData.InTanksLobby > -1)
                {
                    Events.TankRoyale.DeathCheck(player);
                    return;
                }

                if (sessionData.InAirsoftLobby >= 0)
                {
                    if (player.GetSharedData<int>("PlayerAirsoftTeam") == 0 || player.GetSharedData<int>("PlayerAirsoftTeam") == 1 || Events.Airsoft.AirsoftPlayerData.ContainsKey(player) && Events.Airsoft.AirsoftPlayerData[player].IsGunGamePlayer == true)
                    {
                        Events.Airsoft.DeathCheck(player, entityKiller, weapon);
                        return;
                    }
                    else
                    {
                        Events.Airsoft.DeathCheck(player, entityKiller, weapon);
                    }
                }
                if (EventSys.AdminEvent.EventState != 0 && EventSys.ExitFromMP(player))
                {                    
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MPfail), 7000);
                    return;
                }
                if (CarRoom.OnExitTestDrive (player, isDeath: true)) // Если вдруг что-то пойдёт не так и игрок в тест-драйве умрёт с GM'ом каким-то чудом.
                {
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TestDriveExpired), 5000);
                    return;
                }
                
                Chars.Repository.Event_PlayerDeath(player);
                
                if (World.War.Repository.OnPlayerDeath(player, entityKiller, weapon))
                   return;
                
                FractionCommands.onPlayerDeathHandler(player, entityKiller, weapon);
                SafeMain.onPlayerDeathHandler(player, entityKiller, weapon);
                Army.Event_PlayerDeath(player, entityKiller, weapon);
                Police.Event_PlayerDeath(player, entityKiller, weapon);
                Houses.HouseManager.Event_OnPlayerDeath(player, entityKiller, weapon);
              //   Jobs.Collector.Event_PlayerDeath(player, entityKiller, weapon);
               //  Jobs.Gopostal.Event_PlayerDeath(player, entityKiller, weapon);
                 EventSys.Event_PlayerDeath(player, entityKiller, weapon);
                 characterData.IsAlive = false;

                // Trigger.ClientEvent(player, "UpdateTime");

                if (characterData.DemorganTime >= 1 || characterData.ArrestTime >= 1)
                {
                    sessionData.DeathData.IsDying = true;
                    ReviveFunc(player);
                }
                else
                {
                    
               //     NAPI.Player.SpawnPlayer(player, player.Position);
                    /*NAPI.Task.Run(() =>
                    {
                        try
                        {
                            if (!player.IsCharacterData()) return;
                            Trigger.PlayAnimation(player, "dead", deadAnims[Main.rnd.Next(8)], 39);
                            // Trigger.ClientEventInRange(player.Position, 250f, "PlayAnimToKey", player, false, "dead");
                        }
                        catch (Exception e)
                        {
                            Log.Write($"DeathConfirm Task Exception: {e.ToString()}");
                        }
                    }, 500);*/
                    //
                     if (!sessionData.DeathData.IsDying)
                    {
                         DeathConfirm(player);

                        var fracId = player.GetFractionId();
                        
                        /*if ((Manager.FractionTypes[fracId] == FractionsType.Mafia && (MafiaWars.warIsGoing || MafiaWars.warStarting)) ||
                            (Manager.FractionTypes[fracId] == FractionsType.Gangs && (GangsCapture.captureIsGoing || GangsCapture.captureStarting)))
                        {
                            sessionData.DeathData.InDeath = true;
                            player.SetSharedData("InDeath", true);
                        }
                        else
                        {*/
                             sessionData.DeathData.InDeath = true;
                             player.SetSharedData("InDeath", true);
                            int medics = Manager.FractionMembersCount ((int) Models.Fractions.EMS);
                            if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Armybox) || Attachments.HasAttachment(player, Attachments.AttachmentsName.Medboxaz))
                            {
                                DropBox(player);
                            }

                        // Trigger.ClientEvent(player, "setToRagdoll");   

                        // if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Cuffs))
                        // {
                        //     Console.WriteLine("Cuffs123");
                        //     Attachments.AddAttachment(player, Attachments.AttachmentsName.Cuffs);
                        // }
            if (entityKiller == null)
                    {
                        // Обработка случая, когда killer == null, если это необходимо
                    }
                    else
                    {
                    // Получение информации о оружии
                    string weaponName = null;
                    if (Weapons.TryGetValue(weapon, out var name))
                    {
                        weaponName = name;
                    //    Console.WriteLine($"Name: {weaponName}");
                    }
                    else
                    {
                        weaponName = "Dead";
                    //    Console.WriteLine("Weapon not found.");
                    }

                    var uuid = entityKiller.GetUUID();
                    
                    var playerPosition = player.Position;
                    var killerPosition = entityKiller.Position;
                //    Console.WriteLine($"{entityKiller.Name}, {uuid}");

                    // Вычисление расстояния
                    float distance = CalculateDistance(playerPosition, killerPosition);
                 //   Console.WriteLine($"{distance}m");

                        if (entityKiller.IsCharacterData() && entityKiller != player)
                        {
                            // ctext, killer, uuid , weapon , dis
                            var ctext = LangFunc.GetText(LangType.Ru, DataName.YouAreDeadFromPlayer, entityKiller.Name, distance.ToString("F2")); // Пример с форматированием

                         //   Console.WriteLine($"Sending to client: Text: {ctext}, Name: {entityKiller.Name}, UUID: {uuid}, Weapon: {weaponName}, Distance: {distance}");

                            Trigger.ClientEvent(player, "openHospitalDialog", ctext, entityKiller.Name, uuid, weaponName, distance.ToString("F2"));

                          //  Console.WriteLine($"{entityKiller.Name}, {uuid}, {weaponName}, {distance}");

                            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вас убил UUID: {uuid}.", 10000);
                        }
                    
                        else 
                        {
                            var ctext = LangFunc.GetText(LangType.Ru, DataName.YouAreDeadFromPlayer, entityKiller.Name, distance.ToString("F2")); // Пример с форматированием
                            Trigger.ClientEvent(player, "openHospitalDialog", ctext, "Dead", uuid, weaponName, distance.ToString("F2"));
                        }
                        }
                    }

                }
            }
            catch (Exception e)
            {
                Log.Write($"onPlayerDeathHandler Exception: {e.ToString()}");
            }
        }

        public void DropBox(ExtPlayer player, uint boxType, string boxModel)
        {
            try
            {
                if (!Attachments.HasAttachment(player, boxType))
                {
              //      Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас нет ящика", 2000);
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
                Trigger.ClientEvent(player, "OffShowTextPostavka");
            }
            catch (Exception e)
            {
                Log.Write($"DropBox Exception: {e.ToString()}");
            }
        }

      //  [Command("dropbox2")]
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
                //Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас нет ящика", 2000);
            }

            Trigger.ClientEvent(player, "OffShowTextPostavka");
        }

        [CustomEvent("server:OnHospitalDialogCallback")]
        public void OnHospitalDialogCallback(ExtPlayer player, int state)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                
                if (!sessionData.DeathData.IsDying) return;
                
                if (!player.IsCharacterData()) return;
                
                if (sessionData.TimersData.DeathTimer != null)
                {
                    Timers.Stop(sessionData.TimersData.DeathTimer);
                    sessionData.TimersData.DeathTimer = null;
                }
                
                //Notify.Send(player, NotifyType.Alert, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.InfoDead), 15000) //old

                int reviveTimerMS = 300000;

                if (state == 1)
                {
                    Commands.RPChat("sb", player, LangFunc.GetText(LangType.Ru, DataName.BolnicaAdmNearWait));
                }
                
                if (state == 2)
                {
                    OnCallEms(player, true);
                    reviveTimerMS = 600000;
                    Players.Phone.Messages.Repository.AddSystemMessage(player, (int)DefaultNumber.Ems,LangFunc.GetText(LangType.Ru, DataName.SuccessCallMedic), DateTime.Now);
                    Commands.RPChat("sb", player, LangFunc.GetText(LangType.Ru, DataName.BolnicaAdmNearVrach));
                }
                else if (state == 3)
                {
                    reviveTimerMS = 60000;
                    //Trigger.SendToAdmins(1, LangFunc.GetText(LangType.Ru, DataName.BolnicaAdm, player.Name, player.Value));
                    Commands.RPChat("sb", player, LangFunc.GetText(LangType.Ru, DataName.BolnicaAdmNear));
                }
                
                Trigger.ClientEvent(player, "DeathTimer", reviveTimerMS);
                sessionData.TimersData.DeathTimer = Timers.StartOnce(reviveTimerMS, () => ReviveFunc(player), true);
            }
            catch (Exception e)
            {
                Log.Write($"OnHospitalDialogCallback Exception: {e.ToString()}");
            }
        }

        public static void DeathConfirm(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;

                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;

           //     Main.OnAntiAnim(player);
                //player.SetSharedData("vmuted", true);
                sessionData.DeathData.IsDying = true;
                sessionData.DeathData.IsReviving = false;
                characterData.IsAlive = false;
                characterData.CurPosition = (characterData.Gender == true) ? emsCheckpoints[1] : emsCheckpoints[2];
                Players.Phone.Call.Repository.OnPut(player);
                if (sessionData.TimersData.DeathTimer != null)
                {
                    Timers.Stop(sessionData.TimersData.DeathTimer);
                    sessionData.TimersData.DeathTimer = null;
                }
                //NAPI.Player.SpawnPlayer(player, player.Position);
                sessionData.TimersData.DeathTimer = Timers.StartOnce(60000, () => ReviveFunc(player), true);
                Notify.Send(player, NotifyType.Alert, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.InfoDead), 20000);
                Trigger.ClientEvent(player, "DeathTimer", 60000);
            }
            catch (Exception e)
            {
                Log.Write($"DeathConfirm Exception: {e.ToString()}");
            }
        }

        public static void ReviveFunc(ExtPlayer player, bool reviveonplace = false)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;

                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;

                if (!sessionData.DeathData.IsDying) return;

                if (sessionData.TimersData.DeathTimer != null)
                {
                    Timers.Stop(sessionData.TimersData.DeathTimer);
                    sessionData.TimersData.DeathTimer = null;
                }
                if (sessionData.DeathData.IsReviving) return;
                sessionData.DeathData.IsDying = false;
                if (EMSCalls.ContainsKey(player))
                {
                    var blip = EMSCalls[player];
                    if (blip != null && blip.Exists) 
                        blip.Delete();
                    
                    EMSCalls.Remove(player);
                }
                Trigger.ClientEvent(player, "freeze", false);
                Trigger.ClientEvent(player, "DeathTimer", false);
                player.SetSharedData("InDeath", false);
                Vector3 spawnPos;
                if (!reviveonplace)
                {
                    var spawnDimension = 0;
                    var fracId = player.GetFractionId();
                    if (characterData.DemorganTime >= 1)
                    {
                        spawnPos = Admin.DemorganPositions[Main.rnd.Next(55)] + new Vector3(0, 0, 1.12);
                        player.SetSkin(Admin.DemorganSkins[Main.rnd.Next(14)]);
                    }
                    else if (characterData.ArrestTime >= 1)
                    {
                        spawnPos = Police.PrisonPositionsaspa;
                        if (characterData.ArrestType == 1) spawnPos = Sheriff.FirstPrisonPosition;
                        else if (characterData.ArrestType == 2) spawnPos = Sheriff.SecondPrisonPosition;
                        else spawnPos = Police.PrisonPosition;
                    }
                    else if (fracId == (int) Models.Fractions.ARMY) 
                    {
                        spawnPos = Manager.FractionSpawns[14] + new Vector3(0, 0, 1.12);
                        spawnDimension = 0;
                    }
                    else if (fracId == (int) Models.Fractions.SHERIFF) spawnPos = Manager.FractionSpawns[18] + new Vector3(0, 0, 1.12);
                    else if (fracId == (int) Models.Fractions.FIB) spawnPos = Manager.FractionSpawns[(int) Models.Fractions.FIB] + new Vector3(0, 0, 1.12);
                    else spawnPos = (characterData.Gender == true) ? emsCheckpoints[1] : emsCheckpoints[2];
                    characterData.InCasino = false;
                    characterData.InsideGarageID = -1;
                    characterData.InsideHotelID = -1;
                    characterData.InsideOrganizationID = -1;
                    characterData.InsideHouseID = -1;
                    Trigger.Dimension(player, (uint)spawnDimension);

                    if (sessionData.CuffedData.Cuffed)
                    {
                        FractionCommands.unCuffPlayer(player, false);
                        sessionData.CuffedData.CuffedByCop = false;
                        sessionData.CuffedData.CuffedByMafia = false;
                    }

                }
                else spawnPos = player.Position + new Vector3(0, 0, 0.5);
                characterData.CurPosition = spawnPos;
                NAPI.Player.SpawnPlayer(player, spawnPos);
                Trigger.StopAnimation(player);
                if (characterData.DemorganTime <= 0) NAPI.Player.SetPlayerHealth(player, 20);
                else NAPI.Player.SetPlayerHealth(player, 3);
                characterData.IsAlive = true;
                sessionData.DeathData.InDeath = false;
                if (characterData.DemorganTime <= 0 && characterData.Unmute <= 0) player.SetSharedData("vmuted", false);
                Main.OffAntiAnim(player);
            }
            catch (Exception e)
            {
                Log.Write($"ReviveFunc Exception: {e.ToString()}");
            }
        }

        public static void payMedkit(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (sessionData.SellItemData.Buyer != player) return;
                var target = sessionData.SellItemData.Seller;
                var targetSessionData = target.GetSessionData();
                if (targetSessionData == null) return;
                int price = sessionData.SellItemData.Price;
                if (!target.IsCharacterData() || player.Position.DistanceTo(target.Position) > 2)
                {
                    sessionData.SellItemData = new SellItemData();
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouFarFromSeller), 3000);
                    return;
                }
                if (UpdateData.CanIChange(player, sessionData.SellItemData.Price, true) != 255)
                {
                    targetSessionData.SellItemData = new SellItemData();
                    sessionData.SellItemData = new SellItemData();
                    return;
                }
                ItemStruct item = Chars.Repository.isItem(target, "inventory", ItemId.HealthKit);
                if (item == null || item.Item.Count < 1)
                {
                    targetSessionData.SellItemData = new SellItemData();
                    sessionData.SellItemData = new SellItemData();
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MedicNoApteka), 3000);
                    return;
                }
                if (Chars.Repository.isFreeSlots(player, ItemId.HealthKit, 1) != 0)
                {
                    targetSessionData.SellItemData = new SellItemData();
                    sessionData.SellItemData = new SellItemData();
                    return;
                }
                Chars.Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.HealthKit);
                Chars.Repository.RemoveIndex(target, item.Location, item.Index, 1);

                var fractionData = Manager.GetFractionData((int) Models.Fractions.CITY);
                if (fractionData != null)
                    fractionData.Money += Convert.ToInt32(price * 0.85);
                
                MoneySystem.Wallet.Change(player, -price);
                MoneySystem.Wallet.Change(target, Convert.ToInt32(price * 0.15));
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouBuyApteka), 3000);
                Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouSellApteka, player.Value), 3000);
                targetSessionData.SellItemData = new SellItemData();
                sessionData.SellItemData = new SellItemData();
            }
            catch (Exception e)
            {
                Log.Write($"payMedkit Exception: {e.ToString()}");
            }
        }

        public static void payHeal(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return; 
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var target = sessionData.SellItemData.Seller;
                var targetSessionData = target.GetSessionData();
                if (targetSessionData == null) return;
                var targetCharacterData = target.GetCharacterData();
                if (targetCharacterData == null) return;
                int price = sessionData.SellItemData.Price;
                if (!target.IsCharacterData() || player.Position.DistanceTo(target.Position) > 2)
                {
                    sessionData.SellItemData = new SellItemData();
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouFarFromSeller), 3000);
                    return;
                }
                if (UpdateData.CanIChange(player, sessionData.SellItemData.Price, true) != 255)
                {
                    targetSessionData.SellItemData = new SellItemData();
                    sessionData.SellItemData = new SellItemData();
                    return;
                }
                if (NAPI.Player.IsPlayerInAnyVehicle(target) && NAPI.Player.IsPlayerInAnyVehicle(player))
                {
                    var pveh = (ExtVehicle)target.Vehicle;
                    var tveh = (ExtVehicle)player.Vehicle;
                    if (pveh != tveh)
                    {
                        targetSessionData.SellItemData = new SellItemData();
                        sessionData.SellItemData = new SellItemData();
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PlayerInOtherVehicle), 3000);
                        return;
                    }
                    var vehicleLocalData = pveh.GetVehicleLocalData();
                    if (vehicleLocalData != null)
                    {
                        if (vehicleLocalData.Access == VehicleAccess.Fraction && vehicleLocalData.Fraction == (int) Models.Fractions.EMS && (pveh.Model == NAPI.Util.GetHashKey("emsnspeedo") || pveh.Model == NAPI.Util.GetHashKey("emsroamer") || pveh.Model == NAPI.Util.GetHashKey("vapidse") || pveh.Model == (uint)VehicleHash.Ambulance || pveh.Model == (uint)VehicleHash.Frogger || pveh.Model == (uint)VehicleHash.Supervolito || pveh.Model == (uint)VehicleHash.Maverick || pveh.Model == (uint)VehicleHash.Lguard))
                        {
                            Notify.Send(target, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouHealSomeone, player.Value), 4000);
                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomeoneHealYou, target.Value), 4000);
                            Trigger.ClientEvent(player, "stopScreenEffect", "PPFilter");
                            NAPI.Player.SetPlayerHealth(player, 100);
                            MoneySystem.Wallet.Change(player, -price);
                            MoneySystem.Wallet.Change(target, price);
                            GameLog.Money($"player({characterData.UUID})", $"player({targetCharacterData.UUID})", price, $"payHeal");
                            targetSessionData.SellItemData = new SellItemData();
                            sessionData.SellItemData = new SellItemData();
                        }
                        else
                        {
                            targetSessionData.SellItemData = new SellItemData();
                            sessionData.SellItemData = new SellItemData();
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotEmsCar), 3000);
                            return;
                        }
                    }
                    return;
                }
                if (SafeZones.IsSafeZone(sessionData.InsideSafeZone, SafeZones.ZoneName.EMS) && SafeZones.IsSafeZone(targetSessionData.InsideSafeZone, SafeZones.ZoneName.EMS))
                {
                    BattlePass.Repository.UpdateReward(player, 15);
                    BattlePass.Repository.UpdateReward(player, 58);
                    Notify.Send(target, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouHealSomeone, player.Value), 4000);
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomeoneHealYou, target.Value), 4000);
                    target.AddTableScore(TableTaskId.Item20);
                    NAPI.Player.SetPlayerHealth(player, 100);
                    MoneySystem.Wallet.Change(player, -price);
                    MoneySystem.Wallet.Change(target, price);
                    GameLog.Money($"player({characterData.UUID})", $"player({targetCharacterData.UUID})", price, $"payHeal");
                    Trigger.ClientEvent(player, "stopScreenEffect", "PPFilter");
                    targetSessionData.SellItemData = new SellItemData();
                    sessionData.SellItemData = new SellItemData();
                    return;
                }
                targetSessionData.SellItemData = new SellItemData();
                sessionData.SellItemData = new SellItemData();
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotEmsCar), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"payHeal Exception: {e.ToString()}");
            }
        }
        
        [Interaction(ColShapeEnums.CallEmsMember)] 
        public static void OpenCallEmsMemberDialog(ExtPlayer player, int _) 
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
 
                Trigger.ClientEvent(player, "openDialog", "CallEmsMemberDialog", LangFunc.GetText(LangType.Ru, DataName.AreYouWantToCallGov)); 
            } 
            catch (Exception e) 
            { 
                Log.Write($"OpenCallEmsMemberDialog Exception: {e.ToString()}"); 
            } 
        }

        [Interaction(ColShapeEnums.FracEms)]
        public static void Open(ExtPlayer player, int index)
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
            else if (sessionData.DeathData.InDeath)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsDying), 3000);
                return;
            }
            else if (Main.IHaveDemorgan(player, true)) return;
            
            BattlePass.Repository.UpdateReward(player, 48);
            BattlePass.Repository.UpdateReward(player, 120);
            BattlePass.Repository.UpdateReward(player, 121);
            BattlePass.Repository.UpdateReward(player, 122);
            BattlePass.Repository.UpdateReward(player, 123);
            BattlePass.Repository.UpdateReward(player, 124);
            BattlePass.Repository.UpdateReward(player, 125);
            player.SelectQuest(new PlayerQuestModel("npc_fracems", 0, 0, false, DateTime.Now));
            Trigger.ClientEvent(player, "client.quest.open", index, "npc_fracems", 0, 0, 0);
        }
        [Interaction(ColShapeEnums.FracEmsVeterinarian)]
        public static void OpenVeterinarian(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) 
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null) 
                return;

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


            player.SelectQuest(new PlayerQuestModel("npc_pet", 0, 0, false, DateTime.Now));
            Trigger.ClientEvent(player, "client.quest.open", index, "npc_pet", 0, 0, 0);
        }
        public static void Perform(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;
            var characterData = player.GetCharacterData();
            if (characterData == null) return;
            if (NAPI.Player.GetPlayerHealth(player) > 99)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoNeedHeal), 3000);
                return;
            }
            if (sessionData.TimersData.HealTimer != null)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AlreadyHealing), 3000);
                return;
            }
            //Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.HealStarted), 7000);
           EventSys.SendCoolMsg(player,"Больница", "Лечение", $"{LangFunc.GetText(LangType.Ru, DataName.HealStarted)}", "", 5000); 
           BattlePass.Repository.UpdateReward(player, 15);
            BattlePass.Repository.UpdateReward(player, 58);
            sessionData.TimersData.HealTimer = Timers.Start(3750, () => healTimer(player), true);
            player.Health = 80;
        }
        [Interaction(ColShapeEnums.IsOpenStock)]
        public static void OnFractionEms(ExtPlayer player, int interact)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var memberFractionData = player.GetFractionMemberData();
                var fractionData = Manager.GetFractionData((int) Models.Fractions.EMS);
                switch (interact)
                {
                    case 1:
                        if (memberFractionData == null || memberFractionData.Id != (int) Models.Fractions.EMS)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotEMS), 3000);
                            return;
                        }
                        if (!sessionData.WorkData.OnDuty)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                            return;
                        }
                        if (fractionData == null || !fractionData.IsOpenStock)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                            return;
                        }
                        OpenHospitalStockMenu(player);
                        return;
                    case 2:
                        if (memberFractionData != null && memberFractionData.Id == (int) Models.Fractions.EMS) FractionClothingSets.OpenFractionClothingSetsMenu(player);
                        else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotEMS), 3000);
                        return;
                    /*case 3:
                        if (NAPI.Player.GetPlayerHealth(player) > 99)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не нуждаетесь в лечении", 3000);
                            break;
                        }
                        if (sessionData.TimersData.HealTimer != null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы уже лечитесь", 3000);
                            break;
                        }
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы начали лечение, но если вы отойдите слишком далеко, то лечение будет прервано", 3000);
                        sessionData.TimersData.HealTimer = Timers.Start(3750, () => healTimer(player), true);
                        return;*/
                    case 4:
                        OpenTattooDeleteMenu(player);
                        return;
                    case 5:
                        if (memberFractionData == null || memberFractionData.Id != (int) Models.Fractions.EMS)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotEMS), 3000);
                            break;
                        }
                        if (!player.IsInVehicle)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CarCantMoveAptekas), 3000);
                            break;
                        }
                        var vehicle = (ExtVehicle)player.Vehicle;
                        var vehicleLocalData = vehicle.GetVehicleLocalData();
                        if (vehicleLocalData != null)
                        {
                            if (!vehicleLocalData.CanMedKits)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CarCantMoveAptekas), 3000);
                                break;
                            }

                            int medCount = Chars.Repository.getCountItem(VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), ItemId.HealthKit);
                            if (medCount >= vMain.GetMaxSlots(vehicle.Model))
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxAptekas), 3000);
                                break;
                            }
                            int zagruz = 75 - medCount;
                            GameLog.FracLog(memberFractionData.Id, player.GetUUID(), -1, player.Name, "-1", $"HumaneLabs({zagruz})");

                            Fractions.Table.Logs.Repository.AddLogs(player, FractionLogsType.TakeMedkits, LangFunc.GetText(LangType.Ru, DataName.FillAptekas, zagruz));

                            Chars.Repository.AddNewItem(null, VehicleManager.GetVehicleToInventory(vehicle.NumberPlate), "vehicle", ItemId.HealthKit, zagruz, MaxSlots: vMain.GetMaxSlots(vehicle.Model), MaxWeight: vMain.GetMaxWeight(vehicle.Model));
                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FulledAptekas), 3000);
                        }
                        return;
                    case 6:
                        if (player.IsInVehicle) return;
                        if (player.Position.Z > 60)
                        {
                            if (sessionData.Following != null)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsFollowing), 3000);
                                return;
                            }
                            player.Position = emsCheckpoints[8] + new Vector3(0, 0, 1.12);
                            Main.PlayerEnterInterior(player, emsCheckpoints[8] + new Vector3(0, 0, 1.12));
                        }
                        else
                        {
                            if (memberFractionData == null || (memberFractionData.Id != (int) Models.Fractions.EMS && memberFractionData.Id != (int) Models.Fractions.CITY))
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotEMS), 3000);
                                break;
                            }
                            if (memberFractionData.Id == (int) Models.Fractions.CITY && memberFractionData.Rank <= (int) Models.Fractions.THELOST)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoDostup), 3000);
                                break;
                            }
                            if (sessionData.Following != null)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsFollowing), 3000);
                                return;
                            }
                            player.Position = emsCheckpoints[7] + new Vector3(0, 0, 1.12);
                            Main.PlayerEnterInterior(player, emsCheckpoints[7] + new Vector3(0, 0, 1.12));
                        }
                        return;
                    case 7:
                        if (memberFractionData == null || (memberFractionData.Id != (int) Models.Fractions.EMS && memberFractionData.Id != (int) Models.Fractions.CITY))
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotEMS), 3000);
                            break;
                        }
                        if (memberFractionData.Id == (int) Models.Fractions.CITY && memberFractionData.Rank <= 17)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoDostup), 3000);
                            break;
                        }
                        if (player.IsInVehicle) return;
                        if (player.Position.Z > 35)
                        {
                            if (sessionData.Following != null)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsFollowing), 3000);
                                return;
                            }
                            player.Position = emsCheckpoints[10] + new Vector3(0, 0, 1.12);
                            Main.PlayerEnterInterior(player, emsCheckpoints[10] + new Vector3(0, 0, 1.12));
                        }
                        else
                        {
                            if (sessionData.Following != null)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsFollowing), 3000);
                                return;
                            }
                            player.Position = emsCheckpoints[9] + new Vector3(0, 0, 1.12);
                            Main.PlayerEnterInterior(player, emsCheckpoints[9] + new Vector3(0, 0, 1.12));
                        }
                        return;
                }
            }
            catch (Exception e)
            {
                Log.Write($"OnFractionEms Exception: {e.ToString()}");
            }
        }

        private static void healTimer(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var accountData = player.GetAccountData();
                if (accountData == null) return;
                if (!player.IsCharacterData()) return;
                if (!SafeZones.IsSafeZone(sessionData.InsideSafeZone, SafeZones.ZoneName.EMS) || player.Health == 100)
                {
                    if (sessionData.TimersData.HealTimer != null)
                    {
                        Timers.Stop(sessionData.TimersData.HealTimer);
                        sessionData.TimersData.HealTimer = null;
                    }
                    Trigger.ClientEvent(player, "stopScreenEffect", "PPFilter");
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.HealEnded), 3000);
                    return;
                }
                switch (accountData.VipLvl)
                {
                    case 2:
                    case 3:
                        if (player.Health + 2 > 100) player.Health = 100;
                        else player.Health = player.Health + 2;
                        break;
                    case 4:
                    case 5:
                        if (player.Health + 3 > 100) player.Health = 100;
                        else player.Health = player.Health + 3;
                        break;
                    default:
                        if (player.Health + 1 > 100) player.Health = 100;
                        player.Health = player.Health + 1;
                        break;
                }
            }
            catch (Exception e)
            {
                Log.Write($"healTimer Exception: {e.ToString()}");
            }
        }
        #region menus
        public static void OpenHospitalStockMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                var fractionData = Fractions.Manager.GetFractionData((int) Fractions.Models.Fractions.EMS);
                if (fractionData == null)
                    return;

                var frameList = new FrameListData();
                frameList.Header = LangFunc.GetText(LangType.Ru, DataName.SkladEmsShtuk, fractionData.MedKits);
                frameList.Callback = callback_hospitalstock;
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.TakeApteka), "takemed"));
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.GetsApteka), "putmed"));
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.GetElektoshok), "tazer"));
                Players.Popup.List.Repository.Open(player, frameList); 
            }
            catch (Exception e)
            {
                Log.Write($"OpenHospitalStockMenu Exception: {e.ToString()}");
            }
        }
        private static void callback_hospitalstock(ExtPlayer player, object listItem)
        {
            try
            {
                if (!(listItem is string))
                    return;
                
                var memberFractionData = player.GetFractionMemberData();
                if (memberFractionData == null || memberFractionData.Id != (int) Models.Fractions.EMS)
                    return;
                
                var fractionData = Manager.GetFractionData(memberFractionData.Id);
                if (fractionData == null)
                    return;
                
                if (player.Position.DistanceTo(emsCheckpoints[3]) >= 5)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFarFromVidacha), 3000);
                    return;
                }
                switch (listItem)
                {
                    case "takemed":
                        if (!Manager.canGetWeapon(player, "Medkits")) return;
                        if (fractionData.MedKits <= 0)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"На складе не осталось аптечек", 3000);
                            return;
                        }
                        else if (Chars.Repository.isFreeSlots(player, ItemId.HealthKit, 1) != 0) return;
                        Chars.Repository.AddNewItem(player, $"char_{player.GetUUID()}", "inventory", ItemId.HealthKit);
                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы взяли аптечку. У Вас {Chars.Repository.getCountItem($"char_{player.GetUUID()}", ItemId.HealthKit)} штук", 3000);
                        fractionData.MedKits--;
                        fractionData.UpdateLabel();
                        GameLog.Stock(memberFractionData.Id, player.GetUUID(), player.Name, "medkit", 1, "out");
                        Fractions.Table.Logs.Repository.AddLogs(player, FractionLogsType.TakeMedkits, LangFunc.GetText(LangType.Ru, DataName.GetApteka));
                        break;
                    case "putmed":
                        ItemStruct ItemStruct = Chars.Repository.isItem(player, "inventory", ItemId.HealthKit);
                        if (ItemStruct == null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У Вас нет аптечек", 3000);
                            return;
                        }
                        Chars.Repository.RemoveIndex(player, ItemStruct.Location, ItemStruct.Index, 1);
                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы положили аптечку. У Вас осталось {Chars.Repository.getCountItem($"char_{player.GetUUID()}", ItemId.HealthKit)} штук", 3000);
                        fractionData.MedKits++;
                        fractionData.UpdateLabel();
                        GameLog.Stock(memberFractionData.Id, player.GetUUID(), player.Name, "medkit", 1, "in");
                        Fractions.Table.Logs.Repository.AddLogs(player, FractionLogsType.TakeMedkits, $"Положил на склад аптечку");
                        break;
                    case "tazer":
                        if (!Configs.FractionWeapons[8].ContainsKey("StunGun"))
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.ErrorDostupWeapon), 3000);
                            return;
                        }
                        if (memberFractionData.Rank < Configs.FractionWeapons[8]["StunGun"])
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoDostupWeapon), 3000);
                            return;
                        }

                        string serial = WeaponRepository.GetSerial(true, 8);
                        Fractions.Table.Logs.Repository.AddLogs(player, FractionLogsType.TakeSpecial, $"Создал StunGun ({serial})");
                        WeaponRepository.GiveWeapon(player, ItemId.StunGun, serial);
                        return;
                }

                //Menu.Item menuItem = new Menu.Item("header", Menu.MenuItem.Header);
                //menuItem.Text = $"Склад ({Stocks.fracStocks[(int) Models.Fractions.EMS].Medkits}шт)";
                //menu.Change(player, 0, menuItem);
            }
            catch (Exception e)
            {
                Log.Write($"callback_hospitalstock Exception: {e.ToString()}");
            }
        }

        public static void OpenTattooDeleteMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                
                var frameList = new FrameListData();
                frameList.Header = LangFunc.GetText(LangType.Ru, DataName.TattooSved);//LangFunc.GetText(LangType.Ru, DataName.SelectZoneTattoo)
                frameList.Callback = callback_tattoodelete;
                
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.Torso), "Torso"));
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.Head), "Head"));
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.LeftArm), "LeftArm"));
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.RightArm), "RightArm"));
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.LeftLeg), "LeftLeg"));
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.RightLeg), "RightLeg"));

                Players.Popup.List.Repository.Open(player, frameList); 
            }
            catch (Exception e)
            {
                Log.Write($"OpenTattooDeleteMenu Exception: {e.ToString()}");
            }
        }

        private static string[] TattooZonesNames = new string[6] { "торса", "головы", "левой руки", "правой руки", "левой ноги", "правой ноги" };
        private static void callback_tattoodelete(ExtPlayer player, object listItem)
        {
            try
            {
                if (!(listItem is string))
                    return;
                
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                
                var zone = Enum.Parse<TattooZones>((string)listItem);
                var custom = player.GetCustomization();
                if (custom == null)
                    return;
                
                if (custom.Tattoos[Convert.ToInt32(zone)].Count == 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У Вас нет татуировок в этой зоне", 3000);
                    return;
                }
                if (UpdateData.CanIChange(player, 300, true) != 255) return;
                MoneySystem.Wallet.Change(player, -300);
                GameLog.Money($"player({characterData.UUID})", $"server", 300, $"tattooRemove");
                
                var fractionData = Fractions.Manager.GetFractionData((int) Fractions.Models.Fractions.CITY);
                if (fractionData != null)
                    fractionData.Money += 150;

                foreach (Tattoo tattoo in custom.Tattoos[Convert.ToInt32(zone)])
                {
                    if (tattoo == null) continue;
                    Decoration decoration = new Decoration();
                    decoration.Collection = NAPI.Util.GetHashKey(tattoo.Dictionary);
                    decoration.Overlay = NAPI.Util.GetHashKey(tattoo.Hash);
                    player.RemoveDecoration(decoration);
                }

                custom.Tattoos[Convert.ToInt32(zone)] = new List<Tattoo>();
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы свели татуировки с " + TattooZonesNames[Convert.ToInt32(zone)], 3000);
            }
            catch (Exception e)
            {
                Log.Write($"callback_tattoodelete Exception: {e.ToString()}");
            }
        }
        #endregion
    }
}
