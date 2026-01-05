using GTANetworkAPI;
using System.Collections.Generic;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo;
using static ContainerSpawn;
using Localization;
using System.Drawing;
using NeptuneEvo.Fractions;
using NeptuneEvo.Fractions.Player;
using Redage.SDK;
using System.Timers;
using static ContainerBoxesSpawner;
using NeptuneEvo.Table.Models;
using System;
using NeptuneEvo.Core;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Players.Phone.Messages.Models;

public class GlobalRobberyGunShop : Script
{
    private static bool isRobberyGunShop;


    //    private Vector3 submarinePosition = new Vector3(1267.8098, 4111.1064, 33.733814);

    public static class RobberyGunShopList
    {
        public static List<CustomLabel> customLabels = new List<CustomLabel>();
        public static List<GTANetworkAPI.Object> singleBoxes = new List<GTANetworkAPI.Object>();
        public static bool isRobberyGunShop = false;
        public static List<ContainerBoxesSpawner> containers = new List<ContainerBoxesSpawner>();
        //        public static GTANetworkAPI.Object xm_prop_x17_sub = null;

        //        public static ColShape postavkaColShape;
        public static Vector3 RobberyGunShopEnums = new Vector3(22.034647, -1110.1521, 29.797009);
        public static int totalBoxCount = 0; // общее количество взятых ящиков
        public static int maxTotalBoxCount = 12; // максимальное общее количество ящиков, которые 
        /*   2 кнопка
        public static void Perform(ExtPlayer player)
        {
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
            Console.WriteLine("Starting postavka command30k"); // Добавлено логирование
            GlobalVariables.StartPostavkaCommand(player);
        }*/

        public static void RobberyGunShopStart(ExtPlayer player)
        {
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
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotGOV), 3000);
                return;
            }

            //            Main.CreateBlip(new Main.BlipData(616, "Ограбление GunShop", RobberyGunShopEnums, 31, true));
            Sounds.Play3d(RobberyGunShopEnums, 150, "heliCrash", "sounds/ograblenie.mp3", new SoundData
            {
                maxDistance = 40,
                fade = 1000,
                volume = 1f
            });
            //            uint model = NAPI.Util.GetHashKey("xm_prop_x17_sub");
            //           xm_prop_x17_sub = NAPI.Object.CreateObject(model, position, new Vector3(), 255, 0);

            //gos
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.ARMY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.CITY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.POLICE, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.FIB, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.EMS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.MERRYWEATHER, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopGOS), true);
            //crime
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.FAMILY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.VAGOS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.MARABUNTA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.BALLAS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.BLOOD, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.YAKUZA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.RUSSIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.ARMENIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.LCN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartRobberyGunShopCrime), true);
            return;
        }
    }
}