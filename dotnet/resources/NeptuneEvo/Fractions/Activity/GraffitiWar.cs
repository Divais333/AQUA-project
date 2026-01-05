using GTANetworkAPI;
using NeptuneEvo.Chars;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Handles;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace NeptuneEvo.Fractions.Activity
{
    public class GraffitiWar : Script
    {
        private static readonly nLog Log = new nLog(nameof(GraffitiWar));
        public static Dictionary<int, Graffiti> Graffities = new Dictionary<int, Graffiti>();

        public static bool IsWar = false;

        private static readonly Dictionary<int, uint> MODES_LIST = new Dictionary<int, uint>()
        {
            { 1, 2144338576},
            { 2, 2534642577},
            { 3, 2515665739},
            { 4, 1950380453},
            { 5, 1219215027},
        };

        // Количество денег, которое добавляется на счет банды за каждую графити!
        private static readonly int MONEY_REWARD_FOR_ONE_GRAFFITI = 1000000;

        [ServerEvent(Event.ResourceStart)]
        public void OnStart()
        {
            try
            {
                var result = MySQL.QueryRead($"SELECT * FROM graf");
                if (result == null || result.Rows.Count == 0)
                {
                    Log.Write("DB GW return null result.", nLog.Type.Warn);
                    return;
                }

                foreach (DataRow Row in result.Rows)
                {
                    int id = Convert.ToInt32(Row["id"]);
                    Vector3 pos = JsonConvert.DeserializeObject<Vector3>(Row["pos"].ToString());
                    Vector3 rot = JsonConvert.DeserializeObject<Vector3>(Row["rot"].ToString());
                    int gang = Convert.ToInt32(Row["band"]);
                    new Graffiti(id, pos, rot, gang);
                }
            }
            catch (Exception e) { Log.Write("OnStart: " + e.ToString(), nLog.Type.Error); }
        }

        public static uint GetDefaultModel(int fractionId)
        {
            if (!MODES_LIST.TryGetValue(fractionId, out var model))
                return 0;

            return model;
        }

        public static void OnUseItem(ExtPlayer player, InventoryItemData inventoryItem, int index)
        {
            try
            {
                var fractionData = player.GetFractionData();
                if (fractionData is null) return;

                if (!player.HasData("graffiti"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны находится около графити!", 3000);
                    return;
                }

                var graffiti = player.GetData<Graffiti>("graffiti");
                if (graffiti is null) return;

                if (MODES_LIST.ContainsKey(fractionData.Id))
                {
                    if (IsWar)
                    {
                        player.PlayAnimation("anim@amb@business@weed@weed_inspecting_lo_med_hi@", "weed_spraybottle_stand_spraying_02_inspectorfemale", 1);

                        Attachments.AddAttachment(player, Attachments.AttachmentsName.Balon);
                        NAPI.Task.Run(() => {
                            try
                            {
                                Attachments.RemoveAttachment(player, Attachments.AttachmentsName.Balon);
                                player.StopAnimation();

                                if (graffiti.TrySetGang(fractionData.Id))
                                {
                                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы захватили точку с графити #{graffiti.ID}", 3000);
                                }
                                else
                                {
                                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Не удалось захватить територию!", 3000);
                                }
                            }
                            catch { }
                        }, 9000);

                        Chars.Repository.RemoveIndex(player, "inventory", index);
                    }
                    else
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Война за графити еще не началась!", 3000);
                        return;
                    }
                }
                else
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не бандит!", 3000);
                    return;
                }
            }
            catch(Exception ex) { Log.Write("OnUseItem: " + ex.ToString()); }
        }

        public static void OnPayday()
        {
            try
            {
                if (DateTime.Now.Hour == 18)
                {
                    IsWar = true;
                    NAPI.Chat.SendChatMessageToAll("~r~[GLOBAL]:" + " ~w~ Началась война за графити! Продлится она до 22:00 по местному времени!");
                }

                if (DateTime.Now.Hour == 22)
                {
                    if (!IsWar) return;

                    NAPI.Chat.SendChatMessageToAll("~r~[GLOBAL]:" + " ~w~Война за графити закончена, деньги поступили на счет фракций");
                    IsWar = false;

                    foreach (var graffiti in Graffities)
                    {
                        var fractionData = Manager.GetFractionData(graffiti.Value.Gang);
                        if (fractionData != null)
                            fractionData.Money += MONEY_REWARD_FOR_ONE_GRAFFITI;
                    }
                }
            }
            catch(Exception ex) { Log.Write("OnPayday: " + ex.ToString()); }
        }
    }

    public class Graffiti
    {
        public int ID { get; set; }
        public Vector3 Position { get; set; }
        public Vector3 Rotation { get; set; }
        public int Gang { get; set; } = 0;
        
        [JsonIgnore]
        public GTANetworkAPI.Object Handle { get; set; }

        [JsonIgnore]
        public ColShape Shape { get; set; }

        public Graffiti(int id, Vector3 pos, Vector3 rot, int gang)
        {
            ID = id; Position = pos; Rotation = rot; Gang = gang;

            Handle = NAPI.Object.CreateObject(GraffitiWar.GetDefaultModel(Gang), Position, Rotation);
            Shape = NAPI.ColShape.CreateCylinderColShape(Position, 8, 5, 0);
            Shape.OnEntityEnterColShape += (s, entity) =>
            {
                try
                {
                    entity.SetData("graffiti", this);
                }
                catch (Exception e) { Console.WriteLine("shape.OnEntityEnterColshape: " + e.Message); }
            };
            Shape.OnEntityExitColShape += (s, entity) =>
            {
                try
                {
                    entity.ResetData("graffiti");
                }
                catch (Exception e) { Console.WriteLine("shape.OnEntityEnterColshape: " + e.Message); }
            };

            GraffitiWar.Graffities.Add(ID, this);
        }

        public bool TrySetGang(int gang)
        {
            try
            {
                if (!GraffitiWar.Graffities.TryGetValue(ID, out var graffiti))
                    return false;

                Gang = gang;
                NAPI.Task.Run(() =>
                {
                    if (Handle != null)
                        Handle.Delete();
                    Handle = NAPI.Object.CreateObject(GraffitiWar.GetDefaultModel(Gang), Position, Rotation);
                });

                Console.WriteLine($"GANG: ${gang}");

                graffiti.Save();
                return true;
            }
            catch { return false; }
        }

        public void Save()
        {
            try
            {
                MySQL.Query($"UPDATE graf SET band={Gang} WHERE id={ID}");
            }
            catch { }
        }
    }
}
