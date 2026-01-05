using GTANetworkAPI;
using GTANetworkMethods;
using NeptuneEvo.Character;
using NeptuneEvo.Handles;
using NeptuneEvo.Organizations.Activity.Classes;
using NeptuneEvo.Organizations.Activity.Data;
using NeptuneEvo.Organizations.Player;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Organizations.Activity
{
    public class ActivityWarController : Script
    {
        private static readonly nLog Log = new nLog(nameof(ActivityWarController));

        [ServerEvent(Event.ResourceStart)]
        public static void OnStart() 
            => ActivityWarManager.Initialize(); 

        [CustomEvent("server.activityWar.open")]
        public static void OpenMenu(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData is null) return;

                var memberData = player.GetOrganizationData();
                if (memberData is null || memberData.Id == -1) return;

                var data = new List<object>();
                int count = 0;
                foreach (var activity in ActivityWarManager.Activities)
                {
                    var organizationData = Organizations.Manager.GetOrganizationData(activity.Value.Owner);

                    var item = new
                    {
                        ID = activity.Key,
                        Name = activity.Value.Name,
                        Owner = organizationData is null ? "" : organizationData.Name,
                        IsMy = memberData.Id == activity.Value.Owner,
                        Date = activity.Value.LastCapture.ToString("HH:mm, dd:MM"),
                        TimeLastCaptured = $"{Convert.ToInt32((DateTime.Now - activity.Value.LastCapture).TotalMinutes)} минут",
                        PlayersInZone = activity.Value.GetPlayers(memberData.Id).Count,
                    };

                    if (item.IsMy)
                        count++;

                    data.Add(item);
                }

                Trigger.ClientEvent(player, "client.activityWar.open", count ,Config.PRICE_FOR_ANY_ACTIVIY, Config.PRICE_FOR_ANY_ACTIVIY_DONATERB, JsonConvert.SerializeObject(data));
            }
            catch (Exception e) { Log.Write("OpenMenu: " + e.ToString()); }
        }

        [CustomEvent("server.activityWar.shootEvent")]
        public static void OnShootEvent(ExtPlayer player, int targetId)
        {
            try
            {
                var target = Main.GetPlayerByID(targetId);
                if (target is null) return;

                var characterData = player.GetCharacterData();
                if (characterData is null || !target.HasData("AW_DATA_ACTIVE")) return;

                ActivityPoint activity = target.GetData<ActivityPoint>("AW_DATA_ACTIVE");

                if (activity is null) return;
                activity.StopCapture(target);
            }
            catch (Exception e) { Log.Write("OnShootEvent: " + e.ToString()); }
        }

        [ServerEvent(Event.PlayerDeath)]
        public static void OnDeath(ExtPlayer player, ExtPlayer entityKiller, uint weapon)
        {
            try
            {
                if (!player.HasData("AW_DATA_ACTIVE")) return;
                ActivityPoint activity = player.GetData<ActivityPoint>("AW_DATA_ACTIVE");

                if (activity is null) return;
                activity.StopCapture(player);
            }
            catch(Exception ex) { Log.Write("OnDeath: " + ex.ToString()); }
        }

        public static void OnPlayerDisconnected(ExtPlayer player, DisconnectionType type, string reason)
        {
            try
            {
                if (!player.HasData("AW_DATA_ACTIVE")) return;
                ActivityPoint activity = player.GetData<ActivityPoint>("AW_DATA_ACTIVE");

                if (activity is null) return;
                activity.StopCapture();
            }
            catch (Exception e) { Log.Write("OnPlayerDisconnected: " + e.ToString()); }
        }

        [Command("cactpoint", GreedyArg = true)]
        public static void CMD_CreateActivityPoint(ExtPlayer player, string name)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData is null || characterData.AdminLVL < 8) return;

                var activity = new ActivityPoint
                {
                    Name = name,
                    Owner = -1,
                    Radius = 60,
                    Heading = Convert.ToInt32(player.Rotation.Z),
                    Point = player.Position,
                    LastCapture = DateTime.Now
                };

                activity.GTAElements();

                ActivityWarManager.LastID++;
                ActivityWarManager.Activities.TryAdd(ActivityWarManager.LastID, activity);

                MySQL.Query($"INSERT INTO `family_activities` (`id`,`owner`,`name`,`point`,`heading`,`radius`,`lastcapture`) VALUES({ActivityWarManager.LastID - 1}, {activity.Owner}, '{name}', '{JsonConvert.SerializeObject(activity.Point)}', {activity.Heading}, {activity.Radius}, '{MySQL.ConvertTime(activity.LastCapture)}')");
            }
            catch (Exception e) { Log.Write("CMD_CreateActivityPoint: " + e.ToString()); }
        }
    }
}
