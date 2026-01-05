import CustomEvent from "../utils/customEvents/eventsHandler";
var vehicleswanted = [];

global.localplayer.setVisible(true, false);

CustomEvent.register("payday", (exp, level, cash) => {
	CustomEvent.call('client.charStore.EXP', exp);
	CustomEvent.call('client.charStore.LVL', level);
	mp.gui.emmit(`window.updateLevel()`);
	if (cash > 0 && !global.menuCheck())
		mp.gui.emmit(`window.PayDay(${cash})`);
	/*if (wasexp === 999999) {
		wasexp = 0;
		nextexp = 0;
	}
    if(!mp.game.graphics.hasHudScaleformLoaded(19)) 
	{
		mp.game.graphics.requestHudScaleform(19);
		while (!mp.game.graphics.hasHudScaleformLoaded(19)) mp.game.wait(0);
	}
	mp.game.graphics.pushScaleformMovieFunctionFromHudComponent(19, "SET_COLOUR");
	mp.game.graphics.pushScaleformMovieFunctionParameterInt(116);
	mp.game.graphics.pushScaleformMovieFunctionParameterInt(123);
	mp.game.graphics.popScaleformMovieFunctionVoid();
	mp.game.graphics.pushScaleformMovieFunctionFromHudComponent(19, "SET_RANK_SCORES");
	mp.game.graphics.pushScaleformMovieFunctionParameterInt(0); 
	mp.game.graphics.pushScaleformMovieFunctionParameterInt(reqexp);
	mp.game.graphics.pushScaleformMovieFunctionParameterInt(wasexp);
	mp.game.graphics.pushScaleformMovieFunctionParameterInt(nextexp);
	mp.game.graphics.pushScaleformMovieFunctionParameterInt(level);
	mp.game.graphics.popScaleformMovieFunctionVoid();
	mp.game.graphics.pushScaleformMovieFunctionFromHudComponent(19, "OVERRIDE_ANIMATION_SPEED");
	mp.game.graphics.pushScaleformMovieFunctionParameterInt(5000);
	mp.game.graphics.popScaleformMovieFunctionVoid();
	mp.game.audio.playSoundFrontend(-1, "RANK_UP", "HUD_AWARDS", true);*/
});

CustomEvent.register("pedStreamIn", (entity) => {
	//entity.taskLookAt(global.localplayer.handle, -1, 2048, 3);

	if (entity.PedId == 1 && entity.getModel() == mp.game.joaat("s_f_y_ranger_01")) { // Ketrin Kellerman
		entity.taskPlayAnim("anim@mp_player_intuppersalute", "idle_a", 8.0, 1.0, -1, 49, 0.0, false, false, false);
	}
});

CustomEvent.register('setVehiclesWanted', function (numbers) {
	vehicleswanted[numbers] = true;
});

CustomEvent.register('clearVehicleWanted', function (numbers) {
	if (vehicleswanted[numbers] !== undefined) delete vehicleswanted[numbers];
});

const PlayerHash = mp.game.joaat("PLAYER");
const NonFriendlyHash = mp.game.joaat("FRIENDLY_PLAYER");
const FriendlyHash = mp.game.joaat("NON_FRIENDLY_PLAYER");

global.localplayer.setRelationshipGroupHash(PlayerHash);

mp.game.ped.addRelationshipGroup("FRIENDLY_PLAYER", 0);
mp.game.ped.addRelationshipGroup("NON_FRIENDLY_PLAYER", 0);

mp.game.ped.setRelationshipBetweenGroups(0, PlayerHash, FriendlyHash);

mp.game.ped.setRelationshipBetweenGroups(5, PlayerHash, NonFriendlyHash);
mp.game.ped.setRelationshipBetweenGroups(5, NonFriendlyHash, PlayerHash);

global.dmgdisabled = false;

CustomEvent.register('disabledmg', function (player, toggle) {
	try {
		if (player !== undefined && player != null) {
			if (global.localplayer == player) {
				global.dmgdisabled = toggle;
				if (toggle) {
					mp.players.forEachInStreamRange((entity) => {
						if (entity != global.localplayer) entity.setRelationshipGroupHash(FriendlyHash);
					});
				} else {
					mp.players.forEachInStreamRange((entity) => {
						if (entity != global.localplayer) entity.setRelationshipGroupHash(NonFriendlyHash);
					});
				}
			} else {
				if (toggle) {
					mp.players.forEachInStreamRange((entity) => {
						if (entity == player) entity.setRelationshipGroupHash(FriendlyHash);
					});
				} else {
					mp.players.forEachInStreamRange((entity) => {
						if (entity == player) entity.setRelationshipGroupHash(NonFriendlyHash);
					});
				}
			}
		}
	} catch (e) {
		CustomEvent.callServer("client_trycatch", "player/basicsync", "disabledmg", `${e}`);
	}
});

// global.playersBlips = {};

CustomEvent.register("playerStreamIn", (entity) => {
	if (entity['DMGDisable']) entity.setRelationshipGroupHash(FriendlyHash);
	else entity.setRelationshipGroupHash(NonFriendlyHash);

	if (entity['INVISIBLE']) {
		entity.setVisible(false, false);
		entity.setAlpha(0);
	} else if (entity["REDNAME"])
		entity.setAlpha(100);
	else
		entity.setAlpha(255);
});

const deletePlayerBlip = (player) => {
	if (player) {
		if (player.blipId) {
			mp.game.ui.removeBlip(player.blipId);
			delete player.blipId;
		}
	}
}

gm.createPlayerBlip = (player) => {
	if (player && mp.players.exists(player)) {
	  if (player['ALVL']){
		return;
	  }
  
	  let color = 0; // цвет для всех
  
	  //if (global.fractionId == player['fraction']) {
	  if ((global.fractionId !== 0 && global.fractionId === player['fraction']) || (global.organizationId !== 0 && global.organizationId === player['organization'])) {
		color = 2; // цвет для тиммейтов
	  }
  
	  if (player['InDeath']) {
		color = 70; // цвет для мертвых
	  }
  
	  if (player.blipId) {
		nativeInvoke("SET_BLIP_COLOUR", player.blipId, color);
	  } else {
		let playerBlip = nativeInvoke("ADD_BLIP_FOR_ENTITY", player.handle);
		nativeInvoke("SET_BLIP_COLOUR", playerBlip, color);
		nativeInvoke("SET_BLIP_CATEGORY", playerBlip, 7);
		nativeInvoke("_SET_BLIP_SHOW_HEADING_INDICATOR", playerBlip, true);
		player.blipId = playerBlip;
	  }
  
	}
  }

CustomEvent.register("playerStreamOut", (entity) => {
	deletePlayerBlip(entity);
});

CustomEvent.register("vehicleStreamIn", (entity) => {
	if ([7, 9].includes(global.fractionId)) {
		const myvehicle = global.localplayer.vehicle;
		if (myvehicle && myvehicle.getPedInSeat(-1) == global.localplayer.handle && myvehicle.getClass() == 18) {
			var vehnum = Natives.GET_VEHICLE_NUMBER_PLATE_TEXT(entity.handle).replace(/\s+/g, '');
			if (vehicleswanted[vehnum] !== undefined) {
				//TODO
				CustomEvent.call('notify', 3, 9, translateText("Транспортное средство с номерами ") + vehnum + translateText(" было замечено неподалёку!"), 3000);
			}
		}
	}
});