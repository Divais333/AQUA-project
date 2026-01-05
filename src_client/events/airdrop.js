import CustomEvent from "../utils/customEvents/eventsHandler";

const 
    covercrate_model = ["prop_container_ld_pu", "prop_container_ld_pu", "prop_container_ld_pu"],
    parachute_model = "p_parachute1_mp_dec";
let globalFightData = {};

let globalDeilveryData = {};

const lodDist = 1000;

let AirdropBlip = null;
let CachesBlip = null;
let PostavkaBlip = null;


CustomEvent.register("create.blip.postavka", (x, y, z) => {
    if (PostavkaBlip !== null) {
        PostavkaBlip.destroy();
    }
    const point = new mp.Vector3(x, y, z);
    PostavkaBlip = mp.blips.new(750, point, { shortRange: false });
});

CustomEvent.register("remove.blip.postavka", () => {
    if (PostavkaBlip !== null) {
        PostavkaBlip.destroy();
        PostavkaBlip = null;
    }
});

CustomEvent.register("playerQuit", (player) => {
    CustomEvent.call(player, "client.postavka.remove", false);
    CustomEvent.call(player, "client.delivery.gangzone.remove", false);
    CustomEvent.call(player, "client.tayniki.remove", false);
    // CustomEvent.call("client.blipZone.remove"); airdrop // Удаление аидроп зоны при выходе доделать
});

CustomEvent.register("create.blip.caches", (x, y, z) => {
    if (CachesBlip !== null) {
        CachesBlip.destroy();
    }
    const point = new mp.Vector3(x, y, z);
    CachesBlip = mp.blips.new(303, point, { shortRange: false });
});

CustomEvent.register("remove.blip.caches", () => {
    if (CachesBlip !== null) {
        CachesBlip.destroy();
        CachesBlip = null;
    }
});

CustomEvent.register("create.blip.airdrop", (x, y, z) => {
    if (AirdropBlip !== null) {
        AirdropBlip.destroy();
    }
    const point = new mp.Vector3(x, y, z);
    AirdropBlip = mp.blips.new(550, point, { shortRange: false });
});

CustomEvent.register("remove.blip.aidrop", () => {
    if (AirdropBlip !== null) {
        AirdropBlip.destroy();
        AirdropBlip = null;
    }
});

CustomEvent.register("client.fight.create", async (id, propId, position, time) => {
    try
    {
        mp.game.object.deleteObject(mp.game.object.getClosestObjectOfType(position.x, position.y, position.z, 5, mp.game.joaat(covercrate_model [propId]), false, true, true))
        CustomEvent.call("client.fight.dell", id);
        await global.loadModel(covercrate_model [propId]);
        await global.loadModel(parachute_model);

        const fightData = {};
        //fightData.crateSpawn = c;
        const posZ = -0.19;
        fightData.object = mp.game.object.createObject(mp.game.joaat(covercrate_model [propId]), position.x, position.y, position.z + (27.5 * time), true, true, true);
        Natives.SET_ENTITY_LOD_DIST (fightData.object, lodDist);
        Natives.ACTIVATE_PHYSICS (fightData.object);
        Natives.SET_DAMPING (fightData.object, 2, 3063 - 3062.1);
        Natives.SET_ENTITY_VELOCITY (fightData.object, 0, 0, posZ);
        Natives.SET_ENTITY_INVINCIBLE (fightData.object, true);
        Natives.SET_ENTITY_PROOFS (fightData.object, true, true, true, true, true, true, true, true, true);

        fightData.parachute = mp.game.object.createObject(mp.game.joaat(parachute_model), position.x, position.y, position.z + (27.5 * time), true, true, true);
        Natives.SET_ENTITY_LOD_DIST (fightData.parachute, lodDist);
        Natives.SET_ENTITY_VELOCITY (fightData.parachute, 0, 0, posZ);

        fightData.sound = Natives.GET_SOUND_ID ();
        //mp.game.audio.playSoundFromEntity(fightData.sound, "Crate_Beeps", fightData.object, "MP_CRATE_DROP_SOUNDS", true, 0);
        Natives.ATTACH_ENTITY_TO_ENTITY (fightData.parachute, fightData.object, 0, 0, 0, 3865.35 - 3860, 0, 0, 0, false, false, false, false, 2, true);
        Natives.FREEZE_ENTITY_POSITION (fightData.object, false);
        // 3860.35 - 3860
        globalFightData[id] = fightData;

        setTimeout(() => {
            const _fightData = globalFightData[id];
            if (_fightData) {
                if (_fightData.parachute && Natives.DOES_ENTITY_EXIST (_fightData.parachute)) {
                    mp.game.object.deleteObject(_fightData.parachute);
                    _fightData.parachute = null;
                }
                const shape = mp.colshapes.newSphere(
                    position.x, position.y, position.z,
                    2.5,
                    0
                );
        
                shape.FightId = id;
                globalFightData[id].share = shape;

                position.z -= 0.3;
                CustomEvent.call("client.particleEffect", "core", "exp_grd_flare", position, 30000);
            }
        }, 1000 * (8.33 * time));
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.fight.create", `${e}`);
    }
});

CustomEvent.register("client.fight.dell", (id) => {
    try
    {
        const fightData = globalFightData[id];
        if (fightData) {
            if (fightData.object && Natives.DOES_ENTITY_EXIST (fightData.object)) 
                mp.game.object.deleteObject(fightData.object);
            if (fightData.parachute && Natives.DOES_ENTITY_EXIST (fightData.parachute)) 
                mp.game.object.deleteObject(fightData.parachute);
            if (fightData.sound) {
                mp.game.audio.stopSound(fightData.sound);
                mp.game.audio.releaseSoundId(fightData.sound);
            }
            if (fightData.share) {
                fightData.share.destroy();
            }
            delete globalFightData[id];
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.fight.dell", `${e}`);
    }
});


CustomEvent.register("airdrop.updateTeamsInfo", (stats) => {
    try
    {
        stats = JSON.parse(stats);

        let data = [
            {
                name: stats[0] ? `${stats[0].Key} (${stats[0].Value.TeammatesInZone})` : translateText("Нет"),
                score: stats[0] ? stats[0].Value.TeamFrags : 0
            },
            {
                name: stats[1] ? `${stats[1].Key} (${stats[1].Value.TeammatesInZone})` : translateText("Нет"),
                score: stats[1] ? stats[1].Value.TeamFrags : 0
            },
            {
                name: stats[2] ? `${stats[2].Key} (${stats[2].Value.TeammatesInZone})` : translateText("Нет"),
                score: stats[2] ? stats[2].Value.TeamFrags : 0
            }
        ];

        mp.gui.emmit(`window.airsoftFunctions(4, '${JSON.stringify(data)}');`);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "airdrop.updateTeamsInfo", `${e}`);
    }
});

global.selectFightId = -1;
CustomEvent.register('playerEnterColshape', (shape) => {
    if (shape && shape.FightId !== undefined && global.selectFightId === -1) {
        CustomEvent.call('hud.oEnter', 1);
        global.selectFightId = shape.FightId;
        global.canHackAirdrop = false;
        CustomEvent.callServer("CheckAirdropLockStatus", global.selectFightId);
    }
});

CustomEvent.register('playerExitColshape', (shape) => {
    if (shape && shape.FightId !== undefined && global.selectFightId !== -1 && shape.FightId === global.selectFightId) {
        CustomEvent.call('hud.cEnter');
        global.selectFightId = -1;
        global.canHackAirdrop = false;
    }
});
// Взлом аирдропа:

const airdropLock = {
    interval: undefined,
    health: 100
};

CustomEvent.register("client.updateAirdropHackStatus", (status, health) => {
    global.canHackAirdrop = status;
    airdropLock.health = health;
});

CustomEvent.register('airdrop_hackStatus', (state) => {
    if (state == 1) {
        global.localplayer.freezePosition(true);

        if (airdropLock.interval !== undefined) {
            clearInterval(airdropLock.interval);
            airdropLock.interval = undefined;
        }

        airdropLock.interval = setInterval(() => {
            airdropLock.health -= 1;
            
            if (airdropLock.health <= 0) {
                airdropLock.health = 0;

                if (airdropLock.interval !== undefined) {
                    clearInterval(airdropLock.interval);
                    airdropLock.interval = undefined;
                }

                global.canHackAirdrop = false;
                global.localplayer.freezePosition(false);
                CustomEvent.callServer('AirdropChangeLockStatus', global.selectFightId, airdropLock.health);
            }
        }, 1000);
    }
    else if (state == 2) {
        if (airdropLock.interval !== undefined) {
            clearInterval(airdropLock.interval);
            airdropLock.interval = undefined;
        }

        global.localplayer.freezePosition(false);
        CustomEvent.callServer('AirdropChangeLockStatus', global.selectFightId, airdropLock.health);
    }
});

CustomEvent.register("render", () => {
    if (global.selectFightId !== -1 && global.canHackAirdrop === true && mp.game.controls.isControlJustPressed(0, 38)) {
        CustomEvent.callServer('server.fight.player.start.hack', global.selectFightId);
    }

    if (global.canHackAirdrop === true && mp.game.controls.isControlJustReleased(0, 38)) {
        CustomEvent.call('airdrop_hackStatus', 2);
    }
});

// Создание зоны:

const airdrop = {
    zone_marker: undefined,
    zone_shape: undefined,
    blipId: false
};

const diver = {
    zone_marker: undefined,
    zone_shape: undefined,
    blipId: false
};

const GangDelivery = {
    zone_marker: undefined,
    zone_shape: undefined,
    blipId: false
};

const Tayniki = {
    zone_marker: undefined,
    zone_shape: undefined,
    blipId: false
};

const Postavka = {
    zone_marker: undefined,
    zone_shape: undefined,
    blipId: false
};

CustomEvent.register("client.airdropZone.create", (position, radius, color, airdrop_minutes) => {
    try
    {
        if (!airdrop.zone_marker) {
            airdrop.zone_marker = mp.markers.new(28, new mp.Vector3(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z) - 1.25), 300.0, {
                visible: true,
                color: [255, 0, 0, 90],
                dimension: -1
            });
        }

        if (!airdrop.zone_shape) {
            airdrop.zone_shape = mp.colshapes.newSphere(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), 300.0, -1);
        }

        if (!airdrop.blipId) {
            airdrop.blipId = mp.game.ui.addBlipForRadius(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), parseFloat(radius));
            nativeInvoke ("SET_BLIP_SPRITE", airdrop.blipId, 9);
            nativeInvoke ("SET_BLIP_ALPHA", airdrop.blipId, 255);
            nativeInvoke ("SET_BLIP_COLOUR", airdrop.blipId, color);
        }

        CustomEvent.call("hud.event", "AirDrop", "Внимание!", `AirDrop будет сброшен через ${airdrop_minutes} мин`, "png", 30 * 1000);

        //_subTitle, _title, _desc, _image, timeWait
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.airdropZone.create", `${e}`);
    }
});

CustomEvent.register("client.diverzone.create", (position, radius, color) => {
    try
    {
        if (!diver.zone_marker) {
            diver.zone_marker = mp.markers.new(28, new mp.Vector3(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z) - 1.25), 300.0, {
                visible: true,
                color: [255, 0, 0, 90],
                dimension: -1
            });
        }

        if (!diver.zone_shape) {
            diver.zone_shape = mp.colshapes.newSphere(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), 300.0, -1);
        }

        if (!diver.blipId) {
            diver.blipId = mp.game.ui.addBlipForRadius(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), parseFloat(radius));
            nativeInvoke ("SET_BLIP_SPRITE", diver.blipId, 9);
            nativeInvoke ("SET_BLIP_ALPHA", diver.blipId, 255);
            nativeInvoke ("SET_BLIP_COLOUR", diver.blipId, color);
        }
        //_subTitle, _title, _desc, _image, timeWait
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.diverzone.create", `${e}`);
    }
});

CustomEvent.register("client.delivery.gangzone.create", (position, radius, color) => {
    try
    {
        if (!GangDelivery.zone_marker) {
            GangDelivery.zone_marker = mp.markers.new(28, new mp.Vector3(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z) - 1.25), 150.0, {
                visible: true,
                color: [0, 0, 255, 90], // Синий цвет
                dimension: -1
            });
        }

        if (!GangDelivery.zone_shape) {
            GangDelivery.zone_shape = mp.colshapes.newSphere(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), 150.0, -1);
        }

        if (!GangDelivery.blipId) {
            GangDelivery.blipId = mp.game.ui.addBlipForRadius(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), parseFloat(radius));
            nativeInvoke("SET_BLIP_SPRITE", GangDelivery.blipId, 9);
            nativeInvoke("SET_BLIP_ALPHA", GangDelivery.blipId, 255);
            nativeInvoke("SET_BLIP_COLOUR", GangDelivery.blipId, 38); // Синий цвет
        }
        //_subTitle, _title, _desc, _image, timeWait
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.delivery.gangzone.create", `${e}`);
    }
});


// CustomEvent.register("client.delivery.gangzone.remove", () => {
//     try {
//         if (GangDelivery.zone_marker) {
//             GangDelivery.zone_marker.destroy();
//             GangDelivery.zone_marker = undefined;
//         }

//         if (GangDelivery.zone_shape) {
//             GangDelivery.zone_shape.destroy();
//             GangDelivery.zone_shape = undefined;
//         }

//         if (GangDelivery.blipId) {
//             mp.game.ui.removeBlip(GangDelivery.blipId);
//             GangDelivery.blipId = false;
//         }
//     } catch (e) {
//         CustomEvent.callServer("client_trycatch", "events/airdrop", "client.delivery.gangzone.remove", `${e}`);
//     }
// });

CustomEvent.register("client.delivery.gangzone.remove", (isGlobal = false) => {
    try {
        if (!isGlobal) {
            // Локальное удаление только для текущего игрока
            if (GangDelivery.zone_marker) {
                GangDelivery.zone_marker.destroy();
                GangDelivery.zone_marker = undefined;
            }

            if (GangDelivery.zone_shape) {
                GangDelivery.zone_shape.destroy();
                GangDelivery.zone_shape = undefined;
            }

            if (GangDelivery.blipId) {
                mp.game.ui.removeBlip(GangDelivery.blipId);
                GangDelivery.blipId = false;
            }
        } else {
            // Глобальное удаление для всех игроков
            mp.players.forEach(player => {
                if (player !== mp.players.local) {
                    // Вызываем локальное событие для других игроков
                    CustomEvent.call(player, "client.delivery.gangzone.remove");
                }
            });

            // Также удаляем для текущего игрока
            CustomEvent.call(mp.players.local, "client.delivery.gangzone.remove", false);
        }
    } catch (e) {
        CustomEvent.callServer(
            "client_trycatch", 
            "events/airdrop", 
            "client.postavka.remove", 
            `${e}`
        );
    }
});

CustomEvent.register("client.tayniki.create", (position, radius, color) => {
    try
    {
        if (!Tayniki.zone_marker) {
            Tayniki.zone_marker = mp.markers.new(28, new mp.Vector3(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z) - 1.25), 150.0, {
                visible: true,
                color: [0, 0, 255, 90], // Синий цвет
                dimension: -1
            });
        }

        if (!Tayniki.zone_shape) {
            Tayniki.zone_shape = mp.colshapes.newSphere(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), 150.0, -1);
        }

        if (!Tayniki.blipId) {
            Tayniki.blipId = mp.game.ui.addBlipForRadius(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), parseFloat(radius));
            nativeInvoke("SET_BLIP_SPRITE", Tayniki.blipId, 9);
            nativeInvoke("SET_BLIP_ALPHA", Tayniki.blipId, 255);
            nativeInvoke("SET_BLIP_COLOUR", Tayniki.blipId, 38); // Синий цвет
        }
        //_subTitle, _title, _desc, _image, timeWait
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.tayniki.create", `${e}`);
    }
});


// CustomEvent.register("client.tayniki.remove", () => {
//     try {
//         if (Tayniki.zone_marker) {
//             Tayniki.zone_marker.destroy();
//             Tayniki.zone_marker = undefined;
//         }

//         if (Tayniki.zone_shape) {
//             Tayniki.zone_shape.destroy();
//             Tayniki.zone_shape = undefined;
//         }

//         if (Tayniki.blipId) {
//             mp.game.ui.removeBlip(Tayniki.blipId);
//             Tayniki.blipId = false;
//         }
//     } catch (e) {
//         CustomEvent.callServer("client_trycatch", "events/airdrop", "client.delivery.gangzone.remove", `${e}`);
//     }
// });

CustomEvent.register("client.tayniki.remove", (isGlobal = false) => {
    try {
        if (!isGlobal) {
            // Локальное удаление только для текущего игрока
            if (Tayniki.zone_marker) {
                Tayniki.zone_marker.destroy();
                Tayniki.zone_marker = undefined;
            }

            if (Tayniki.zone_shape) {
                Tayniki.zone_shape.destroy();
                Tayniki.zone_shape = undefined;
            }

            if (Tayniki.blipId) {
                mp.game.ui.removeBlip(Tayniki.blipId);
                Tayniki.blipId = false;
            }
        } else {
            // Глобальное удаление для всех игроков
            mp.players.forEach(player => {
                if (player !== mp.players.local) {
                    // Вызываем локальное событие для других игроков
                    CustomEvent.call(player, "client.tayniki.remove");
                }
            });

            // Также удаляем для текущего игрока
            CustomEvent.call(mp.players.local, "client.tayniki.remove", false);
        }
    } catch (e) {
        CustomEvent.callServer(
            "client_trycatch", 
            "events/airdrop", 
            "client.tayniki.remove", 
            `${e}`
        );
    }
});


CustomEvent.register("client.postavka.create.only.shape", (position, radius, color) => {
    try {
        if (!Postavka.zone_shape) {
            Postavka.zone_shape = mp.colshapes.newSphere(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), 150.0, -1);
        }
    } catch (e) {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.postavka.create", `${e}`);
    }
});

CustomEvent.register("client.postavka.create", (position, radius, color) => {
    try {
        // if (!Postavka.zone_shape) {
        //     Postavka.zone_shape = mp.colshapes.newSphere(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), 150.0, -1);
        // }

        if (!Postavka.blipId) {
            Postavka.blipId = mp.game.ui.addBlipForRadius(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), parseFloat(radius));
            nativeInvoke("SET_BLIP_SPRITE", Postavka.blipId, 9);
            nativeInvoke("SET_BLIP_ALPHA", Postavka.blipId, 55);
            nativeInvoke("SET_BLIP_COLOUR", Postavka.blipId, color); // Начальный цвет
        }

        // Запускаем таймер для изменения цвета
        if (Postavka.blinkInterval) clearInterval(Postavka.blinkInterval); // Очищаем предыдущий таймер, если он был

        let colors = [38, 1]; // Синий и красный (можно добавить другие)
        let index = 0;

        Postavka.blinkInterval = setInterval(() => {
            index = (index + 1) % colors.length; // Переключаем индекс
            nativeInvoke("SET_BLIP_COLOUR", Postavka.blipId, colors[index]); // Меняем цвет
        }, 1000); // Менять цвет каждую секунду

    } catch (e) {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.postavka.create", `${e}`);
    }
});



CustomEvent.register("client.postavka.remove", (isGlobal = false) => {
    try {
        if (!isGlobal) {
            // Локальное удаление только для текущего игрока
            if (Postavka.zone_marker) {
                Postavka.zone_marker.destroy();
                Postavka.zone_marker = undefined;
            }

            if (Postavka.zone_shape) {
                Postavka.zone_shape.destroy();
                Postavka.zone_shape = undefined;
            }

            if (Postavka.blipId) {
                mp.game.ui.removeBlip(Postavka.blipId);
                Postavka.blipId = false;
            }
        } else {
            // Глобальное удаление для всех игроков
            mp.players.forEach(player => {
                if (player !== mp.players.local) {
                    // Вызываем локальное событие для других игроков
                    CustomEvent.call(player, "client.postavka.remove");
                }
            });

            // Также удаляем для текущего игрока
            CustomEvent.call(mp.players.local, "client.postavka.remove", false);
        }
    } catch (e) {
        CustomEvent.callServer(
            "client_trycatch", 
            "events/airdrop", 
            "client.postavka.remove", 
            `${e}`
        );
    }
});


CustomEvent.register("client.blipZone.diver.remove", () => {
    try
    {
        clearAirdropZoneInfo();

        if (diver.blipId) {
            mp.game.ui.removeBlip (diver.blipId);
            airdrop.blipId = false;
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.blipZone.remove", `${e}`);
    }
});


CustomEvent.register("client.blipZone.remove", () => {
    try
    {
        clearAirdropZoneInfo();

        if (airdrop.blipId) {
            mp.game.ui.removeBlip (airdrop.blipId);
            airdrop.blipId = false;
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.blipZone.remove", `${e}`);
    }
});

CustomEvent.register("client.blipZone.diver.remove", () => {
    try
    {
        clearAirdropZoneInfo();

        if (diver.blipId) {
            mp.game.ui.removeBlip (diver.blipId);
            airdrop.blipId = false;
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/airdrop", "client.blipZone.remove", `${e}`);
    }
});

CustomEvent.register('playerEnterColshape', (shape) => {
    if (shape === airdrop.zone_shape) {
        global.inAirdropZoneShape = true;
        CustomEvent.callServer('AirdropChangePlayerDimension', 1);
    }
});

CustomEvent.register('playerExitColshape', (shape) => {
    if (shape === Caches.zone_shape) {
        global.inAirdropZoneShape = false;
        CustomEvent.callServer('AirdropChangePlayerDimension', 2);
    }
});

CustomEvent.register('playerEnterColshape', (shape) => {
    if (shape === Tayniki.zone_shape) {
      //  global.inAirdropZoneShape = true;
        // CustomEvent.callServer('server.exit.caches.colshape');
    }
});

CustomEvent.register('playerExitColshape', (shape) => {
    if (shape === Tayniki.zone_shape) {
    //    global.inAirdropZoneShape = false;
    CustomEvent.callServer('server.exit.caches.colshape');
    }
});

CustomEvent.register('playerExitColshape', (shape) => {
    if (shape === Postavka.zone_shape) {
    //    global.inAirdropZoneShape = false;
    CustomEvent.callServer('server.exit.postavka.colshape');
    }
});

CustomEvent.register('playerEnterColshape', (shape) => {
    if (shape === Postavka.zone_shape) {
      //  global.inAirdropZoneShape = true;
      CustomEvent.callServer('server.enter.postavka.colshape');
    }
});

function clearAirdropZoneInfo() {
    if (airdrop.zone_marker !== undefined) {
        airdrop.zone_marker.destroy();
        airdrop.zone_marker = undefined;
    }

    if (airdrop.zone_shape !== undefined) {
        airdrop.zone_shape.destroy();
        airdrop.zone_shape = undefined;
    }

    if (airdrop.blipId) {
        mp.game.ui.removeBlip (airdrop.blipId);
        airdrop.blipId = false;
    }
    
    if (global.inAirdropZoneShape === true) { //&& global.dimension === 100) {
        global.inAirdropZoneShape = false;
        CustomEvent.callServer('AirdropChangePlayerDimension', 2);
    }

    mp.gui.emmit(`window.airsoftFunctions(0);`);
}