using GTANetworkAPI;
using NeptuneEvo.Handles;
using NeptuneEvo;
using Localization;
using NeptuneEvo.Fractions;
using NeptuneEvo.Fractions.Player;
using System;
using System.Threading.Tasks;

public class Vzh : Script
{
    //    private Vector3 submarinePosition = new Vector3(1267.8098, 4111.1064, 33.733814);

    public static class GlobalVzh
    {
        public static bool isVzhStarted = false;
        private static ExtPlayer eventStarterPlayer;
        private static Vector3 VzhPos = new Vector3(2738.181, 1642.2802, 24.803595); // Example position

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

    //    [Command("startvzh1")]
    //    public static void startvzh1()
    //    {
    //     StartVzhEvent(true);
    //    }

        public static void StartVzhEvent(bool needStart = false)
        {
            if (needStart)
            {
             ///   Console.WriteLine("Starting VzhEnd after 1 minute");
                isVzhStarted = true;
                NotifyFractions();
                // Запускаем VzhEnd через минуту (60 000 миллисекунд)
               Task.Delay(TimeSpan.FromMinutes(60)).ContinueWith((task) =>
                {
                    VzhEnd(null); // Передаем нужные параметры, если требуется
                });
            }
        }



    private static void NotifyFractions()
    {
        var message = "!{#F08080}[F] " + LangFunc.GetText("Через 60 минут начнется мероприятие Война за Хамеры");
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.ARMY, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.CITY, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.SHERIFF, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.POLICE, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.FIB, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.EMS, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.MERRYWEATHER, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.FAMILY, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.VAGOS, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.MARABUNTA, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.BALLAS, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.BLOOD, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.YAKUZA, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.RUSSIAN, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.ARMENIAN, message, true);
        Manager.sendFractionMessage((int)NeptuneEvo.Fractions.Models.Fractions.LCN, message, true);
    }
    

    public static async void VzhEnd(ExtPlayer player)
    {
        foreach (ExtPlayer foreachPlayer in NeptuneEvo.Character.Repository.GetPlayers())
        {
            var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
            if (foreachMemberFractionData == null)
                continue;

            var fracId = foreachPlayer.GetFractionId();
            if (Configs.IsFractionVzh(fracId))
            {
                Trigger.ClientEvent(foreachPlayer, "create.blip.vzh", VzhPos.X, VzhPos.Y, VzhPos.Z, "Война за хамеры");
                NAPI.Chat.SendChatMessageToAll("!{#FFD900}[ВЗХ] МЕРОПРИЯТИЕ ВОЙНА ЗА ХАМЕРЫ НАЧАТА!");
                break;
            }
        }

        

        for (int i = 0; i < 4; i++)
        {
            await Task.Delay(TimeSpan.FromMinutes(10));
            NAPI.Task.Run(() => NeptuneEvo.Fractions.CarDelivery.CreateVzrCar(player));
        }

        NAPI.Task.Run(() => NeptuneEvo.Fractions.CarDelivery.CreateVzrCar(player));

        await Task.Delay(TimeSpan.FromMinutes(10));

        foreach (ExtPlayer foreachPlayer in NeptuneEvo.Character.Repository.GetPlayers())
        {
            var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
            if (foreachMemberFractionData == null)
                continue;

            var fracId = foreachPlayer.GetFractionId();
            if (Configs.IsFractionVzh(fracId))
            {
                NAPI.Chat.SendChatMessageToAll("!{#FFD900}[ВЗХ] МЕРОПРИЯТИЕ ВОЙНА ЗА ХАМЕРЫ ЗАКОНЧЕНО!");
                Trigger.ClientEvent(foreachPlayer, "remove.blip.vzh");
                isVzhStarted = false;
                break;
            }
        }
    }

    public static void PaydayVzhStart(bool needStart = false)
    {
        var hour = DateTime.Now.Hour;
      //  Console.WriteLine("Current hour: " + hour.ToString());

        // Добавляем проверку времени
        if (hour == 18)
        {
            // Выполняем код только если текущий час равен 4
            StartVzhEvent(needStart);
        }
        else
        {
            // Если текущее время не 4 часа утра, не выполняем код
          //  Console.WriteLine("Not 4 AM, skipping execution.");
          return;
        }
    }

    }
}

    