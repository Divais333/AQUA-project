using NeptuneEvo.Chars.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Core.WeaponSkins.Classes
{
    public class WeaponSkinData
    {
        public ItemId WeaponItem { get; set; }
        public string Name { get; set; }
        public uint Hash { get; set; }
        public uint WeaponHash { get; set; }

        public WeaponSkinData(ItemId weaponItem, string name, uint hash, uint weaponHash)
        {
            WeaponItem = weaponItem;
            Name = name;
            Hash = hash;
            WeaponHash = weaponHash;
        }
    }
}
