import CustomEvent from "../utils/customEvents/eventsHandler";

global.entity = null;
global.nearestObject = null;
global.boosted = false;

var lastEntCheck = 0;
var checkInterval = 200;

var backlightColor = [196, 17, 21];

global.cuffed = false;

global.isInSafeZone = false;
global.isInCity = false;

var lastCuffUpdate = new Date().getTime();
var lastTyreUpdate = new Date().getTime();

CustomEvent.register('CUFFED', function (argument) {
	try 
	{
		global.cuffed = argument;
    } 
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/render", "CUFFED", `${e}`);
	}
});
/*
var safezonetimeout = null;

CustomEvent.register('safeZone', function (argument) {
	try 
	{
		global.isInSafeZone = argument;
		mp.gui.emmit(`window.hudStore.greenZone (${argument})`);
		if(global.isAdmin === true) return;
		if(!argument) 
		{
			if(safezonetimeout != null) 
			{
				clearTimeout(safezonetimeout);
				safezonetimeout = null;
			}
			global.localplayer.setInvincible(false);
			CustomEvent.callServer('IsSafeZone', false);
			return;
		} 
		else 
		{
			if(safezonetimeout == null) 
			{
				safezonetimeout = setTimeout(function () 
				{
					if(global.isInSafeZone) {
						global.localplayer.setInvincible(true);
						CustomEvent.callServer('IsSafeZone', true);
					}
					if(safezonetimeout != null) 
					{
						clearTimeout(safezonetimeout);
						safezonetimeout = null;
					}
				},	15000);
			}
		}
    } 
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/render", "safeZone", `${e}`);
	}
});*/

CustomEvent.register('insideCity', function (argument) {
	global.isInCity = argument;
});

global.binderFunctions.openCircleMenu = () => {// G key
	try 
	{
		if (global.menuCheck() || global.isDemorgan == true || global.attachedtotrunk || global.isDeath == true || (global.inAirsoftLobby !== undefined && global.inAirsoftLobby >= 0) || new Date().getTime() - global.lastCheck < 1000) {
			mp.gui.emitBrowser("hideCarInterface()");
			return;
		}
		mp.gui.emitBrowser("hideCarInterface()");

		if (global.localplayer.vehicle) {
			global.entity = global.localplayer.vehicle;
			global.OpenCircle(translateText("В машине"), 0, global.entity);
			return;
		}

		global.entity = GetLooking (false, true);

		if (!global.loggedin || global.chatActive || global.entity == null || !global.entity.doesExist()) {
			//global.OpenCircle(translateText("Я"), 0);
			mp.gui.emitBrowser("hideCarInterface()");
			return;
		}


        const targetHashes = [
            mp.game.joaat("prop_box_ammo03a"),
            mp.game.joaat("mj_prop_addon_medbox"),
            mp.game.joaat("mj_heavy_sniper_mk2_box")
        ];

        // Функция для проверки прикрепления объектов к игроку
        function isBoxAttachedToPlayer(player) {
            try {
                // Получаем прикрепленные объекты
                const attachedObjects = player.__attachmentObjects || {};

                // Проверяем каждый объект
                for (let id in attachedObjects) {
                    if (attachedObjects.hasOwnProperty(id)) {
                        let obj = attachedObjects[id];
                        if (targetHashes.includes(obj.model)) {
                         //   mp.console.logInfo(`Объект с хешем ${obj.model} прикреплен к игроку.`);
                            return true; // Если найден объект с нужным хешем
                        }
                    }
                }

                //mp.console.logInfo("Прикрепленные объекты не содержат нужных ящиков.");
                return false; // Если ничего не найдено
            } catch (e) {
              //  mp.console.logInfo(`Ошибка при проверке прикрепленных объектов: ${e}`);
                CustomEvent.callServer("client_trycatch", "inventory/attachments", "isBoxAttachedToPlayer", `${e}`);
                return false;
            }
        }

        // Проверка, прикреплен ли объект к игроку
        if (isBoxAttachedToPlayer(global.localplayer)) {
            // Если объект прикреплен, вызываем серверное событие
          //  mp.console.logInfo("Ящик прикреплен, вызываем серверное событие для удаления.");
            CustomEvent.callServer("server.remove.box");
            return;
        } else {
          //  mp.console.logInfo("Ящик не прикреплен, действия не требуются.");
        }
		

		global.lastCheck = new Date().getTime();


		switch (global.entity.type) {
			case "object":
				if (global.entity != null && global.entity.doesExist() && global.entity.isAnObject() && global.entity['dropData'] && global.entity['dropData'].pId !== undefined) {
					
					switch (global.entity['dropData'].ItemId) {
						case 249: 
							global.OpenCircle(translateText("Кальян"), 0, global.entity);
							break;
						default:
							mp.gui.cursor.visible = true;
							break;
					}
				}
				return;
			case "player":
				if(global.GetGender (global.entity) !== -1) {
					mp.gui.cursor.visible = true;
					global.OpenCircle(translateText("Игрок"), 0, global.entity);
				}
				CustomEvent.call('sounds.playInterface', 'inventory/popin', 0.06)
				return;
			case "vehicle":
				mp.gui.cursor.visible = true;
				global.OpenCircle(translateText("Машина"), 0, global.entity);
				CustomEvent.call('sounds.playInterface', 'inventory/popin', 0.06)
				return;
			default:
				//global.OpenCircle(translateText("Я"), 0);
				return;
		}
	} 
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/render", "global.binderFunctions.openCircleMenu", `${e}`);
	}
};

global.binderFunctions.dropObject = () => {// F2 key
	try 
	{
		if (global.menuCheck() || global.isDeath == true || global.isDemorgan == true || global.attachedtotrunk) 
			return;
		// player
		if (global.circleOpen) {
			global.CloseCircle();
			return;
		}
		
		global.entity = GetLooking (true, true);

		if (!global.loggedin || global.chatActive || global.entity == null || new Date().getTime() - global.lastCheck < 1000) 
			return;

		global.lastCheck = new Date().getTime();
		if (global.entity != null && global.entity.doesExist() && global.entity.type == 'object' && global.entity.isAnObject()) {				
			if (global.entity['furniture'])
				CustomEvent.callServer('oSelected', global.entity.remoteId);
			else if (global.entity['dropData'] && global.entity['dropData'].pId === undefined)
				CustomEvent.callServer('server.raise', global.entity);
		} /*else if (global.entity && mp.players.exists(global.entity)) {
			if(global.GetGender (global.entity) !== -1) {
				mp.gui.cursor.visible = true;
				global.OpenCircle(translateText("Игрок"), 0, global.entity);
			}
		}*/
    } 
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/render", "global.binderFunctions.dropObject", `${e}`);
	}
};

var engpm = 0;
var engtm = 1;
CustomEvent.register('svem', (pm, tm) => 
{
	engpm = pm;
	engtm = tm;
});



/*
const systemdata = mp.system;
systemdata.isFocused
*/

const WEAPON_STUNGAN = mp.game.joaat("weapon_stungun");

const isNotAttack = () => {
	if ([7, 9].includes (global.fractionId) && [911657153].includes (global.weaponData.weapon)) 
		return false;
	else if ([600439132, 126349499, WEAPON_STUNGAN].includes (global.weaponData.weapon))
		return false;
	else if (global.isInSafeZone) 
		return true;
	else if (global.isDemorgan == true)
		return true;
	else if (global.attachedtotrunk)
		return true;
	else if (global.dmgdisabled)
		return true;
	
	return false;
}

CustomEvent.register("clearRaceTimer", () => {
    if (raceTimerInterval) {
        clearInterval(raceTimerInterval);
        raceTimerInterval = null;
    }
    raceSecondsRemaining = 0; 
});


let raceSecondsRemaining = 0; 
let raceTimerInterval = null; 

// Обработчик обновления таймера
CustomEvent.register("updateRaceTimer", (time) => {
    raceSecondsRemaining = time;
    if (!raceTimerInterval) {
        raceTimerInterval = setInterval(updateRaceTimer, 1000);
    }
});

// Функция обновления времени
function updateRaceTimer() {
    if (raceSecondsRemaining > 0) {
        raceSecondsRemaining--;
    } else {
        clearInterval(raceTimerInterval);
        raceTimerInterval = null;
    }
}

let secondsRemaining = 0; // Переменная для хранения оставшегося времени
let timerInterval = null; // Интервал для обновления таймера

// Обработчик для обновления оставшегося времени
CustomEvent.register("updateUnfreezeTimer", (time) => {
    secondsRemaining = time;
    // Запускаем интервал, если его еще нет
    if (!timerInterval) {
        timerInterval = setInterval(updateTimer, 1000); // Обновляем каждую секунду
    }
});

// Обработчик для сброса таймера
CustomEvent.register("clearUnfreezeTimer", () => {
    secondsRemaining = 0;
    if (timerInterval) {
        clearInterval(timerInterval); // Останавливаем интервал
        timerInterval = null;
    }
});

// Функция для обновления таймера
function updateTimer() {
    if (secondsRemaining > 0) {
        secondsRemaining--; // Уменьшаем оставшееся время
    } else {
        clearInterval(timerInterval); // Останавливаем интервал, когда время истекло
        timerInterval = null;
    }
}

// Обработчик для отображения таймера
CustomEvent.register("render", () => {
    if (secondsRemaining > 0 || raceSecondsRemaining > 0) {
        const timeText = secondsRemaining > 0 ? formatTime(secondsRemaining) : formatTime(raceSecondsRemaining);

        mp.game.graphics.drawText(timeText, [0.5, 0.5], {
            font: 4,
            color: [255, 255, 255, 255], // Белый цвет
            scale: [1.5, 1.5],
            centre: true,
            outline: true
        });
    }
});





// Функция для преобразования времени в формат "секунды"
function formatTime(seconds) {
    return `${seconds}`; // Прямо отображаем оставшиеся секунды
}

CustomEvent.register("render", () => {
	if (!global.loggedin) return;

	if (global.freeze) {
		global.ToggleFightControls();
		global.ToggleMovementControls();
	}

	if (mp.game.invoke('0x475768A975D5AD17', global.localplayer.handle, 6)) {
		mp.game.controls.disableControlAction(0, 140, true);
		mp.game.controls.disableControlAction(0, 141, true);
		mp.game.controls.disableControlAction(0, 142, true);
	}

	mp.game.player.restoreStamina(100);
	global.localplayer.setRagdollFlag(2);
	global.localplayer.setAccuracy(0);
	mp.game.player.setHealthRechargeMultiplier(0.0);
	mp.game.player.setLockonRangeOverride(1.5);
	mp.game.controls.disableControlAction(1, 7, true); // SlowMo в машине

	// Disable automatic AFK camera that rotates around player
	mp.game.invoke('0x9DFE13ECDC1EC196', false);

	//thanks to kemperrr
	if (mp.game.invoke(getNative('IS_CUTSCENE_ACTIVE')))
		mp.game.invoke(getNative('STOP_CUTSCENE_IMMEDIATELY'));
	if (mp.game.invoke(getNative('GET_RANDOM_EVENT_FLAG')))
		mp.game.invoke(getNative('SET_RANDOM_EVENT_FLAG'), false);
	if (mp.game.invoke(getNative('GET_MISSION_FLAG')))
		mp.game.invoke(getNative('SET_MISSION_FLAG'), false);

	if (pocketEnabled)
		mp.game.controls.disableControlAction(2, 0, true);

	if (isNotAttack ())
	{
		mp.game.controls.disableControlAction(2, 24, true);
		mp.game.controls.disableControlAction(2, 69, true);
		mp.game.controls.disableControlAction(2, 70, true);
		mp.game.controls.disableControlAction(2, 92, true);
		mp.game.controls.disableControlAction(2, 114, true);
		mp.game.controls.disableControlAction(2, 121, true);
		mp.game.controls.disableControlAction(2, 140, true);
		mp.game.controls.disableControlAction(2, 141, true);
		mp.game.controls.disableControlAction(2, 142, true);
		mp.game.controls.disableControlAction(2, 257, true);
		mp.game.controls.disableControlAction(2, 263, true);
		mp.game.controls.disableControlAction(2, 264, true);
		mp.game.controls.disableControlAction(2, 331, true);
		mp.game.player.disableFiring(true);
	}
	if (global.localplayer.isInAnyVehicle(false) && global.localplayer.vehicle)
	{
		let mvs = global.localplayer.vehicle;
		if(mvs.getPedInSeat(-1) == global.localplayer.handle)
		{
			let mvsclass = mvs.getClass();
			mvs.setTyresCanBurst(true);
			if(engtm != 1) mvs.setEngineTorqueMultiplier(engtm);
			if(engpm == 0)
			{
				if (new Date().getTime() - lastTyreUpdate >= 1000)
				{
					lastTyreUpdate = new Date().getTime();
					if(mvsclass != 8 && mvsclass != 13 && (mvs.isTyreBurst(4, true) || mvs.isTyreBurst(5, true))) mvs.setEnginePowerMultiplier(-90);
					else
					{
						if(global.isInCity) mvs.setEnginePowerMultiplier(-40);
						else if(global.boosted) mvs.setEnginePowerMultiplier(20);
						else mvs.setEnginePowerMultiplier(0);
					}
				}
			} else mvs.setEnginePowerMultiplier(engpm);
			if(mvs.isInAir() && global.localplayer.isInAnyPlane()) mp.game.controls.disableControlAction(0, global.Inputs.VEH_FLY_THROTTLE_DOWN, true);
		}
	} else if (global.cuffed && !global.localplayer.vehicle && new Date().getTime() - lastCuffUpdate >= 3000) {
		CustomEvent.callServer("cuffUpdate");
		lastCuffUpdate = new Date().getTime();
	}

	if (global.afkStatus) {
		mp.game.graphics.drawText(global.Loc('AFK::STATUS'), [0.5, 0.9], {
			font: 4,
			color: [255, 255, 255, 255],
			scale: [0.4, 0.4],
			centre: true,
		});
	}
});


//*************************************************************** */

const activeResolution = mp.game.graphics.getScreenActiveResolution(1, 1);

const getEntityPointToPoint = (flags) => {
	const getBoneCoords = mp.players.local.getBoneCoords(12844, 0.5, 0, 0);

	const screen2dToWorld3d = mp.game.graphics.screen2dToWorld3d([
		activeResolution.x / 2,
		activeResolution.y / 2,
		2 | 4 | 8
	]);

	if (!screen2dToWorld3d)
		return null;

	getBoneCoords.z -= 0.3;

	const testPointToPoint = mp.raycasting.testPointToPoint(getBoneCoords, screen2dToWorld3d, mp.players.local, flags);

	if (testPointToPoint) {			
		if (testPointToPoint.entity.type === void(0))
			return null;
			
		return testPointToPoint.entity;
	}
	return null;
}

const getLookingAtEntity = () => {
	try {
		const testPointToPoint = getEntityPointToPoint (global.RAYCASTING_FLAGS.vehicles | global.RAYCASTING_FLAGS.players | global.RAYCASTING_FLAGS.players2 | global.RAYCASTING_FLAGS.objects);

		if (testPointToPoint) {			
			if (testPointToPoint.type !== "player" && testPointToPoint.type !== "vehicle")
				return null;

			const ePosition = testPointToPoint.position;
			const pPosition = localplayer.position;
	
			if (mp.game.gameplay.getDistanceBetweenCoords(ePosition.x, ePosition.y, ePosition.z, pPosition.x, pPosition.y, pPosition.z, true) > 6.0)
				return null;
	
			return testPointToPoint;
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/render", "getLookingAtEntity", `${e}`);
	}
	
	return null;
}

global.clearScript = (entity) => {
	if (typeof(entity) === 'number' && entity !== 0/* && mp.game.entity.isAnObject(entity)*/)
		mp.game.shapetest.releaseScriptGuidFromEntity(entity);
}

const getNearestLookingObject = () => {
	try {
		let getBoneCoords = localplayer.getBoneCoords(12844, 0.5, 0, 0);

		const screen2dToWorld3d = mp.game.graphics.screen2dToWorld3d([
			activeResolution.x / 2,
			activeResolution.y / 2,
			2 | 4 | 8
		]);

		if (!screen2dToWorld3d)
			return null;	
			
		getBoneCoords.z -= 0.3;
	
		const testPointToPoint = mp.raycasting.testPointToPoint(getBoneCoords, screen2dToWorld3d, global.localplayer, -1);
		if (!testPointToPoint)
			return null;

		const
			position = testPointToPoint.position,
			objects = [];

		//global.clearScript (testPointToPoint.entity);

		mp.objects.forEachInStreamRange(object => {
			const getCoords = object.getCoords(true),
				objectDist = global.vdist2(position, getCoords), 
				playerDist = global.vdist2(global.localplayer.position, getCoords);
			if (objectDist <= 2.2 && playerDist <= 3.0) {
				objects.push({
					'distance': objectDist,
					'entity': object
				});
			}
		});
		const object = objects.sort((object1, object2) => object1.distance - object2.distance)[0];
		
		return object ? object.entity : null;
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/render", "getNearestLookingObject", `${e}`);
	}
}


CustomEvent.register(global.renderName ["500ms"], () => {
	if (!global.loggedin) return;
	GetLooking ();
});

CustomEvent.register(global.renderName ["2.5ms"], () => {
	if (!global.loggedin) return;
	GetLooking (true);
});

let antiFloodLooking = 0; 

const GetLooking = (isObj = false, isBtn = false) => {
	try {
		if (!global.loggedin) 
			return null;
		else if (antiFloodLooking > new Date().getTime())
			return global.entity;

		/*if (!isBtn && global.entity !== null && global.entity.doesExist()) {

			const ePosition = global.entity.position;
			const pPosition = localplayer.position;
	
			//if (mp.game.gameplay.getDistanceBetweenCoords(ePosition.x, ePosition.y, ePosition.z, pPosition.x, pPosition.y, pPosition.z, true) <= 3.0) return global.entity;
		}
		*/


		antiFloodLooking = new Date().getTime() + 250;

		if (!global.localplayer.vehicle) {
			let getEntity = null;

			if (!isObj)
				getEntity = getLookingAtEntity();
			
			if ((getEntity || ((isObj || isBtn) && (getEntity = getNearestLookingObject()))) && getEntity && getEntity.type && [
				"vehicle",
				"object",
				"player"
			].includes(getEntity.type)) {
				if (getEntity === global.entity) 
					return getEntity;
				if ("player" === getEntity.type && !global.localplayer.hasClearLosTo(getEntity.handle, 17)) {
					global.entity = null;
					return null;
				}
				if ("vehicle" === getEntity.type && getEntity.getVariable("isDrone")) {
					global.entity = null;
					return null;
				}
				if ("player" === getEntity.type && (getEntity['INVISIBLE'] || global.GetGender (getEntity) === -1)) {
					global.entity = null;
					return null;
				}

				global.entity = getEntity;
				
				return getEntity;
			}
		}/* else {
			mp.players.forEachInStreamRange(player => {
				if(player !== global.localplayer && global.localplayer.vehicle == ) 
			});
		}*/
		global.entity = null;
	}
	catch (e) 
	{
		if(new Date().getTime() - global.trycatchtime["player/render1"] < 60000) return;
		global.trycatchtime["player/render1"] = new Date().getTime();
		CustomEvent.callServer("client_trycatch", "player/render", "time.5s", `${e}`);
	}
	return null;
};


const colorsData = [
	[255, 255, 255]
];

let markerToPlayer = null;
let markerRotation = 360;

let focusObject = null;

CustomEvent.register("client.check", () => {
mp.gui.chat.push("open");
});


// if (now - lastUpdate >= 5000) { // обновляем каждые 500 миллисекунд
// 	lastUpdate = now;
// 	mp.gui.emitBrowser("carInterfaceUI.opened = true");
// 	mp.gui.emitBrowser(`carInterfaceUI.openInterface()`);
// }

CustomEvent.register("client.test.2", () => {
    mp.gui.emitBrowser(`carInterfaceUI.openInterface()`);
});


CustomEvent.register("render", () => {
    if (!global.loggedin || !global.showhud) return;

    if (markerToPlayer) {
        markerToPlayer.destroy();
        markerToPlayer = null;
    }

    // Проверка: если entity не существует или вне зоны видимости, сбрасываем отображение интерфейса
    if (global.entity && (!global.entity.doesExist() || global.entity['INVISIBLE'] || mp.game.gameplay.getDistanceBetweenCoords(global.entity.position.x, global.entity.position.y, global.entity.position.z, localplayer.position.x, localplayer.position.y, localplayer.position.z, true) > 6.0)) {
        GetLooking();
        mp.gui.emitBrowser("hideCarInterface()");
        return;
    }
    
    // Дополнительная проверка на удаленные транспортные средства
    if (global.entity && global.entity.type === "vehicle" && (!mp.vehicles.exists(global.entity) || global.entity.handle === 0)) {
        global.entity = null;
        mp.gui.emitBrowser("hideCarInterface()");
        return;
    }

    if (global.circleOpen) return;

    if (global.entity) {
        const type = global.entity.type;
        const position = global.entity.position;

        if (type === "player") {
            if (global.localplayer.isInAnyVehicle(false)) {
                mp.game.graphics.drawText(global.Keys[global.userBinder[32].keyCode], [position.x, position.y, position.z], {
                    font: 0,
                    color: [255, 255, 255, 185],
                    scale: [0.4, 0.4],
                    outline: true
                });
            } else {
                const fractionID = 0;
                if (--markerRotation < 0) markerRotation = 380;

                markerToPlayer = mp.markers.new(27, new mp.Vector3(position.x, position.y, position.z - 0.975), 1, {
                    'rotation': new mp.Vector3(0, 0, markerRotation),
                    'color': [
                        colorsData[fractionID][0],
                        colorsData[fractionID][1],
                        colorsData[fractionID][2],
                        185
                    ],
                    'visible': true,
                    'dimension': global.localplayer.dimension
                });

                let text = `${global.Keys[global.userBinder[31].keyCode]}`;

				const avaliablePairedPlayers = entity.getVariable("e-dev.anim-pairs");
				if (avaliablePairedPlayers && avaliablePairedPlayers > 0) {
					text = `(${global.Keys[global.userBinder[31].keyCode]}) - Взаимодействие \n(Е) - Парная анимация`;
				}

				mp.game.graphics.drawText(text, [position.x, position.y, position.z], {
					font: 0,
					color: [255, 255, 255, 185],
					scale: [0.3, 0.3],
					outline: true
				});
            }
        } 
        /*
		// Проверка наведения на машину
		else if (type === "vehicle" && global.entity !== localplayer.vehicle) {
			// if (global.menuCheck() || global.isDemorgan == true || global.attachedtotrunk || global.isDeath == true || (global.inAirsoftLobby !== undefined && global.inAirsoftLobby >= 0) || new Date().getTime() - global.lastCheck < 1000) 
			// {
			// 	mp.gui.emitBrowser("hideCarInterface()");
			// }
			if (global.menuCheck() || global.isDemorgan == true || global.attachedtotrunk || global.isDeath == true || (global.inAirsoftLobby !== undefined && global.inAirsoftLobby >= 0) || new Date().getTime() - global.lastCheck < 1000)
			{
				mp.gui.emitBrowser("hideCarInterface()");
				return
		    }

			const playerPos = mp.players.local.position;
			const vehiclePos = global.entity.position;
		
			const dist = mp.game.system.vdist(
				playerPos.x, playerPos.y, playerPos.z,
				vehiclePos.x, vehiclePos.y, vehiclePos.z
			);
		
			const maxDistance = 20.0;
			if (dist < maxDistance) {

				// Получаем состояние автомобиля с помощью getVehicleIndicatorsInfo
				global.getVehicleIndicatorsInfo(global.entity);
		
				// Получаем состояние замка автомобиля
				const lockState = global.entity.getVariable('vLock');
		
				// Получаем состояние двигателя автомобиля
				const engineState = global.entity.getVariable('vEngine');
		
				// Получаем состояние индикаторов
				const indicatorsState = global.entity.getVariable('vIL');
				let rightIndicator = 0, leftIndicator = 0;
				if (indicatorsState) {
					const indicators = indicatorsState.split("|").map(Number);
					rightIndicator = indicators[0];
					leftIndicator = indicators[1];
				}
		
				// Получаем Engine HP автомобиля (правильное значение для HP дисплея)
				const vehicleEngineHP = global.entity.getEngineHealth();
				const vehicleHPPercent = Math.floor((vehicleEngineHP / 1000) * 100); // Нормализуем Engine HP от 0-1000 до 0-100%
				const screenPos = mp.game.graphics.world3dToScreen2d(vehiclePos.x, vehiclePos.y, vehiclePos.z);
				if (screenPos) {
					const scale = Math.max(0.3, 1.0 - (dist / maxDistance));
		
					const petrol = global.entity.getVariable("PETROL") || 0; // Получаем уровень топлива для автомобиля, на который смотрим
					mp.gui.emitBrowser(`
					startCarInterface(${scale}, ${screenPos.x * 100}, ${screenPos.y * 100}, 0, 0, 0, ${!lockState}, ${vehicleHPPercent}, ${petrol}, ${engineState});
				`);
					
				}
			} else {
				// Скрываем интерфейс, если не наведено на машину
				 mp.gui.emitBrowser("hideCarInterface()");
				//carInterfaceUI.closeInterface(); // Hide the interface
			}
		} */
		
        else if (type === "object") {
            if (global.entity !== focusObject) {
                global.GetItemData(global.entity);
                focusObject = global.entity;
            } else {
                mp.gui.emit(`window.hudItem.dropFocus()`);
            }

            if (global.entity['dropData'] && (global.entity['dropData'].pId !== undefined || global.entity['dropData'].fId !== undefined)) {
                let textKey = global.Keys[global.userBinder[31].keyCode];

                if (global.isAdmin && global.entity['dropData'].pId !== undefined) {
                    const player = mp.players.atRemoteId(global.entity['dropData'].pId);
                    if (player) {
                        textKey += `\n(( ${player.name} ))`
                    }
                }

                mp.game.graphics.drawText(textKey, [position.x, position.y, position.z], {
                    font: 0,
                    color: [255, 255, 255, 185],
                    scale: [0.4, 0.4],
                    outline: true
                });
            } else {
                mp.game.graphics.drawText(global.Keys[global.userBinder[32].keyCode], [position.x, position.y, position.z], {
                    font: 0,
                    color: [255, 255, 255, 185],
                    scale: [0.4, 0.4],
                    outline: true
                });
            }
        }
    } else {
        // Скрываем интерфейс, если наведение отсутствует
        mp.gui.emitBrowser("hideCarInterface()");
    }
});






//
/*
gm.interaction = new class {
	constructor() {
		this.interactionDistance = 2.5;

		CustomEvent.register("ready", () => {
			//mp.game.graphics.hasStreamedTextureDictLoaded("commonmenu") || mp.game.graphics.requestStreamedTextureDict("commonmenu", !0);
			this.load();
		});

		CustomEvent.register("render", () => {
			if (global.cameraManager.gameplayCam()) {
				if (this.entityWorldPosition) {
					const position = mp.game.graphics.world3dToScreen2d(this.entityWorldPosition);
					if (position) {
						const ratio = mp.game.graphics.getScreenAspectRatio(true);
						mp.game.graphics.drawSprite("commonmenu", "common_medal", position.x, position.y, 0.01, 0.01 * ratio, 0, 256, 256, 256, 128);
					}
				} else if (mp.players.local.vehicle && mp.game.controls.isControlJustPressed(0, 86))
					this.processHornAction();
			}
		});

	}
	load() {
		gm.timers.setInterval(() => {
			delete this.entityWorldPosition;
			delete this.entity;
			if (!global.cameraManager.gameplayCam()) return;
			if (!this.isAvailable()) return;
			const e = this.getRaycastData(),
				r = this.getEntityFromRaycastData(e);
			r && this.isInteractionEntity(r) && this.isEntityInInteractionDistance(r) && ((this.entity = r), this.updateEntityWorldPosition());
		}, 200);
	}
	getRaycastData() {
		const getDirection = gm.player.camera.gameplayCamera.getDirection();
		const getBoneCoords = mp.players.local.vehicle ?
			mp.players.local.getBoneCoords(31086, 0.2, 0, 0) :
			mp.players.local.getBoneCoords(11816, -0.2, 0, 0);

		const a = getDirection.multiply(this.interactionDistance).add(getBoneCoords);
		return mp.raycasting.testPointToPoint(getBoneCoords, a, mp.players.local, RAYCASTING_FLAGS.vehicles | RAYCASTING_FLAGS.players);
	}
	getEntityFromRaycastData(e) {
		if (!e) return null;
		let r = null;
		if ("number" == typeof e.entity) {
			const a = gm.player.peds.get({ handle: e.entity });
			a && a.props && a.props.interaction && (r = this.getPedEntity(a.props));
		} else t.y.IS_ENTITY_VISIBLE(e.entity.handle) && (r = e.entity);
		return r;
	}
	isInteractionEntity(e) {
		return ["vehicle", "player", "ped"].includes(e.type);
	}
	updateEntityWorldPosition() {
		const e = new mp.Vector3(0, 0, 1);
		if ("vehicle" === this.entity.type) {
			const r = mp.game.gameplay.getModelDimensions(this.entity.model);
			e.z = r.max.z;
		}
		this.entityWorldPosition = utils.makeVector3(this.entity.position).add(e);
	}
	isAvailable() {
		return (
			!mp.players.local.isFaint &&
			!gm.player.actions.isPlayerInvisible(mp.players.local) &&
			!!gm.player.actions.isVisible(mp.players.local) &&
			!gm.vehicleShove.isShovedInTrunk() &&
			!(!gm.competitions || gm.competitions.isOnCompetition()) &&
			!gm.inventories.isInteractionDisabled()
		);
	}
	isEntityInInteractionDistance(e) {
		const r = 2 * this.interactionDistance,
			a = 3 * this.interactionDistance;
		let t = r;
		if (mp.vehicles.exists(e)) {
			const o = mp.game.gameplay.getModelDimensions(e.model),
				i = Math.abs(o.min.y) + o.max.y;
			(t = r), i > t && (t = i), t > a && (t = a);
		}
		return utils.isPositionsInRadius(e.position, mp.players.local.position, t);
	}
	processHornAction() {
		gm.player.peds
			.filter((e) => !1 !== gm.player.peds.getProps({ index: e.index }).hornInteraction)
			.some((e) => {
				const r = gm.player.peds.getProps({ index: e.index });
				return !!utils.isPositionsInRadius(mp.players.local.position, r.position, r.hornInteraction) && ((this.entity = this.getPedEntity(r)), !0);
			});
	}
	getPedEntity(e) {
		return { ...e, type: "ped", isPed: !0 };
	}
}



*/

// Event-Handler für das Verstecken des Car-Interface bei Fahrzeug-Löschung
CustomEvent.register('entityStreamOut', (entity) => {
    try {
        if (entity && entity.type === "vehicle" && global.entity && global.entity.handle === entity.handle) {
            global.entity = null;
            mp.gui.emitBrowser("hideCarInterface()");
        }
    } catch (e) {
        CustomEvent.callServer("client_trycatch", "player/render", "entityStreamOut", `${e}`);
    }
});

// Zusätzlicher Event-Handler für Fahrzeug-Zerstörung
mp.events.add('entityDestroyed', (entity) => {
    try {
        if (entity && entity.type === "vehicle" && global.entity && global.entity.handle === entity.handle) {
            global.entity = null;
            mp.gui.emitBrowser("hideCarInterface()");
        }
    } catch (e) {
        CustomEvent.callServer("client_trycatch", "player/render", "entityDestroyed", `${e}`);
    }
});

// Event-Handler für das Verstecken des Interface beim Betreten eines Fahrzeugs
mp.events.add('playerEnterVehicle', () => {
    try {
        mp.gui.emitBrowser("hideCarInterface()");
    } catch (e) {
        CustomEvent.callServer("client_trycatch", "player/render", "playerEnterVehicle", `${e}`);
    }
});


















