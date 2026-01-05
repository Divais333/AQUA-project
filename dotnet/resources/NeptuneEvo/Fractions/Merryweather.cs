using System;
using GTANetworkAPI;
using Localization;
using NeptuneEvo.Handles;
using NeptuneEvo.Core;
using Redage.SDK;
using NeptuneEvo.GUI;

using NeptuneEvo.Chars;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Players.Popup.List.Models;
using NeptuneEvo.Functions;
using NeptuneEvo.Table.Models;
using NeptuneEvo.VehicleData.LocalData.Models;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.Quests.Models;

namespace NeptuneEvo.Fractions
{
    class Merryweather : Script
    {
        private static readonly nLog Log = new nLog("Fractions.Merryweather");
        private static Vector3 StockPosition = new Vector3(118.78607, -729.3473, 242.15198);
        public static Vector3 GunsPosition = new Vector3(120.03433, -726.8909, 242.15198);
        public static Vector3 CloakroomPosition = new Vector3(149.38002, -759.5788, 242.15195);
        private static Vector3 CloakroomSpecialPosition = new Vector3(2072.9485, 2987.4739, -67.70155);
        private static Vector3 ArrestPosition = new Vector3(462.65753, -997.70874, 24.914713);
        private static Vector3 ArrestPositionsaspa = new Vector3(1688.2034, 2585.197, 45.908012);
        public static Vector3[] Coords = new Vector3[3]
        {
            new Vector3(2036.511, 2941.482, -63.021739), // Колшэйп входа на другой этаж // 2036.511, 2941.482, -61.90174
            new Vector3(2157.496, 2921.067, -82.19534), // Колшэйп изнутри этажа, чтобы вернуться назад // 2157.496, 2921.067, -81.07534
            new Vector3(2038.304, 2935.693, -62.90551), // Колшэйп раздевалки :yes:
        };

        public static Vector3[] CoordsToLift = new Vector3[4]
        {
            new Vector3(-144.151, -576.9016, 31.42646),
            new Vector3(2151.268, 2920.965, -62.899879),
            new Vector3(-133.7187, -584.309, 200.7373),
            new Vector3(1048.357, -3097.174, -39.99794),
        };

        private static int PedSecretaryId = 0;

        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                Main.CreateBlip(new Main.BlipData(526, "IAA", GunsPosition, 38, true));

                CustomColShape.CreateCylinderColShape(ArrestPosition, 6, 3, 0, ColShapeEnums.FractionPolicArrest, 0);
                CustomColShape.CreateCylinderColShape(ArrestPositionsaspa, 7, 3, 0, ColShapeEnums.FractionPolicArrestsaspa, 0);
                //CustomColShape.CreateCylinderColShape(policeCheckpoints[1], 1, 2, 0, ColShapeEnums.FractionMerryweather, 1);

                CustomColShape.CreateCylinderColShape(CloakroomPosition, 1, 2, 0, ColShapeEnums.FractionMerryweather, 2);
                NAPI.Marker.CreateMarker(30, CloakroomPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(CloakroomSpecialPosition, 1, 2, 0, ColShapeEnums.FractionMerryweather, 3);
                NAPI.Marker.CreateMarker(30, CloakroomSpecialPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));

                //CustomColShape.CreateCylinderColShape(policeCheckpoints[7], 1, 2, 0, ColShapeEnums.FractionMerryweather, 4);
                CustomColShape.CreateCylinderColShape(StockPosition, 1, 2, 0, ColShapeEnums.FractionMerryweather, 5);
                NAPI.Marker.CreateMarker(20, StockPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));

                //                CustomColShape.CreateCylinderColShape(VehicleBoostPosition, 3, 5, 1, ColShapeEnums.FractionMerryweather, 6);
                //                NAPI.Marker.CreateMarker(44, VehicleBoostPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220), dimension: 1);



                //               Ped ped = PedSystem.Repository.CreateQuest("s_m_y_cop_01", new Vector3(441.88885, -981.0362, 30.689314), 89.897484f, title: "~y~NPC~w~ Офицер Энтони\nДежурный", colShapeEnums: ColShapeEnums.FracPolic); // new 440.2257, -978.9015, 30.689318 old 442.6866f, -981.88605f, 30.689486f
                //                PedSecretaryId = ped.Value;
                //                ExtPed extPed2 = PedSystem.Repository.CreateQuest("ig_prolsec_02", new Vector3(1687.8705, 2588.1404, 45.90805), -87.58191f, title: "~y~NPC~w~ Надзиратель\n/arrest id");
                PedSystem.Repository.CreateQuest("s_m_m_fibsec_01", new Vector3(120.03433, -726.8909, 242.15198), 90.13812f, title: "~y~NPC~w~ Агент Роберт\nСкладской", colShapeEnums: ColShapeEnums.FracMerryweather);
                //                PedSystem.Repository.CreateQuest("s_f_y_cop_01", new Vector3(437.73935, -980.2533, 30.689327), 140.0675f, title: "~y~NPC~w~ Офицер Лиса\nВызвать сотрудника", colShapeEnums: ColShapeEnums.CallPoliceMember);
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }

        public static void OpenLiftMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Trigger.ClientEvent(player, "openlift", 1, "fraction.lift.merryweather");
            }
            catch (Exception e)
            {
                Log.Write($"OpenLiftMenu Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.FracMerryweather)]
        public static void Open(ExtPlayer player, int index)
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
            if (PedSecretaryId == index)
            {
                BattlePass.Repository.UpdateReward(player, 47);
                player.SelectQuest(new PlayerQuestModel("npc_fracmerry", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_fracmerry", 0, 0, 0);
            }
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.MERRYWEATHER)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoIAA), 3000);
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
                OpenMerryweatherGunMenu(player);
                return;
            }
        }

        public static void Perform(ExtPlayer player)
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

        [Interaction(ColShapeEnums.FractionMerryweather)]
        public static void OnFractionMerryweather(ExtPlayer player, int interact)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;


                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.MERRYWEATHER)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoIAA), 3000);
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
                        OpenSpecialMerryweatherMenu(player);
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
                        sessionData.OnFracStock = 17;
                        Chars.Repository.LoadOtherItemsData(player, "Fraction", "17", 5, Chars.Repository.InventoryMaxSlots["Fraction"], MaxWeight: Chars.Repository.InventoryMaxWeight["Fraction"]);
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
                            if (vehicleLocalData.Access == VehicleAccess.Fraction && vehicleLocalData.Fraction == (int)Models.Fractions.MERRYWEATHER)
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
                Log.Write($"OnFractionMerryweather Exception: {e.ToString()}");
            }
        }

        public static bool is_warg = false;

        #region menus
        public static void OpenMerryweatherGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Manager.OpenFractionSM(player, "merry");
            }
            catch (Exception e)
            {
                Log.Write($"OpenMerryweatherGunMenu Exception: {e.ToString()}");
            }
        }

        public static void OpenSpecialMerryweatherMenu(ExtPlayer player)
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
                if (player.Position.DistanceTo(CloakroomSpecialPosition) >= 6)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFarFromVidacha), 3000);
                    return;
                }
                if (player.GetFractionId() != (int)Models.Fractions.MERRYWEATHER) return;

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
                Log.Write($"OpenSpecialMerryweatherMenu Exception: {e.ToString()}");
            }
        }

        [CustomEvent("fraction.lift.merryweather")]
        public static void callback_lift(ExtPlayer player, int floor)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (player.IsInVehicle) return;

                if (sessionData.Following != null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsFollowing), 5000);
                    return;
                }
                string data = (characterData.Gender) ? "128_0_true" : "98_0_false";

                if (player.GetFractionId() != (int)Models.Fractions.MERRYWEATHER && Chars.Repository.isItem(player, "inventory", ItemId.Jewelry, data) == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsBadgeFIBorPD), 5000);
                    return;
                }
                NAPI.Entity.SetEntityPosition(player, CoordsToLift[floor] + new Vector3(0, 0, 1.12));
                Main.PlayerEnterInterior(player, CoordsToLift[floor] + new Vector3(0, 0, 1.12));
            }
            catch (Exception e)
            {
                Log.Write($"callback_lift Exception: {e.ToString()}");
            }
        }
        #endregion
    }
}
