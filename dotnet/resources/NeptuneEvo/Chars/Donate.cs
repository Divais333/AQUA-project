using GTANetworkAPI;
using NeptuneEvo.Handles;
using NeptuneEvo.Accounts;
using System.Linq;
using NeptuneEvo.Players.Models;

using NeptuneEvo.Players;

using NeptuneEvo.Character.Models;

using NeptuneEvo.Character;

using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core;
using NeptuneEvo.MoneySystem;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GTANetworkMethods;
using Localization;
using NeptuneEvo.Functions;
using NeptuneEvo.Players.Phone.Messages.Models;
using NeptuneEvo.Houses;
using NeptuneEvo.Utils;

namespace NeptuneEvo.Chars
{
    class Donate : Script
    {
        private static readonly nLog Log = new nLog("Chars.Donate");

        public static string SetUnique(string Unique)
        {
            if (Unique == null || Unique.Split('_').Length < 2)
            {
                Random rand = new Random();
                string category = "packages";
                int index = rand.Next(0, 10);
                /*if (rand.Next(0, 100) > 50)
                {
                    category = "cases";
                    index = rand.Next(3, 9);
                }*/


                category = "cases";
                index = rand.Next(3, 9);

                Unique = $"{category}_{index}_0";
            }

            return Unique;
        }

        public static int GetPrice(string Unique, string category, int index, int price)
        {
            try
            {
                if (Unique != null && Unique.Split('_').Length > 1 && Unique.Split("_")[0] == category &&
                    Convert.ToInt32(Unique.Split("_")[1]) == index && Convert.ToInt32(Unique.Split("_")[2]) == 0)
                {
                    price = Convert.ToInt32(price * 0.7);
                }

                return price;
            }
            catch (Exception e)
            {
                Log.Write($"GetPrice Exception: {e.ToString()}");
                return price;
            }
        }

        public static void UpdatePrice(ExtPlayer player, string category, int index, int price)
        {
            try
            {

                var accountData = player.GetAccountData();

                if (accountData == null) return;

                if (accountData.Unique != null && accountData.Unique.Split('_').Length > 1 &&
                    accountData.Unique.Split("_")[0] == category &&
                    Convert.ToInt32(accountData.Unique.Split("_")[1]) == index &&
                    Convert.ToInt32(accountData.Unique.Split("_")[2]) == 0)
                {
                    accountData.Unique = $"{accountData.Unique.Split("_")[0]}_{accountData.Unique.Split("_")[1]}_1";
                    Trigger.ClientEvent(player, "client.accountStore.Unique", accountData.Unique, true);
                    price = Convert.ToInt32(price * 0.7);
                }

                UpdateData.RedBucks(player, price, LangFunc.GetText(LangType.Ru, DataName.DonShopBought));
            }
            catch (Exception e)
            {
                Log.Write($"GetPrice Exception: {e.ToString()}");
                return;
            }
        }

        public static void UpdatePriceAC(ExtPlayer player, string category, int index, int price)
        {
            try
            {

                var accountData = player.GetAccountData();

                if (accountData == null) return;

                if (accountData.Unique != null && accountData.Unique.Split('_').Length > 1 &&
                    accountData.Unique.Split("_")[0] == category &&
                    Convert.ToInt32(accountData.Unique.Split("_")[1]) == index &&
                    Convert.ToInt32(accountData.Unique.Split("_")[2]) == 0)
                {
                    accountData.Unique = $"{accountData.Unique.Split("_")[0]}_{accountData.Unique.Split("_")[1]}_1";
                    Trigger.ClientEvent(player, "client.accountStore.Unique", accountData.Unique, true);
                    price = Convert.ToInt32(price * 0.7);
                }

                UpdateData.Aquacoins(player, price, LangFunc.GetText(LangType.Ru, DataName.DonShopBought));
            }
            catch (Exception e)
            {
                Log.Write($"GetPrice Exception: {e.ToString()}");
                return;
            }
        }

        public static DonatePremiumData[] DonatesPremiumData = {
            new DonatePremiumData
            {
                Price = 15000,
                GiveRb = 150,
                GiveMoney = 20000
            },
            new DonatePremiumData
            {
                Price = 1500,
                GiveRb = 0,
                GiveMoney = 50
            },
            new DonatePremiumData
            {
                Price = 3500,
                GiveRb = 0,
                GiveMoney = 70
            },
            new DonatePremiumData
            {
                Price = 5000,
                GiveRb = 0,
                GiveMoney = 110
            },
            new DonatePremiumData
            {
                Price = 10000,
                GiveRb = 0,
                GiveMoney = 200
            },
        };

        public static int AddPayment(int id)
        {
            if (id == 0 || id >= DonatesPremiumData.Length)
                return 0;

            return DonatesPremiumData[id].GiveMoney;
        }

        [CustomEvent("server.donate.buy.premium")]
        public void BuyPremium(ExtPlayer player, int id)
        {
            try
            {
                if (!player.IsCharacterData()) return;

                var accountData = player.GetAccountData();

                if (accountData == null) return;

                switch (id)

                {

                    case 0:// Подписка

                        if (accountData.isSubscribe)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SubAlreadyBuy), 3000);

                            return;

                        }

                        int price = DonatesPremiumData[0].Price;

                        if (accountData.Aquacoins < price)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);

                            return;

                        }

                        accountData.isSubscribe = true;

                        accountData.SubscribeEndTime = DateTime.Now.AddDays(30);

                        UpdateData.Aquacoins(player, -price, LangFunc.GetText(LangType.Ru, DataName.SubBought));

                        RewardSubscribe(player);

                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouBoughtSub), 3000);

                        break;

                    case 1:// Type.SilverVIP:

                        if (accountData.VipLvl >= 1)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AlreadyBoughtVIP), 3000);

                            return;

                        }

                        if (accountData.Aquacoins < DonatesPremiumData[1].Price)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);

                            return;

                        }

                        UpdateData.Aquacoins(player, -DonatesPremiumData[1].Price, msg: LangFunc.GetText(LangType.Ru, DataName.BoughtSilverVIP));

                        accountData.VipLvl = 1;

                        accountData.VipDate = DateTime.Now.AddDays(30);

                        //Repository.PlayerStats(player);

                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BuySilverVIP), 3000);

                        break;

                    case 2:// Type.GoldVIP:

                        if (accountData.VipLvl >= 1)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AlreadyBoughtVIP), 3000);

                            return;

                        }

                        if (accountData.Aquacoins < DonatesPremiumData[2].Price)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);

                            return;

                        }

                        UpdateData.Aquacoins(player, -DonatesPremiumData[2].Price, msg: LangFunc.GetText(LangType.Ru, DataName.BoughtGoldVIP));

                        accountData.VipLvl = 2;

                        accountData.VipDate = DateTime.Now.AddDays(30);

                        //Repository.PlayerStats(player);

                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BuyGoldVIP), 3000);

                        break;

                    case 3:// Type.PlatinumVIP:

                        if (accountData.VipLvl >= 1)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AlreadyBoughtVIP), 3000);

                            return;

                        }

                        if (accountData.Aquacoins < DonatesPremiumData[3].Price)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);

                            return;

                        }

                        UpdateData.Aquacoins(player, -DonatesPremiumData[3].Price, msg: LangFunc.GetText(LangType.Ru, DataName.BoughtPlatinumVIP));

                        accountData.VipLvl = 3;

                        accountData.VipDate = DateTime.Now.AddDays(30);

                        //Repository.PlayerStats(player);

                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BuyPlatinumVIP), 3000);

                        break;

                    case 4:// Type.DiamondVIP:

                        if (accountData.VipLvl >= 1)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AlreadyBoughtVIP), 3000);

                            return;

                        }

                        if (accountData.Aquacoins < DonatesPremiumData[4].Price)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);

                            return;

                        }

                        UpdateData.Aquacoins(player, -DonatesPremiumData[4].Price, LangFunc.GetText(LangType.Ru, DataName.BoughtDiamondVIP));

                        accountData.VipLvl = 4;

                        accountData.VipDate = DateTime.Now.AddDays(30);

                        //Repository.PlayerStats(player);

                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BuyDiamondVIP), 3000);

                        break;
                }

            }

            catch (Exception e)

            {

                Log.Write($"BuyPremium Exception: {e.ToString()}");

            }
        }
        [CustomEvent("server.donate.reward")]
        public void RewardSubscribe(ExtPlayer player)
        {
            try

            {

                var accountData = player.GetAccountData();

                if (accountData == null) return;

                if (!accountData.isSubscribe)

                {

                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSubscription), 3000);

                    return;

                }

                else if (accountData.SubscribeTime > DateTime.Now)

                {

                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.Only24hPrize), 3000);

                    return;

                }

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                int moneyCash = DonatesPremiumData[0].GiveMoney;

                Wallet.Change(player, moneyCash);

                GameLog.Money($"system", $"player({characterData.UUID})", moneyCash, $"rewardSubscribe");



                int donateCash = DonatesPremiumData[0].GiveRb;

                UpdateData.RedBucks(player, donateCash, msg: LangFunc.GetText(LangType.Ru, DataName.SubBonus));

                accountData.SubscribeTime = DateTime.Now.AddDays(1);

                Repository.AddNewItemWarehouse(player, ItemId.Case5, 1);

                Trigger.ClientEvent(player, "client.accountStore.Subscribe", JsonConvert.SerializeObject(accountData.SubscribeTime));

            }

            catch (Exception e)

            {

                Log.Write($"RewardSubscribe Exception: {e.ToString()}");

            }
        }

        [CustomEvent("server.donate.load")]
        public void LoadPack(ExtPlayer player)
        {
            if (!player.IsCharacterData()) return;

            Trigger.ClientEvent(player, "client.donate.init",
                JsonConvert.SerializeObject(DonatesPremiumData),
                JsonConvert.SerializeObject(Main.DonatePack.PriceRB), JsonConvert.SerializeObject(Main.DonatePack.List),
                Chars.Repository.RoulleteCategoryListJson, JsonConvert.SerializeObject(Repository.RouletteCasesDataJson));
        }

        [CustomEvent("server.donate.buy.set")]
        public void BuySet(ExtPlayer player, int id)
        {

            try

            {

                var accountData = player.GetAccountData();

                if (accountData == null) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                switch (id)

                {

                    case 0: //Type.BagOnFoot:

                        {



                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[0]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }
                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "Casco") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case3, 2) == -1) // КЕЙС

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[0]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[0]);

                            if (accountData.VipLvl != 2) accountData.VipDate = DateTime.Now.AddDays(5);

                            else accountData.VipDate = accountData.VipDate.AddDays(5);

                            accountData.VipLvl = 2;

                            UpdateData.Exp(player, 30);

                            characterData.Licenses[1] = true; // легковой

                            characterData.Licenses[7] = true; // мед

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NaHodDonPack, Main.DonatePack.PriceRB[0]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.NaHodDonPack, Main.DonatePack.PriceRB[0]));

                            break;

                        }

                    case 1: //Type.BagStart:

                        {

                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[1]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }
                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Mask, 1, "208_0_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[1]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[1]);

                            if (accountData.VipLvl != 2) accountData.VipDate = DateTime.Now.AddDays(7);

                            else accountData.VipDate = accountData.VipDate.AddDays(7);

                            accountData.VipLvl = 2;

                            characterData.Licenses[1] = true; // легковой

                            characterData.Licenses[7] = true; // мед

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "Iwagen") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case4, 5) == -1) // КЕЙС

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            UpdateData.Exp(player, 35);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.StarterDonPack, Main.DonatePack.PriceRB[1]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.StarterDonPack, Main.DonatePack.PriceRB[1]));

                            break;

                        }

                    case 2: //Type.BagAdvanced:

                        {

                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[2]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "MarkII") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }
                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Mask, 1, "197_1_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case5, 5) == -1) // КЕЙС ПОТОМ ГЛЯНУТЬ

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }



                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[2]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[2]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(2);

                            else accountData.VipDate = accountData.VipDate.AddDays(2);

                            accountData.VipLvl = 3;



                            characterData.Licenses[1] = true; // легковой

                            characterData.Licenses[7] = true; // мед

                            characterData.Licenses[6] = true; // gun lic



                            UpdateData.Exp(player, 40);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PromotedDonPack, Main.DonatePack.PriceRB[2]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.PromotedDonPack, Main.DonatePack.PriceRB[2]));

                            break;

                        }

                    case 3: //Type.BagCharged:

                        {

                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[3]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "Jeepsrt8") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Mask, 1, "213_0_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }
                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case6, 2) == -1) // КЕЙС ПОТОМ ГЛЯНУТЬ

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }


                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[3]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[3]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(5); // ВИПКУ ГЛЯНУТЬ

                            else accountData.VipDate = accountData.VipDate.AddDays(5);

                            accountData.VipLvl = 3;



                            characterData.Licenses[4] = true; // helicopter

                            characterData.Licenses[5] = true; // самолет

                            characterData.Licenses[6] = true; // gun lic



                            UpdateData.Exp(player, 70);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.LoadedDonPack, Main.DonatePack.PriceRB[3]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.LoadedDonPack, Main.DonatePack.PriceRB[3]));

                            break;

                        }

                    case 4: //Type.BagGoodStart:

                        {

                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[4]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            int vehiclesCount = VehicleManager.GetVehiclesCarCountToPlayer(player.Name);

                            if (vehiclesCount >= Houses.GarageManager.MaxGarageCars)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 6000);

                                return;

                            }

                            var house = Houses.HouseManager.GetHouse(player, true);

                            if (house != null)
                            {
                                var garage = house.GetGarageData();
                                if (garage == null || vehiclesCount >= Houses.GarageManager.GarageTypes[garage.Type].MaxCars)
                                {
                                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 3000);
                                    return;
                                }
                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[4]);

                            VehicleManager.Create(player, "Komoda", new Color(225, 225, 225), new Color(225, 225, 225));

                            Wallet.Change(player, Main.DonatePack.GiveMoney[4]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(30);

                            else accountData.VipDate = accountData.VipDate.AddDays(30);

                            accountData.VipLvl = 3;

                            UpdateData.Exp(player, 35);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.GoodStartDonPack, Main.DonatePack.PriceRB[4]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.GoodStartDonPack, Main.DonatePack.PriceRB[4]));

                            break;

                        }

                    case 5: //Type.BagBigPlans:

                        {

                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[5]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[5]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[5]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(45);

                            else accountData.VipDate = accountData.VipDate.AddDays(45);

                            accountData.VipLvl = 3;

                            characterData.Licenses[4] = true;

                            characterData.Licenses[5] = true;

                            UpdateData.Exp(player, 30);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BigPlansDonPack, Main.DonatePack.PriceRB[5]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.BigPlansDonPack, Main.DonatePack.PriceRB[5]));

                            break;

                        }

                    case 6: //Type.BagFatCheck:

                        {

                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[6]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case6, 5) == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Bag, 1, "92_0_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "MLEvoX") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[6]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[6]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(7);

                            else accountData.VipDate = accountData.VipDate.AddDays(7);

                            accountData.VipLvl = 3;



                            characterData.Licenses[4] = true; // helicopter

                            characterData.Licenses[5] = true; // самолет

                            characterData.Licenses[6] = true; // gun lic

                            characterData.Licenses[8] = true; // paramedic


                            UpdateData.Exp(player, 150);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BigCheckDonPack, Main.DonatePack.PriceRB[6]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.BigCheckDonPack, Main.DonatePack.PriceRB[6]));

                            break;

                        }

                    case 7: //Type.BagExcellentStart:

                        {

                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[7]))
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);
                                return;
                            }

                            int vehiclesCount = VehicleManager.GetVehiclesCarCountToPlayer(player.Name);

                            if (vehiclesCount >= Houses.GarageManager.MaxGarageCars)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 6000);
                                return;
                            }

                            var house = Houses.HouseManager.GetHouse(player, true);

                            if (house != null)
                            {
                                var garage = house.GetGarageData();

                                if (garage == null || vehiclesCount >= Houses.GarageManager.GarageTypes[garage.Type].MaxCars)
                                {
                                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 3000);
                                    return;
                                }
                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[7]);

                            VehicleManager.Create(player, "Pariah", new Color(225, 225, 225), new Color(225, 225, 225));

                            Wallet.Change(player, Main.DonatePack.GiveMoney[7]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(60);

                            else accountData.VipDate = accountData.VipDate.AddDays(60);

                            accountData.VipLvl = 3;

                            UpdateData.Exp(player, 45);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.GreatDonPack, Main.DonatePack.PriceRB[7]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.GreatDonPack, Main.DonatePack.PriceRB[7]));

                            break;

                        }

                    case 8: //Type.BagLegend:

                        {

                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[8]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }


                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "DodgeViper") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Bag, 1, "118_0_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case7, 5) == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[8]);


                            Wallet.Change(player, Main.DonatePack.GiveMoney[8]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(15);

                            else accountData.VipDate = accountData.VipDate.AddDays(15);


                            characterData.Licenses[4] = true; // helicopter

                            characterData.Licenses[5] = true; // самолет

                            characterData.Licenses[6] = true; // gun lic

                            characterData.Licenses[8] = true; // paramedic

                            accountData.VipLvl = 3;


                            var number = Players.Phone.Sim.Repository.GenerateSimCard(10000, 99999);

                            Chars.Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.SimCard, 1, number.ToString());

                            UpdateData.Exp(player, 230);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.LegendPackDon, Main.DonatePack.PriceRB[8]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.LegendPackDon, Main.DonatePack.PriceRB[8]));

                            break;

                        }

                    case 9: //Type.BagPerfectStart:

                        {

                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[9]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            int vehiclesCount = VehicleManager.GetVehiclesCarCountToPlayer(player.Name);

                            if (vehiclesCount >= Houses.GarageManager.MaxGarageCars)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 6000);

                                return;

                            }

                            var house = Houses.HouseManager.GetHouse(player, true);

                            if (house != null)

                            {

                                var garage = house.GetGarageData();

                                if (garage == null || vehiclesCount >= Houses.GarageManager.GarageTypes[garage.Type].MaxCars)

                                {

                                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 3000);

                                    return;

                                }

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[9]);

                            VehicleManager.Create(player, "Neon", new Color(225, 225, 225), new Color(225, 225, 225));

                            var number = Players.Phone.Sim.Repository.GenerateSimCard(10000, 99999);

                            Chars.Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.SimCard, 1, number.ToString());

                            Wallet.Change(player, Main.DonatePack.GiveMoney[9]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(120);

                            else accountData.VipDate = accountData.VipDate.AddDays(120);

                            accountData.VipLvl = 3;

                            UpdateData.Exp(player, 60);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BuyDonateGreatStart, Main.DonatePack.PriceRB[9]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.BuyDonateGreatStart, Main.DonatePack.PriceRB[9]));

                            break;

                        }

                    case 10: //Type.BagDaddy: +

                        {

                            if (accountData.RedBucks < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[10]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Hat, 1, "210_0_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "Lambo580") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[10]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[10]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(30);
                            else accountData.VipDate = accountData.VipDate.AddDays(30);

                            accountData.VipLvl = 3;

                            var number = Players.Phone.Sim.Repository.GenerateSimCard(1000, 9999);

                            Chars.Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.SimCard, 1, number.ToString());

                            characterData.Licenses[4] = true; // helicopter

                            characterData.Licenses[5] = true; // самолет

                            characterData.Licenses[6] = true; // gun lic

                            characterData.Licenses[8] = true; // paramedic


                            UpdateData.Exp(player, 350);

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case14, 2) == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }
                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case15, 1) == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно приобрели набор «Батя»!", 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, $"Куплен набор «Батя» (-{Main.DonatePack.GiveMoney[10]} RedBucks)");

                            break;

                        }

                    default:

                        // Not supposed to end up here. 
                        break;

                }

            }

            catch (Exception e)

            {

                Log.Write($"BuySet Exception: {e.ToString()}");

            }
        }

        [CustomEvent("server.donate.buy.set.ac")]
        public void BuySetAC(ExtPlayer player, int id)
        {

            try

            {

                var accountData = player.GetAccountData();

                if (accountData == null) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
//Console.WriteLine("123");
                switch (id)

                {

                    case 0: //Type.BagOnFoot:

                        {

                         

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[0]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }
                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "Casco") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case3, 2) == -1) // КЕЙС

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[0]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[0]);

                            if (accountData.VipLvl != 2) accountData.VipDate = DateTime.Now.AddDays(5);

                            else accountData.VipDate = accountData.VipDate.AddDays(5);

                            accountData.VipLvl = 2;

                            UpdateData.Exp(player, 30);

                            characterData.Licenses[1] = true; // легковой

                            characterData.Licenses[7] = true; // мед

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NaHodDonPack, Main.DonatePack.PriceRB[0]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.NaHodDonPack, Main.DonatePack.PriceRB[0]));

                            break;

                        }

                    case 1: //Type.BagStart:

                        {
                            Console.WriteLine("53453");

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[1]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            if (!NeptuneEvo.Core.Armor.ArmorManager.AddArmor(player, "army.armor.2"))
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Данный бронежилет уже есть в планшете, упакуйте что бы купить еще!", 3000);
                                return;
                            }

                            NeptuneEvo.Core.Armor.ArmorManager.AddArmor(player, "army.armor.2");

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[1]);


                            Chars.Repository.AddNewItemWarehouse(player, ItemId.Mask, 1, "362_0_True");
                            Chars.Repository.AddNewItemWarehouse(player, ItemId.Leg, 1, "59_9_True");
                            Chars.Repository.AddNewItemWarehouse(player, ItemId.Feet, 1, "220_0_True");
                            Chars.Repository.AddNewItemWarehouse(player, ItemId.Top, 1, "697_1_True");
                            Chars.Repository.AddNewItemWarehouse(player, ItemId.Bag, 1, "300_0_True");
                            Chars.Repository.AddNewItemWarehouse(player, ItemId.Jewelry, 1, "315_0_True");
                            Chars.Repository.AddNewItemWarehouse(player, ItemId.Decals, 1, "245_0_True");

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.StarterDonPack, Main.DonatePack.PriceRB[1]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.StarterDonPack, Main.DonatePack.PriceRB[1]));

                            break;

                        }

                    case 2: //Type.BagAdvanced:

                        {

                            Console.WriteLine("534536");

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[2]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "MarkII") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }
                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Mask, 1, "197_1_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case5, 5) == -1) // КЕЙС ПОТОМ ГЛЯНУТЬ

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }



                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[2]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[2]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(2);

                            else accountData.VipDate = accountData.VipDate.AddDays(2);

                            accountData.VipLvl = 3;



                            characterData.Licenses[1] = true; // легковой

                            characterData.Licenses[7] = true; // мед

                            characterData.Licenses[6] = true; // gun lic



                            UpdateData.Exp(player, 40);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PromotedDonPack, Main.DonatePack.PriceRB[2]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.PromotedDonPack, Main.DonatePack.PriceRB[2]));

                            break;

                        }

                    case 3: //Type.BagCharged:

                        {
                                                        Console.WriteLine("534536123");

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[3]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "Jeepsrt8") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Mask, 1, "213_0_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }
                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case6, 2) == -1) // КЕЙС ПОТОМ ГЛЯНУТЬ

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }


                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[3]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[3]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(5); // ВИПКУ ГЛЯНУТЬ

                            else accountData.VipDate = accountData.VipDate.AddDays(5);

                            accountData.VipLvl = 3;



                            characterData.Licenses[4] = true; // helicopter

                            characterData.Licenses[5] = true; // самолет

                            characterData.Licenses[6] = true; // gun lic



                            UpdateData.Exp(player, 70);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.LoadedDonPack, Main.DonatePack.PriceRB[3]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.LoadedDonPack, Main.DonatePack.PriceRB[3]));

                            break;

                        }

                    case 4: //Type.BagGoodStart:

                        {
                            Console.WriteLine("1453");

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[4]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            int vehiclesCount = VehicleManager.GetVehiclesCarCountToPlayer(player.Name);

                            if (vehiclesCount >= Houses.GarageManager.MaxGarageCars)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 6000);

                                return;

                            }

                            var house = Houses.HouseManager.GetHouse(player, true);

                            if (house != null)
                            {
                                var garage = house.GetGarageData();
                                if (garage == null || vehiclesCount >= Houses.GarageManager.GarageTypes[garage.Type].MaxCars)
                                {
                                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 3000);
                                    return;
                                }
                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[4]);

                            VehicleManager.Create(player, "Komoda", new Color(225, 225, 225), new Color(225, 225, 225));

                            Wallet.Change(player, Main.DonatePack.GiveMoney[4]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(30);

                            else accountData.VipDate = accountData.VipDate.AddDays(30);

                            accountData.VipLvl = 3;

                            UpdateData.Exp(player, 35);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.GoodStartDonPack, Main.DonatePack.PriceRB[4]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.GoodStartDonPack, Main.DonatePack.PriceRB[4]));

                            break;

                        }

                    case 5: //Type.BagBigPlans:

                        {

                            Console.WriteLine("1453535");

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[5]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[5]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[5]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(45);

                            else accountData.VipDate = accountData.VipDate.AddDays(45);

                            accountData.VipLvl = 3;

                            characterData.Licenses[4] = true;

                            characterData.Licenses[5] = true;

                            UpdateData.Exp(player, 30);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BigPlansDonPack, Main.DonatePack.PriceRB[5]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.BigPlansDonPack, Main.DonatePack.PriceRB[5]));

                            break;

                        }

                    case 6: //Type.BagFatCheck:

                        {
                            Console.WriteLine("6547");

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[6]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case6, 5) == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Bag, 1, "92_0_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "MLEvoX") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[6]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[6]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(7);

                            else accountData.VipDate = accountData.VipDate.AddDays(7);

                            accountData.VipLvl = 3;



                            characterData.Licenses[4] = true; // helicopter

                            characterData.Licenses[5] = true; // самолет

                            characterData.Licenses[6] = true; // gun lic

                            characterData.Licenses[8] = true; // paramedic


                            UpdateData.Exp(player, 150);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BigCheckDonPack, Main.DonatePack.PriceRB[6]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.BigCheckDonPack, Main.DonatePack.PriceRB[6]));

                            break;

                        }

                    case 7: //Type.BagExcellentStart:

                        {

                            Console.WriteLine("3547");

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[7]))
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);
                                return;
                            }

                            int vehiclesCount = VehicleManager.GetVehiclesCarCountToPlayer(player.Name);

                            if (vehiclesCount >= Houses.GarageManager.MaxGarageCars)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 6000);
                                return;
                            }

                            var house = Houses.HouseManager.GetHouse(player, true);

                            if (house != null)
                            {
                                var garage = house.GetGarageData();

                                if (garage == null || vehiclesCount >= Houses.GarageManager.GarageTypes[garage.Type].MaxCars)
                                {
                                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 3000);
                                    return;
                                }
                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[7]);

                            VehicleManager.Create(player, "Pariah", new Color(225, 225, 225), new Color(225, 225, 225));

                            Wallet.Change(player, Main.DonatePack.GiveMoney[7]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(60);

                            else accountData.VipDate = accountData.VipDate.AddDays(60);

                            accountData.VipLvl = 3;

                            UpdateData.Exp(player, 45);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.GreatDonPack, Main.DonatePack.PriceRB[7]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.GreatDonPack, Main.DonatePack.PriceRB[7]));

                            break;

                        }

                    case 8: //Type.BagLegend:

                        {

Console.WriteLine("3757");

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[8]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }


                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "DodgeViper") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Bag, 1, "118_0_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case7, 5) == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[8]);


                            Wallet.Change(player, Main.DonatePack.GiveMoney[8]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(15);

                            else accountData.VipDate = accountData.VipDate.AddDays(15);


                            characterData.Licenses[4] = true; // helicopter

                            characterData.Licenses[5] = true; // самолет

                            characterData.Licenses[6] = true; // gun lic

                            characterData.Licenses[8] = true; // paramedic

                            accountData.VipLvl = 3;


                            var number = Players.Phone.Sim.Repository.GenerateSimCard(10000, 99999);

                            Chars.Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.SimCard, 1, number.ToString());

                            UpdateData.Exp(player, 230);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.LegendPackDon, Main.DonatePack.PriceRB[8]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.LegendPackDon, Main.DonatePack.PriceRB[8]));

                            break;

                        }

                    case 9: //Type.BagPerfectStart:

                        {
                            Console.WriteLine("8567");

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[9]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            int vehiclesCount = VehicleManager.GetVehiclesCarCountToPlayer(player.Name);

                            if (vehiclesCount >= Houses.GarageManager.MaxGarageCars)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 6000);

                                return;

                            }

                            var house = Houses.HouseManager.GetHouse(player, true);

                            if (house != null)

                            {

                                var garage = house.GetGarageData();

                                if (garage == null || vehiclesCount >= Houses.GarageManager.GarageTypes[garage.Type].MaxCars)

                                {

                                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MaxCarsDonPack), 3000);

                                    return;

                                }

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[9]);

                            VehicleManager.Create(player, "Neon", new Color(225, 225, 225), new Color(225, 225, 225));

                            var number = Players.Phone.Sim.Repository.GenerateSimCard(10000, 99999);

                            Chars.Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.SimCard, 1, number.ToString());

                            Wallet.Change(player, Main.DonatePack.GiveMoney[9]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(120);

                            else accountData.VipDate = accountData.VipDate.AddDays(120);

                            accountData.VipLvl = 3;

                            UpdateData.Exp(player, 60);

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BuyDonateGreatStart, Main.DonatePack.PriceRB[9]), 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, LangFunc.GetText(LangType.Ru, DataName.BuyDonateGreatStart, Main.DonatePack.PriceRB[9]));

                            break;

                        }

                    case 10: //Type.BagDaddy: +

                        {

                            Console.WriteLine("8564");

                            if (accountData.Aquacoins < GetPrice(accountData.Unique, "packages", id, Main.DonatePack.PriceRB[10]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Hat, 1, "210_0_True") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceForAccessory), 3000);

                                return;

                            }

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.CarCoupon, 1, "Lambo580") == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            UpdatePrice(player, "packages", id, -Main.DonatePack.PriceRB[10]);

                            Wallet.Change(player, Main.DonatePack.GiveMoney[10]);

                            if (accountData.VipLvl != 3) accountData.VipDate = DateTime.Now.AddDays(30);
                            else accountData.VipDate = accountData.VipDate.AddDays(30);

                            accountData.VipLvl = 3;

                            var number = Players.Phone.Sim.Repository.GenerateSimCard(1000, 9999);

                            Chars.Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.SimCard, 1, number.ToString());

                            characterData.Licenses[4] = true; // helicopter

                            characterData.Licenses[5] = true; // самолет

                            characterData.Licenses[6] = true; // gun lic

                            characterData.Licenses[8] = true; // paramedic


                            UpdateData.Exp(player, 350);

                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case14, 2) == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }
                            if (Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.Case15, 1) == -1)

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);

                                return;

                            }

                            //Repository.PlayerStats(player);

                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно приобрели набор «Батя»!", 3000);

                            GameLog.AccountLog(accountData.Login, accountData.HWID, accountData.IP, accountData.SocialClub, $"Куплен набор «Батя» (-{Main.DonatePack.GiveMoney[10]} Aquacoins)");

                            break;

                        }

                    default:

                        // Not supposed to end up here. 
                        break;

                }

            }

            catch (Exception e)

            {

                Log.Write($"BuySet Exception: {e.ToString()}");

            }
        }

        [CustomEvent("server.donate.buy.char")]
        public void BuyChar(ExtPlayer player, int id, string name)
        {
            try

            {

                var accountData = player.GetAccountData();

                if (accountData == null)

                    return;



                var characterData = player.GetCharacterData();

                if (characterData == null)

                    return;



                switch (id)

                {

                    case 1:

                        var sessionData = player.GetSessionData();
                        if (sessionData == null) return;
                        if (!player.IsCharacterData()) return;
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

                        if (accountData.Aquacoins < 1000)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);

                            return;

                        }

                        if (characterData.DemorganTime != 0 || characterData.ArrestTime != 0)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoCreatorDemorgan), 5000);

                            return;

                        }

                        UpdateData.Aquacoins(player, -1000, msg: LangFunc.GetText(LangType.Ru, DataName.SendCreator));

                        Character.Friend.Repository.ClearFriends(player, player.Name);

                        Customization.SendToCreator(player);

                        break;

                    case 0:

                        if (accountData.Aquacoins < 800)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);

                            return;

                        }



                        if (!Main.PlayerNames.Values.Contains(player.Name)) return;

                        try

                        {

                            string[] split = name.Split("_");

                            Log.Debug($"SPLIT: {split[0]} {split[1]}");



                            if (split[0] == "null" || string.IsNullOrEmpty(split[0]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoName), 3000);

                                return;

                            }

                            else if (split[1] == "null" || string.IsNullOrEmpty(split[1]))

                            {

                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoFamily), 3000);

                                return;

                            }

                        }

                        catch (Exception e)

                        {

                            Log.Write("ERROR ON CHANGENAME DONATION\n" + e.ToString());

                            return;

                        }



                        if (Main.PlayerNames.Values.Contains(name))

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NameExists), 3000);

                            return;

                        }



                        ExtPlayer target = (ExtPlayer)NAPI.Player.GetPlayerFromName(player.Name);



                        if (target == null || target.IsNull) return;

                        else

                        {

                            Admin.AdminsLog(1, LangFunc.GetText(LangType.Ru, DataName.ChangeNameAdmins, player.Name, player.Value, name), 1);

                            UpdateData.Aquacoins(player, -800, msg: LangFunc.GetText(LangType.Ru, DataName.ChangeName));

                            Character.Change.Repository.ChangeName(player, name);

                        }

                        break;



                    case 2:

                        if (characterData.Warns <= 0)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.Nowarn), 3000);

                            return;

                        }

                        if (accountData.Aquacoins < 1000)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);

                            return;

                        }

                        UpdateData.Aquacoins(player, -1000, msg: LangFunc.GetText(LangType.Ru, DataName.SnyatieWarn));

                        characterData.Warns -= 1;

                        //Repository.PlayerStats(player);

                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucUnwarn), 3000);

                        break;

                    default:

                        // Not supposed to end up here. 
                        break;

                }

            }

            catch (Exception e)

            {

                Log.Write($"BuyChar Exception: {e.ToString()}");

            }
        }
        [CustomEvent("server.donate.change")]
        public void Change(ExtPlayer player, int amount)
        {
            try

            {

                if (!player.IsCharacterData()) return;

                var accountData = player.GetAccountData();

                if (accountData == null) return;

                if (amount <= 0)

                {

                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.Amount1OrMore), 3000);

                    return;

                }

                if (accountData.Aquacoins < amount)

                {

                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);

                    return;

                }

                int totalamount = amount * Convert.ToInt32(1000 * Main.DonateSettings.Convert);

                Players.Phone.Messages.Repository.AddSystemMessage(player, (int)DefaultNumber.RedAge, LangFunc.GetText(LangType.Ru, DataName.SucConvertAcToMoney, amount, totalamount), DateTime.Now);
                //Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucConvertRbToMoney, amount, totalamount), 3000);

                UpdateData.Aquacoins(player, -amount, msg: LangFunc.GetText(LangType.Ru, DataName.ConvertAcTo, totalamount));

                Wallet.Change(player, +totalamount);

            }

            catch (Exception e)

            {

                Log.Write($"Change Exception: {e.ToString()}");

            }
        }
        [CustomEvent("server.buySlots")]
        public void BuyChar(ExtPlayer player, int slotId)
        {
            try
            {
                var accountData = player.GetAccountData();
                if (accountData == null) return;
                if (accountData.Chars[slotId] != -2)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.Already3Slot), 3000);
                    return;
                }

                if (accountData.Aquacoins < 1000)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);

                    return;

                }

                UpdateData.Aquacoins(player, -1000, msg: LangFunc.GetText(LangType.Ru, DataName.Buy3Slot));

                if (accountData.VipLvl <= 3)

                {

                    accountData.VipDate = (accountData.VipLvl == 0) ? DateTime.Now.AddDays(30) : accountData.VipDate.AddDays(30);

                    accountData.VipLvl = 3;

                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PlatinumVIP30d), 3000);

                }

                else

                {

                    accountData.VipDate = accountData.VipDate.AddDays(7);

                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PlattoVip7d), 5000);

                }



                accountData.Chars[slotId] = -1;

                Trigger.ClientEvent(player, "unlockSlot", slotId);

            }

            catch (Exception e)

            {

                Log.Write($"BuyChar Exception: {e.ToString()}");

            }
        }
       public class VipModel
        {
            public string Name { get; }
            public int Days { get; }
            public string RequiredDataKey { get; }
            public int PaymentAmount { get; } // Минимальный платеж
            public int Price { get; } // Цена VIP

            public VipModel(string name, int days, string requiredDataKey, int paymentAmount, int price)
            {
                Name = name;
                Days = days;
                RequiredDataKey = requiredDataKey;
                PaymentAmount = paymentAmount;
                Price = price;
            }
        }


        public static class VipManager
        {
            public static readonly Dictionary<int, VipModel> ModelVip = new Dictionary<int, VipModel>()
            {
                { 1, new VipModel("Чёрная галочка", 30, "ReplenishedMin9999", 5000, 5000 ) },
                { 2, new VipModel("Желтая галочка", 30, "ReplenishedMin1999", 1000, 1000) },
                { 3, new VipModel("Голубая галочка", 30, "ReplenishedMin5999", 3000, 3000) }, 
                { 4, new VipModel("Корона", 30, "ReplenishedMin13999", 7000, 3000) }, 
                { 5, new VipModel("Императорская корона", 30, "ReplenishedMin19999", 10000, 10000) }, 
            };
        }


        [CustomEvent("server.buy.status")]
        public static void PurchaseVip(ExtPlayer player, int modelId)
        {
            try
            {
                
                var accountData = player.GetAccountData();
                if (accountData == null)
                {
                    Log.Write("Account data is null for player.");
                    return;
                }

                // Получаем информацию о VIP модели по ее ID
                if (!Donate.VipManager.ModelVip.TryGetValue(modelId, out var vipModel))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Неверный ID модели для покупки VIP", 3000);
                    return;
                }

                // Проверка наличия данных о пополнении
                // if (!player.HasData(vipModel.RequiredDataKey) || !player.GetData<bool>(vipModel.RequiredDataKey))
                // {
                //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Не выполнены условия для получения {vipModel.Name}, а именно не замечено платежа от {vipModel.PaymentAmount}Р", 3000);
                //     return;
                // }

                if (accountData.RedBucks < vipModel.Price)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, 
                        $"У вас недостаточно средств. Требуется {vipModel.Price} RB.", 3000);
                    return;
                }


                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var targetAccountData = player.GetAccountData();
                if (targetAccountData == null) return;

                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы купили {vipModel.Name}", 3000);
                EventSys.SendCoolMsg(player, "Система", "Покупка VIP", $"Вы успешно купили {vipModel.Name}", "", 7000);
                GameLog.Admin($"{player.Name}", $"purchased {vipModel.Name} ({vipModel.Days} days)", $"{player.Name}");

                // Установка VIP-аккаунта
                targetAccountData.VipLvl = Array.IndexOf(NeptuneEvo.Core.Group.GroupNames, vipModel.Name);
                targetAccountData.VipDate = DateTime.Now.AddDays(vipModel.Days);

                // Установка дополнительных данных в зависимости от типа VIP
                switch (vipModel.Name)
                {
                    case "Чёрная галочка":
                        player.SetSharedData("Old2", true);
                        player.SetData("ReplenishedMin9999", false);
                        break;
                    case "Голубая галочка":
                        player.SetSharedData("Old3", true);
                        player.SetData("ReplenishedMin5999", false);
                        break;
                    case "Желтая галочка":
                        player.SetSharedData("Old1", true);
                        player.SetData("ReplenishedMin1999", false);
                        break;
                    case "Корона":
                        player.SetSharedData("admin", true);
                        player.SetData("ReplenishedMin13999", false);
                        break;
                    case "Императорская корона":
                        player.SetSharedData("admin_7", true);
                        player.SetData("ReplenishedMin19999", false);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception e)
            {
                Log.Write($"PurchaseVip Exception: {e}");
            }
        }


        class DonateClothesData
        {
            public int PriceRB { get; set; } = 0;
            public ItemId ItemId { get; set; } = ItemId.Debug;
            public string Data { get; set; } = "";
            public DonateClothesData(int PriceRB, ItemId ItemId, string Data)
            {
                this.PriceRB = PriceRB;
                this.ItemId = ItemId;
                this.Data = Data;
            }
        }

        private static readonly Dictionary<int, (ItemId itemId, string serial, int Coins, string Name)> ModelToItemId = new Dictionary<int, (ItemId, string, int, string)>()
        {
            { 1, (ItemId.Mask, "361_0_True", 200, "Маска") },


            { 555, (ItemId.Top, "555_0_True", 100, "Верхняя одежда") },
                // Добавьте другие соответствия моделей и предметов
        };

        [CustomEvent("server::donate:buyClothes")]
        private static void BuyClothes1(ExtPlayer player, int model)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null)
                    return;

                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return;

                var accountData = player.GetAccountData();
                if (accountData == null)
                    return;

                if (ModelToItemId.TryGetValue(model, out var itemData))
                {
                    var itemId = itemData.itemId;

                    if (accountData.RedBucks <= itemData.Coins)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Недостаточно Aqua Coins для покупки", 3000);
                        return;
                    }

                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы купили {itemData.Name}", 3000);
                    accountData.RedBucks -= itemData.Coins;
                    Trigger.ClientEvent(player, "client::playermenu:update", "OrleanPoints", accountData.RedBucks);

                    // Добавление предмета в инвентарь
                    int slotId = Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", itemId, 1, itemData.serial);

                    if (slotId == -1)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас недостаточно места в инвентаре", 3000);
                        return;
                    }
                }
                else
                {
                    // Модель не найдена в списке ModelToItemId
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Упс что то пошло не так при покупке... обратитесь к администрации сервера", 3000);
                }
            }
            catch (Exception e)
            {
                Log.Write($"BuyClothes1 Exception: {e.ToString()}");
            }
        }

        private static IReadOnlyDictionary<int, DonateClothesData> DonateArmorList = new Dictionary<int, DonateClothesData>()
        {
            {0, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.0")},
            {1, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.1")},
            {2, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.2")},
            {3, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.3")},
            {4, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.4")},
            {5, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.5")},
            {6, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.6")},
            {7, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.7")},
            {8, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.8")},
            {9, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.9")},
            {10, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.10")},         
            {11, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.11")},
            {12, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.12")},
            {13, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.13")},
            {14, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.14")},
            {15, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.15")},
            {16, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.16")},
            {17, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.17")},
            {18, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.18")},
            {19, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.19")},
            {20, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.20")},
            {21, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.21")},
            {22, new DonateClothesData(15000, ItemId.BodyArmor, "aqua.22")},

            {23, new DonateClothesData(20000, ItemId.BodyArmor, "neon.1")},
            {24, new DonateClothesData(20000, ItemId.BodyArmor, "neon.2")},

            {25, new DonateClothesData(20000, ItemId.BodyArmor, "mility.1")},
                         
        };

        [CustomEvent("server.donate.buy.armor")]
        public void BuyArmor(ExtPlayer player, int id)
        {
            try
            {
                if (!DonateArmorList.ContainsKey(id)) return;

                DonateClothesData aData = DonateArmorList[id];

                var accountData = player.GetAccountData();
                if (accountData == null) return;

                if (accountData.Aquacoins < aData.PriceRB)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);
                    return;
                }

                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                else if (Repository.isFreeSlots(player, aData.ItemId, 1) != 0) return;

                if (!NeptuneEvo.Core.Armor.ArmorManager.AddArmor(player, aData.Data))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Данный бронежилет уже есть в планшете, упакуйте что бы купить еще!", 3000);
                    return;
                }

                NeptuneEvo.Core.Armor.ArmorManager.AddArmor(player, aData.Data);

                UpdateData.Aquacoins(player, -aData.PriceRB, msg: LangFunc.GetText("1", id));

                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText("1"), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"BuyArmor Exception: {e.ToString()}");
            }
        }

        public class DonateBusiness
        {
            public int Price { get; }
            public Business BusinessData { get; }

            public DonateBusiness(int price, Business businessData)
            {
                Price = price;
                BusinessData = businessData;
            }
        }

        public class DonateBusinessManager : Script
        {
            private static readonly IReadOnlyDictionary<int, DonateBusiness> DonateBusinessList = new Dictionary<int, DonateBusiness>()
            {
                {36, new DonateBusiness(5000, BusinessManager.BizList.GetValueOrDefault(36)) },
                // Добавьте другие бизнесы здесь...
            };

          //  [CustomEvent("server.waypoint.donate.house")]


            [CustomEvent("server.donate.buy.business")]
            public static void buyBusinessCommand(ExtPlayer player, int id = 0)
            {
                try
                {
                    var accountData = player.GetAccountData();
                    if (accountData == null) return;

                    var characterData = player.GetCharacterData();
                    if (characterData == null) return;

                    if (player.IsInVehicle) return;
                    if (characterData.DemorganTime >= 1) return;

                    if (!player.HasData("ReplenishedMin9999") || !player.GetData<bool>("ReplenishedMin9999"))
                    {
                //  NAPI.Chat.SendChatMessageToPlayer(player, $"~b~Не замечено платежа от 500р. Операция считается засчитана с того момента когда в чат синем текстом будет написано что вы пополнили на сумму от 500р.");
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Не замечено платежа от 10000Р", 7000);
                    return;
                    }
                    
                    // If id is 0, it means purchase is via usual mechanism, not from DonateBusinessList
                    if (id == 0)
                    {
                        id = CustomColShape.GetDataToEnum(player, ColShapeEnums.BusinessAction);
                        if (id == (int)ColShapeData.Error)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NeedBeNearBiz), 3000);
                            return;
                        }
                    }

                    DonateBusiness donateBusiness = DonateBusinessList.GetValueOrDefault(id);
                    if (donateBusiness == null)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("erorr"), 3000);
                        return;
                    }

                    var biz = donateBusiness.BusinessData;

                    if (!Main.PlayerUUIDs.ContainsKey(player.Name)) return;
                    if (characterData.BizIDs.Count >= NeptuneEvo.Core.Group.GroupMaxBusinesses[accountData.VipLvl])
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantGetMoreThanBiz, NeptuneEvo.Core.Group.GroupMaxBusinesses[accountData.VipLvl]), 3000);
                        return;
                    }
                    if (biz.IsAuction)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BizAuc), 3000);
                        return;
                    }

                    if (Players.Phone.Auction.Repository.IsBet(characterData.UUID, NeptuneEvo.Players.Phone.Auction.Models.AuctionType.Biz))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouBizAuc), 6000);
                        return;
                    }
                    if (biz.Owner.Equals(player.Name))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BizYours), 3000);
                        return;
                    }
                    if (biz.IsOwner())
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.BizOtherPlayer), 3000);
                        return;
                    }
                    if (UpdateData.CanIChange(player, biz.SellPrice, true) != 255) return;
                    if (Main.ServerNumber != 0 && (characterData.AdminLVL >= 1 && characterData.AdminLVL <= 6))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.AdminTransferRestricted), 3000);
                        return;
                    }

                    Wallet.Change(player, -donateBusiness.Price); // Use donateBusiness.Price instead of biz.SellPrice
                    GameLog.Money($"player({characterData.UUID})", $"server", donateBusiness.Price, $"buyBiz({biz.ID})");

                    Players.Phone.Messages.Repository.AddSystemMessage(player, (int)DefaultNumber.Bank, LangFunc.GetText(LangType.Ru, DataName.BizBuy, BusinessManager.BusinessTypeNames[biz.Type], donateBusiness.Price), DateTime.Now);
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Поздравляем с покупкой бизнеса!", 10000);
                    Trigger.ClientEvent(player, "client.rieltagency.delBlip", 464, biz.ID);

                    foreach (var product in biz.Products)
                        product.Lefts = 0;

                    var orders = new List<Order>();

                    foreach (var order in biz.Orders)
                    {
                        if (order.Taked)
                            orders.Add(order);
                        else
                            NeptuneEvo.Core.BusinessManager.Orders.TryRemove(order.UID, out _);
                    }

                    biz.Orders = orders;
                    biz.SetOwner(player.Name);
                    characterData.BizIDs.Add(id);

                    int tax = Convert.ToInt32(donateBusiness.Price / 100f * biz.Tax);
                    var bizBalance = Bank.Accounts[biz.BankID];
                    bizBalance.Balance = tax * 2;
                    bizBalance.IsSave = true;
                    
                    Character.Save.Repository.SaveBiz(player);
                    player.SetData("ReplenishedMin9999", false);
                }
                catch (Exception e)
                {
                    Log.Write($"buyBusinessCommand Exception: {e.ToString()}");
                }
            }


            public class DonateHouse
            {
                public int PriceRB { get; }
                public NeptuneEvo.Houses.House HouseData { get; }

                public DonateHouse(int priceRB, NeptuneEvo.Houses.House houseData)
                {
                    PriceRB = priceRB;
                    HouseData = houseData;
                }
            }

            public class DonateHouseManager : Script
            {
                private static readonly IReadOnlyDictionary<int, DonateHouse> DonateHouseList = new Dictionary<int, DonateHouse>()
                {
                    { 1637, new DonateHouse(10000, NeptuneEvo.Houses.HouseManager.Houses.FirstOrDefault(h => h.ID == 1637)) },
                    // Добавьте другие дома здесь...
                };



                [CustomEvent("server.donate.buy.house")]
                public void BuyHouse(ExtPlayer player, int id)
                {
                    try
                    {
                        if (!DonateHouseList.ContainsKey(id)) return;

                        DonateHouse houseData = DonateHouseList[id];

                        var accountData = player.GetAccountData();
                        if (accountData == null) return;

                        if (accountData.Aquacoins < houseData.PriceRB)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);
                            return;
                        }

                        var characterData = player.GetCharacterData();
                        if (characterData == null) return;

                        var house = houseData.HouseData;

                        if (!string.IsNullOrEmpty(house.Owner))
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У недвижимости уже имеется хозяин", 3000);
                            return;
                        }

                        // Проверка и покупка дома
                        house.SetOwner(player.Name);
                        MoneySystem.Wallet.Change(player, -houseData.PriceRB);
                        UpdateData.Aquacoins(player, -houseData.PriceRB, msg: LangFunc.GetText("Покупка дома", id));

                        house.UpdateLabel();

                        Trigger.ClientEvent(player, "createWaypoint", houseData.HouseData.Position.X, houseData.HouseData.Position.Y, houseData.HouseData.Position.Z);

                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно приобрели дом: {house.ID}!", 6000);
                    }
                    catch (Exception e)
                    {
                        Log.Write($"BuyHouse Exception: {e.ToString()}");
                    }
                }

                [CustomEvent("server.waypoint.donate.house")]
                public void WayPointHouseDonate(ExtPlayer player, int id)
                {
                    try
                    {
                        if (!DonateHouseList.ContainsKey(id))
                        {
                            Log.Write($"WayPointHouseDonate: House with id {id} not found in DonateHouseList");
                            return;
                        }

                        DonateHouse houseData = DonateHouseList[id];

                        if (houseData == null || houseData.HouseData == null)
                        {
                            Log.Write($"WayPointHouseDonate: House data or HouseData is null for id {id}");
                            return;
                        }

                        var accountData = player.GetAccountData();
                        if (accountData == null) return;

                        var characterData = player.GetCharacterData();
                        if (characterData == null) return;

                        var house = houseData.HouseData;

                        if (house.Position == null)
                        {
                            Log.Write($"WayPointHouseDonate: House position is null for id {id}");
                            return;
                        }

                        Trigger.ClientEvent(player, "createWaypoint", house.Position.X, house.Position.Y, house.Position.Z);

                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Маршрут к дому успешно построен: {house.ID}!", 6000);
                    }
                    catch (Exception e)
                    {
                        Log.Write($"WayPointHouseDonate Exception: {e}");
                    }
                }


                public class BuyItem
                {
                    public int PriceRB { get; }
                    public ItemId ItemId { get; set; } = ItemId.Debug;
                    public string Data { get; set; } = "";

                    public BuyItem(int priceRB, ItemId itemId, string itemName)
                    {
                        PriceRB = priceRB;
                        ItemId = itemId;
                        this.Data = Data;
                    }
                }

                private static IReadOnlyDictionary<int, BuyItem> BuyItemList = new Dictionary<int, BuyItem>()
                {
                    {4, new BuyItem(53000, ItemId.GasCan, "")},
                    {2, new BuyItem(100000, ItemId.Wrench, "")},
                    {1, new BuyItem(2000000, ItemId.Medovuha, "")},
                    {3, new BuyItem(500000, ItemId.HealthKit, "")},
                    // Добавьте другие типы анимаций здесь...
                };

                [CustomEvent("server.donate.buy.items")]
                public void BuyItems(ExtPlayer player, int id)
                {
                    try
                    {
                   
                        var characterData = player.GetCharacterData();
                        if (characterData == null) return;
                
                        if (!BuyItemList.ContainsKey(id)) return;

                        BuyItem aData = BuyItemList[id];

                        var accountData = player.GetAccountData();
                        if (accountData == null) return;


                        if (!MoneySystem.Wallet.Change(player, -aData.PriceRB))
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoMoney), 3000);
                            return;
                        }

                        // if (!MoneySystem.Bank.Change(characterData.Bank, -aData.PriceRB))
                        // {
                        //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoMoney), 3000);
                        //     return;
                        // }

                        // if (accountData.Aquacoins < aData.PriceRB)
                        // {
                        //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);
                        //     return;
                        // }

                        if (Repository.isFreeSlots(player, aData.ItemId, 1) != 0) return;
                         Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", aData.ItemId, 1, aData.Data);
                        var uuid = player.GetUUID();


                        // if (NeptuneEvo.Na4.PlayerAnimationsManager.PlayerAnimations.ContainsKey(uuid) && NeptuneEvo.Na4.PlayerAnimationsManager.PlayerAnimations[uuid].ContainsKey(animName))
                        // {
                        //     // Анимация уже существует для этого игрока
                        //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас уже есть {animName} анимация, покупка отмененна", 6000);
                        //     return;
                        // }

                        // // Добавление новой анимации
                        // NeptuneEvo.Na4.PlayerAnimationsManager.SaveAnimation(uuid, animName);
                        // UpdateData.Aquacoins(player, -aData.PriceRB, msg: LangFunc.GetText("Покупка анимации", id));

                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно купили!", 6000);

                        
                    }
                    catch (Exception e)
                    {
                        Log.Write($"BuyAnimations Exception: {e.ToString()}");
                    }
                }


                public class DonateAnimation
                {
                    public int PriceRB { get; }
                    public ItemId ItemId { get; }
                    public string AnimationName { get; }

                    public DonateAnimation(int priceRB, ItemId itemId, string animationName)
                    {
                        PriceRB = priceRB;
                        ItemId = itemId;
                        AnimationName = animationName;
                    }
                }

                private static IReadOnlyDictionary<int, DonateAnimation> DonateAnimationList = new Dictionary<int, DonateAnimation>()
                {
                    {123, new DonateAnimation(10000, ItemId.AnimationGift, "atomic_synth_player")},
                    {239000, new DonateAnimation(1500, ItemId.AnimationGift, "savor_the_w")},
                    // Добавьте другие типы анимаций здесь...
                };

                [CustomEvent("server.donate.buy.animation")]
                public void BuyAnimations(ExtPlayer player, int id)
                {
                    try
                    {
                        if (!DonateAnimationList.ContainsKey(id)) return;

                        DonateAnimation aData = DonateAnimationList[id];

                        var accountData = player.GetAccountData();
                        if (accountData == null) return;

                        if (accountData.Aquacoins < aData.PriceRB)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);
                            return;
                        }

                        var characterData = player.GetCharacterData();
                        if (characterData == null) return;

                        if (Repository.isFreeSlots(player, aData.ItemId, 1) != 0) return;

                        var uuid = player.GetUUID();

                        string animName = aData.AnimationName;

                        if (NeptuneEvo.Na4.PlayerAnimationsManager.PlayerAnimations.ContainsKey(uuid) && NeptuneEvo.Na4.PlayerAnimationsManager.PlayerAnimations[uuid].ContainsKey(animName))
                        {
                            // Анимация уже существует для этого игрока
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас уже есть {animName} анимация, покупка отмененна", 6000);
                            return;
                        }

                        // Добавление новой анимации
                        NeptuneEvo.Na4.PlayerAnimationsManager.SaveAnimation(uuid, animName);
                        UpdateData.Aquacoins(player, -aData.PriceRB, msg: LangFunc.GetText("Покупка анимации", id));

                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы успешно приобрели анимацию: {animName}!", 6000);
                    }
                    catch (Exception e)
                    {
                        Log.Write($"BuyAnimations Exception: {e.ToString()}");
                    }
                }


        class DonateGunData
        {
            public int PriceRB { get; set; } = 0;
            public ItemId ItemId { get; set; } = ItemId.Debug;
            public string Data { get; set; } = "";
            public int Quantity { get; set; } = 1; // Новое поле

            public DonateGunData(int PriceRB, ItemId ItemId, string Data, int Quantity)
            {
                this.PriceRB = PriceRB;
                this.ItemId = ItemId;
                this.Data = Data;
                this.Quantity = Quantity;
            }
        }

            private static IReadOnlyDictionary<int, DonateGunData> DonateGunList = new Dictionary<int, DonateGunData>()
            {
                {1, new DonateGunData(0, ItemId.Defibrillator, "FreeDefik", 1)},
                {1637, new DonateGunData(0, ItemId.HeavySniperMk2, "FreeSnipe", 1)},
                {36, new DonateGunData(0, ItemId.CombatMGMk2, "FreeSnipe", 1)},
                {2, new DonateGunData(0, ItemId.HairClipper, "FreeSnipe", 1)},
            };

  
            [CustomEvent("server.donate.buy.gun")]
            public void BuyGun(ExtPlayer player, int id)
            {
                try
                {
                    if (player == null)
                    {
                        Log.Write("Player object is null.");
                        return;
                    }

                    if (!DonateGunList.ContainsKey(id))
                    {
                        Log.Write($"Item with id {id} is not found in DonateGunList.");
                        return;
                    }

                    DonateGunData cData = DonateGunList[id];

                    var accountData = player.GetAccountData();
                    if (accountData == null)
                    {
                        Log.Write("Account data is null for player.");
                        return;
                    }

                    if (accountData.RedBucks < 350)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("У вас нет на балансе 350р"), 3000);
                        return;
                    }

                    var characterData = player.GetCharacterData();
                    if (characterData == null)
                    {
                        Log.Write("Character data is null for player.");
                        return;
                    }

                    if (Repository.isFreeSlots(player, cData.ItemId, cData.Quantity) != 0)
                    {
                        return;
                    }

                    // Добавление нового предмета в склад игрока с указанным количеством (Quantity)
                    Chars.Repository.AddNewItemWarehouse(player, cData.ItemId, cData.Quantity, cData.Data);

                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText($"Поздравляю вы забрали дополнительно {cData.ItemId} бесплатно! В скором временем вам прейдёт посылка!"), 10000);

                    player.SetData("ReplenishedMin350", false);
                }
                catch (Exception e)
                {
                    Log.Write($"BuyClothes Exception: {e.ToString()}");
                }
            }


                private static IReadOnlyDictionary<int, DonateClothesData> DonateClothesList = new Dictionary<int, DonateClothesData>()
             {
            //ж
            {20, new DonateClothesData(1000, ItemId.Mask, "182_0_False")},


            // м верх
            {695, new DonateClothesData(4000, ItemId.Top, "695_0_True")},
            {10001, new DonateClothesData(4000, ItemId.Top, "695_1_True")},
            {10002, new DonateClothesData(4000, ItemId.Top, "695_2_True")},
            {10003, new DonateClothesData(4000, ItemId.Top, "695_3_True")},
            {10004, new DonateClothesData(4000, ItemId.Top, "695_4_True")},

            {46900, new DonateClothesData(4000, ItemId.Top, "469_0_True")},
            {46910, new DonateClothesData(4000, ItemId.Top, "469_1_True")},
            {46920, new DonateClothesData(4000, ItemId.Top, "469_2_True")},
            {46930, new DonateClothesData(4000, ItemId.Top, "469_3_True")},
            {46940, new DonateClothesData(4000, ItemId.Top, "469_4_True")},
            {46950, new DonateClothesData(4000, ItemId.Top, "469_5_True")},

            {65700, new DonateClothesData(4000, ItemId.Top, "657_0_True")},
            {65710, new DonateClothesData(4000, ItemId.Top, "657_1_True")},
            {65720, new DonateClothesData(4000, ItemId.Top, "657_2_True")},
            {65730, new DonateClothesData(4000, ItemId.Top, "657_3_True")},
            {65740, new DonateClothesData(4000, ItemId.Top, "657_4_True")},
            
            // м штаны
            {295100, new DonateClothesData(4000, ItemId.Leg, "295_0_True")},
            {295110, new DonateClothesData(4000, ItemId.Leg, "295_1_True")},
            {295120, new DonateClothesData(4000, ItemId.Leg, "295_2_True")},
            {295130, new DonateClothesData(4000, ItemId.Leg, "295_3_True")},
            {295140, new DonateClothesData(4000, ItemId.Leg, "295_4_True")},
            {295150, new DonateClothesData(4000, ItemId.Leg, "295_5_True")},
            {295160, new DonateClothesData(4000, ItemId.Leg, "295_6_True")},
            {295170, new DonateClothesData(4000, ItemId.Leg, "295_7_True")},

            {265100, new DonateClothesData(4000, ItemId.Leg, "265_0_True")},

            // м аксессуар
            {243, new DonateClothesData(4000, ItemId.Jewelry, "243_0_True")},
            {24301, new DonateClothesData(4000, ItemId.Jewelry, "243_1_True")},
            {24302, new DonateClothesData(4000, ItemId.Jewelry, "243_2_True")},
            {24303, new DonateClothesData(4000, ItemId.Jewelry, "243_3_True")},
            {24304, new DonateClothesData(4000, ItemId.Jewelry, "243_4_True")},
            {24305, new DonateClothesData(4000, ItemId.Jewelry, "243_5_True")},
            {24306, new DonateClothesData(4000, ItemId.Jewelry, "243_6_True")},
            {24307, new DonateClothesData(4000, ItemId.Jewelry, "243_7_True")},
            {24308, new DonateClothesData(4000, ItemId.Jewelry, "243_8_True")},
            {24309, new DonateClothesData(4000, ItemId.Jewelry, "243_9_True")},
            {24310, new DonateClothesData(4000, ItemId.Jewelry, "243_10_True")},
            {24311, new DonateClothesData(4000, ItemId.Jewelry, "243_11_True")},
            {24312, new DonateClothesData(4000, ItemId.Jewelry, "243_12_True")},
            {24313, new DonateClothesData(4000, ItemId.Jewelry, "243_13_True")},
            {24314, new DonateClothesData(4000, ItemId.Jewelry, "243_14_True")},
            {24315, new DonateClothesData(4000, ItemId.Jewelry, "243_15_True")},

            {290, new DonateClothesData(4000, ItemId.Jewelry, "290_0_True")},

            {291, new DonateClothesData(4000, ItemId.Jewelry, "291_0_True")},
            {29101, new DonateClothesData(4000, ItemId.Jewelry, "291_1_True")},

            {292, new DonateClothesData(4000, ItemId.Jewelry, "292_0_True")},

            {293, new DonateClothesData(4000, ItemId.Jewelry, "293_0_True")},
            {295, new DonateClothesData(4000, ItemId.Jewelry, "295_0_True")},
            {296, new DonateClothesData(4000, ItemId.Jewelry, "296_0_True")},
            {297, new DonateClothesData(4000, ItemId.Jewelry, "297_0_True")},
            {298, new DonateClothesData(4000, ItemId.Jewelry, "298_0_True")},
            {299, new DonateClothesData(4000, ItemId.Jewelry, "299_0_True")},
            {300, new DonateClothesData(4000, ItemId.Jewelry, "300_0_True")},
            {301, new DonateClothesData(4000, ItemId.Jewelry, "301_0_True")},
            {302, new DonateClothesData(4000, ItemId.Jewelry, "302_0_True")},
            {303, new DonateClothesData(4000, ItemId.Jewelry, "303_0_True")},
            {304, new DonateClothesData(4000, ItemId.Jewelry, "304_0_True")},
            {305, new DonateClothesData(4000, ItemId.Jewelry, "305_0_True")},
            {306, new DonateClothesData(4000, ItemId.Jewelry, "306_0_True")},
            {307, new DonateClothesData(4000, ItemId.Jewelry, "307_0_True")},
            {308, new DonateClothesData(4000, ItemId.Jewelry, "308_0_True")},
            {309, new DonateClothesData(4000, ItemId.Jewelry, "309_0_True")},

            {240000, new DonateClothesData(4000, ItemId.Jewelry, "240_0_True")},
            {240100, new DonateClothesData(4000, ItemId.Jewelry, "240_1_True")},
            {240200, new DonateClothesData(4000, ItemId.Jewelry, "240_2_True")},
            {240300, new DonateClothesData(4000, ItemId.Jewelry, "240_3_True")},

            {242000, new DonateClothesData(4000, ItemId.Jewelry, "242_0_True")},

            {245000, new DonateClothesData(4000, ItemId.Jewelry, "245_0_True")},


            {319000, new DonateClothesData(10000, ItemId.Jewelry, "319_0_True")},
            {319010, new DonateClothesData(10000, ItemId.Jewelry, "319_1_True")},
            {319020, new DonateClothesData(10000, ItemId.Jewelry, "319_2_True")},
            {319030, new DonateClothesData(10000, ItemId.Jewelry, "319_3_True")},
            {319040, new DonateClothesData(10000, ItemId.Jewelry, "319_4_True")},
            {319050, new DonateClothesData(10000, ItemId.Jewelry, "319_5_True")},
            {319060, new DonateClothesData(10000, ItemId.Jewelry, "319_6_True")},
            {319070, new DonateClothesData(10000, ItemId.Jewelry, "319_7_True")},
            {319080, new DonateClothesData(10000, ItemId.Jewelry, "319_8_True")},
            {319090, new DonateClothesData(10000, ItemId.Jewelry, "319_9_True")},

            // м рюкзаки
            {126000, new DonateClothesData(6000, ItemId.Bag, "128_0_True")},
            {126030, new DonateClothesData(6000, ItemId.Bag, "128_3_True")},
            {126040, new DonateClothesData(6000, ItemId.Bag, "128_4_True")},

            {128000, new DonateClothesData(4000, ItemId.Bag, "128_0_True")},
            {128010, new DonateClothesData(4000, ItemId.Bag, "128_1_True")},
            {128020, new DonateClothesData(4000, ItemId.Bag, "128_2_True")},

            {170000, new DonateClothesData(7000, ItemId.Bag, "170_0_True")},
            {170100, new DonateClothesData(7000, ItemId.Bag, "170_1_True")},
            {170200, new DonateClothesData(7000, ItemId.Bag, "170_2_True")},
            {170300, new DonateClothesData(7000, ItemId.Bag, "170_3_True")},
            {170400, new DonateClothesData(7000, ItemId.Bag, "170_4_True")},
            {170500, new DonateClothesData(7000, ItemId.Bag, "170_5_True")},
            {170600, new DonateClothesData(7000, ItemId.Bag, "170_6_True")},

            {176000, new DonateClothesData(5000, ItemId.Bag, "176_0_True")},
            {176100, new DonateClothesData(5000, ItemId.Bag, "176_1_True")},
            {176200, new DonateClothesData(5000, ItemId.Bag, "176_2_True")},
            {176300, new DonateClothesData(5000, ItemId.Bag, "176_3_True")},
            {176400, new DonateClothesData(5000, ItemId.Bag, "176_4_True")},
            {176500, new DonateClothesData(5000, ItemId.Bag, "176_5_True")},
            {176600, new DonateClothesData(5000, ItemId.Bag, "176_6_True")},

            {179000, new DonateClothesData(7000, ItemId.Bag, "179_0_True")},
            {179100, new DonateClothesData(7000, ItemId.Bag, "179_1_True")},
            {179200, new DonateClothesData(7000, ItemId.Bag, "179_2_True")},
            {179300, new DonateClothesData(7000, ItemId.Bag, "179_3_True")},
            {179400, new DonateClothesData(7000, ItemId.Bag, "179_4_True")},
            {179500, new DonateClothesData(7000, ItemId.Bag, "179_5_True")},
            {179600, new DonateClothesData(7000, ItemId.Bag, "179_6_True")},

            {180000, new DonateClothesData(4000, ItemId.Bag, "180_0_True")},
            {180100, new DonateClothesData(4000, ItemId.Bag, "180_1_True")},
            {180200, new DonateClothesData(4000, ItemId.Bag, "180_2_True")},
            {180300, new DonateClothesData(4000, ItemId.Bag, "180_3_True")},
            {180400, new DonateClothesData(4000, ItemId.Bag, "180_4_True")},
            {180500, new DonateClothesData(4000, ItemId.Bag, "180_5_True")},
            {180600, new DonateClothesData(4000, ItemId.Bag, "180_6_True")},

            {181000, new DonateClothesData(6500, ItemId.Bag, "181_0_True")},
            {181100, new DonateClothesData(6500, ItemId.Bag, "181_1_True")},
            {181200, new DonateClothesData(6500, ItemId.Bag, "181_2_True")},
            {181300, new DonateClothesData(6500, ItemId.Bag, "181_3_True")},
            {181400, new DonateClothesData(6500, ItemId.Bag, "181_4_True")},
            {181500, new DonateClothesData(6500, ItemId.Bag, "181_5_True")},
            {181600, new DonateClothesData(6500, ItemId.Bag, "181_6_True")},

            {182000, new DonateClothesData(7500, ItemId.Bag, "182_0_True")},
            {182100, new DonateClothesData(7500, ItemId.Bag, "182_1_True")},
            {182200, new DonateClothesData(7500, ItemId.Bag, "182_2_True")},
            {182300, new DonateClothesData(7500, ItemId.Bag, "182_3_True")},
            {182400, new DonateClothesData(7500, ItemId.Bag, "182_4_True")},
            {182500, new DonateClothesData(7500, ItemId.Bag, "182_5_True")},
            {182600, new DonateClothesData(7500, ItemId.Bag, "182_6_True")},

            {183000, new DonateClothesData(4000, ItemId.Bag, "183_0_True")},
            {183100, new DonateClothesData(4000, ItemId.Bag, "183_1_True")},
            {183200, new DonateClothesData(4000, ItemId.Bag, "183_2_True")},
            {183300, new DonateClothesData(4000, ItemId.Bag, "183_3_True")},
            {183400, new DonateClothesData(4000, ItemId.Bag, "183_4_True")},
            {183500, new DonateClothesData(4000, ItemId.Bag, "183_5_True")},
            {183600, new DonateClothesData(4000, ItemId.Bag, "183_6_True")},

            {184000, new DonateClothesData(7500, ItemId.Bag, "212_0_True")},
            {184100, new DonateClothesData(7500, ItemId.Bag, "212_1_True")},
            {184200, new DonateClothesData(7500, ItemId.Bag, "212_2_True")},
            {184300, new DonateClothesData(7500, ItemId.Bag, "212_3_True")},
            {184400, new DonateClothesData(7500, ItemId.Bag, "212_4_True")},
            {184500, new DonateClothesData(7500, ItemId.Bag, "212_5_True")},
            {184600, new DonateClothesData(7500, ItemId.Bag, "212_6_True")},

            {1861000, new DonateClothesData(4000, ItemId.Bag, "186_0_True")},
            {1861100, new DonateClothesData(4000, ItemId.Bag, "186_11_True")},

            {1861200, new DonateClothesData(4000, ItemId.Bag, "186_12_True")},
            {1861300, new DonateClothesData(4000, ItemId.Bag, "186_13_True")},
            {1861400, new DonateClothesData(4000, ItemId.Bag, "186_14_True")},
            {1861500, new DonateClothesData(4000, ItemId.Bag, "186_15_True")},
            {1861600, new DonateClothesData(4000, ItemId.Bag, "186_16_True")},
            {1861700, new DonateClothesData(4000, ItemId.Bag, "186_17_True")},

            {1861800, new DonateClothesData(4000, ItemId.Bag, "186_18_True")},
            {1862100, new DonateClothesData(4000, ItemId.Bag, "186_21_True")},

            {1862000, new DonateClothesData(4000, ItemId.Bag, "186_21_True")},

            {200000, new DonateClothesData(4000, ItemId.Bag, "200_0_True")},
            {200100, new DonateClothesData(4000, ItemId.Bag, "200_1_True")},
            {200200, new DonateClothesData(4000, ItemId.Bag, "200_2_True")},
            {200300, new DonateClothesData(4000, ItemId.Bag, "200_3_True")},
            {200400, new DonateClothesData(4000, ItemId.Bag, "200_4_True")},
            {200500, new DonateClothesData(4000, ItemId.Bag, "200_5_True")},

            {203000, new DonateClothesData(4000, ItemId.Bag, "203_0_True")},
            {203100, new DonateClothesData(4000, ItemId.Bag, "203_1_True")},
            {203203, new DonateClothesData(4000, ItemId.Bag, "203_2_True")},
            {203300, new DonateClothesData(4000, ItemId.Bag, "203_3_True")},
            {203400, new DonateClothesData(4000, ItemId.Bag, "203_4_True")},
            {203500, new DonateClothesData(4000, ItemId.Bag, "203_5_True")},

            {204010, new DonateClothesData(5000, ItemId.Bag, "204_1_True")},
            {204020, new DonateClothesData(5000, ItemId.Bag, "204_2_True")},

            {204070, new DonateClothesData(5000, ItemId.Bag, "204_7_True")},
            {204080, new DonateClothesData(5000, ItemId.Bag, "204_8_True")},
            {204090, new DonateClothesData(5000, ItemId.Bag, "204_9_True")},

            {205060, new DonateClothesData(5000, ItemId.Bag, "205_6_True")},
            {205070, new DonateClothesData(5000, ItemId.Bag, "205_7_True")},

            {205080, new DonateClothesData(5000, ItemId.Bag, "205_8_True")},
            {205090, new DonateClothesData(5000, ItemId.Bag, "205_9_True")},
            {2050100, new DonateClothesData(5000, ItemId.Bag, "205_10_True")},
            {2050110, new DonateClothesData(5000, ItemId.Bag, "205_11_True")},
            {2050120, new DonateClothesData(5000, ItemId.Bag, "205_12_True")},

            {202000, new DonateClothesData(5000, ItemId.Bag, "202_0_True")},
            {202010, new DonateClothesData(5000, ItemId.Bag, "202_1_True")},
            {202020, new DonateClothesData(5000, ItemId.Bag, "202_2_True")},
            {202030, new DonateClothesData(5000, ItemId.Bag, "202_3_True")},

            {195000, new DonateClothesData(2000, ItemId.Bag, "195_0_True")},
            {195010, new DonateClothesData(2000, ItemId.Bag, "195_1_True")},
            {195020, new DonateClothesData(2000, ItemId.Bag, "195_2_True")},
            {195030, new DonateClothesData(2000, ItemId.Bag, "195_3_True")},
            {195040, new DonateClothesData(2000, ItemId.Bag, "195_4_True")},
            {195050, new DonateClothesData(2000, ItemId.Bag, "195_5_True")},
            {195060, new DonateClothesData(2000, ItemId.Bag, "195_6_True")},
            {195070, new DonateClothesData(2000, ItemId.Bag, "195_7_True")},
            {195080, new DonateClothesData(2000, ItemId.Bag, "195_8_True")},
            {195090, new DonateClothesData(2000, ItemId.Bag, "195_9_True")},
            {1950100, new DonateClothesData(2000, ItemId.Bag, "195_10_True")},
            {1950110, new DonateClothesData(2000, ItemId.Bag, "195_11_True")},

            {169000, new DonateClothesData(2000, ItemId.Bag, "169_0_True")},
            {169010, new DonateClothesData(2000, ItemId.Bag, "169_1_True")},

            {185080, new DonateClothesData(2000, ItemId.Bag, "185_8_True")},
            {1850160, new DonateClothesData(2000, ItemId.Bag, "185_16_True")},
            {1850220, new DonateClothesData(2000, ItemId.Bag, "185_22_True")},

            {209000, new DonateClothesData(2000, ItemId.Bag, "209_0_True")},
            {209010, new DonateClothesData(2000, ItemId.Bag, "209_1_True")},

            {201000, new DonateClothesData(2000, ItemId.Bag, "201_0_True")},
            {201070, new DonateClothesData(2000, ItemId.Bag, "201_7_True")},
                      
            // м маски
            {361, new DonateClothesData(4000, ItemId.Mask, "361_0_True")},
            {36101, new DonateClothesData(4000, ItemId.Mask, "361_1_True")},
            {36102, new DonateClothesData(4000, ItemId.Mask, "361_2_True")},
            {36103, new DonateClothesData(4000, ItemId.Mask, "361_3_True")},
            {36104, new DonateClothesData(4000, ItemId.Mask, "361_4_True")},

            {360, new DonateClothesData(4000, ItemId.Mask, "360_0_True")},
            {36001, new DonateClothesData(4000, ItemId.Mask, "360_1_True")},
            {36002, new DonateClothesData(4000, ItemId.Mask, "360_2_True")},
            {36003, new DonateClothesData(4000, ItemId.Mask, "360_3_True")},
            {36004, new DonateClothesData(4000, ItemId.Mask, "360_4_True")},

            {359, new DonateClothesData(4000, ItemId.Mask, "359_0_True")},
            {35901, new DonateClothesData(4000, ItemId.Mask, "359_1_True")},
            {35902, new DonateClothesData(4000, ItemId.Mask, "359_2_True")},
            {35903, new DonateClothesData(4000, ItemId.Mask, "359_3_True")},
            {35904, new DonateClothesData(4000, ItemId.Mask, "359_4_True")},

            {358, new DonateClothesData(4000, ItemId.Mask, "358_0_True")},
            {35801, new DonateClothesData(4000, ItemId.Mask, "358_1_True")},
            {35802, new DonateClothesData(4000, ItemId.Mask, "358_2_True")},
            {35803, new DonateClothesData(4000, ItemId.Mask, "358_3_True")},
            {35804, new DonateClothesData(4000, ItemId.Mask, "358_4_True")},

            {355, new DonateClothesData(4000, ItemId.Mask, "355_0_True")},
            {35501, new DonateClothesData(4000, ItemId.Mask, "355_1_True")},
            {35502, new DonateClothesData(4000, ItemId.Mask, "355_2_True")},

            {352, new DonateClothesData(4000, ItemId.Mask, "352_0_True")},

            {344, new DonateClothesData(4000, ItemId.Mask, "344_0_True")},
            {34401, new DonateClothesData(4000, ItemId.Mask, "344_1_True")},
            {34402, new DonateClothesData(4000, ItemId.Mask, "344_2_True")},
            {34403, new DonateClothesData(4000, ItemId.Mask, "344_3_True")},
            {34404, new DonateClothesData(4000, ItemId.Mask, "344_4_True")},
            /*
            {341, new DonateClothesData(4000, ItemId.Mask, "341_0_True")},
            {34101, new DonateClothesData(4000, ItemId.Mask, "341_1_True")},
            {34102, new DonateClothesData(4000, ItemId.Mask, "341_2_True")},
            {34103, new DonateClothesData(4000, ItemId.Mask, "341_3_True")},
            {34104, new DonateClothesData(4000, ItemId.Mask, "341_4_True")},
            */

            {340, new DonateClothesData(4000, ItemId.Mask, "340_0_True")},
            {34001, new DonateClothesData(4000, ItemId.Mask, "340_1_True")},
            {34002, new DonateClothesData(4000, ItemId.Mask, "340_2_True")},
            {34003, new DonateClothesData(4000, ItemId.Mask, "340_3_True")},
            {34004, new DonateClothesData(4000, ItemId.Mask, "340_4_True")},

            {337, new DonateClothesData(4000, ItemId.Mask, "337_0_True")},
            {33701, new DonateClothesData(4000, ItemId.Mask, "337_1_True")},
            {33702, new DonateClothesData(4000, ItemId.Mask, "337_2_True")},
            {33703, new DonateClothesData(4000, ItemId.Mask, "337_3_True")},
            {33704, new DonateClothesData(4000, ItemId.Mask, "337_4_True")},

            {330, new DonateClothesData(4000, ItemId.Mask, "330_0_True")},
            {33001, new DonateClothesData(4000, ItemId.Mask, "330_1_True")},
            {33002, new DonateClothesData(4000, ItemId.Mask, "330_2_True")},
            {33003, new DonateClothesData(4000, ItemId.Mask, "330_3_True")},
            {33004, new DonateClothesData(4000, ItemId.Mask, "330_4_True")},

            {323, new DonateClothesData(4000, ItemId.Mask, "323_0_True")},
            {32301, new DonateClothesData(4000, ItemId.Mask, "323_1_True")},
            {32302, new DonateClothesData(4000, ItemId.Mask, "323_2_True")},
            {32303, new DonateClothesData(4000, ItemId.Mask, "323_3_True")},
            {32304, new DonateClothesData(4000, ItemId.Mask, "323_4_True")},

            {322, new DonateClothesData(4000, ItemId.Mask, "322_0_True")},
            {32201, new DonateClothesData(4000, ItemId.Mask, "322_1_True")},
            {32202, new DonateClothesData(4000, ItemId.Mask, "322_2_True")},
            {32203, new DonateClothesData(4000, ItemId.Mask, "322_3_True")},
            {32204, new DonateClothesData(4000, ItemId.Mask, "322_4_True")},

            {320, new DonateClothesData(4000, ItemId.Mask, "320_0_True")},
            {32001, new DonateClothesData(4000, ItemId.Mask, "320_1_True")},
            {32002, new DonateClothesData(4000, ItemId.Mask, "320_2_True")},
            {32003, new DonateClothesData(4000, ItemId.Mask, "320_3_True")},
            {32004, new DonateClothesData(4000, ItemId.Mask, "320_4_True")},

            {318, new DonateClothesData(4000, ItemId.Mask, "318_0_True")},
            {31801, new DonateClothesData(4000, ItemId.Mask, "318_1_True")},
            {31802, new DonateClothesData(4000, ItemId.Mask, "318_2_True")},
            {31803, new DonateClothesData(4000, ItemId.Mask, "318_3_True")},
            {31804, new DonateClothesData(4000, ItemId.Mask, "318_4_True")},

            {33900, new DonateClothesData(4000, ItemId.Mask, "339_0_True")},
            {33910, new DonateClothesData(4000, ItemId.Mask, "339_1_True")},
            {33920, new DonateClothesData(4000, ItemId.Mask, "339_2_True")},
            {33930, new DonateClothesData(4000, ItemId.Mask, "339_3_True")},
            {33940, new DonateClothesData(4000, ItemId.Mask, "339_4_True")},
            {33950, new DonateClothesData(4000, ItemId.Mask, "339_5_True")},

            {29800, new DonateClothesData(4000, ItemId.Mask, "298_0_True")},
            {29810, new DonateClothesData(4000, ItemId.Mask, "298_1_True")},
            {29820, new DonateClothesData(4000, ItemId.Mask, "298_2_True")},
            {29830, new DonateClothesData(4000, ItemId.Mask, "298_3_True")},
            {29840, new DonateClothesData(4000, ItemId.Mask, "298_4_True")},
            {29850, new DonateClothesData(4000, ItemId.Mask, "298_5_True")},
            {29860, new DonateClothesData(4000, ItemId.Mask, "298_6_True")},
            {29870, new DonateClothesData(4000, ItemId.Mask, "298_7_True")},

            {30300, new DonateClothesData(4000, ItemId.Mask, "303_0_True")},
            {30310, new DonateClothesData(4000, ItemId.Mask, "303_1_True")},
            {30320, new DonateClothesData(4000, ItemId.Mask, "303_2_True")},
            {30330, new DonateClothesData(4000, ItemId.Mask, "303_3_True")},
            {30340, new DonateClothesData(4000, ItemId.Mask, "303_4_True")},
            {30350, new DonateClothesData(4000, ItemId.Mask, "303_5_True")},
            {30360, new DonateClothesData(4000, ItemId.Mask, "303_6_True")},
            {30370, new DonateClothesData(4000, ItemId.Mask, "303_7_True")},

            {31700, new DonateClothesData(4000, ItemId.Mask, "317_0_True")},
            {31710, new DonateClothesData(4000, ItemId.Mask, "317_1_True")},
            {31720, new DonateClothesData(4000, ItemId.Mask, "317_2_True")},
            {31730, new DonateClothesData(4000, ItemId.Mask, "317_3_True")},
            {31740, new DonateClothesData(4000, ItemId.Mask, "317_4_True")},
            {31750, new DonateClothesData(4000, ItemId.Mask, "317_5_True")},
            {31760, new DonateClothesData(4000, ItemId.Mask, "317_6_True")},
            {31770, new DonateClothesData(4000, ItemId.Mask, "317_7_True")},

            {27600, new DonateClothesData(4000, ItemId.Mask, "276_0_True")},
            {27610, new DonateClothesData(4000, ItemId.Mask, "276_1_True")},
            {27620, new DonateClothesData(4000, ItemId.Mask, "276_2_True")},
            {27630, new DonateClothesData(4000, ItemId.Mask, "276_3_True")},

            {22100, new DonateClothesData(4000, ItemId.Mask, "221_0_True")},
            {22110, new DonateClothesData(4000, ItemId.Mask, "221_1_True")},
            {22120, new DonateClothesData(4000, ItemId.Mask, "221_2_True")},
            {22130, new DonateClothesData(4000, ItemId.Mask, "221_3_True")},

            {28700, new DonateClothesData(4000, ItemId.Mask, "287_0_True")},
            {28710, new DonateClothesData(4000, ItemId.Mask, "287_1_True")},
            {28720, new DonateClothesData(4000, ItemId.Mask, "287_2_True")},
            {28730, new DonateClothesData(4000, ItemId.Mask, "287_3_True")},

            {28100, new DonateClothesData(4000, ItemId.Mask, "281_0_True")},
            {28110, new DonateClothesData(4000, ItemId.Mask, "281_1_True")},
            {28120, new DonateClothesData(4000, ItemId.Mask, "281_2_True")},
            {28130, new DonateClothesData(4000, ItemId.Mask, "281_3_True")},

            {31330, new DonateClothesData(4000, ItemId.Mask, "313_3_True")},

            // шапки

            {239000, new DonateClothesData(4000, ItemId.Hat, "239_0_True")},
            {239010, new DonateClothesData(4000, ItemId.Hat, "239_1_True")},
            {239020, new DonateClothesData(4000, ItemId.Hat, "239_2_True")},
            {239030, new DonateClothesData(4000, ItemId.Hat, "239_3_True")},

            {213030, new DonateClothesData(4000, ItemId.Hat, "239_3_True")},

        };

        private Dictionary<string, ItemId> clothingTypes = new Dictionary<string, ItemId>
        {
            { "bags", ItemId.Bag },
            { "shirts", ItemId.Undershit }, // Замените на соответствующий элемент
            { "pants", ItemId.Leg },         // Замените на соответствующий элемент
            { "shoes", ItemId.Feet },        // Замените на соответствующий элемент
            { "hats", ItemId.Hat }           // Замените на соответствующий элемент
        };

        [CustomEvent("server.donate.buy.clothes1")]
        public void OnBuyClothes(ExtPlayer player, string img, int price)
        {
            var accountData = player.GetAccountData();
            if (accountData == null) return;


            if (accountData.Aquacoins < price)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);
                return;
            }

            // Извлечение данных из URL
            var regex = new Regex(@"inventoryItems/clothes/(?<gender>male|female)/(?<typeclothes>\w+)/(?<data>\w+_\w+\.png)");
            var match = regex.Match(img);

            if (match.Success)
            {
                string type = "clothes";
                string gender = match.Groups["gender"].Value;
                string typeclothes = match.Groups["typeclothes"].Value;
                string data = match.Groups["data"].Value.Replace(".png", ""); // Убираем расширение .png

                // Добавляем _True, если gender равен male
                if (gender == "male")
                {
                    data += "_True"; // Добавляем суффикс _True
                }

                if (gender == "female")
                {
                    data += "_False"; // Добавляем суффикс _True
                }

                if (clothingTypes.TryGetValue(typeclothes, out ItemId itemId))
                {
                    // Проверяем, есть ли свободные слоты в инвентаре
                    // if (Repository.isFreeSlots(player, itemId, 1) == 0) // Здесь itemId — это уже ItemId
                    // {
                    //     player.SendChatMessage("Ошибка: недостаточно свободных слотов в инвентаре.");
                    //     return;
                    // }

                    // Добавляем новый предмет в инвентарь
                                            var characterData = player.GetCharacterData();

                        if (characterData == null) return;
                    else if (Repository.isFreeSlots(player, itemId, 1) != 0) return;
                    Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", itemId, 1, data);
                    UpdateData.Aquacoins(player, -price, msg: LangFunc.GetText("Покупка одежды"));
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PremiumClothesBuy), 3000);
                    // Логика обработки покупки одежды
                }
                else
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Ошибка: при покупке одежды"), 3000);
                }
            }
            else
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Произошла ошибка"), 3000);
            }
        }


 private Dictionary<string, ItemId> clothingTypesRubles = new Dictionary<string, ItemId>
        {
            { "bags", ItemId.Bag },
            { "tops", ItemId.Top },
            { "shirts", ItemId.Undershit }, // Замените на соответствующий элемент
            { "pants", ItemId.Leg },         // Замените на соответствующий элемент
            { "shoes", ItemId.Feet },        // Замените на соответствующий элемент
            { "hats", ItemId.Hat },
            { "accessories", ItemId.Jewelry },
            { "legs", ItemId.Leg },
            { "masks", ItemId.Mask }           // Замените на соответствующий элемент
        };

        [CustomEvent("server.donate.buy.clothes2")]
        public void OnBuyClothesRubles(ExtPlayer player, string img, int price)
        {
            var accountData = player.GetAccountData();
            if (accountData == null) return;

            if (accountData.RedBucks < price)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("У вас недостаточно Р"), 3000);
                return;
            }

            // Извлечение данных из URL
            var regex = new Regex(@"inventoryItems/clothes/(?<gender>male|female)/(?<typeclothes>\w+)/(?<data>\w+_\w+\.png)");
            var match = regex.Match(img);

            if (match.Success)
            {
                string type = "clothes";
                string gender = match.Groups["gender"].Value;
                string typeclothes = match.Groups["typeclothes"].Value;
                string data = match.Groups["data"].Value.Replace(".png", ""); // Убираем расширение .png

                // Добавляем _True, если gender равен male
                if (gender == "male")
                {
                    data += "_True"; // Добавляем суффикс _True
                }

                if (gender == "female")
                {
                    data += "_False"; // Добавляем суффикс _True
                }

                if (clothingTypesRubles.TryGetValue(typeclothes, out ItemId itemId))
                {
                    // Проверяем, есть ли свободные слоты в инвентаре
                    // if (Repository.isFreeSlots(player, itemId, 1) == 0) // Здесь itemId — это уже ItemId
                    // {
                    //     player.SendChatMessage("Ошибка: недостаточно свободных слотов в инвентаре.");
                    //     return;
                    // }

                    // Добавляем новый предмет в инвентарь
                    var characterData = player.GetCharacterData();

                    if (characterData == null) return;
                    else if (Repository.isFreeSlots(player, itemId, 1) != 0) return;
                    Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", itemId, 1, data);
                    UpdateData.Rubles(player, -price, msg: LangFunc.GetText("Покупка одежды"));
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PremiumClothesBuy), 3000);
                    // Логика обработки покупки одежды
                }
                else
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Ошибка: при покупке одежды"), 3000);
                }
            }
            else
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Произошла ошибка"), 3000);
            }
        }

            

                [CustomEvent("server.donate.buy.clothes")]
                public void BuyClothes(ExtPlayer player, int id)
                {

                    try

                    {

                        if (!DonateClothesList.ContainsKey(id)) return;

                        DonateClothesData cData = DonateClothesList[id];



                        var accountData = player.GetAccountData();

                        if (accountData == null) return;

                        if (accountData.Aquacoins < cData.PriceRB)

                        {

                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetAC), 3000);

                            return;

                        }

                        var characterData = player.GetCharacterData();

                        if (characterData == null) return;

                        else if (Repository.isFreeSlots(player, cData.ItemId, 1) != 0) return;

                        Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", cData.ItemId, 1, cData.Data);

                        UpdateData.Aquacoins(player, -cData.PriceRB, msg: LangFunc.GetText(LangType.Ru, DataName.LKLogBuyClothes, id));

                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PremiumClothesBuy), 3000);

                    }

                    catch (Exception e)

                    {

                        Log.Write($"BuyClothes Exception: {e.ToString()}");

                    }
                }



                private List<List<object>> VehicleNumberData = new List<List<object>>
        {
            new List<object>{500000, "$", "Обычный"},//0
            new List<object>{5000, "RB", "Редкий"},//1
            new List<object>{7000, "RB", "Уникальный"},//2
            new List<object>{10000, "RB", "Уникальный"},//3
            new List<object>{15000, "RB", "Люкс"},//4
            new List<object>{35000, "RB", "Люкс"}//5
            
        };
                public static int GetVehicleNumberPrice(string number)
                {
                    object[] test = { 30000, "RB", "Люкс" };

                    var rg = new Regex(@"([A-Za-z]{1,1})([0-9]{1,1})([0-9]{1,1})([0-9]{1,1})([A-Za-z]{1,1})", RegexOptions.IgnoreCase);

                    if (rg.IsMatch(number))
                    {
                        var coincidence = 0;
                        for (var i = 1; i < 4; i++)
                        {
                            for (var x = i + 1; x < 4; x++)
                            {
                                if (number[i] == number[x]) coincidence++;
                            }
                        }

                        if (number[0] != number[4])
                        {
                            if (coincidence == 0)
                                return 0;//вирты
                            if (coincidence == 1 && number[1] != number[3])
                                return 1;
                            if (coincidence == 1 && number[1] == number[3])
                                return 2;
                            if (coincidence == 3)
                                return 3;
                        }
                        else if (number[0] == number[4])
                        {
                            if (coincidence == 0)
                                return 1;
                            if (coincidence == 1 && number[1] != number[3])
                                return 2;
                            if (coincidence == 1 && number[1] == number[3])
                                return 3;
                            if (coincidence == 3)
                                return 4;
                        }
                    }

                    return 5;
                }
                [CustomEvent("server.donate.buyVehNumber")]
                public void BuyVehNumber(ExtPlayer player, string number)
                {
                    var accountData = player.GetAccountData();
                    if (accountData == null) return;

                    var characterData = player.GetCharacterData();
                    if (characterData == null) return;

                    if (!FunctionsAccess.IsWorking("donatebuyVehNumber"))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                        return;
                    }
                    number = number.ToUpper();

                    var rg = new Regex(@"^[A-Z0-9]+$", RegexOptions.IgnoreCase);
                    if (!rg.IsMatch(number))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IncorrectInputNewNumber), 3000);
                        return;
                    }

                    if (VehicleManager.VehicleNumbers.Contains(number))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Номер уже существует", 3000);
                        return;
                    }
                    var numberData = VehicleNumberData[GetVehicleNumberPrice(number)];

                    var money = Convert.ToInt32(numberData[0]);

                    if (numberData[1].ToString() == "$" && UpdateData.CanIChange(player, money, true) != 255) return;
                    if (numberData[1].ToString() == "RB" && accountData.RedBucks < money)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);
                        return;
                    }
                    if (Chars.Repository.isFreeSlots(player, ItemId.VehicleNumber, 1) != 0)
                        return;

                    Chars.Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.VehicleNumber, 1, number);

                    if (numberData[1].ToString() == "$")
                    {
                        GameLog.Money($"player({characterData.UUID})", $"buyVehNumber", money, $"buyVehNumber");
                        Wallet.Change(player, -money);
                    }
                    else
                    {
                        Players.Phone.Messages.Repository.AddSystemMessage(player, (int)DefaultNumber.RedAge, LangFunc.GetText(LangType.Ru, DataName.DonNumBuy, number, money), DateTime.Now);
                        UpdateData.RedBucks(player, -money, LangFunc.GetText(LangType.Ru, DataName.DonNumBuy, number, money));
                    }
                    //client.donate.close
                    Trigger.ClientEvent(player, "client.donate.close");
                }

                private List<List<object>> SimData = new List<List<object>>
        {
            new List<object>{55000, "RB", "Люкс"},//0
            new List<object>{45000, "RB", "Люкс"},//1
            new List<object>{35000, "RB", "Люкс"},//2
            new List<object>{25000, "RB", "Редкий"},//3
            new List<object>{20000, "RB", "Редкий"},//4
            new List<object>{15000, "RB", "Уникальный"},//5
            new List<object>{10000, "RB", "Уникальный"},//6
            new List<object>{7500, "RB", "Уникальный"},//7
            new List<object>{5000, "RB", "Обычный"},//8
            
        };

                [CustomEvent("server.donate.buySim")]
                public void BuyVehNumber(ExtPlayer player, int sim)
                {
                    var accountData = player.GetAccountData();
                    if (accountData == null) return;

                    var characterData = player.GetCharacterData();
                    if (characterData == null) return;

                    if (!FunctionsAccess.IsWorking("donatebuySim"))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                        return;
                    }

                    if (sim < 1 || sim > 999_999_999)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Неверный формат номера", 3000);
                        return;
                    }

                    if (Players.Phone.Sim.Repository.Contains(sim))
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Номер уже существует", 3000);
                        return;
                    }

                    var numberData = SimData[sim.ToString().Length - 1];

                    var money = Convert.ToInt32(numberData[0]);

                    if (accountData.RedBucks < money)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NetRB), 3000);
                        return;
                    }
                    if (Chars.Repository.isFreeSlots(player, ItemId.SimCard, 1) != 0)
                        return;

                    Chars.Repository.AddNewItem(player, $"char_{characterData.UUID}", "inventory", ItemId.SimCard, 1, sim.ToString());

                    Players.Phone.Messages.Repository.AddSystemMessage(player, (int)DefaultNumber.RedAge, LangFunc.GetText(LangType.Ru, DataName.DonSimBuy, sim, money), DateTime.Now);
                    UpdateData.RedBucks(player, -money, LangFunc.GetText(LangType.Ru, DataName.DonSimBuy, sim, money));
                    //client.donate.close
                    Trigger.ClientEvent(player, "client.donate.close");
                }

            }
        }
    }
}