import CustomEvent from "../utils/customEvents/eventsHandler";

var rtimer = null;
var nowplaying;

function vehradio(entity) {
	try 
	{
		if (entity && mp.vehicles.exists(entity)) {
			if (global.localplayer.vehicle == entity) {
				mp.game.audio.setRadioToStationName("OFF");
			}
		} else {
			if (rtimer != null) {
				clearInterval(rtimer);
				rtimer = null;
			}
		}
	}
	catch (e) 
	{
		if(new Date().getTime() - global.trycatchtime["vehicle/radiosync"] < 5000) return;
		global.trycatchtime["vehicle/radiosync"] = new Date().getTime();
		CustomEvent.callServer("client_trycatch", "vehicle/radiosync", "vehradio", `${e}`);
	}
};

CustomEvent.register("playerEnterVehicle", (entity, seat) => {
	try
	{
		if (entity != null) {
			if (rtimer != null) clearInterval(rtimer);
			rtimer = setInterval(function () { vehradio(entity); }, 1000);
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "vehicle/radiosync", "playerEnterVehicle", `${e}`);
	}
});

CustomEvent.register("playerLeaveVehicle", (entity) => {
	try
	{
		if (rtimer != null) {
			clearInterval(rtimer);
			rtimer = null;
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "vehicle/radiosync", "playerLeaveVehicle", `${e}`);
	}
});