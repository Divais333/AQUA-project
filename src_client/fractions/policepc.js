import CustomEvent from "../utils/customEvents/eventsHandler";

// POLICE PC //
var policepcOpened = false;
var pcSubmenu;

global.binderFunctions.o_policepc = () => {// U key
	try
	{
		if (!global.loggedin || global.chatActive || global.editing || global.menuCheck() || new Date().getTime() - global.lastCheck < 1000) return;
		CustomEvent.callServer('openCopCarMenu');
		global.lastCheck = new Date().getTime();
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/policepc", "global.binderFunctions.o_policepc", `${e}`);
	}
};

CustomEvent.register("client.info.jailmenu", (uuid, name, gender, number) => {
    if (!loggedin || chatActive || cuffed) return;
    mp.gui.emmit(`window.router.setView("PlayerJailmenu");`);
    mp.gui.emmit(`window.jailmenu(${uuid},${JSON.stringify(name)},${gender},${number});`);
    global.gamemenu = true;
    global.menuOpen(true);
});
CustomEvent.register('client.info.jailmenu.user', (uuiduser, jailtime, reason, zalog) => {
    CustomEvent.callServer("server.jailmenu.user", uuiduser, jailtime, reason, zalog);
});


// CustomEvent.register("client.info.demorgan", (name, demorganTime, reason, adminName) => {
//     window.jaildemmenu = function (name, demorganTime, reason, adminName) {
//         console.log(`Name: ${name}, Demorgan Time: ${demorganTime}, Reason: ${reason}, Admin: ${adminName}`);
//     };
    
//     window.jaildemmenu(name, demorganTime, reason, adminName);
// });

// CustomEvent.register("client.info.demorgan", (name, demorganTime, reason, adminName) => {
//     mp.gui.chat.push(`Demorgan Event Triggered`);
//     mp.gui.chat.push(`Name: ${name}`);
//     mp.gui.chat.push(`Demorgan Time: ${demorganTime}`);
//     mp.gui.chat.push(`Reason: ${reason}`);
//     mp.gui.chat.push(`Admin: ${adminName}`);
    
//     mp.gui.emmit(`window.jaildemmenu('${name}', ${demorganTime}, '${reason}', '${adminName}');`);
// });

CustomEvent.register("client.info.jailmenude", (name, demorganTime, reason, adminName) => {
	mp.gui.emmit(`window.jaildemmenu(${JSON.stringify(name)}, ${demorganTime}, '${reason}', ${JSON.stringify(adminName)});`);
});


CustomEvent.register('client.info.jailmenu.exit', () => {
    global.binderFunctions.GameMenuClose ();
});

CustomEvent.register("playerLeaveVehicle", () => 
{
	try
	{
		if(policepcOpened)
		{
			CustomEvent.call("closePc");
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/policepc", "playerLeaveVehicle", `${e}`);
	}
})

CustomEvent.register("openPc", () => {
	try
	{
		if (global.menuCheck()) return;
		policepcOpened = true;
		mp.gui.emmit(`window.router.setView("FractionsPolicecomputer");`);
		gm.discord(translateText("Использует бортовой компьютер"));
		global.menuOpen();
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/policepc", "openPc", `${e}`);
	}
});

CustomEvent.register("closePc", () => {
	try
	{
		policepcOpened = false;
		mp.gui.emmit(`window.router.setHud();`);
		global.menuClose();
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/policepc", "closePc", `${e}`);
	}
});

global.binderFunctions.c_policepc = () => {
	try
	{
		if(policepcOpened) {
			CustomEvent.call("closePc");
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/policepc", "global.binderFunctions.c_policepc", `${e}`);
	}
};

CustomEvent.register('client:pcMenuExit', () => {
	try
	{
		policepcOpened = false;
		mp.gui.emmit(`window.router.setHud();`);
		global.menuClose();
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/policepc", "client:pcMenuExit", `${e}`);
	}
});

CustomEvent.register('client:pcMenuInput', (callback, data) => {
    CustomEvent.callServer(callback, data);
});

CustomEvent.register('client:wantedListRequest', () => {
    CustomEvent.callServer('checkWantedList');
});


CustomEvent.register("executeCarInfo", (model, holder) => {
    mp.gui.emmit(`window.policecomputer.openCar("${model}","${holder}")`);
});

CustomEvent.register("executePersonInfo", (name, lastname, uuid, fraction_name, pnumber, gender, wantedlvl, lic, houseInfo) => {
    mp.gui.emmit(`window.policecomputer.openPerson("${name}","${lastname}","${uuid}","${fraction_name}","${pnumber}","${gender}","${wantedlvl}","${lic}","${houseInfo}")`);
});

CustomEvent.register("executeWantedList", (data) => {
    mp.gui.emmit(`window.policecomputer.openWanted('${data}')`);
});