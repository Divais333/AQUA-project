import CustomEvent from "../utils/customEvents/eventsHandler";

var markers = [];

CustomEvent.register('createCheckpoint', function (uid, type, position, scale, dimension, r, g, b, dir) {
	try
	{
		if (typeof markers[uid] != "undefined") 
		{
			markers[uid].destroy();
			markers[uid] = undefined;
		}
		if (dir != undefined) 
		{
			markers[uid] = mp.checkpoints.new(type, position, scale,
				{
					direction: dir,
					color: [r, g, b, 200],
					visible: true,
					dimension: dimension
				});
		}
		else 
		{
			markers[uid] = mp.markers.new(type, position, scale,
				{
					visible: true,
					dimension: dimension,
					color: [r, g, b, 255]
				});

			//nativeInvoke("DRAW_MARKER")


			//void DRAW_MARKER(type, position.x, position.y, position.z,
			// 0.0, 0.0, 0.0,
			// 0.0, 0.0, 0.0,
			// scale, scale, scale, r, g, b, 255, false, false, 2, BOOL rotate, char* textureDict, char* textureName, BOOL drawOnEnts);
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/checkpoints", "createCheckpoint", `${e}`);
	}
});

CustomEvent.register('deleteCheckpoint', function (uid) {
	try
	{
		if (typeof markers[uid] == "undefined") return;
		markers[uid].destroy();
		markers[uid] = undefined;
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/checkpoints", "deleteCheckpoint", `${e}`);
	}
});

CustomEvent.register('createWaypoint', async (x, y) => {
	try
	{
		//if (Natives.IS_WAYPOINT_ACTIVE ())
		//	Natives._DELETE_WAYPOINT ();

		mp.game.ui.setNewWaypoint(x, y);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/checkpoints", "createWaypoint", `${e}`);
	}
});

var workBlip = null;
CustomEvent.register('createWorkBlip', function (position, blipColor = 49) {
	try
	{
		if (workBlip != null) workBlip.destroy();
		workBlip = mp.blips.new(0, position,
			{
				name: translateText("Чекпоинт"),
				scale: 1,
				color: blipColor,
				alpha: 255,
				drawDistance: 100,
				shortRange: false,
				rotation: 0,
				dimension: 0,
			});
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/checkpoints", "createWorkBlip", `${e}`);
	}
}); 
CustomEvent.register('deleteWorkBlip', function () {
	try
	{
		if (workBlip != null) 
		{
			workBlip.destroy();
			workBlip = null;
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/checkpoints", "deleteWorkBlip", `${e}`);
	}
});

var garageBlip = null;
CustomEvent.register('createGarageBlip', function (position) {
	try
	{
		if (garageBlip != null) garageBlip.destroy();
		garageBlip = mp.blips.new(473, position,
		{
			name: translateText("Гараж"),
			scale: 1,
			color: 45,
			alpha: 255,
			drawDistance: 100,
			shortRange: true,
			rotation: 0,
			dimension: 0,
		});
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/checkpoints", "createGarageBlip", `${e}`);
	}
});

CustomEvent.register('deleteGarageBlip', function () {
	try
	{
		if (garageBlip != null) garageBlip.destroy();
		garageBlip = null;
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/checkpoints", "deleteGarageBlip", `${e}`);
	}
});

CustomEvent.register('changeBlipColor', function (blip, color) {
	try
	{
		if (blip == null) return;
        blip.setColour(color);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/checkpoints", "changeBlipColor", `${e}`);
	}
});

CustomEvent.register('changeBlipAlpha', function (blip, alpha) {
	try
	{
		if (blip == null) return;
        blip.setAlpha(alpha);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/checkpoints", "changeBlipAlpha", `${e}`);
	}
});

let blipsData = {}

//petData.blip.setCoords(ped.position);

CustomEvent.register('createBlip', function (id, name, blipId, position, scale = 1, color = 49, alpha = 255, displayID = undefined, radius = false) {
	CustomEvent.call('deleteBlip', id);


	let blipData = {
		name: name,
		color: color,
		alpha: alpha,
		drawDistance: 100,
		shortRange: false,
		rotation: 0,
		dimension: 0,
	}

	if (scale)
		blipData.scale = scale;

	if (radius)
		blipData.radius = radius;

	blipsData [id] = mp.blips.new(blipId, position, blipData);

	if (displayID != undefined)
		blipsData [id].setDisplay(displayID);
});


CustomEvent.register('deleteBlip', function (id) {
	if (blipsData [id]) {
		blipsData [id].destroy();
		delete blipsData [id];
	}
});


CustomEvent.register("client.open.collector.minigame", (id) => {
		global.menuOpen(true);
		mp.gui.emmit(`window.router.setView('BankMinigames');`);
		mp.gui.emmit(`window.BankId(${JSON.stringify(id)});`);
});

CustomEvent.register("client.collector.completed", (idbank) => {
	CustomEvent.callServer("server.completed.atm", idbank);
});

CustomEvent.register("client.close.collector", () => {
	mp.gui.emmit(`window.router.setHud();`);
	global.menuClose();
});

CustomEvent.register("client.open.electrician.minigame", (shapeId) => {
	mp.console.logInfo(`${shapeId}`);
	global.menuOpen(true);
	mp.gui.emmit(`window.router.setView('HotwireMinigames');`);
	mp.gui.emmit(`window.shapeId1(${JSON.stringify(shapeId)});`);
});

CustomEvent.register("client.electrician.completed", (shapeId) => {
	CustomEvent.callServer("server.electrician.completed", shapeId, false);
});

CustomEvent.register("client.electrician.cancel", (shapeId) => {
	CustomEvent.callServer("server.electrician.completed", shapeId, true);
});

CustomEvent.register("client.close.electrician", () => {
	mp.gui.emmit(`window.router.setHud();`);
	global.menuClose();
});

   