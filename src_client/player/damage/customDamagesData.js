const weaponCategory = {
    none: 0,
    melee: 1,
    pistol: 2,
    shotgun: 3,
    smg: 4,
    assaultRifle: 5,
    sniperRifle: 6,
    extra: 7
}

export default {
    [mp.game.joaat('weapon_dagger')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_bat')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_bottle')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_crowbar')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_unarmed')]: {
        damage: 9,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_flashlight')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_golfclub')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_hammer')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_hatchet')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_knuckle')]: {
        damage: 27,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_knife')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_machete')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_switchblade')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_nightstick')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_wrench')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_battleaxe')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_poolcue')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_stone_hatchet')]: {
        damage: 33,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        category: weaponCategory.melee
    },
    [mp.game.joaat('weapon_pistol')]: {
        damage: 9,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_pistol_mk2')]: {
        damage: 11,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_combatpistol')]: {
        damage: 11,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_appistol')]: {
        damage: 7,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_stungun')]: {
        damage: 0,
        distance: 129,
        shotCount: 1,
        isStungun: true,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_flaregun')]: {
        damage: 5,
        distance: 129,
        shotCount: 1,
        isProjectile: true,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_pistol50')]: {
        damage: 15,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_snspistol')]: {
        damage: 9,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_snspistol_mk2')]: {
        damage: 11,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_heavypistol')]: {
        damage: 12,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_vintagepistol')]: {
        damage: 12,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_revolver')]: {
        damage: 75,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('WEAPON_UFOREVOLVER')]: {
        damage: 75,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('WEAPON_ICEREVOLVER')]: {
        damage: 75,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    //WEAPON_ICEREVOLVER
    [mp.game.joaat('weapon_revolver_mk2')]: {
        damage: 90,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_doubleaction')]: {
        damage: 29,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_marksmanpistol')]: {
        damage: 75,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_ceramicpistol')]: {
        damage: 15,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_navyrevolver')]: {
        damage: 55,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_gadgetpistol')]: {
        damage: 65,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_glockp80')]: {
        damage: 15,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.pistol
    },
    [mp.game.joaat('weapon_pumpshotgun')]: {
        damage: 22,
        distance: 30,
        shotCount: 8,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('weapon_pumpshotgun_mk2')]: {
        damage: 26,
        distance: 40,
        shotCount: 8,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('weapon_sawnoffshotgun')]: {
        damage: 25,
        distance: 30,
        shotCount: 8,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('weapon_assaultshotgun')]: {
        damage: 13,
        distance: 30,
        shotCount: 6,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('weapon_bullpupshotgun')]: {
        damage: 28,
        distance: 30,
        shotCount: 8,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('weapon_dbshotgun')]: {
        damage: 50,
        distance: 20,
        shotCount: 12,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('weapon_heavyshotgun')]: {
        damage: 45,
        distance: 75,
        shotCount: 1,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('WEAPON_OSIRISHEAVYSHOTGUN')]: {
        damage: 45,
        distance: 75,
        shotCount: 1,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('WEAPON_KATANAHEAVYSHOTGUN')]: {
        damage: 45,
        distance: 75,
        shotCount: 1,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('WEAPON_UFOHEAVYSHOTGUN')]: {
        damage: 45,
        distance: 75,
        shotCount: 1,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('weapon_autoshotgun')]: {
        damage: 20,
        distance: 30,
        shotCount: 6,
        category: weaponCategory.shotgun
    },
    [mp.game.joaat('weapon_musket')]: {
        damage: 65,
        distance: 100,
        shotCount: 1,
        category: weaponCategory.shotgun
    },

    [mp.game.joaat('weapon_microsmg')]: {
        damage: 6,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.smg
    },
    [mp.game.joaat('weapon_smg')]: {
        damage: 15,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.smg
    },
    [mp.game.joaat('weapon_smg_mk2')]: {
        damage: 16,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.smg
    },
    [mp.game.joaat('weapon_combatpdw')]: {
        damage: 16,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.smg
    },
    [mp.game.joaat('weapon_machinepistol')]: {
        damage: 15,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.smg
    },
    [mp.game.joaat('WEAPON_OSIRISMACHINEPISTOL')]: {
        damage: 15,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.smg
    },
    [mp.game.joaat('WEAPON_UFOMACHINEPISTOL')]: {
        damage: 15,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.smg
    },
    [mp.game.joaat('weapon_minismg')]: {
        damage: 13,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.smg
    },
    [mp.game.joaat('weapon_assaultsmg')]: {
        damage: 15,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.smg
    },
    [mp.game.joaat('weapon_assaultrifle')]: {
        damage: 18,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_assaultrifle_mk2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('WEAPON_OSIRISASSAULTRIFLE_MK2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('WEAPON_ICEASSAULTRIFLE_MK2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },

    //WEAPON_ICEASSAULTRIFLE_MK2
    [mp.game.joaat('WEAPON_KATANAASSAULTRIFLE_MK2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('WEAPON_UFOASSAULTRIFLE_MK2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_carbinerifle')]: {
        damage: 17,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('WEAPON_UFOCARBINERIFLE')]: {
        damage: 17,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('WEAPON_OSIRISCARBINERIFLE')]: {
        damage: 17,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('WEAPON_ICECARBINERIFLE')]: {
        damage: 17,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    //WEAPON_ICECARBINERIFLE
    [mp.game.joaat('WEAPON_OSIRISCARBINERIFLE_MK2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('WEAPON_KATANACARBINERIFLE_MK2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('WEAPON_ICECARBINERIFLE_MK2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    //WEAPON_ICECARBINERIFLE_MK2
    [mp.game.joaat('WEAPON_UFOCARBINERIFLE_MK2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_carbinerifle_mk2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_advancedrifle')]: {
        damage: 19,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_specialcarbine')]: {
        damage: 18,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_specialcarbine_mk2')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_bullpuprifle')]: {
        damage: 17,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_bullpuprifle_mk2')]: {
        damage: 19,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_compactrifle')]: {
        damage: 17,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_militaryrifle')]: {
        damage: 21,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_mg')]: {
        damage: 23,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_combatmg')]: {
        damage: 21,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_combatmg_mk2')]: {
        damage: 23,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('WEAPON_KATANACOMBATMG_MK2')]: {
        damage: 23,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_gusenberg')]: {
        damage: 17,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.smg
    },
    [mp.game.joaat('weapon_sniperrifle')]: {
        damage: 70,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('weapon_heavysniper')]: {
        damage: 95,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('WEAPON_UFOHEAVYSNIPER')]: {
        damage: 95,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('WEAPON_ICEHEAVYSNIPER')]: {
        damage: 95,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('WEAPON_OSIRISHEAVYSNIPER')]: {
        damage: 95,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('weapon_heavysniper_mk2')]: {
        damage: 115,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('WEAPON_OSIRISHEAVYSNIPER_MK2')]: {
        damage: 115,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('WEAPON_KATANAHEAVYSNIPER_MK2')]: {
        damage: 115,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('WEAPON_ICEHEAVYSNIPER_MK2')]: {
        damage: 115,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    //WEAPON_ICEHEAVYSNIPER_MK2
    [mp.game.joaat('WEAPON_UFOHEAVYSNIPER_MK2')]: {
        damage: 115,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('WEAPON_FLAMEHEAVYSNIPER_MK2')]: {
        damage: 115,
        distance: 300,
        shotCount: 1,
        isSniper: true,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('weapon_marksmanrifle')]: {
        damage: 45,
        distance: 300,
        shotCount: 1,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('weapon_marksmanrifle_mk2')]: {
        damage: 50,
        distance: 300,
        shotCount: 1,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('weapon_rpg')]: {
        damage: 0,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_grenadelauncher')]: {
        damage: 0,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_grenadelauncher_smoke')]: {
        damage: 0,
        distance: 129,
        shotCount: 1,
        isProjectile: true,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_minigun')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_firework')]: {
        damage: 0,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_railgun')]: {
        damage: 0,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_hominglauncher')]: {
        damage: 0,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_compactlauncher')]: {
        damage: 0,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_rayminigun')]: {
        damage: 20,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_fireextinguisher')]: {
        damage: 0,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_snowball')]: {
        damage: 1,
        distance: 25,
        shotCount: 1,
        isProjectile: true,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_ball')]: {
        damage: 1,
        distance: 25,
        shotCount: 1,
        isProjectile: true,
        category: weaponCategory.extra
    },
    //

    [mp.game.joaat('a_c_chop')]: {
        damage: 20,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        isPet: true,
        category: weaponCategory.extra
    },
    [mp.game.joaat('a_c_husky')]: {
        damage: 20,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        isPet: true,
        category: weaponCategory.extra
    },
    [mp.game.joaat('a_c_poodle')]: {
        damage: 20,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        isPet: true,
        category: weaponCategory.extra
    },
    [mp.game.joaat('a_c_pug')]: {
        damage: 10,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        isPet: true,
        category: weaponCategory.extra
    },
    [mp.game.joaat('a_c_rottweiler')]: {
        damage: 20,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        isPet: true,
        category: weaponCategory.extra
    },
    [mp.game.joaat('a_c_shepherd')]: {
        damage: 20,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        isPet: true,
        category: weaponCategory.extra
    },
    [mp.game.joaat('a_c_westy')]: {
        damage: 10,
        distance: 5,
        shotCount: 1,
        isMelee: true,
        isPet: true,
        category: weaponCategory.extra
    },
    [mp.game.joaat('weapon_tacticalrifle')]: {
        damage: 10,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_heavyrifle')]: {
        damage: 22,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.assaultRifle
    },
    [mp.game.joaat('weapon_precisionrifle')]: {
        damage: 100,
        distance: 129,
        shotCount: 1,
        category: weaponCategory.sniperRifle
    },
    [mp.game.joaat('weapon_combatshotgun')]: {
        damage: 17,
        distance: 35,
        shotCount: 6,
        category: weaponCategory.shotgun
    },
};