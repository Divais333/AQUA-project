import CustomEvent from "../utils/customEvents/eventsHandler";

global.gamemenu = false;
global.myStats = false;


global.binderFunctions.GTA5DEVMENU = () => {
	if (global.tableInFocus)
		return;

    if (!global.gamemenu) GTA5DEVMENU ();
	else GTA5DEVMENU_CLOSE();
};

// Funktion zum korrekten Schließen des F2-Menüs
const GTA5DEVMENU_CLOSE = () => {
	try {
		// Force close everything - inventory, warehouse, and F2 menu
		global.binderFunctions.InventoryClose(true);
		
		// Reset F2 menu state
		mp.gui.emmit(`window.router.setHud();`);
		global.gamemenu = false;
		global.menuClose();
		global.myStats = false;
	} catch (e) {
		CustomEvent.callServer("client_trycatch", "gta5devmenu/index", "GTA5DEVMENU_CLOSE", e.toString());
	}
};

global.svistCooldown = false;

global.binderFunctions.SVIST = () => {
    // Проверяем условия, кроме кулдауна
    if (!global.loggedin || global.chatActive || global.editing || global.cuffed || global.isDeath == true || global.isDemorgan == true || global.attachedtotrunk || global.menuCheck() || (global.inAirsoftLobby !== undefined && global.inAirsoftLobby >= 0)) {
        return;
    }

    // Проверяем кулдаун
    if (global.svistCooldown) {
        return;
    }

    // Устанавливаем кулдаун на 3 секунды
    global.svistCooldown = true;
    setTimeout(() => {
        global.svistCooldown = false;
    }, 3000); // 3000 миллисекунд = 3 секунды

    // Вызываем серверное событие
    CustomEvent.callServer("server.exute.svist");
};


const GTA5DEVMENU = () => {
	try
	{
		if (!global.loggedin || global.chatActive || global.editing || global.cuffed || global.isDeath == true || global.isDemorgan == true || global.attachedtotrunk || global.menuCheck() || (global.inAirsoftLobby !== undefined && global.inAirsoftLobby >= 0)) return;
		if (!global.myStats) CustomEvent.callServer('server.gamemenu.updatestats');   
		
		// Fix: Setze gamemenu State korrekt
		global.gamemenu = true;
		global.menuOpen(true);
		mp.gui.emmit(`window.router.setView("Gta5devMenu");`);
		CustomEvent.call("client.battlepass.open");
		CustomEvent.call("client.phone.cars.load");
		CustomEvent.call("client.gta5devmenucars"); 
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "inventory/index", "GTA5DEVMENU", e.toString());
	}
}

CustomEvent.register("client.stockitems", () => {
	CustomEvent.callServer('server.gta5devmenustock', 0)
})

CustomEvent.register("client.stockitemsexit", () => {
	GTA5DEVMENU_CLOSE();
})

CustomEvent.register("open.f3.menu.donate", () => {
	//if (!global.loggedin || global.chatActive || global.editing || global.cuffed || global.isDeath == true || global.isDemorgan == true || global.attachedtotrunk || global.menuCheck() || (global.inAirsoftLobby !== undefined && global.inAirsoftLobby >= 0)) return;
	if (!global.myStats) CustomEvent.callServer('server.gamemenu.updatestats');   
	//CustomEvent.call("client.donate.load");
	mp.gui.emmit(`window.router.setView("Gta5devMenu");`);
//	CustomEvent.call("client.battlepass.open");
//CustomEvent.call("client.phone.cars.load");
	//CustomEvent.call("client.gta5devmenucars"); 
	global.gamemenu = true;
	global.menuOpen(true);
	mp.gui.emmit(`window.listernEvent ('client.donate.setCases');`);
})

CustomEvent.register("open.f3.menu.shopcar", () => {
	//if (!global.loggedin || global.chatActive || global.editing || global.cuffed || global.isDeath == true || global.isDemorgan == true || global.attachedtotrunk || global.menuCheck() || (global.inAirsoftLobby !== undefined && global.inAirsoftLobby >= 0)) return;
	if (!global.myStats) CustomEvent.callServer('server.gamemenu.updatestats');   
	//CustomEvent.call("client.donate.load");
	mp.gui.emmit(`window.router.setView("Gta5devMenu");`);
//	CustomEvent.call("client.battlepass.open");
//CustomEvent.call("client.phone.cars.load");
	//CustomEvent.call("client.gta5devmenucars"); 
	global.gamemenu = true;
	global.menuOpen(true);
	mp.gui.emmit(`window.listernEvent ('client.donate.setShopCar');`);
})

CustomEvent.register("client::donate:buyCar", (model) => {
	CustomEvent.callServer("server::donate:buyCar", model)
});

CustomEvent.register("client::donate:buyCar:AC", (model) => {
	CustomEvent.callServer("server::donate:buyCar:AC", model)
});

CustomEvent.register("client.inventory.InitOtherDataStock", (otherId, Id, json, maxSlot, selectItemId, isArmyCar, isMyTent, maxWeight) => {
	// Close the quest dialog first to allow inventory to open
	CustomEvent.call('client.quest.close', false);

	try {
		const payload = json && json.length ? json : '[]';
		mp.gui.emmit(`if (window.gta5devmenustockitems) window.gta5devmenustockitems(${payload});`);
	}
	catch (e) {
		CustomEvent.callServer("client_trycatch", "inventory/index", "InitOtherDataStock", e.toString());
	}
	
	// Wait a moment for the quest dialog to close, then trigger the inventory system
	setTimeout(() => {
		// Call the existing inventory event handler which properly opens the inventory interface
		CustomEvent.call('client.inventory.InitOtherData', otherId, Id, json, maxSlot, selectItemId, isArmyCar, isMyTent, maxWeight);
	}, 100);
});

