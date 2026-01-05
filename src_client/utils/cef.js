import CustomEvent from "../utils/customEvents/eventsHandler";

let cefInit = false;
let cefInitData = [];

let last_pausemenustatus = false;
let last_cursorstate = false;
let last_warningactive = false;
//mp.gui.chat.show(false);
let main_browser = null;
//main_browser.reload(true);
//const main_browser = mp.browsers.new("package://interface/index.html");
//main_browser.markAsChat();


//package://interface/local.html

const getInterfaceUrl = (serverId) => {
	return 'package://cef/index.html';
}

let second_browser = null;

CustomEvent.register('client.init.cef', (serverId) => {
	mp.gui.cursor.visible = true;
	mp.game.ui.setPauseMenuActive(false);

	mp.gui.chat.show(false);

	if (main_browser !== null)
		main_browser.destroy();

	main_browser = mp.browsers.new(getInterfaceUrl (serverId));
	main_browser.markAsChat();

	second_browser = mp.browsers.new('http://package/browser/index.html');
});

// const targetPos = { x: -94.84791, y: 97.19083, z: 72.42528 };
// const maxDistance = 20.0;

// function updateCarInterfacePosition() {
//     const playerPos = mp.players.local.position;
//     const dist = mp.game.system.vdist(
//         playerPos.x, playerPos.y, playerPos.z,
//         targetPos.x, targetPos.y, targetPos.z
//     );

//     if (dist < maxDistance) {
//         const screenPos = mp.game.graphics.world3dToScreen2d(targetPos.x, targetPos.y, targetPos.z);
//         if (screenPos) {
//             const scale = Math.max(0.3, 1.0 - (dist / maxDistance));
//             mp.console.logInfo("Displaying Taynik Interface:", screenPos);
//             mp.gui.emitBrowser(`
//                 startTaynikInterface(${scale}, ${screenPos.x * 100}, ${screenPos.y * 100}, 0, 0, 0)
//             `);
//         } else {
//             mp.console.logInfo("Target position is off-screen!");
//         }
//     } else {
//         mp.gui.emitBrowser("hideTaynikInterface()");
//     }
// }

// CustomEvent.register("render", updateCarInterfacePosition);





global.second_browserReady = false;
CustomEvent.register("browserDomReady", (browser) => {
	if (browser != main_browser && browser != second_browser && browser != global.cef) return;
	
	CustomEvent.registerBrowser(browser);

	if (browser == second_browser) {
		setTimeout(() => { global.second_browserReady = true }, 200);
	}
});

mp.gui.emitBrowser = (execute) => {
	second_browser.execute(execute);
};

mp.gui.emmit = (execute, log = 0) => {
	try
	{
		if (log) {
			const text = `[cef debug] ${execute}`;
			if (cefInit) main_browser.execute(`console.log(${JSON.stringify(text)})`);
			else cefInitData.push(`console.log(${JSON.stringify(text)})`);
			//if (cefInit) 
			//	mp.gui.chat.push(text);
		}
		if (cefInit) main_browser.execute (execute);
		else cefInitData.push (execute);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/cef", "mp.gui.emmit", `${e}`);
	}
}

mp.gui.json = (name, json) => {
	try
	{
		if (cefInit) 
			main_browser.execute (`${name}('${JSON.stringify (json)}')`);
		else 
			cefInitData.push (execute);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/cef", "mp.gui.emmit", `${e}`);
	}
}


//mp.gui.execute (`window.location='package://interface/index.html'`, false);

CustomEvent.register("client:AuthInit", () => {

});

CustomEvent.register("client:OnBrowserInit", () => {
	try
	{
		cefInit = true;

		if (cefInitData.length) {
			cefInitData.forEach((execute) => {
				//mp.gui.execute (execute);
				main_browser.execute (execute);
			});
			cefInitData = [];
		}
		
		// Исправляем баг с курсором в меню паузы
		if (last_pausemenustatus == false && mp.game.ui.isPauseMenuActive())
		{
			last_pausemenustatus = true;
			last_cursorstate = mp.gui.cursor.visible;
			mp.gui.cursor.visible = false;
		}
		else if(last_pausemenustatus == true && !mp.game.ui.isPauseMenuActive())
		{
			last_pausemenustatus = false;
			mp.gui.cursor.visible = last_cursorstate;
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/cef", "client:OnBrowserInit", `${e}`);
	}
    
});

global.IsJsonString = (str) => {
    try 
	{
        JSON.parse(str);
    } 
	catch (e) 
	{
        return false;
    }
    return true;
}
