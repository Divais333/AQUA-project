import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register('setWorldLights', function (toggle) {
	try 
	{
		mp.game.graphics.resetLightsState();
		for (let i = 0; i <= 16; i++) {
			if(i != 6 && i != 7) mp.game.graphics.setLightsState(i, toggle);
		}
	} 
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "world/sync", "setWorldLights", `${e}`);
	}
});

CustomEvent.register('setDoorLocked', function (model, x, y, z, locked, angle) {
	try 
	{
		mp.game.object.doorControl(model, x, y, z, locked, 0, 0, angle);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "world/sync", "setDoorLocked", `${e}`);
	}
});