import CustomEvent from "../utils/customEvents/eventsHandler";

const setComponentsToPlayer = async (entity, data) => {
	try 
	{
		if (entity && mp.players.exists(entity) && entity.type === 'player' && entity.handle !== 0) {
			if (!data) data = entity.getVariable("weaponComponents");
			if (data && data != "undefined" && data != "null" && data.split("|")) {
				let [weaponHash, indexData] = data.split("|");
				weaponHash = parseInt(weaponHash);
				entity.__weaponHash = weaponHash;
		
				indexData = (indexData && indexData.length > 0) ? JSON.parse(indexData) : [];

				while (entity.weapon != weaponHash) {
					await global.wait(1);
				}

				if (entity != global.localplayer) {
					mp.game.invoke("0xF25DF915FA38C5F3", entity.handle, true);
					mp.game.invoke("0xBF0FD6E56C964FCB", entity.handle, weaponHash >> 0, -1, false, true);
				}

				for (let index of indexData) 
					addComponentToPlayer(entity, weaponHash, index);

				mp.game.invoke("0xADF692B254977C0C", entity.handle, weaponHash >> 0, true);
			} else {
				removeAllComponentFromPlayer(entity);
			}
		}
	}
	catch (e) 
	{
		if(new Date().getTime() - global.trycatchtime["synchronization/weaponsComponents"] < 5000) return;
		global.trycatchtime["synchronization/weaponsComponents"] = new Date().getTime();
		CustomEvent.callServer("client_trycatch", "synchronization/weaponsComponents", "setComponentsToPlayer", `${e}`);
	}
}

const addComponentToPlayer = (player, weaponHash, componentHash) => {
	try
	{
		if (player && mp.players.exists(player) && player.type === 'player') 
		{
			if (!player.hasOwnProperty("__weaponComponentData")) player.__weaponComponentData = new Set();
			player.__weaponComponentData.add(componentHash);
			mp.game.weapon.giveComponentToPed(player.handle, weaponHash >> 0, componentHash >> 0);
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "synchronization/weaponsComponents", "addComponentToPlayer", `${e}`);
	}
}

const removeAllComponentFromPlayer = (player) => {
	try
	{
		if (player && mp.players.exists(player) && player.type === 'player') 
		{
			if (!player.hasOwnProperty("__weaponHash")) return;
			if (!player.hasOwnProperty("__weaponComponentData")) return;

			for (let component of player.__weaponComponentData) mp.game.invoke("0x1E8BE90C74FB4C09", player.handle, player.__weaponHash >> 0, component >> 0);
			player.__weaponComponentData = new Set();
			delete player.__weaponComponentData;
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "synchronization/weaponsComponents", "removeAllComponentFromPlayer", `${e}`);
	}
}

mp.events.addDataHandler("weaponComponents", async (entity, value, oldValue) => {
    setComponentsToPlayer (entity, value);
});


CustomEvent.register("playerStreamIn", (entity) => {
	setComponentsToPlayer (entity, entity.getVariable("weaponComponents"));
});


CustomEvent.register("playerStreamOut", (entity) => {
	if (entity && entity.hasOwnProperty("__weaponComponentData")) {
		entity.__weaponComponentData = new Set();
		delete entity.__weaponComponentData;
	}
});