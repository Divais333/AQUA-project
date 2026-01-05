using Localization;
using NeptuneEvo.Character;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core.Armor;
using NeptuneEvo.Core.WeaponSkins.Classes;
using NeptuneEvo.Core.WeaponSkins.Data;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace NeptuneEvo.Core.WeaponSkins
{
    public class WeaponSkinsManager
    {
        private static readonly nLog Log = new nLog(nameof(WeaponSkinsManager));
        public static readonly string DatabaseName = "player_weapon_skins";
        public static Dictionary<int, Dictionary<string, bool>> PlayerWeaponSkins = new Dictionary<int, Dictionary<string, bool>>();

        public static void OnStart()
        {
            try
            {
                DataTable data = MySQL.QueryRead($"SELECT * FROM `{DatabaseName}`");
                if (data != null && data.Rows.Count != 0)
                {
                    HashSet<int> existingUUIDs = new HashSet<int>();

                    foreach (DataRow row in data.Rows)
                    {
                        int uuid = Convert.ToInt32(row["uuid"]);
                        Dictionary<string, bool> list = JsonConvert.DeserializeObject<Dictionary<string, bool>>(row["list"].ToString());

                        if (existingUUIDs.Contains(uuid))
                        {
                            Log.Write($"Duplicate UUID found: {uuid}. Skipping entry.");
                        }
                        else
                        {
                            PlayerWeaponSkins[uuid] = list;
                            existingUUIDs.Add(uuid);
                        }
                    }
                }

                Log.Write($"Загружена система скинов на оружия BY ATB ({PlayerWeaponSkins.Count})");
            }
            catch (Exception ex)
            {
                Log.Write("OnStart: " + ex.ToString());
            }
        }

    


        public static void OnCommand(ExtPlayer player, int uuid, string type)
        {
            try
            {

                if (!CommandsAccess.CanUseCmd(player, AdminCommands.giveweaponskin)) return;
                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return;

                if (!characterData.IsAdminAuthenticated)
                {
                    player.SendChatMessage("У вас нет прав администратора или вы не прошли вторичную авторизацию.");
                    return;
                }

                var target = Main.GetPlayerByUUID(uuid);
                if (target is null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Игрок не найден!", 3000);
                    return;
                }

                if (!AddWeaponSkin(target, type))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Не удалось выдать скин оружия!", 3000);
                    return;
                }

                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы выдали скин!", 3000);
            }
            catch (Exception ex) { Log.Write("OnCommand: " + ex.ToString()); }
        }

        public static bool GetPlayerWeaponSkins(int uuid, out Dictionary<string, bool> list)
        {
            if (!PlayerWeaponSkins.TryGetValue(uuid, out var tempList))
            {
                list = new Dictionary<string, bool>();
                PlayerWeaponSkins.TryAdd(uuid, list);
                MySQL.Query($"INSERT INTO `{DatabaseName}` (`uuid`, `list`) VALUES({uuid}, '{JsonConvert.SerializeObject(list)}')");
                return false;
            }
            else
            {
                list = tempList;
                return true;
            }
        }

        public static void Save(int uuid)
        {
            if (GetPlayerWeaponSkins(uuid, out Dictionary<string, bool> list))
                MySQL.Query($"UPDATE `{DatabaseName}` SET `list`='{JsonConvert.SerializeObject(list)}' WHERE `uuid`={uuid}");
        }

        public static bool AddWeaponSkin(ExtPlayer player, string type)
        {
            try
            {
                int uuid = player.GetUUID();
                if (Config.GetWeaponSkinData(type) is null || !GetPlayerWeaponSkins(uuid, out Dictionary<string, bool> list)) return false;

                if (list.ContainsKey(type))
                    return false;

                list.Add(type, false);
                UpdateStorage(player);
                Save(uuid);

                return true;
            }
            catch (Exception ex) { Log.Write("AddWeaponSkin: " + ex.ToString()); return false; }
        }

        public static bool RemoveWeaponSkin(ExtPlayer player, string type)
        {
            try
            {
                int uuid = player.GetUUID();
                if (!GetPlayerWeaponSkins(uuid, out Dictionary<string, bool> list))
                    return false;

                bool state = list[type];
                list.Remove(type);
                UpdateStorage(player);
                Save(uuid);

                return true;
            }
            catch (Exception ex) { Log.Write("RemoveWeaponSkin: " + ex.ToString()); return false; }
        }

        public static void UpdateStorage(ExtPlayer player)
        {
            if (!GetPlayerWeaponSkins(player.GetUUID(), out var storage)) return;
            Trigger.ClientEvent(player, "client.armorManager.setStorage", "weapons", JsonConvert.SerializeObject(storage));
        }

        public static void WeaponSkinAction(ExtPlayer player, string type)
        {
            try
            {
                if (!GetPlayerWeaponSkins(player.GetUUID(), out Dictionary<string, bool> list) || !list.TryGetValue(type, out bool state)) return;

                if (state)
                {
                    list[type] = false;
                }
                else
                {
                    var data = Config.GetWeaponSkinData(type);
                    if (data is null) return;

                    List<string> activeSkins = list.Where(x => x.Value).Select(x => x.Key).ToList();
                    foreach (var activeSkin in activeSkins)
                    {
                        var wsData = Config.GetWeaponSkinData(activeSkin);
                        if (wsData is null) continue;

                        if (wsData.WeaponItem == data.WeaponItem)
                            list[activeSkin] = false;
                    }

                    list[type] = true;
                }

                //TryWearWeapon(player);

                Save(player.GetUUID());
                UpdateStorage(player);
            }
            catch(Exception ex) { Log.Write("WeaponSkinAction: " + ex.ToString()); }
        }

        public static void CreateGiftWeaponSkin(ExtPlayer player, string type)
        {
            try
            {
                if (!GetPlayerWeaponSkins(player.GetUUID(), out var list) || !list.ContainsKey(type)) return;

                if (Chars.Repository.AddNewItem(player, $"char_{player.CharacterData.UUID}", "inventory", ItemId.WeaponSkinGift, 1, type) == -1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);
                    return;
                }

                RemoveWeaponSkin(player, type);
                //TryWearWeapon(player);

                UpdateStorage(player);

                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы упаковали бронежилет!", 3000);
            }
            catch (Exception ex) { Log.Write("CreateGiftArmor: " + ex.ToString()); }
        }

        public static void TryWearWeapon(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData is null || sessionData.ActiveWeap is null || sessionData.ActiveWeap.Item is null || !Chars.Repository.ItemsInfo.TryGetValue(sessionData.ActiveWeap.Item.ItemId, out var itemData)) return;

                InventoryItemData fastSlotItem = Chars.Repository.GetItemData(player, "fastSlots", sessionData.ActiveWeap.Index);
                if (fastSlotItem != sessionData.ActiveWeap.Item) return;

                if (itemData.functionType == newItemType.Weapons || itemData.functionType == newItemType.MeleeWeapons)
                {
                    WeaponRepository.CustomEvent_changeWeapon(player, sessionData.ActiveWeap.Index + 1);
                }
            }
            catch(Exception ex) { Log.Write("TryWearWeapon: " + ex.ToString()); }
        }

        #region Item
        public static void UseGift(ExtPlayer player, InventoryItemData inventoryItem, string arrayName, int index)
        {
            try
            {
                string type = inventoryItem.Data;
                if (Config.GetWeaponSkinData(type) is null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Коробка со скином содержит ошибку!", 3000);
                    return;
                }

                if (!AddWeaponSkin(player, type))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас уже есть этот скин!", 3000);
                    return;
                }

                Chars.Repository.RemoveIndex(player, arrayName, index, 1);
            }
            catch (Exception ex) { Log.Write("UseGift: " + ex.ToString()); }
        }
        #endregion

        public static WeaponSkinData GetActiveWeaponSkinFromItemId(int uuid, ItemId itemId)
        {
            try
            {
                if (!GetPlayerWeaponSkins(uuid, out Dictionary<string, bool> list))
                    return null;

                foreach(string type in list.Where(x => x.Value).Select(x => x.Key))
                {
                    var skinData = Config.GetWeaponSkinData(type);
                    if (skinData != null && skinData.WeaponItem == itemId)
                        return skinData;
                }

                return null;
            }
            catch(Exception ex) { Log.Write("GetActiveWeaponSkinFromItemId: " + ex.ToString()); return null; }
        }

        public static ItemId GetItemIdFromHash(uint hash)
        {
            var weaponData = Config.WEAPON_SKINS_TYPE.Values.ToList().Find(x => x.WeaponHash == hash);
            if (weaponData is null)
                return ItemId.Debug;

            return weaponData.WeaponItem;
        }
    }
}
