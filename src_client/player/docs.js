import CustomEvent from "../utils/customEvents/eventsHandler";

// DOCS //
let showDocs = false;

CustomEvent.register('passport', (data) => {
    try
    {
        if (global.menuCheck() && !global.isBSearchActive || showDocs) return;
        mp.gui.emmit(`window.router.setView("PlayerPassport", ${data})`);
        gm.discord(translateText("Смотрит паспорт"));
        showDocs = true;
        global.menuOpen();
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/docs", "passport", `${e}`);
    }
});

CustomEvent.register('licenses', (data) => {
    try
    {
        if (global.menuCheck() && !global.isBSearchActive || showDocs) return;
        mp.gui.emmit(`window.router.setView("PlayerLicense", ${data})`);
        gm.discord(translateText("Смотрит лицензии"));
        
        showDocs = true;
        global.menuOpen();
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/docs", "licenses", `${e}`);
    }
});

CustomEvent.register('dochide', () => {
    try
    {
        if (!global.isBSearchActive) {
            global.menuClose();
            mp.gui.emmit(`window.router.setHud();`);
        } else {
            mp.gui.emmit(`window.router.setView("FractionsBSearch", ${global.isBSearchActive});`);        
        }
        showDocs = false;
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/docs", "dochide", `${e}`);
    }
});

CustomEvent.register('client.docs', (pageId, data) => {
    try
    {
        if (global.menuCheck() && !global.isBSearchActive || showDocs) return;
        mp.gui.emmit(`window.router.setView("PlayerDocumets", {page: '${pageId}', data: ${data}})`);
        gm.discord(translateText("Смотрит документы"));
        showDocs = true;
        global.menuOpen();
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/docs", "client.docs", `${e}`);
    }
});

global.CloseDocs = () => {
    if (!showDocs) return;
    if (!global.isBSearchActive) {
        global.menuClose();
        mp.gui.emmit(`window.router.setHud();`);
    } else {
        mp.gui.emmit(`window.router.setView("FractionsBSearch", ${global.isBSearchActive});`);
    }
    showDocs = false;
}