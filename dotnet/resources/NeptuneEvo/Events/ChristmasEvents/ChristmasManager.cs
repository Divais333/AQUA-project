using Localization;
using NeptuneEvo.Character;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Events.Christmas.Player;
using NeptuneEvo.Events.Christmas.Data;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace NeptuneEvo.Events.ChristmasEvents
{
    public class ChristmasEvents
    {



    [CustomEvent("open.christman.events")]
    public static void CanTakeCandy(ExtPlayer player)
    {
        try
        {
            var sessionData = player.GetSessionData();
            if (sessionData is null) return;

            DateTime eventEndDate = new DateTime(2025, 1, 15);
            DateTime currentDate = DateTime.Now;

            int remainingDays = (eventEndDate - currentDate).Days;

            var eventData = new
            {
            day = remainingDays
            };

            Trigger.ClientEvent(player, "open.winter.events", JsonConvert.SerializeObject(eventData));
        }
        catch (Exception ex)
        {
            Console.WriteLine("DataChristmanEvents: " + ex.ToString());
        }
    }

        // [Interaction(ColShapeEnums.PedAirDrop)]
        // public static void Open(ExtPlayer player, int index)
        // {
        //     try
        //     {
        //         var sessionData = player.GetSessionData();
        //         if (sessionData == null) return;
        //         var characterData = player.GetCharacterData();
        //         if (characterData == null) return;
        //         if (sessionData.CuffedData.Cuffed)
        //         {
        //             Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsCuffed), 3000);
        //             return;
        //         }
        //         if (sessionData.DeathData.InDeath)
        //         {
        //             Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsDying), 3000);
        //             return;
        //         }
        //         if (Main.IHaveDemorgan(player, true)) return;
        //         if (!FunctionsAccess.IsWorking("PedAirDrop_Open"))
        //         {
        //             Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
        //             return;
        //         }

        //         if (player.IsFractionMemberData())
        //         {
        //             int random_dialog = new Random().Next(0, 2);
        //             player.SelectQuest(new PlayerQuestModel("npc_airdrop", random_dialog, 0, false, DateTime.Now));
        //             Trigger.ClientEvent(player, "client.quest.open", index, "npc_airdrop", random_dialog, 0, 0);
        //         }
        //         else
        //         {
        //             if (player.IsOrganizationMemberData())
        //             {
        //                 int random_dialog = new Random().Next(0, 2);
        //                 player.SelectQuest(new PlayerQuestModel("npc_airdrop", random_dialog, 0, false, DateTime.Now));
        //                 Trigger.ClientEvent(player, "client.quest.open", index, "npc_airdrop", random_dialog, 0, 0);
        //             }
        //             else
        //             {
        //                 player.SelectQuest(new PlayerQuestModel("npc_airdrop", -1, 0, false, DateTime.Now));
        //                 Trigger.ClientEvent(player, "client.quest.open", index, "npc_airdrop", -1, 0, 0);
        //             }
        //         }
        //     }
        //     catch (Exception e)
        //     {
        //         Log.Write($"Open Exception: {e.ToString()}");
        //     }
        // }





    }
}