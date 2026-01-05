using GTANetworkAPI;
using NeptuneEvo.Chars;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core.Improvements.Classes;
using NeptuneEvo.Core.Improvements.Data;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Core.Improvements
{
    public class ImprovementsManager
    {
        private static readonly nLog Log = new nLog(nameof(ImprovementsManager));

        public static void OnUse(ExtPlayer player, InventoryItemData inventoryItem, string location, int index)
        {
            try
            {
                var session = player.GetSessionData();
                if (session is null) return;

                if (!GetImprovementItemData(inventoryItem.ItemId, out var improvementsData)) return;

                if (session.TimersData.ImprovementData != null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"На вас уже действует какой-то эффект!", 3000);
                    return;
                }

                if (Config.COOLDOWN_TO_USE_AFTER_GET_DAMAGE != 0 && session.LastDamage.AddSeconds(Config.COOLDOWN_TO_USE_AFTER_GET_DAMAGE) > DateTime.Now)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"В вас недавно стреляли!", 3000);
                    return;
                }

                StartImprovement(player, improvementsData);

                Chars.Attachments.AddAttachment(player, improvementsData.AttachmentHash);
                switch(inventoryItem.ItemId) 
                { 
                    case ItemId.Medovuha:
                        player.PlayAnimation("amb@world_human_drinking@beer@male@idle_a", "idle_c", 49);
                        Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/petpivoooo.MP3");
                        break;
                    case ItemId.EnergeticLit:
                        player.PlayAnimation("amb@world_human_drinking@beer@male@idle_a", "idle_c", 49);
                        Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/lit_enegry.MP3");
                        Trigger.ClientEvent(player, "client.energetic.status", true);
                        Chars.Attachments.AddAttachment(player, Attachments.AttachmentsName.Litenegry);
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                               if (player is null) return;
                               Trigger.ClientEvent(player, "client.energetic.status", false);
                               Chars.Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Litenegry);
                            }
                            catch (Exception ex) { Log.Write("StopAnimation.Task: " + ex.ToString()); }
                        }, 6000);
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                               if (player is null) return;
                               Trigger.ClientEvent(player, "client.energetic.status", false);
                            }
                            catch (Exception ex) { Log.Write("StopAnimation.Task: " + ex.ToString()); }
                        }, 600-0);
                        break;    
                     case ItemId.Analgetic:
                    player.PlayAnimation("mp_suicide", "pill_fp", 49);
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                                if (player is null) return;
                                player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
                                Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/spank.mp3");
                            }
                            catch (Exception ex) { Log.Write("StopAnimation.Task: " + ex.ToString()); }
                        }, 2700);
                        
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
//                                Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/spank.mp3");
                            }
                            catch (Exception ex) { Log.Write("OnUse.Task: " + ex.ToString()); }
                        }, 1700);
                        break; 
                    case ItemId.Analgin:
                    player.PlayAnimation("mp_suicide", "pill_fp", 49);
                    Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/tabletka.mp3");
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                                if (player is null) return;
                                player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
                            }
                            catch (Exception ex) { Log.Write("StopAnimation.Task: " + ex.ToString()); }
                        }, 2700);
                        
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
//                                Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/analgin.mp3");
                            }
                            catch (Exception ex) { Log.Write("OnUse.Task: " + ex.ToString()); }
                        }, 1700);
                        break;     
                    case ItemId.Ibyprofen:
                    player.PlayAnimation("mp_suicide", "pill_fp", 49);
                    Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/ibynoprofren.mp3");
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                                if (player is null) return;
                                player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
                            }
                            catch (Exception ex) { Log.Write("StopAnimation.Task: " + ex.ToString()); }
                        }, 2700);
                        
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
//                                Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/analgin.mp3");
                            }
                            catch (Exception ex) { Log.Write("OnUse.Task: " + ex.ToString()); }
                        }, 1700);
                        break;         
                    case ItemId.Spank:
                        player.PlayAnimation("mp_suicide", "pill_fp", 49);
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                                if (player is null) return;
                                player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
//                                Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/spank.mp3");
                            }
                            catch (Exception ex) { Log.Write("StopAnimation.Task: " + ex.ToString()); }
                        }, 2700);
                        
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                                Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/spank.mp3");
                            }
                            catch (Exception ex) { Log.Write("OnUse.Task: " + ex.ToString()); }
                        }, 1700);
                        
                        // Остановить анимацию через 5 секунд
                        break;
                }
                NAPI.Task.Run(() => 
                { 
                    try
                    {
                        if (player is null) return;

                        player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);
                        Attachments.RemoveAttachment(player, improvementsData.AttachmentHash);
                    }
                    catch(Exception ex) { Log.Write("OnUse.Task: " + ex.ToString()); }
                }, 5000);

                Chars.Repository.RemoveIndex(player, location, index);
            }
            catch (Exception ex) { Log.Write("OnUse: " + ex.ToString()); }
        }

        private static void StartImprovement(ExtPlayer player, ImprovementsData improvementsData)
        {
            try
            {
                var session = player.GetSessionData();
                if (session is null) return;

                if (improvementsData.Healing > 0)
                    Heal(player, improvementsData.Healing);

                session.TimersData.ImprovementData = Timers.StartOnce(1000 * improvementsData.TimeEffect, () => StopImprovement(player));
                player.SetSharedData("improvementData.damageMultiplayer", improvementsData.DamageMultiplayer);

                Trigger.ClientEvent(player, "client.improvements.timer", improvementsData.TimeEffect);
            }
            catch(Exception ex) { Log.Write("StartImprovement: " + ex.ToString()); }
        }

        private static void StopImprovement(ExtPlayer player)
        {
            try
            {
                var session = player.GetSessionData();
                if (session is null) return;

                if (session.TimersData.ImprovementData != null)
                    Timers.Stop(session.TimersData.ImprovementData);

                session.TimersData.ImprovementData = null;
                player.SetSharedData("improvementData.damageMultiplayer", 0);
            }
            catch(Exception ex) { Log.Write("StopImprovement: " + ex.ToString()); }
        }

        private static void Heal(ExtPlayer player, int value)
        {
            try
            {
                if(player.Health > 99)
                    value = 0;

                if (player.Health > value)
                    value = 100 - player.Health;

                player.Health += value;
            }
            catch(Exception ex) { Log.Write("Heal: " + ex.ToString()); }
        }

        public static bool GetImprovementItemData(ItemId itemId, out ImprovementsData improvementsData)
        {
            Config.IMPROVEMENTS_DATA.TryGetValue(itemId, out improvementsData);
            return improvementsData != null;
        }
    }
}
