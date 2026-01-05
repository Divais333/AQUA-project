import CamerasManager from './modules/camerasManager';
import CustomEvent from '../utils/customEvents/eventsHandler';

import SCENARIO_CLUB from './data/club';
import SCENARIO_XMAS from './data/xmas';
import SCENARIO_STREET from './data/street';

let currentScenario = SCENARIO_CLUB;

global.isScenePlayed = function() {
    return currentScenario.isPlaying;
}

global.getCharactersScenario = function() {
    return currentScenario.characters;
}

global.getCustomizationScenario = function() {
    return currentScenario.scenes.customization;
}

global.getSpawnScenario = function() {
    return currentScenario.scenes.spawn;
}

global.getIntroCamera = function() {
    return mainCamera;
}

let mainCamera;
let timeout;
let pedsPool = [];
let vehiclesPool = [];

async function startScenario() {
    mp.game.cam.doScreenFadeOut(0);
    mp.game.streaming.clearFocus();

    await global.wait(1500);
    
    global.localplayer.position = currentScenario.playerPosition;
    global.localplayer.freezePosition(true);

    mp.game.streaming.requestIpl(currentScenario.iplName);
    if (currentScenario.deleteObjects)
        currentScenario.deleteObjects.forEach(data => {
            mp.game.entity.createModelHide(data.x, data.y, data.z, data.radius, data.model, true);
        });

    createPeds();
    createVehicles();

    while (pedsPool.filter(x => x.isScenReady).length != currentScenario.peds.length || vehiclesPool.filter(x => x.isScenReady).length != currentScenario.vehicles.length || !global.second_browserReady) {
        await global.wait(100);
    }

    currentScenario.isPlaying = true;

    mp.game.cam.doScreenFadeIn(500);

	mp.gui.cursor.show(false, false);

    createCamera(0);

    mp.gui.emitBrowser(`intro.opened = true`);
};

let isLMBClicked = false;
function render() {
    if (!global.isSpawnOpened())
    mp.game.cam.setUseHiDof();
    
    if (!currentScenario.isPlaying || isLMBClicked) return;

    if(mp.game.controls.isDisabledControlJustReleased(0, 24) && !mp.gui.cursor.visible) {
        mp.gui.emitBrowser(`intro.opened = false`);
        
        CustomEvent.callServer("server.startGame");
        isLMBClicked = true;
    }
}

function stopScenario() {
    currentScenario.isPlaying =false;

    destroyCamera();
    destroyPeds();
    destroyVehicles();

    if (timeout !== null) {
        clearTimeout(timeout);
        timeout = null;
    }

    mp.game.streaming.removeIpl(currentScenario.iplName);

};

function createCamera(index) {
    let intro = currentScenario;
    if (!intro.isPlaying) return;

    var cameraSettings = intro.cameras[index];
    if (typeof(cameraSettings) == 'undefined') {
        createCamera(0);
        return;
    }

    let camType = typeof(cameraSettings.to) == 'undefined' ? "default" : "interpolate";
    //mp.console.logInfo(`${index}: ${camType}`);
    
    destroyCamera();

    if (camType == "default") 
    {
        mainCamera = CamerasManager.createCamera("intro", "default", cameraSettings.from.pos, new mp.Vector3(0, 0, 0), cameraSettings.from.fov);
        CamerasManager.pointAtCoord(mainCamera, cameraSettings.from.pointAt);
        CamerasManager.setActiveCamera(mainCamera, true);

        timeout = setTimeout(() => {
            createCamera(index + 1);
        }, intro.defaultSceneDuration);
    }
    if (camType == "interpolate") 
    {
        mainCamera = CamerasManager.createCamera("intro", "default", cameraSettings.from.pos, new mp.Vector3(0, 0, 0), cameraSettings.from.fov);
        CamerasManager.pointAtCoord(mainCamera, cameraSettings.to.pointAt);
        CamerasManager.setActiveCamera(mainCamera, true);
        CamerasManager.setActiveCameraWithInterpExt(mainCamera, cameraSettings.to.pos, cameraSettings.from.pointAt, cameraSettings.duration, 0, 0);

        timeout = setTimeout(() => {
            createCamera(index + 1);
        }, cameraSettings.duration);
    }

    if (cameraSettings.dof !== undefined) {
        if (cameraSettings.dof.shallowMode !== undefined) mainCamera.setUseShallowDofMode(cameraSettings.dof.shallowMode);
        if (cameraSettings.dof.nearDof !== undefined) mainCamera.setNearDof(cameraSettings.dof.nearDof);
        if (cameraSettings.dof.farDof !== undefined) mainCamera.setFarDof(cameraSettings.dof.farDof);
        if (cameraSettings.dof.strength !== undefined) mainCamera.setDofStrength(cameraSettings.dof.strength);
    }
};

function destroyCamera() {
    if (mainCamera != null) {
        mainCamera.destroy();
        mainCamera = null;
        mp.game.cam.renderScriptCams(false, true, 0, true, true);
    }
};

function createPeds() {
    currentScenario.peds.forEach(data => {
        let entity = mp.peds.new(mp.game.joaat(data.model), data.position, data.heading, global.localplayer.dimension);

        entity.scenData = data;
        entity.isScenReady = false;

        pedsPool.push(entity);
        onStream(entity);
    });
};

function destroyPeds() {
    pedsPool.forEach(entity => entity.destroy());
    pedsPool = [];
};

function createVehicles() {
    currentScenario.vehicles.forEach(data => {
        var veh = mp.vehicles.new(mp.game.joaat(data.model), data.position, {
            numberPlate: data.numberPlate,
            heading: data.rotation,
            dimension: global.localplayer.dimension,
        });

        veh.setLodDist(1000);
        veh.scenData = data;
        veh.isScenReady = false;

        if (typeof(data.freezePosition) === 'boolean')
            veh.freezePosition(data.freezePosition);
        
        vehiclesPool.push(veh);
        onStream(veh);
    });
};

function destroyVehicles() {
    vehiclesPool.forEach(entity => entity.destroy());
    vehiclesPool = [];
};

function onStream(entity) {
    if (!entity || entity.handle == 0 || !entity.scenData) return;
    
    let data = entity.scenData;
    switch(entity.type) {
        case "ped":
            if (typeof(data.animation) !== 'undefined') {
                global.requestAnimDict(data.animation.animDict).then(() => {
                    if (entity && entity.handle && mp.peds.exists(entity))
                        entity.taskPlayAnim(data.animation.animDict, data.animation.animName, 8, 1.0, -1, 1, 0, false, false, false); 
                });
            }

            if (typeof(data.scenario) !== 'undefined')
                entity.taskStartScenarioInPlace(data.scenario, 0, false);

            if (typeof(data.freezePosition) !== 'undefined')
                entity.freezePosition(data.freezePosition);
        break;
        case "vehicle":
            if (typeof(data.colors) !== 'undefined')
                entity.setColours(data.colors[0], data.colors[1]);
            
            if (typeof(data.freezePosition) == 'boolean')
                entity.freezePosition(data.freezePosition);
            
            // if (typeof(data.lightState) !== 'undefined')
            //     entity.setLights(data.lightState);

            if (typeof(data.engine) !== 'undefined')
                entity.setEngineOn(data.engine, true, true);

            if (typeof(data.doors) !== 'undefined') {
                for (const [id, state] of Object.entries(data.doors))
                    state ? entity.setDoorOpen(parseInt(id), false, false) : entity.setDoorShut(parseInt(id), false);
            }

        break;
    }

    entity.isScenReady = true;
};

function moveToScene(scene, duration) {
    var data = currentScenario.scenes[scene];
    if (!data) return;

    if (timeout !== null) {
        clearTimeout(timeout);
        timeout = undefined;
    }

    CamerasManager.setActiveCameraWithInterpNew(mainCamera, data.camPos, data.camLookAt, duration, 0, 0, data.fov, {
        nearDof: 0,
        farDof: 1000,
        strength: 1,
        shallowMode: true
    });
}

CustomEvent.register("client.into.set_position", () => {
    global.localplayer.position = currentScenario.playerPosition;
    global.localplayer.freezePosition(true);
});

CustomEvent.register("client.characterSelector.select", (uuid, index) => {
    if (new Date().getTime() - global.lastCheck < 700) return;
    
    let slot = index
    if (slot == -1) return;

    let charsData = global.getCharactersScenario();
    
    let scenario = charsData[slot];
    if (uuid < 0) 
        scenario = currentScenario.scenes.characters;

    if (typeof(scenario) == 'undefined') return;

    CamerasManager.setActiveCameraWithInterpNew(mainCamera, scenario.camPos, scenario.camLookAt, 700, 0, 0, scenario.fov, scenario.dof);
});

CustomEvent.register({
    "merumond.intro.start": startScenario,
    "merumond.intro.stop": stopScenario,
    "render": render,
    "entityStreamIn": onStream,
    "client.merumond.intro.scene": moveToScene
});




let attachedVehicles = {}; // Хранение данных о привязанных машинах

async function attachVehicleToVehicle(truck, towed) {
    let reAttachInterval = setInterval(() => {
        if (mp.vehicles.exists(truck)) {
            if (mp.vehicles.exists(towed)) {
                // Проверяем, если машина привязана, выполняем перепривязку
                if (!attachedVehicles[truck.remoteId] || attachedVehicles[truck.remoteId] !== towed.remoteId) {
                    mp.gui.chat.push(`Привязываем ${towed.remoteId} к ${truck.remoteId}`);
                    truck.attachToTrailer(towed.handle, 1000); // Привязываем машину
                    attachedVehicles[truck.remoteId] = towed.remoteId;
                }

                // Убираем повреждения и включаем защиту на буксируемой машине
                towed.setCanBeVisiblyDamaged(false);       // Без видимых повреждений
                towed.setCanBreak(false);                  // Отключаем поломки
                towed.setDeformationFixed();               // Исправляем деформацию
                towed.setDirtLevel(0);                     // Убираем грязь
                towed.setDisablePetrolTankDamage(true);    // Отключаем повреждения топливного бака
                towed.setDisablePetrolTankFires(true);     // Отключаем пожары
                towed.setInvincible(true);                 // Режим бога
            } else {
                // Если буксируемой машины больше нет
                if (reAttachInterval) clearInterval(reAttachInterval);
                mp.gui.chat.push(`Машина ${towed.remoteId} больше не существует.`);
                delete attachedVehicles[truck.remoteId];
            }
        } else {
            // Если грузовика больше нет
            if (reAttachInterval) clearInterval(reAttachInterval);
            mp.gui.chat.push(`Грузовик ${truck.remoteId} больше не существует.`);
            delete attachedVehicles[truck.remoteId];
        }
    }, 1000); // Проверка состояния каждые 1 секунду
}

// Привязать ближайшую машину к текущей машине
CustomEvent.register("AttachNearestVehicle", () => {
    const player = mp.players.local; // Локальный игрок
    const truck = player.vehicle;   // Транспортное средство игрока

    if (!truck) {
        mp.gui.chat.push("Вы не находитесь в транспортном средстве!");
        return;
    }

    // Найти ближайшее транспортное средство
    const nearbyVehicles = mp.vehicles.toArray();
    let nearestVehicle = null;
    let nearestDistance = Number.MAX_VALUE;

    nearbyVehicles.forEach((v) => {
        if (v === truck) return; // Пропустить своё транспортное средство

        const distance = v.position.subtract(truck.position).length();
        if (distance < nearestDistance) {
            nearestVehicle = v;
            nearestDistance = distance;
        }
    });

    if (!nearestVehicle || nearestDistance > 10) { // Ограничение на максимальное расстояние
        mp.gui.chat.push("Рядом нет подходящих транспортных средств для привязки!");
        return;
    }

    mp.gui.chat.push(`Попытка привязать машину ${nearestVehicle.remoteId} к машине ${truck.remoteId}`);
    CustomEvent.call("Attach::Vehicle", truck, nearestVehicle);
});


// Событие привязки буксируемой машины к грузовику
CustomEvent.register('Attach::Vehicle', (truck, towed) => {
    if (attachedVehicles[truck.remoteId]) {
        setTimeout(() => {
            truck.attachToTrailer(towed.handle, 1000);
        }, 50); // Короткая задержка для стабильной привязки
        return;
    }

    if (mp.vehicles.exists(truck) && mp.vehicles.exists(towed)) {
        setTimeout(() => {
            truck.attachToTrailer(towed.handle, 1000); // Привязываем машину
            attachVehicleToVehicle(truck, towed);     // Управляем процессом
        }, 200); // Задержка для корректной привязки
    } else {
        mp.gui.chat.push("Одна из машин недоступна для привязки.");
    }
});

// Обработка появления объекта в стриме
CustomEvent.register('entityStreamIn', (entity) => {
    if (entity && mp.vehicles.exists(entity)) {
        if (entity.type === "vehicle") {
            const trailerId = entity.getVariable("TRAILER");
            if (trailerId != null) {
                const trailer = mp.vehicles.atRemoteId(trailerId);
                if (trailer) {
                    CustomEvent.call("Attach::Vehicle", entity, trailer);
                }
            }
        }
    }
});

// Обработка выхода объекта из стрима
CustomEvent.register('entityStreamOut', (entity) => {
    if (entity && mp.vehicles.exists(entity)) {
        if (entity.type === "vehicle") {
            const trailerId = entity.getVariable("TRAILER");
            if (trailerId != null) {
                const trailer = attachedVehicles[entity.remoteId];
                if (trailer) {
                    mp.gui.chat.push(`Буксируемая машина ${trailer} уничтожена.`);
                    delete attachedVehicles[entity.remoteId];
                }
            }
        }
    }
});
