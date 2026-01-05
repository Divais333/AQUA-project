import CustomEvent from "../utils/customEvents/eventsHandler";

// WEAPON CRAFT //
let weaponCraftFracId = 0;

CustomEvent.register('client.craft.create', (category, activeItemID) => {    
    try
    {
        if(new Date().getTime() - global.lastCheck < 50) return;
        global.lastCheck = new Date().getTime();
        CustomEvent.callServer('server.craft.create', weaponCraftFracId, category, activeItemID);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/weaponcraft", "client.craft.create", `${e}`);
    }
});

CustomEvent.register('client.craft.createAmmo', (category, value) => {  
    try
    {
        if(new Date().getTime() - global.lastCheck < 50) return;
        global.lastCheck = new Date().getTime();  
        CustomEvent.callServer('server.craft.createAmmo', weaponCraftFracId, category, value);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/weaponcraft", "client.craft.createAmmo", `${e}`);
    }
});

CustomEvent.register('client.craft.close', () => {
    try
    {
        mp.gui.emmit(`window.router.setHud();`);
        global.menuClose();
        weaponCraftFracId = 0;
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/weaponcraft", "client.craft.close", `${e}`);
    }
});

CustomEvent.register('client.fraction.craft.open', async (fId, weaponJson, ammoJson) => {
    try
    {
        //mp.gui.chat.push(`${frac}:${json}`);
        weaponCraftFracId = fId;
        mp.gui.emmit(
            `window.router.setView("FractionsCraft", ['${weaponJson}','${ammoJson}'])`
        );
        global.menuOpen();
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/weaponcraft", "client.fraction.craft.open", `${e}`);
    }
});