import { ItemId, itemsInfo } from "../../../../../json/itemsInfo";

export const ITEMS_CONFIG = {
    [ItemId.Pistol]: {
        name: itemsInfo[ItemId.Pistol].Name,
        description: itemsInfo[ItemId.Pistol].Description,
        ammoType: ItemId.PistolAmmo,

        model: "weapon_pistol",
        isWeaponObject: true,

        stats: {
            damage: 38,
            fireRate: 40,
            range: 25,
            clipSize: 12,
            caliber: itemsInfo[ItemId.PistolAmmo].Name,
            weight: 0
        }
    },
    [ItemId.CombatPistol]: {
        name: itemsInfo[ItemId.CombatPistol].Name,
        description: itemsInfo[ItemId.CombatPistol].Description,
        ammoType: ItemId.PistolAmmo,

        model: "weapon_combatpistol",
        isWeaponObject: true,

        stats: {
            damage: 38,
            fireRate: 40,
            range: 25,
            clipSize: 12,
            caliber: itemsInfo[ItemId.PistolAmmo].Name,
            weight: 0
        }
    },
    [ItemId.Revolver]: {
        name: itemsInfo[ItemId.Revolver].Name,
        description: itemsInfo[ItemId.Revolver].Description,
        ammoType: ItemId.PistolAmmo,

        model: "weapon_revolver",
        isWeaponObject: true,

        stats: {
            damage: 70,
            fireRate: 20,
            range: 35,
            clipSize: 6,
            caliber: itemsInfo[ItemId.PistolAmmo].Name,
            weight: 0
        }
    },
    [ItemId.HeavyPistol]: {
        name: itemsInfo[ItemId.HeavyPistol].Name,
        description: itemsInfo[ItemId.HeavyPistol].Description,
        ammoType: ItemId.PistolAmmo,

        model: "weapon_heavypistol",
        isWeaponObject: true,

        stats: {
            damage: 40,
            fireRate: 40,
            range: 35,
            clipSize:18,
            caliber: itemsInfo[ItemId.PistolAmmo].Name,
            weight: 0
        }
    },
    [ItemId.APPistol]: {
        name: itemsInfo[ItemId.APPistol].Name,
        description: itemsInfo[ItemId.APPistol].Description,
        ammoType: ItemId.PistolAmmo,

        model: "weapon_appistol",
        isWeaponObject: true,

        stats: {
            damage: 26,
            fireRate: 80,
            range: 35,
            clipSize: 18,
            caliber: itemsInfo[ItemId.PistolAmmo].Name,
            weight: 0
        }
    },
    [ItemId.Pistol50]: {
        name: itemsInfo[ItemId.Pistol50].Name,
        description: itemsInfo[ItemId.Pistol50].Description,
        ammoType: ItemId.PistolAmmo,

        model: "weapon_pistol50",
        isWeaponObject: true,

        stats: {
            damage: 51,
            fireRate: 60,
            range: 35,
            clipSize: 9,
            caliber: itemsInfo[ItemId.PistolAmmo].Name,
            weight: 0
        }
    },

    // submachine-guns
    [ItemId.CombatPDW]: {
        name: itemsInfo[ItemId.CombatPDW].Name,
        description: itemsInfo[ItemId.CombatPDW].Description,
        ammoType: ItemId.SMGAmmo,

        model: "weapon_combatpdw",
        isWeaponObject: true,

        stats: {
            damage: 25,
            fireRate: 50,
            range: 38,
            clipSize: 30,
            caliber: itemsInfo[ItemId.SMGAmmo].Name,
            weight: 0
        }
    },
    [ItemId.MachinePistol]: {
        name: itemsInfo[ItemId.MachinePistol].Name,
        description: itemsInfo[ItemId.MachinePistol].Description,
        ammoType: ItemId.SMGAmmo,

        model: "weapon_machinepistol",
        isWeaponObject: true,

        stats: {
            damage: 28,
            fireRate: 70,
            range: 30,
            clipSize: 12,
            caliber: itemsInfo[ItemId.SMGAmmo].Name,
            weight: 0
        }
    },
    [ItemId.SMGMk2]: {
        name: itemsInfo[ItemId.SMGMk2].Name,
        description: itemsInfo[ItemId.SMGMk2].Description,
        ammoType: ItemId.SMGAmmo,

        model: "weapon_smg_mk2",
        isWeaponObject: true,

        stats: {
            damage: 22,
            fireRate: 55,
            range: 35,
            clipSize: 30,
            caliber: itemsInfo[ItemId.SMGAmmo].Name,
            weight: 0
        }
    },
    [ItemId.MiniSMG]: {
        name: itemsInfo[ItemId.MiniSMG].Name,
        description: itemsInfo[ItemId.MiniSMG].Description,
        ammoType: ItemId.SMGAmmo,

        model: "weapon_minismg",
        isWeaponObject: true,

        noModifications: true,

        stats: {
            damage: 12,
            fireRate: 84,
            range: 30,
            clipSize: 12,
            caliber: itemsInfo[ItemId.SMGAmmo].Name,
            weight: 0
        }
    },
    [ItemId.MicroSMG]: {
        name: itemsInfo[ItemId.MicroSMG].Name,
        description: itemsInfo[ItemId.MicroSMG].Description,
        ammoType: ItemId.SMGAmmo,

        model: "weapon_microsmg",
        isWeaponObject: true,

        stats: {
            damage: 28,
            fireRate: 70,
            range: 30,
            clipSize: 12,
            caliber: itemsInfo[ItemId.SMGAmmo].Name,
            weight: 0
        }
    },
    [ItemId.SMG]: {
        name: itemsInfo[ItemId.SMG].Name,
        description: itemsInfo[ItemId.SMG].Description,
        ammoType: ItemId.SMGAmmo,

        model: "weapon_smg",
        isWeaponObject: true,

        stats: {
            damage: 22,
            fireRate: 55,
            range: 35,
            clipSize: 30,
            caliber: itemsInfo[ItemId.SMGAmmo].Name,
            weight: 0
        }
    },

    // shotguns

    [ItemId.BullpupShotgun]: {
        name: itemsInfo[ItemId.BullpupShotgun].Name,
        description: itemsInfo[ItemId.BullpupShotgun].Description,
        ammoType: ItemId.ShotgunsAmmo,

        model: "weapon_bullpupshotgun",
        isWeaponObject: true,

        stats: {
            damage: 67,
            fireRate: 20,
            range: 20,
            clipSize: 8,
            caliber: itemsInfo[ItemId.ShotgunsAmmo].Name,
            weight: 0
        }
    },
    [ItemId.PumpShotgun]: {
        name: itemsInfo[ItemId.PumpShotgun].Name,
        description: itemsInfo[ItemId.PumpShotgun].Description,
        ammoType: ItemId.ShotgunsAmmo,

        model: "weapon_pumpshotgun",
        isWeaponObject: true,

        stats: {
            damage: 67,
            fireRate: 20,
            range: 20,
            clipSize: 8,
            caliber: itemsInfo[ItemId.ShotgunsAmmo].Name,
            weight: 0
        }
    },
    [ItemId.SawnOffShotgun]: {
        name: itemsInfo[ItemId.SawnOffShotgun].Name,
        description: itemsInfo[ItemId.SawnOffShotgun].Description,
        ammoType: ItemId.ShotgunsAmmo,

        model: "weapon_sawnoffshotgun",
        isWeaponObject: true,

        stats: {
            damage: 96,
            fireRate: 20,
            range: 15,
            clipSize: 8,
            caliber: itemsInfo[ItemId.ShotgunsAmmo].Name,
            weight: 0
        }
    },
    [ItemId.DoubleBarrelShotgun]: {
        name: itemsInfo[ItemId.DoubleBarrelShotgun].Name,
        description: itemsInfo[ItemId.DoubleBarrelShotgun].Description,
        ammoType: ItemId.ShotgunsAmmo,

        model: "weapon_dbshotgun",
        isWeaponObject: true,

        noModifications: true,

        stats: {
            damage: 98,
            fireRate: 25,
            range: 10,
            clipSize: 2,
            caliber: itemsInfo[ItemId.ShotgunsAmmo].Name,
            weight: 0
        }
    },
    [ItemId.PumpShotgunMk2]: {
        name: itemsInfo[ItemId.PumpShotgunMk2].Name,
        description: itemsInfo[ItemId.PumpShotgunMk2].Description,
        ammoType: ItemId.ShotgunsAmmo,

        model: "weapon_pumpshotgun_mk2",
        isWeaponObject: true,

        stats: {
            damage: 67,
            fireRate: 20,
            range: 20,
            clipSize: 8,
            caliber: itemsInfo[ItemId.ShotgunsAmmo].Name,
            weight: 0
        }
    },

    // Rifles
    [ItemId.AssaultRifle]: {
        name: itemsInfo[ItemId.AssaultRifle].Name,
        description: itemsInfo[ItemId.AssaultRifle].Description,
        ammoType: ItemId.RiflesAmmo,

        model: "weapon_assaultrifle",
        isWeaponObject: true,

        stats: {
            damage: 30,
            fireRate: 60,
            range: 45,
            clipSize: 30,
            caliber: itemsInfo[ItemId.RiflesAmmo].Name,
            weight: 0
        }
    },
    [ItemId.CompactRifle]: {
        name: itemsInfo[ItemId.CompactRifle].Name,
        description: itemsInfo[ItemId.CompactRifle].Description,
        ammoType: ItemId.RiflesAmmo,

        model: "weapon_compactrifle",
        isWeaponObject: true,

        noModifications: true,

        stats: {
            damage: 36,
            fireRate: 60,
            range: 45,
            clipSize: 30,
            caliber: itemsInfo[ItemId.RiflesAmmo].Name,
            weight: 0
        }
    },
    [ItemId.CarbineRifle]: {
        name: itemsInfo[ItemId.CarbineRifle].Name,
        description: itemsInfo[ItemId.CarbineRifle].Description,
        ammoType: ItemId.RiflesAmmo,

        model: "weapon_carbinerifle",
        isWeaponObject: true,

        stats: {
            damage: 32,
            fireRate: 65,
            range: 45,
            clipSize: 30,
            caliber: itemsInfo[ItemId.RiflesAmmo].Name,
            weight: 0
        }
    },
    [ItemId.AdvancedRifle]: {
        name: itemsInfo[ItemId.AdvancedRifle].Name,
        description: itemsInfo[ItemId.AdvancedRifle].Description,
        ammoType: ItemId.RiflesAmmo,

        model: "weapon_advancedrifle",
        isWeaponObject: true,

        stats: {
            damage: 34,
            fireRate: 70,
            range: 45,
            clipSize: 30,
            caliber: itemsInfo[ItemId.RiflesAmmo].Name,
            weight: 0
        }
    },
    [ItemId.BullpupRifle]: {
        name: itemsInfo[ItemId.BullpupRifle].Name,
        description: itemsInfo[ItemId.BullpupRifle].Description,
        ammoType: ItemId.RiflesAmmo,

        model: "weapon_bullpuprifle",
        isWeaponObject: true,

        stats: {
            damage: 32,
            fireRate: 70,
            range: 45,
            clipSize: 30,
            caliber: itemsInfo[ItemId.RiflesAmmo].Name,
            weight: 0
        }
    },

    // Equipments
    [ItemId.BodyArmor]: {
        name: itemsInfo[ItemId.BodyArmor].Name,
        description: itemsInfo[ItemId.BodyArmor].Description,

        model: "prop_armour_pickup",
        isWeaponObject: false,
        positionOffset: { x: 0, y: 0, z: -.3 }
    },
    [ItemId.PistolAmmo]: {
        name: itemsInfo[ItemId.PistolAmmo].Name,
        description: itemsInfo[ItemId.PistolAmmo].Description,

        model: "prop_box_ammo07a",
        isWeaponObject: false,
        positionOffset: { x: 0, y: 0, z: .065 }
    },
    [ItemId.ShotgunsAmmo]: {
        name: itemsInfo[ItemId.ShotgunsAmmo].Name,
        description: itemsInfo[ItemId.ShotgunsAmmo].Description,

        model: "prop_box_ammo07a",
        isWeaponObject: false,
        positionOffset: { x: 0, y: 0, z: .065 }
    },
    [ItemId.SMGAmmo]: {
        name: itemsInfo[ItemId.SMGAmmo].Name,
        description: itemsInfo[ItemId.SMGAmmo].Description,

        model: "prop_box_ammo07a",
        isWeaponObject: false,
        positionOffset: { x: 0, y: 0, z: .065 }
    },
    [ItemId.RiflesAmmo]: {
        name: itemsInfo[ItemId.RiflesAmmo].Name,
        description: itemsInfo[ItemId.RiflesAmmo].Description,

        model: "prop_box_ammo07a",
        isWeaponObject: false,
        positionOffset: { x: 0, y: 0, z: .065 }
    },
    [ItemId.SniperAmmo]: {
        name: itemsInfo[ItemId.SniperAmmo].Name,
        description: itemsInfo[ItemId.SniperAmmo].Description,

        model: "prop_box_ammo07a",
        isWeaponObject: false,
        positionOffset: { x: 0, y: 0, z: .065 }
    },
}