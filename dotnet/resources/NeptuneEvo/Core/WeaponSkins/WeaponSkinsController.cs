using GTANetworkAPI;
using NeptuneEvo.Core.Armor;
using NeptuneEvo.Handles;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Core.WeaponSkins
{
    public class WeaponSkinsController : Script
    {
        [ServerEvent(Event.ResourceStart)]
        public void OnStart()
            => WeaponSkinsManager.OnStart();

        [CustomEvent("server.weaponSkins.action")]
        public static void On_WeaponSkinAction(ExtPlayer player, string type)
            => WeaponSkinsManager.WeaponSkinAction(player, type);

        [Command("giveweaponskin")]
        
        public static void OnCommand(ExtPlayer player, int uuid, string type)
            => WeaponSkinsManager.OnCommand(player, uuid, type);

        [CustomEvent("server.weaponSkins.createGift")]
        public static void On_CreateGiftWeaponSkin(ExtPlayer player, string type)
            => WeaponSkinsManager.CreateGiftWeaponSkin(player, type);
    }
}
