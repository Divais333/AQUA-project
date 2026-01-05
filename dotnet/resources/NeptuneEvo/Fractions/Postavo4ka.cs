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

public class ContainerSpawn : Script
{
    //    private Vector3 submarinePosition = new Vector3(1267.8098, 4111.1064, 33.733814);

    public static class GlobalVariables
    {
        public static List<CustomLabel> customLabels = new List<CustomLabel>();
        public static List<GTANetworkAPI.Object> singleBoxes = new List<GTANetworkAPI.Object>();
        public static bool isPostavkaStarted = false;
        public static List<ContainerBoxesSpawner> containers = new List<ContainerBoxesSpawner>();
        public static GTANetworkAPI.Object xm_prop_x17_sub = null;


        //        public static ColShape postavkaColShape;
        public static Vector3 Postavka = new Vector3(1299.907, 4218.0005, 32.981586);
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

        public static void StartPostavkaCommand(ExtPlayer player)
        {
            var fractionData = player.GetFractionData();
         
            if (fractionData == null || (fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.CITY && fractionData.Id != (int)NeptuneEvo.Fractions.Models.Fractions.ARMY))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Доступ к заказу поставки есть только у SANG / GOV"), 3000);
                    return;
                }

            isPostavkaStarted = true;
            ContainerSpawn containerSpawn = new ContainerSpawn();

            ContainerBoxesSpawner containerSpawner = new ContainerBoxesSpawner(Postavka, new Vector3(), MaterialsSupply.CountContainers);
            containers.Add(containerSpawner);

            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.ZakazPostavki), 10000);
            Main.CreateBlip(new Main.BlipData(750, "Загрузка материалов", Postavka, 31, true));
            CustomColShape.CreateCylinderColShape(Postavka, 6, 3, 0, ColShapeEnums.Postavka, 0);
            Vector3 position = new Vector3(1282.1276, 4128.7837, 41.521706); // Замените x, y, z на фактические координаты
            uint model = NAPI.Util.GetHashKey("xm_prop_x17_sub"); //mj_prop_addon_weapbox
            xm_prop_x17_sub = NAPI.Object.CreateObject(model, position, new Vector3(), 255, 0);

            //            postavkaColShape = CustomColShape.CreateCylinderColShape(Postavka, 6, 3, 0, ColShapeEnums.Postavka, 0);
            //gos
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.ARMY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.CITY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.POLICE, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.FIB, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.EMS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaGOS), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.MERRYWEATHER, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaGOS), true);
            //crime
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.FAMILY, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.VAGOS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.MARABUNTA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.BALLAS, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.BLOOD, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.YAKUZA, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.RUSSIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.ARMENIAN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaCrime), true);
            Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.LCN, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.SendInfoStartPostavkaCrime), true);
            return;
        }
    }

    // Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoPolice), 3000); return;
    //  Trigger.SendChatMessage(player, "~r~Redname OFF");
    /*
    [Interaction(ColShapeEnums.ZakazPostavki)]
public static void ZakazPostavo4ki(ExtPlayer player, int _)
{
    try
    {
        Trigger.ClientEvent(player, "client.sm.exit");
        Trigger.ClientEvent(player, "openDialog", "ZAKAZ_POSTAVO4KI", "Вы действительно хотите заказать поставку материалов?");

        // Вызываем команду startpostavka
        GlobalVariables.StartPostavkaCommand(player);
    }
    catch (Exception e)
    {
        Log.Write($"RemoveCars Exception: {e.ToString()}");
    }
}

    */


    public ContainerSpawn()
    {

    }
}


public class ContainerBoxesSpawner
{

    public class CustomLabel
    {
        public TextLabel Label { get; private set; }

        public CustomLabel(TextLabel label)
        {
            Label = label;
        }

        public void Delete()
        {
            // Здесь вы можете добавить код для удаления текстовой метки
            // Возможно, вам придется использовать некоторые функции RAGE Multiplayer
            NAPI.Entity.DeleteEntity(Label.Handle);
        }
    }

    public void RemoveAllBoxes()
    {
        while (_boxes.Count > 0)
        {
            var box = _boxes.Pop();
            NAPI.Entity.DeleteEntity(box);
        }
    }


    public void RemoveBox()
    {
        if (_boxes.Count > 0)
        {
            var box = _boxes.Pop();
            NAPI.Entity.DeleteEntity(box);
        }
    }
    /*
    public static List<(float distOffset, float zOffset)> SingleBoxPositionOffsets = new List<(float distOffset, float zOffset)>
{
    (distOffset: 0.6f, zOffset: 0),
};

*/
    public static List<(float distOffset, float zOffset)> PositionOffsets = new List<(float distOffset, float zOffset)>
    {
    // Колонна 1
    (distOffset: 1.2f, zOffset: 0),
    (distOffset: 1.2f, zOffset: 0.4F),
    (distOffset: 1.2f, zOffset: 0.8F),
    (distOffset: 1.2f, zOffset: 1.2F),

    // Колонна 2
    (distOffset: 0, zOffset: 0),
    (distOffset: 0, zOffset: 0.4F),
    (distOffset: 0, zOffset: 0.8F),
    (distOffset: 0, zOffset: 1.2F),

    // Колонна 3
    (distOffset: -1.2f, zOffset: 0),
    (distOffset: -1.2f, zOffset: 0.4F),
    (distOffset: -1.2f, zOffset: 0.8F),
    (distOffset: -1.2f, zOffset: 1.2F),
};
    private int _materialsPerBox;
    private Stack<GTANetworkAPI.Object> _boxes = new Stack<GTANetworkAPI.Object>();

    public ContainerBoxesSpawner(Vector3 position, Vector3 containerRotation, int countBox, List<(float distOffset, float zOffset)> positionOffsets)
    {
        _materialsPerBox = countBox / positionOffsets.Count;

        var boxRotation = containerRotation;

        for (int i = 0; i < positionOffsets.Count; i++)
        {
            var offsets = positionOffsets[i];
            var boxPosition = position + new Vector3(offsets.distOffset, 0, offsets.zOffset);

            _boxes.Push(NAPI.Object.CreateObject(NAPI.Util.GetHashKey("prop_box_ammo03a"), boxPosition, boxRotation));
        }
    }


    public ContainerBoxesSpawner(Vector3 position, Vector3 containerRotation, int countBox)
    {
        _materialsPerBox = countBox / PositionOffsets.Count;

        var boxRotation = containerRotation;

        for (int i = 0; i < PositionOffsets.Count; i++)
        {
            var offsets = PositionOffsets[i];
            var boxPosition = position + new Vector3(offsets.distOffset, 0, offsets.zOffset);

            _boxes.Push(NAPI.Object.CreateObject(NAPI.Util.GetHashKey("prop_box_ammo03a"), boxPosition, boxRotation));
        }
    }

}

public static class MaterialsSupply
{
    public const int CountContainers = 20;
}
