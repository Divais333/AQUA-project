import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register({
    "client.armorManager.callServer": (eventName, ...args) => {
        CustomEvent.callServer(eventName, ...args);
    },
    "client.armorManager.init": (armors, weapons) => {
        mp.gui.emmit(`window.equipments.setData(${armors}, ${weapons})`);
    },
    "client.armorManager.setStorage": (type, data) => {
        mp.gui.emmit(`window.equipments.setStorage('${type}', ${data})`); // хайп
    },
    "client.armorManager.open": () => {
        global.menuOpen();
        mp.gui.emmit(`window.router.setView('ArmorManager');`);
    },
    "client.armorManager.close": () => {
        global.menuClose();
        mp.gui.emmit(`window.router.setHud();`);
    },
});
/*
mp.keys.bind(global.Keys.VK_K, false, () => {
    if (!global.loggedin || global.chatActive || global.editing || global.menuCheck() || new Date().getTime() - global.lastCheck < 1000) return;
    CustomEvent.callServer("server.armorMenu.open")
});*/