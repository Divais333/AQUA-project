import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register('eventsMenuShow', () => {
    try
    {
        if (global.menuCheck() || global.eventsMenuActive) return;
        mp.gui.emmit(`window.router.setView("GamesOtherMain")`);
        global.menuOpen();
        global.eventsMenuActive = true;
    }
    catch (e)
    {
        CustomEvent.callServer("client_trycatch", "events/eventsMenu", "eventsMenuShow", `${e}`);
    }
});

CustomEvent.register('eventsMenuHide', () => {
    try
    {
        if (!global.eventsMenuActive) return;
        mp.gui.emmit(`window.router.setHud();`);
        global.menuClose();
        global.eventsMenuActive = false;
    }
    catch (e)
    {
        CustomEvent.callServer("client_trycatch", "events/eventsMenu", "eventsMenuHide", `${e}`);
    }
});

CustomEvent.register('selectEventClient', (index) => {
    CustomEvent.call('eventsMenuHide');
    CustomEvent.callServer('selectEventServer', index);
});