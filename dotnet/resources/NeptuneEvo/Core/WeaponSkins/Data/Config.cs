using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core.Armor.Classes;
using NeptuneEvo.Core.WeaponSkins.Classes;
using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;

namespace NeptuneEvo.Core.WeaponSkins.Data
{
    public class Config
    {
        public static readonly Dictionary<string, WeaponSkinData> WEAPON_SKINS_TYPE = new Dictionary<string, WeaponSkinData>()
        {
            { "osirisassaultriflemk2", new WeaponSkinData(weaponItem: ItemId.AssaultRifleMk2, name: "AssaultRifleMk2 Osiris", hash: NAPI.Util.GetHashKey("w_ar_osirisassaultriflemk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_OSIRISASSAULTRIFLE_MK2")) },
            { "ufoassaultriflemk2", new WeaponSkinData(weaponItem: ItemId.AssaultRifleMk2, name: "AssaultRifleMk2 Game", hash: NAPI.Util.GetHashKey("w_ar_ufoassaultriflemk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_UFOASSAULTRIFLE_MK2")) },

            { "iceassaultriflemk2", new WeaponSkinData(weaponItem: ItemId.AssaultRifleMk2, name: "AssaultRifleMk2 Ice", hash: NAPI.Util.GetHashKey("w_ar_iceassaultriflemk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_ICEASSAULTRIFLE_MK2")) },

            { "katanaassaultriflemk2", new WeaponSkinData(weaponItem: ItemId.AssaultRifleMk2, name: "AssaultRifleMk2 Katana", hash: NAPI.Util.GetHashKey("w_ar_katanaassaultriflemk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_KATANAASSAULTRIFLE_MK2")) },

            { "osiriscarbinerifle", new WeaponSkinData(weaponItem: ItemId.CarbineRifle, name: "CarbineRifle Osiris", hash: NAPI.Util.GetHashKey("w_ar_osiriscarbinerifle"), weaponHash: NAPI.Util.GetHashKey("WEAPON_OSIRISCARBINERIFLE")) },

            { "icecarbinerifle", new WeaponSkinData(weaponItem: ItemId.CarbineRifle, name: "CarbineRifle Ice", hash: NAPI.Util.GetHashKey("w_ar_icecarbinerifle"), weaponHash: NAPI.Util.GetHashKey("WEAPON_ICECARBINERIFLE")) },
            //dragon carbiner
            { "ufocarbinerifle", new WeaponSkinData(weaponItem: ItemId.CarbineRifle, name: "CarbineRifle Game", hash: NAPI.Util.GetHashKey("w_ar_ufocarbinerifle"), weaponHash: NAPI.Util.GetHashKey("WEAPON_UFOCARBINERIFLE")) },
            { "carbinerifle.dragon.gold", new WeaponSkinData(weaponItem: ItemId.CarbineRifle, name: "CarbineRifle Dragon Gold", hash: NAPI.Util.GetHashKey("w_ar_carbinerifle_majestic3"), weaponHash: NAPI.Util.GetHashKey("WEAPON_CARBINERIFLE_MAJESTIC_01")) },
            { "carbinerifle.dragon.silver", new WeaponSkinData(weaponItem: ItemId.CarbineRifle, name: "CarbineRifle Dragon Silver", hash: NAPI.Util.GetHashKey("w_ar_carbinerifle_majestic4"), weaponHash: NAPI.Util.GetHashKey("WEAPON_CARBINERIFLE_MAJESTIC_01")) },
            { "carbinerifle.dragon.bronze", new WeaponSkinData(weaponItem: ItemId.CarbineRifle, name: "CarbineRifle Dragon Bronze", hash: NAPI.Util.GetHashKey("w_ar_carbinerifle_majestic2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_CARBINERIFLE_MAJESTIC_01")) },

            //dragon carbiner mk2
            { "osiriscarbineriflemk2", new WeaponSkinData(weaponItem: ItemId.CarbineRifleMk2, name: "CarbineRifleMk2 Osiris", hash: NAPI.Util.GetHashKey("w_ar_osiriscarbineriflemk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_OSIRISCARBINERIFLE_MK2")) },

            { "katanacarbineriflemk2", new WeaponSkinData(weaponItem: ItemId.CarbineRifleMk2, name: "CarbineRifleMk2 Katana", hash: NAPI.Util.GetHashKey("w_ar_katanacarbineriflemk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_KATANACARBINERIFLE_MK2")) },

            { "icecarbineriflemk2", new WeaponSkinData(weaponItem: ItemId.CarbineRifleMk2, name: "CarbineRifleMk2 Ice", hash: NAPI.Util.GetHashKey("w_ar_icecarbineriflemk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_ICECARBINERIFLE_MK2")) },

            { "ufocarbineriflemk2", new WeaponSkinData(weaponItem: ItemId.CarbineRifleMk2, name: "CarbineRifleMk2 Game", hash: NAPI.Util.GetHashKey("w_ar_ufocarbineriflemk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_UFOCARBINERIFLE_MK2")) },
            //dragon revolver
            //dragon revolver mk2 
            { "uforevolver", new WeaponSkinData(weaponItem: ItemId.RevolverMk2, name: "RevolverMk2 Game", hash: NAPI.Util.GetHashKey("w_pi_uforevolver"), weaponHash: NAPI.Util.GetHashKey("WEAPON_UFOREVOLVER")) },

            { "icerevolvermk2", new WeaponSkinData(weaponItem: ItemId.RevolverMk2, name: "RevolverMk2 Ice", hash: NAPI.Util.GetHashKey("w_pi_icerevolver"), weaponHash: NAPI.Util.GetHashKey("WEAPON_ICEREVOLVER")) },
            { "icerevolver", new WeaponSkinData(weaponItem: ItemId.Revolver, name: "Revolver Ice", hash: NAPI.Util.GetHashKey("w_pi_icerevolver"), weaponHash: NAPI.Util.GetHashKey("WEAPON_ICEREVOLVER")) },

            // dragon HEAVYSHOTGUN 

            { "katanaheavyshotgun", new WeaponSkinData(weaponItem: ItemId.HeavyShotgun, name: "HeavyShotgun Katana", hash: NAPI.Util.GetHashKey("w_sg_katanaheavyshotgun"), weaponHash: NAPI.Util.GetHashKey("WEAPON_KATANAHEAVYSHOTGUN")) },

            { "osirisheavyshotgun", new WeaponSkinData(weaponItem: ItemId.HeavyShotgun, name: "HeavyShotgun Osiris", hash: NAPI.Util.GetHashKey("w_sg_osirisheavyshotgun"), weaponHash: NAPI.Util.GetHashKey("WEAPON_OSIRISHEAVYSHOTGUN")) },
            { "ufoheavyshotgun", new WeaponSkinData(weaponItem: ItemId.HeavyShotgun, name: "HeavyShotgun Game", hash: NAPI.Util.GetHashKey("w_sg_ufoheavyshotgun"), weaponHash: NAPI.Util.GetHashKey("WEAPON_UFOHEAVYSHOTGUN")) },
            { "heavyshotgun.dragon.bronze", new WeaponSkinData(weaponItem: ItemId.HeavyShotgun, name: "HeavyShotgun Dragon Bronze", hash: NAPI.Util.GetHashKey("w_sg_heavyshotgun_majestic2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_HEAVYSHOTGUN_MAJESTIC_01")) },

            // dragon smgmk2 
            { "smgmk2.dragon.gold", new WeaponSkinData(weaponItem: ItemId.SMGMk2, name: "Smg Mk2 Dragon Gold", hash: NAPI.Util.GetHashKey("w_sb_smgmk2_majestic0"), weaponHash: NAPI.Util.GetHashKey("WEAPON_SMG_MK2_MAJESTIC_01")) },
            { "smgmk2.dragon.silver", new WeaponSkinData(weaponItem: ItemId.SMGMk2, name: "Smg Mk2 Dragon Silver", hash: NAPI.Util.GetHashKey("w_sb_smgmk2_majestic1"), weaponHash: NAPI.Util.GetHashKey("WEAPON_SMG_MK2_MAJESTIC_01")) },


            // MachinePistol
            { "osiriscompactsmg", new WeaponSkinData(weaponItem: ItemId.MachinePistol, name: "MachinePistol Osiris", hash: NAPI.Util.GetHashKey("w_sb_osiriscompactsmg"), weaponHash: NAPI.Util.GetHashKey("WEAPON_OSIRISMACHINEPISTOL")) },
            { "ufocompactsmg", new WeaponSkinData(weaponItem: ItemId.MachinePistol, name: "MachinePistol Game", hash: NAPI.Util.GetHashKey("w_sb_ufocompactsmg"), weaponHash: NAPI.Util.GetHashKey("WEAPON_UFOMACHINEPISTOL")) },

            // dragon  pdw
            { "pdw.dragon.gold", new WeaponSkinData(weaponItem: ItemId.CombatPDW, name: "CombatPDW Dragon Gold", hash: NAPI.Util.GetHashKey("w_sb_pdw_majestic0"), weaponHash: NAPI.Util.GetHashKey("WEAPON_COMBATPDW_MAJESTIC_01")) },
            { "pdw.dragon.silver", new WeaponSkinData(weaponItem: ItemId.CombatPDW, name: "CombatPDW Dragon Silver", hash: NAPI.Util.GetHashKey("w_sb_pdw_majestic1"), weaponHash: NAPI.Util.GetHashKey("WEAPON_COMBATPDW_MAJESTIC_01")) },
            { "pdw.dragon.bronze", new WeaponSkinData(weaponItem: ItemId.CombatPDW, name: "CombatPDW Dragon Bronze", hash: NAPI.Util.GetHashKey("w_sb_pdw_majestic2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_COMBATPDW_MAJESTIC_01")) },

            // heavy sniper +

            { "katanaheavysnipermk2", new WeaponSkinData(weaponItem: ItemId.HeavySniperMk2, name: "Heavy Sniper Mk2 Katana", hash: NAPI.Util.GetHashKey("w_sr_katanaheavysnipermk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_KATANAHEAVYSNIPER_MK2")) },

            { "osirisheavysnipermk2", new WeaponSkinData(weaponItem: ItemId.HeavySniperMk2, name: "Heavy Sniper Mk2 Osiris", hash: NAPI.Util.GetHashKey("w_sr_osirisheavysnipermk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_OSIRISHEAVYSNIPER_MK2")) },
            { "osirisheavysniper", new WeaponSkinData(weaponItem: ItemId.HeavySniper, name: "Heavy Sniper Osiris", hash: NAPI.Util.GetHashKey("w_sr_osirisheavysniper"), weaponHash: NAPI.Util.GetHashKey("WEAPON_OSIRISHEAVYSNIPER")) },

            { "iceheavysnipermk2", new WeaponSkinData(weaponItem: ItemId.HeavySniperMk2, name: "Heavy Sniper Mk2 Ice", hash: NAPI.Util.GetHashKey("w_sr_iceheavysnipermk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_ICEHEAVYSNIPER_MK2")) },

            { "iceheavysniper", new WeaponSkinData(weaponItem: ItemId.HeavySniper, name: "Heavy Sniper Ice", hash: NAPI.Util.GetHashKey("w_sr_iceheavysniper"), weaponHash: NAPI.Util.GetHashKey("WEAPON_ICEHEAVYSNIPER")) },

            { "ufoheavysniper", new WeaponSkinData(weaponItem: ItemId.HeavySniper, name: "Heavy Sniper", hash: NAPI.Util.GetHashKey("w_sr_ufoheavysniper"), weaponHash: NAPI.Util.GetHashKey("WEAPON_UFOHEAVYSNIPER")) },
            { "ufoheavysnipermk2", new WeaponSkinData(weaponItem: ItemId.HeavySniperMk2, name: "Heavy Sniper Mk2", hash: NAPI.Util.GetHashKey("w_sr_ufoheavysniper"), weaponHash: NAPI.Util.GetHashKey("WEAPON_UFOHEAVYSNIPER_MK2")) },


            // Combat MG
            { "katanacombatmgmk2", new WeaponSkinData(weaponItem: ItemId.CombatMGMk2, name: "Combatmg Mk2 Katana", hash: NAPI.Util.GetHashKey("w_mg_katanacombatmgmk2"), weaponHash: NAPI.Util.GetHashKey("WEAPON_KATANACOMBATMG_MK2")) }

        };

        public static WeaponSkinData GetWeaponSkinData(string type)
        {
            WEAPON_SKINS_TYPE.TryGetValue(type, out WeaponSkinData armor);
            return armor;
        }
    }
}
