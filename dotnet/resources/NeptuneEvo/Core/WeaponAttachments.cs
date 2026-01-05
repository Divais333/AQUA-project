using NeptuneEvo.Chars;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core.WeaponSkins;
using NeptuneEvo.Database.Models;
using NeptuneEvo.Fractions;
using GTANetworkAPI;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;
using NeptuneEvo.Handles;
using NeptuneEvo.Core;

namespace NeptuneEvo.Core
{
    public class WeaponAttachments
    {
        private static nLog Logger = new nLog(nameof(WeaponAttachments));

        /// <summary>
        /// Название даты для синхронизации с клиентом
        /// </summary>
        private static readonly string DATA_NAME = "weapon.attachments";

        /// <summary>
        /// Количество быстрых слотов
        /// </summary>
        private static readonly int COUNT_OF_SLOTS = 4;

        /// <summary>
        /// Настройки позиций для каждого типа атача
        /// </summary>
        private static readonly List<AttachWepaonCoordinates> _attachmentWepaonCoordinates = new List<AttachWepaonCoordinates>()
        {
            new AttachWepaonCoordinates(WeaponAttachmentType.PistolAttachment, new Vector3(0.02, 0.06, 0.1), new Vector3(-100.0, 0.0, 0.0), 51826),
            new AttachWepaonCoordinates(WeaponAttachmentType.SMGAttachment, new Vector3(0.08, 0.03, -0.1), new Vector3(-80.77, 0.0, 0.0), 58271),
            new AttachWepaonCoordinates(WeaponAttachmentType.ShotgunAttachment, new Vector3(-0.1, -0.15, 0.11), new Vector3(-180.0, 0.0, 0.0), 24818),
            new AttachWepaonCoordinates(WeaponAttachmentType.RifleAttachment, new Vector3(-0.1, -0.15, -0.13), new Vector3(0.0, 0.0, 3.5), 24818),
            new AttachWepaonCoordinates(WeaponAttachmentType.SniperAttachment, new Vector3(-0.1, -0.15, 0.01), new Vector3(0.0, 0.0, 3.5), 24818),
        };

        /// <summary>
        /// Список типов оружия и атачей
        /// </summary>
        private static Dictionary<ItemId, WeaponAttachmentType> _weaponAttachments = new Dictionary<ItemId, WeaponAttachmentType>()
        {
            { ItemId.AssaultRifle, WeaponAttachmentType.RifleAttachment },
            { ItemId.Pistol50, WeaponAttachmentType.PistolAttachment },
            { ItemId.StunGun, WeaponAttachmentType.PistolAttachment },
            { ItemId.SNSPistolMk2, WeaponAttachmentType.PistolAttachment },
            { ItemId.SawnOffShotgun, WeaponAttachmentType.ShotgunAttachment },
            { ItemId.AdvancedRifle, WeaponAttachmentType.RifleAttachment },
            { ItemId.PistolMk2, WeaponAttachmentType.PistolAttachment },
            { ItemId.PumpShotgun, WeaponAttachmentType.ShotgunAttachment },
            { ItemId.APPistol, WeaponAttachmentType.PistolAttachment },
            { ItemId.PumpShotgunMk2, WeaponAttachmentType.ShotgunAttachment },
            { ItemId.AssaultShotgun, WeaponAttachmentType.ShotgunAttachment },
            { ItemId.DoubleBarrelShotgun, WeaponAttachmentType.ShotgunAttachment },
            { ItemId.HeavyShotgun, WeaponAttachmentType.ShotgunAttachment },
            { ItemId.HeavyPistol, WeaponAttachmentType.PistolAttachment },
            { ItemId.VintagePistol, WeaponAttachmentType.PistolAttachment },
            { ItemId.MarksmanPistol, WeaponAttachmentType.PistolAttachment },
            { ItemId.Revolver, WeaponAttachmentType.PistolAttachment },
            { ItemId.RevolverMk2, WeaponAttachmentType.PistolAttachment },
            { ItemId.DoubleAction, WeaponAttachmentType.PistolAttachment },
            { ItemId.SMG, WeaponAttachmentType.SMGAttachment },
            { ItemId.SMGMk2, WeaponAttachmentType.SMGAttachment },
            { ItemId.CombatPDW, WeaponAttachmentType.SMGAttachment },
            { ItemId.MachinePistol, WeaponAttachmentType.PistolAttachment },
            { ItemId.MiniSMG, WeaponAttachmentType.SMGAttachment },
            { ItemId.AssaultRifleMk2, WeaponAttachmentType.RifleAttachment },
            { ItemId.SpecialCarbineMk2, WeaponAttachmentType.RifleAttachment },
            { ItemId.SpecialCarbine, WeaponAttachmentType.RifleAttachment },
            { ItemId.CarbineRifleMk2, WeaponAttachmentType.RifleAttachment },
            { ItemId.CarbineRifle, WeaponAttachmentType.RifleAttachment },
            { ItemId.BullpupRifle, WeaponAttachmentType.RifleAttachment },
            { ItemId.BullpupRifleMk2, WeaponAttachmentType.RifleAttachment },
            { ItemId.CompactRifle, WeaponAttachmentType.SMGAttachment },
            { ItemId.HeavySniper, WeaponAttachmentType.SniperAttachment },
            { ItemId.Gusenberg, WeaponAttachmentType.RifleAttachment },
            { ItemId.HeavySniperMk2, WeaponAttachmentType.SniperAttachment },
            { ItemId.SniperRifle, WeaponAttachmentType.SniperAttachment },
            { ItemId.MG, WeaponAttachmentType.RifleAttachment },
            { ItemId.CombatMG, WeaponAttachmentType.RifleAttachment },
            { ItemId.CombatMGMk2, WeaponAttachmentType.RifleAttachment },
            { ItemId.MarksmanRifleMk2, WeaponAttachmentType.SniperAttachment },
            { ItemId.AssaultSMG, WeaponAttachmentType.SMGAttachment },
            { ItemId.NavyRevolver, WeaponAttachmentType.PistolAttachment },
            { ItemId.CombatShotgun, WeaponAttachmentType.ShotgunAttachment },
            { ItemId.MilitaryRifle, WeaponAttachmentType.RifleAttachment },
            { ItemId.MicroSMG, WeaponAttachmentType.SMGAttachment },
            { ItemId.HeavyRifle, WeaponAttachmentType.RifleAttachment },
            { ItemId.Musket, WeaponAttachmentType.ShotgunAttachment },
        };

        private static WeaponAttachmentType GetWeaponAttachmentTypeByItemType(ItemId itemId)
        {
            return _weaponAttachments[itemId];
        }

        /// <summary>
        /// Использовать функцию, когда нужно установить или обновить слот
        /// </summary>
        public static void SetWeaponInFastSlot(ExtPlayer player, InventoryItemData item, int fastslot)
        {
            Attach(player, item, fastslot);
        }

        /// <summary>
        /// Использовать функцию когда нужно удалить слот
        /// </summary>
        public static void RemoveWeaponFromFastSlot(ExtPlayer player, int dropSlot)
        {
            Detach(player, dropSlot);
        }

        public static void OnSpawn(ExtPlayer player)
        {
            try
            {
                for (int i = 0; i < COUNT_OF_SLOTS; i++)
                {
                    var item = NeptuneEvo.Chars.Repository.GetItemData(player, "fastSlots", i);
                    if (item != null && item.ItemId != ItemId.Debug)
                        SetWeaponInFastSlot(player, item, i);
                }
            }
            catch(Exception ex) { Logger.Write("OnSpawn: " + ex.ToString()); }
        }

        private static void Attach(ExtPlayer player, InventoryItemData item, int slot)
        {
            try
            {
                var weaponHash = WeaponComponents.GetRealWeaponHash(player, item.ItemId);
                WeaponAttachmentType weaponAttachmentType = GetWeaponAttachmentTypeByItemType(item.ItemId);

                var componentsData = WeaponComponents.GetComponents(player, item, weaponHash);
                var attObj = new AttachedObject(slot, weaponHash, AttachWepaonCoordinates.GetAttachWepaonCoordinates(weaponAttachmentType).Bone, AttachWepaonCoordinates.GetAttachWepaonCoordinates(weaponAttachmentType).Position, AttachWepaonCoordinates.GetAttachWepaonCoordinates(weaponAttachmentType).Rotation, componentsData);
                
                List<AttachedObject> attList = new List<AttachedObject>();
                if (!player.HasSharedData(DATA_NAME))
                {
                    attList.Add(attObj);
                }
                else
                {
                    attList = JsonConvert.DeserializeObject<List<AttachedObject>>(player.GetSharedData<string>(DATA_NAME));

                    var oldSlotItem = attList.Find(x => x.Slot == slot);
                    if (oldSlotItem != null)
                        attList.Remove(oldSlotItem);

                    attList.Add(attObj);
                }

                player.SetSharedData(DATA_NAME, JsonConvert.SerializeObject(attList));
            }
            catch (Exception ex) { Logger.Write("OnSpawn: " + ex.ToString()); }
        }

        private static void Detach(ExtPlayer player, int slot)
        {
            try
            {
                if (!player.HasSharedData(DATA_NAME)) 
                    return;

                var attList = JsonConvert.DeserializeObject<List<AttachedObject>>(player.GetSharedData<string>(DATA_NAME));
                attList.Remove(attList.Find(x => x.Slot == slot));

                player.SetSharedData(DATA_NAME, JsonConvert.SerializeObject(attList));
            }
            catch (Exception ex) { Logger.Write("OnSpawn: " + ex.ToString()); }
        }

        private class AttachedObject
        {
            public int Slot { get; set; }
            public uint Model { get; set; }
            public int Bone { get; set; }
            public Vector3 PosOffset { get; set; }
            public Vector3 RotOffset { get; set; }
            public List<uint> ComponentsData { get; set; }

            public AttachedObject(int slot, uint model, int bone, Vector3 pos, Vector3 rot, List<uint> componentsData)
            {
                Slot = slot;
                Model = model;
                Bone = bone;
                PosOffset = pos;
                RotOffset = rot;
                ComponentsData = componentsData;
            }
        }

        private class AttachWepaonCoordinates
        {
            public WeaponAttachmentType WeaponAttachmentType { get; set; }
            public Vector3 Position { get; set; }
            public Vector3 Rotation { get; set; }
            public int Bone { get; set; }
            public AttachWepaonCoordinates(WeaponAttachmentType weaponAttachmentType, Vector3 position, Vector3 rotation, int bone)
            {
                WeaponAttachmentType = weaponAttachmentType;
                Position = position;
                Rotation = rotation;
                Bone = bone;
            }

            public static AttachWepaonCoordinates GetAttachWepaonCoordinates(WeaponAttachmentType weaponAttachmentType)
            {
                return _attachmentWepaonCoordinates.Find(x => x.WeaponAttachmentType == weaponAttachmentType);
            }
        }

        private enum WeaponAttachmentType
        {
            PistolAttachment = 1,
            SMGAttachment = 2,
            ShotgunAttachment = 3,
            RifleAttachment = 4,
            SniperAttachment = 5,
        }
    }
}
