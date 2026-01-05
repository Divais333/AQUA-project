import CustomEvent from "../utils/customEvents/eventsHandler";

//Рация
let MaxRange = 12.0;
let isRadio = false;
let isVoice = false;

const listernType = {
	None: 0,
	Talk: 1,
	Phone: 2,
	Radio: 3,
}

global.binderFunctions.enableRadioVoice = () => {
	try
	{
		if (
			global.chatActive || 
			global.localplayer['vmuted'] ||
			!global.loggedin || 
			isVoice || 
			global.reportactive ||
			global.startedMafiaGame && global.mafiaGameProcess == 1 ||
			global.startedMafiaGame && global.mafiaGameProcess == 3 ||
			global.isDeaf ||
			global.menuCheck() && !global.walkieTalkieMenu && !global.mafiaMenuActive
		) return;	
		//else if (!global.organizationId && !global.fractionId)
		//	return;	
		CustomEvent.callServer("addRadio");
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "global.binderFunctions.enableVoice", `${e}`);
	}
}

let PlayerIdsToListernRadio = [];
CustomEvent.register('StartRadio', (json) => {
	try
	{
		isRadio = true;
		mp.voiceChat.muted = false;
		CustomEvent.call("PlayAnimToKey", global.localplayer, true, "radio");
		mp.gui.emmit(`window.hudStore.radio (1)`);
		CustomEvent.call("sounds.playInterface", "radio/on", 0.02, false);
		global.localplayer.playFacialAnim("mic_chatter", "mp_facial");
		PlayerIdsToListernRadio = JSON.parse (json);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "AddRadio", `${e}`);
	}
});


global.binderFunctions.disableRadioVoice = () => {
	try
	{
		if (
			!global.loggedin || 
			mp.voiceChat.muted ||
			!isRadio) return;		
		isRadio = false;	 
		CustomEvent.callServer("disableRadio");
		//CustomEvent.call("PlayAnimToKey", global.localplayer, false, "radio");
		mp.voiceChat.muted = true;
		mp.gui.emmit(`window.hudStore.radio (0)`);
		CustomEvent.call("sounds.playInterface", "radio/off", 0.02, false);
		global.localplayer.playFacialAnim("mood_normal_1", "facials@gen_male@variations@normal");
		//'
		let player;
		PlayerIdsToListernRadio.forEach((playerId) => {
			player = mp.players.atRemoteId(playerId);
			if (player)
				g_voiceMgr.remove(player, false);
		});
		PlayerIdsToListernRadio = []
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "global.binderFunctions.disableVoice", `${e}`);
	}
}

CustomEvent.register('AddRadio', (playerId) => {
	try
	{
		if (global.MaxVolumeRadio > 0) {
			let name = "";
			const player = mp.players.atRemoteId(playerId);
			if (player) {
				if (global.pplMuted [player.name] || global.pplMutedMe [player.name]) return false;
				else if (player.isListening == listernType.Phone) return false;
				else if (global.isDeaf && !player['ALVL']) return false;
				else if (global.FirstLVLMute && player['DMGDisable']) return false;

				g_voiceMgr.remove(player, false);

				player.isListening = listernType.Radio;
				player.voice3d = false;
				player.voiceVolume = global.getSoundRadioVolume(100);
				//CustomEvent.call("PlayAnimToKey", player, true, "radio");
				name = global.getName(player);
				mp.gui.emmit(`window.voice.add('${name}', ${playerId})`);
				mp.gui.emmit(`window.events.callEvent('cef.walkietalkie.addPlayerInfo', '${name}', ${playerId})`);
				mp.game.audio.playSoundFrontend(-1, "Start_Squelch", "CB_RADIO_SFX", true);
			}
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "AddRadio", `${e}`);
	}
});

CustomEvent.register('RemoveRadio', (playerId) => {
	try
	{
		mp.gui.emmit(`window.voice.dell(${playerId})`);
		mp.gui.emmit(`window.events.callEvent('cef.walkietalkie.removePlayerInfo', ${playerId})`);
		const player = mp.players.atRemoteId(playerId);
		if (player) {
			CustomEvent.call("PlayAnimToKey", player, false, "radio");
			player.isListening = listernType.None;
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "AddRadio", `${e}`);
	}
});

CustomEvent.register('LeaveRadio', () => {
	mp.players.forEach((player) => {
		if (player && player.isListening == listernType.Radio)  {
				
			mp.gui.emmit(`window.voice.dell(${player.remoteId})`);
			mp.gui.emmit(`window.events.callEvent("cef.walkietalkie.removePlayerInfo", ${player.remoteId})`);
			CustomEvent.callServer("remove_voice_listener", player);
		}
	});

});

CustomEvent.register('UpdateVoiceRadio', () => {
	mp.players.forEach((player) => {
		if (player && player.isListening == listernType.Radio)  {
			player.voiceVolume = global.getSoundRadioVolume (100);
		}
	});
});

global.getSoundRadioVolume = (volume) => {
	return parseFloat(MaxVolumeRadio * 0.01 * (volume * 0.01));
}

//////////////////////////////////////////////////////////////////////////

CustomEvent.register('openWalkieTalkieMenu', async (isGovFactionPlayer, walkieTalkieFrequency) => {
	try
	{		
		if (!global.loggedin || global.chatActive || global.editing || global.isDemorgan || global.menuCheck() || global.localplayer.getVariable("InDeath")) return;
		if (!global.walkieTalkieMenu) {			
			mp.gui.emmit(`window.hudStore.isWalkietalkie (true)`);
			mp.gui.emmit(`window.events.callEvent("cef.walkietalkie.updateMainInfo", '${global.Keys[global.userBinder[50].keyCode]}', ${isGovFactionPlayer}, ${walkieTalkieFrequency})`);			
			global.menuOpen(true);
			gm.discord(translateText("Настраивает рацию"));
			global.walkieTalkieMenu = true;
		}
	}
	catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/voice", "openWalkieTalkieMenu", `${e}`);
    }
});

CustomEvent.register('closeWalkieTalkieMenu', () => {
	try
	{
		if (global.walkieTalkieMenu === true) {
			mp.gui.emmit(`window.hudStore.isWalkietalkie (false)`);
			global.menuClose();
			global.walkieTalkieMenu = false;
		}
	}
	catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/voice", "closeWalkieTalkieMenu", `${e}`);
    }
});

CustomEvent.register('UpdateWalkieTalkieVolume_client', (value) => {
	try
	{
		global.MaxVolumeRadio = value;
		CustomEvent.call('UpdateVoiceRadio');
	}
	catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/voice", "UpdateWalkieTalkieVolume_client", `${e}`);
    }
});

CustomEvent.register('UpdateWalkieTalkieFrequency_client', (value) => {
	try
	{
		CustomEvent.callServer('UpdateWalkieTalkieFrequency', value)
	}
	catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/voice", "UpdateWalkieTalkieFrequency_client", `${e}`);
    }
});

CustomEvent.register('PressedDangerButton_client', () => {
	try
	{
		if (global.fractionId == 7 || global.fractionId == 9 || global.fractionId == 18) {
			CustomEvent.callServer('PressedDangerButton');
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "PressedDangerButton_client", `${e}`);
	}
});

CustomEvent.register('StartDangerButtonSound_client', (_url) => {
	try
	{
		if (global.MaxVolumeRadio > 0) {
			CustomEvent.call('sounds.playInterface', _url, global.getSoundRadioVolume (80));
		}
	}
	catch (e)
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "StartDangerButtonSound_client", `${e}`);
	}
});

let eventsRefresh = new Date().getTime();
global.binderFunctions.takeWalkieTalkie = () => {
    try
    {
		if (!global.loggedin || global.chatActive || global.editing || global.menuCheck()) return;
		if (!global.walkieTalkieMenu) {
			if (new Date().getTime() - eventsRefresh < 1000) {
                CustomEvent.call('notify', 4, 9, translateText("Слишком быстро."), 1500);
                return;
            }
        
            eventsRefresh = new Date().getTime();

			CustomEvent.callServer("TakeWalkieTalkie_server");
		} else {
			CustomEvent.call('closeWalkieTalkieMenu');
		}
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/voice", "global.binderFunctions.takeWalkieTalkie", `${e}`);
    }
}

//////////////////////////////////////////////////////////////////////////

global.binderFunctions.enableVoice = () => {
	try
	{
		if (
			global.phoneMute ||
			global.chatActive || 
			global.localplayer['vmuted'] ||
			!global.loggedin || 
			isRadio || 
			global.reportactive ||
			global.startedMafiaGame && global.mafiaGameProcess == 1 ||
			global.startedMafiaGame && global.mafiaGameProcess == 3 ||
			global.isDeaf
		) return;
		if (mp.voiceChat.muted) {
			isVoice = true;
			mp.voiceChat.muted = false;
			mp.gui.emmit(`window.hudStore.microphone (1)`);
			global.localplayer.playFacialAnim("mic_chatter", "mp_facial");
		} else
			global.binderFunctions.disableVoice (false);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "global.binderFunctions.enableVoice", `${e}`);
	}
}

global.binderFunctions.disableVoice = (isBtn = true) => {
	try
	{
		if (
			!global.loggedin || 
			mp.voiceChat.muted
		) return;
		isVoice = false;
		mp.voiceChat.muted = true;
		mp.gui.emmit(`window.hudStore.microphone (0)`);
		global.localplayer.playFacialAnim("mood_normal_1", "facials@gen_male@variations@normal");
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "global.binderFunctions.disableVoice", `${e}`);
	}
}

let voiceReloadTime = 0;
global.binderFunctions.voiceReload = () => {
	try
	{
		if (voiceReloadTime >= new Date().getTime()) return;
		voiceReloadTime = new Date().getTime() + 2000;
		mp.gui.chat.push(translateText("Вы успешно перезагрузили голосовой чат для себя."));
		mp.voiceChat.cleanupAndReload(true, true, true);
		global.pplMuted = [];
		CustomEvent.callServer("unmuteAll");
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "global.binderFunctions.voiceReload", `${e}`);
	}
}

CustomEvent.register('v_reload', () => {
	try
	{
		mp.voiceChat.cleanupAndReload(true, true, true);
		global.pplMuted = [];
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "v_reload", `${e}`);
	}
});

let localPos = global.localplayer.position;
let playerPos = global.localplayer.position;

let PhoneTalkPlayer = null; 

mp.events.addDataHandler("PhoneTalk", (entity, value, oldValue) => {
	try
	{
		if (entity && mp.players.exists(entity) && entity.type === 'player' && entity === global.localplayer) {
			if (value) {
				CustomEvent.call("client.phone.callAccept");//Подтверждамем звонок

				let player = mp.players.atRemoteId(value - 1);
				if (player) {
					PhoneTalkPlayer = player; 

					g_voiceMgr.remove(player, false);

					player.isListening = listernType.Phone;

					player.voice3d = false;
					player.voiceVolume = global.getSoundVolume (100);
				}
			} else {
				if (PhoneTalkPlayer && mp.players.exists (PhoneTalkPlayer)) {
					CustomEvent.callServer("remove_voice_listener", PhoneTalkPlayer);
					PhoneTalkPlayer.isListening = listernType.None;
				}
				PhoneTalkPlayer = null;
			}
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "PhoneTalk", `${e}`);
	}
});

CustomEvent.register('playerStartTalking', (player) => {
	try
	{		
		if (player && mp.players.exists(player) && player.type === 'player') {
			/*if (player.isListening = listernType.Phone) {
				player.voiceVolume = global.getSoundVolume (100);
			} else if (player.isListening = listernType.Radio) {	
				player.voiceVolume = global.getSoundRadioVolume (100);
			} else  {
				if (player.isListening = listernType.None) player.voiceVolume = 0.0; 
				else player.voice3d = true;
			}*/
			player.playFacialAnim("mic_chatter", "mp_facial");
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "playerStartTalking", `${e}`);
	}
});

CustomEvent.register('playerStopTalking', (player) => {
	try
	{
		if (player && mp.players.exists(player) && player.type === 'player') 
			player.playFacialAnim("mood_normal_1", "facials@gen_male@variations@normal");
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "playerStopTalking", `${e}`);
	}
});

CustomEvent.register('clientSyncHandle', (status) => {
	try
	{
		if (!status) {
			mp.players.forEach((player) => {
				if (player && player.isListening == listernType.Talk)  {
					g_voiceMgr.remove(player, false);
					CustomEvent.callServer("remove_voice_listener_sync", player);
				}
			});
		} else {			
			mp.players.forEach((player) => {
				if (player && player.isListening == listernType.Talk)  {
					g_voiceMgr.remove(player, true);
				}
			});
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/voice", "clientSyncHandle", `${e}`);
	}
});

let g_voiceMgr = {
    listeners: [],

    add: function (player, notify) {
		try
		{
			if (this.listeners.indexOf(player) === -1) 
			{
				player.voiceVolume = 0.0;
				player.voice3d = true;
				player.isListening = listernType.Talk;

				if (notify && !PlayerIdsToListernRadio.includes(player.remoteId)) 
					CustomEvent.callServer("add_voice_listener", player);

				this.listeners.push(player);
			}
		}
		catch (e) 
		{
			CustomEvent.callServer("client_trycatch", "player/voice", "add", `${e}`);
		}
    },

    remove: function (player, removefrom) {
		try
		{
			let index = this.listeners.indexOf(player);
			if (index !== -1) 
			{
				this.listeners.splice(index, 1);
				player.voiceVolume = 0.0;
				player.isListening = listernType.None;

				if (removefrom && !PlayerIdsToListernRadio.includes(player.remoteId))
					CustomEvent.callServer("remove_voice_listener", player);
					
				return true;
			}
		}
		catch (e) 
		{
			CustomEvent.callServer("client_trycatch", "player/voice", "remove", `${e}`);
		}
		return false;
    }
};

CustomEvent.register("playerQuit", (player) => {
    if (player.isListening) 
		g_voiceMgr.remove(player, false);
});

// Я разрешаю слушать себя пользователям

const IsVoiceToPlayer = (player) => {
	try 
	{
        if (!player) return false;
        else if (player.handle === 0) return false;
        else if (player === global.localplayer) return false;
        else if (player.isListening) return false;		
        else if (global.pplMuted [player.name] || global.pplMutedMe [player.name]) return false;
		// else if (player["InDeath"]) return false;
		else if (global.isDeaf && !player['ALVL']) return false;
		else if (!global.isAdmin && player['isDeaf']) return false;
		else if (global.FirstLVLMute && player['DMGDisable']) return false;
        else if (global.localplayer['VoiceZone'] && !player['ALVL'] && global.localplayer['VoiceZone'] !== player['VoiceZone']) return false;
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/voice", "IsVoiceToPlayer", `${e}`);
        return false;
    }
    return true;
}

const IsVoiceListenerToPlayer = (player) => {
	try {
        if (!player) return false;
		// else if (global.isDeath) return false;
        else if (player.handle === 0) return false;
        else if (!player.isListening) return false;
        else if (global.pplMuted [player.name] || global.pplMutedMe [player.name]) return false;
		// else if (player["InDeath"]) return false;
		else if (global.isDeaf && !player['ALVL']) return false;
		else if (!global.isAdmin && player['isDeaf']) return false;
		else if (global.FirstLVLMute && player['DMGDisable']) return false;
        else if (global.localplayer['VoiceZone'] && !player['ALVL'] && global.localplayer['VoiceZone'] !== player['VoiceZone']) return false;
	}
	catch (e) 
	{
        CustomEvent.callServer("client_trycatch", "player/voice", "IsVoiceListenerToPlayer", `${e}`);
        return false;
	}
    return true;
}

global.getSoundVolume = (volume) => {
	return parseFloat(MaxVoiceVolume * 0.01 * (volume * 0.01));
}

mp.events.addDataHandler("VoiceDist", (entity, value, oldValue) => {
	try
	{
		if (entity && mp.players.exists(entity) && entity.type === 'player') {
			entity.voiceDist = Number (value);
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "synchronization/state", "ALVL", `${e}`);
	}
});


const voiceUpdate = () => {
	try {

        localPos = global.localplayer.position;
		
		if (!global.isDeath) {
			mp.players.forEachInStreamRange(player => {
				if (IsVoiceToPlayer (player)) 
				{
					playerPos = player.position;
					const dist = mp.game.system.vdist(playerPos.x, playerPos.y, playerPos.z, localPos.x, localPos.y, localPos.z);

					if (global.localplayer.voiceDist && dist <= global.localplayer.voiceDist) 
						g_voiceMgr.add(player, true);
					else if (player.voiceDist && dist <= player.voiceDist) 
						g_voiceMgr.add(player, true);
					else if (dist <= MaxRange) 
						g_voiceMgr.add(player, true);
				}
			});
		}
        
		g_voiceMgr.listeners.forEach((player) => {
			if (IsVoiceListenerToPlayer (player)) 
			{
				playerPos = player.position;
				const dist = mp.game.system.vdist(playerPos.x, playerPos.y, playerPos.z, localPos.x, localPos.y, localPos.z);
				
				if (global.localplayer.voiceDist && dist <= global.localplayer.voiceDist) {
					
					if (dist <= MaxRange) 
						player.voiceVolume = global.getSoundVolume(100 * (1 - (dist / MaxRange)));
					else 
						player.voiceVolume = 0;
				}
				else if (player.voiceDist && dist <= player.voiceDist) 
					player.voiceVolume = global.getSoundVolume(100 * (1 - (dist / player.voiceDist)));
				else if (dist <= MaxRange) 
					player.voiceVolume = global.getSoundVolume(100 * (1 - (dist / MaxRange)));
				else 
					g_voiceMgr.remove(player, true);
			}
			else 
				g_voiceMgr.remove(player, true);
		});

	}
	catch (e) 
	{
		if(new Date().getTime() - global.trycatchtime["player/voice"] < 60000) return;
		global.trycatchtime["player/voice"] = new Date().getTime();
		CustomEvent.callServer("client_trycatch", "player/voice", "voiceUpdate", `${e}`);
	}
}

CustomEvent.register(global.renderName ["350ms"], voiceUpdate);


































//


global.voiceData = new class {
	constructor () {
		this.listeners = [];

		this.queueAddList = new Set();
		this.queueRemoveList = new Set();

		this.sendAddData = (gm.createTimeout)(() => {
			if (this.queueAddList.size) {
				CustomEvent.callServer("add_voice_listeners", JSON.stringify(Array.from(this.queueAddList)))
				this.queueAddList.clear();
			}
		}, 150);

		this.sendRemoveData = (gm.createTimeout)(() => {
			if (this.queueRemoveList.size) {
				CustomEvent.callServer("remove_voice_listeners", JSON.stringify(Array.from(this.queueRemoveList)));
				this.queueRemoveList.clear();
			};
		}, 150);
	}
	add (player) {
		if (!this.listeners.includes(player))
			this.listeners.push(player);

		player.voiceVolume = 0;
		player.voice3d = true;
		this.queueAddList.add(player.remoteId);
		this.queueRemoveList.delete(player.remoteId);
		this.sendAddData();
		player.isListening = true;
	}
	remove (player, _3260925) {
		const index = this.listeners.indexOf(player);
		if (-1 !== index)
			this.listeners.splice(index, 1);

		player.isListening = false;

		_3260925 && (this.queueRemoveList.add(player.remoteId), this.queueAddList.delete(player.remoteId), this.sendRemoveData());
	}

	IsVoiceToPlayer (player) {
		if (!player) return false;
		else if (player === global.localplayer) return false;
		else if (player.isListening) return false;
		else if (global.pplMuted [player.name] || global.pplMutedMe [player.name]) return false;
		//else if (player["InDeath"]) return false;
		else if (global.isDeaf && !player['ALVL']) return false;
		else if (!global.isAdmin && player['isDeaf']) return false;
		else if (global.FirstLVLMute && player['DMGDisable']) return false;
		else if (global.localplayer['VoiceZone'] && !player['ALVL'] && global.localplayer['VoiceZone'] !== player['VoiceZone']) return false;
		return true;
	}

	IsVoiceListenerToPlayer (player) {
		if (!player) return false;
		// else if (global.isDeath) return false;
		else if (!player.isListening) return false;
		else if (global.pplMuted [player.name] || global.pplMutedMe [player.name]) return false;
		//else if (player["InDeath"]) return false;
		else if (global.isDeaf && !player['ALVL']) return false;
		else if (!global.isAdmin && player['isDeaf']) return false;
		else if (global.FirstLVLMute && player['DMGDisable']) return false;
		else if (global.localplayer['VoiceZone'] && !player['ALVL'] && global.localplayer['VoiceZone'] !== player['VoiceZone']) return false;
		return true;
	}
}











