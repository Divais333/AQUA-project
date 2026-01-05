using GTANetworkAPI;
using System.Collections.Generic;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo;
//using static ContainerSpawn;
using Localization;
using NeptuneEvo.Fractions;
using NeptuneEvo.Fractions.Player;
using Redage.SDK;
//using static ContainerBoxesSpawner;
using NeptuneEvo.Table.Models;
using System;
using NeptuneEvo.Chars;

public class SpankPostavka : Script
{

    public static class SpankPostavkaList
    {
        //        public static List<CustomLabel> customLabels = new List<CustomLabel>();
        public static List<GTANetworkAPI.Object> singleBoxes = new List<GTANetworkAPI.Object>();
        public static bool IsSpankPostavka = false;
        public static List<SpankBoxesSpawner> containers = new List<SpankBoxesSpawner>();
        //        public static GTANetworkAPI.Object xm_prop_x17_sub = null;

        //        public static ColShape postavkaColShape;
        public static Vector3 SpankPosition = new Vector3(713.5741, 4093.6995, 34.727818);
        public static int totalBoxCount = 0; // общее количество взятых ящиков
        public static int maxTotalBoxCount = 12; // максимальное общее количество ящиков, которые 
        private static DateTime lastPostavka;
        private static GTANetworkAPI.Object xm_prop_x17_sub;

        public static ExtColShape PedColshape { get; private set; }

        [ServerEvent(Event.ResourceStart)]
        public static void onResourceStart()
        {
            Main.CreateBlip(new Main.BlipData(51, "AZ", SpankPosition, 1, true));
            CustomColShape.CreateCylinderColShape(SpankPosition, 6, 3, 0, ColShapeEnums.SpankPosition, 0);

        }

        public static void Take(ExtPlayer player)
        {
            // Получаем текущее время на сервере
            DateTime serverTime = DateTime.Now;

            
            if (serverTime.Hour < 12 || serverTime.Hour >= 22)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Заказ медикаментов доступен с 12:00 до 22:00.", 3000);
                return;
            }
            
            if (IsSpankPostavka)
            {
                //               Console.WriteLine("Postavka already started");
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PostavkaTrue), 3000);
                return;
            }

            if ((DateTime.Now - lastPostavka).TotalHours < 1)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Нельзя слишком часто заказывать медикаменты.", 3000);
                return;
            }

            if (!player.IsFractionAccess(RankToAccess.ZAKAZ_POSTAVO4KI))
            {
                //               Console.WriteLine("Player does not have fraction access");
                return;
            }
            //            Console.WriteLine("Starting postavka command30k");
            StartPostavkaCommand(player);
            lastPostavka = DateTime.Now;
        }

        [Interaction(ColShapeEnums.SpankPosition)]
        public static void TakeSpank(ExtPlayer player)
        {

            // Проверяем, была ли запущена поставка
            if (!IsSpankPostavka)
            {

                return;
            }

            // Проверяем, прикреплен ли уже ящик
            if (Attachments.HasAttachment(player, Attachments.AttachmentsName.Medboxaz))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас в руках ящик", 3000);
                return;
            }

            var fractionData = player.GetFractionData();
            if (fractionData == null || fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.ARMY)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotArmy), 3000);
                return;
            }

            Attachments.AddAttachment(player, Attachments.AttachmentsName.Medboxaz);
            NeptuneEvo.Trigger.PlayAnimation(player, "anim@heists@box_carry@", "idle", 49);

            // Удаляем ящик с сцены
            if (SpankBoxesSpawner._boxes.Count > 0)
            {
                var box = SpankBoxesSpawner._boxes.Pop();
                NAPI.Entity.DeleteEntity(box);
            }

            totalBoxCount++; // увеличиваем общий счетчик ящиков

            // Проверяем, не превысило ли общее количество взятых ящиков максимальное значение
            if (totalBoxCount >= maxTotalBoxCount)
            {
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.LastTakeBox), 3000);
                IsSpankPostavka = false; // завершаем поставку
                PostavkaStop();
                CustomColShape.DeleteColShape(PedColshape);

                if (xm_prop_x17_sub != null)
                {
                    xm_prop_x17_sub.Delete();
                    xm_prop_x17_sub = null;
                }
                // Удаляем ящики
                foreach (var container in containers)
                {
                    container.RemoveAllBoxes();
                }
                containers.Clear();
            }

        }

        public static void PostavkaStop()
        {
            try
            {
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.FAMILY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticCrime), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.VAGOS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticCrime), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.MARABUNTA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticCrime), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.BALLAS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticCrime), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.BLOOD, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticCrime), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.YAKUZA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticCrime), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.RUSSIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticCrime), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.ARMENIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticCrime), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.LCN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticCrime), true); // SendStartPostavkaCrime
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.POLICE, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticGOS), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticGOS), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.FIB, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticGOS), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.ARMY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticGOS), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.EMS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticGOS), true);
                Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.CITY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendStartPostavkaAnalgeticGOS), true);
                return;
            }
            catch (Exception e)
            {
                NAPI.Util.ConsoleOutput($"PostavkaStop Exception: {e.ToString()}");
            }
        }

        public static void StartPostavkaCommand(ExtPlayer player)
        {
            var fractionData = player.GetFractionData();

            if (fractionData == null || (fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.CITY && fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.ARMY))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Доступ к заказу поставки есть только у SANG / GOV"), 3000);
                    return;
                }

            IsSpankPostavka = true;
            SpankBoxesSpawner.ContainerBoxesSpawner(SpankBoxesSpawner.SpankPosition, new Vector3(), MaterialsSupply.CountContainers, SpankBoxesSpawner.PositionOffsets);

            Main.CreateBlip(new Main.BlipData(51, "Поставка", SpankPosition, 1, true));
            PedColshape = CustomColShape.CreateCylinderColShape(SpankPosition, 6, 3, 0, ColShapeEnums.SpankPosition, 0);
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.ZakazPostavki), 10000);
            Vector3 position = new Vector3(714.1896, 4059.3953, 29.735622); // Замените x, y, z на фактические координаты
            uint model = NAPI.Util.GetHashKey("xm_prop_x17_sub"); //mj_prop_addon_weapbox
            xm_prop_x17_sub = NAPI.Object.CreateObject(model, position, new Vector3(), 255, 0);

            //            postavkaColShape = CustomColShape.CreateCylinderColShape(Postavka, 6, 3, 0, ColShapeEnums.Postavka, 0);
            //gos
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.ARMY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.CITY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.POLICE, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.FIB, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.EMS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.MERRYWEATHER, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticGOS), true);
            //crime
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.FAMILY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.VAGOS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.MARABUNTA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.BALLAS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.BLOOD, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.YAKUZA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.RUSSIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.ARMENIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.LCN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartAnalgeticCrime), true);
            return;
        }
    }
}