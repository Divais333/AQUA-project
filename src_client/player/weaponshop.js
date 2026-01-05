import CustomEvent from "../utils/customEvents/eventsHandler";

// WEAPON SHOP //
let weaponShopOpened = false;

const weaponshopDebug = (message, payload = null, notify = false) => {
    try {
        const details = payload ? ` ${JSON.stringify(payload)}` : "";
        if (mp?.console?.logInfo) mp.console.logInfo(`[weaponshop] ${message}${details}`);
    } catch (e) {
        // ignore console issues
    }

    if (notify) {
        try {
            CustomEvent.call('notify', 4, 9, `[DEBUG] ${message}`, 4000);
        } catch (err) {
            // ignore notify issues
        }
    }
};

CustomEvent.register('wshop', async (act, value, sub) => {
    try
    {
        if(new Date().getTime() - global.lastCheck < 50) return;
        global.lastCheck = new Date().getTime();
        
        switch (act) {
            case "cat":
                if (value == 3 || value == 4) return;
                wshop.tab = value;
                weaponShopOpened = true;
                mp.gui.emmit(`window.router.setView("BusinessWeaponShop")`);
                await global.wait(50);
                mp.gui.emmit(`window.weaponshop.setData(${value},'${JSON.stringify(wshop.data[value])}')`);
                break;
            case "buy":
                CustomEvent.callServer('wshop', wshop.tab, value);
                break;
            case "rangebuy":
                CustomEvent.callServer('wshopammo', value, sub);
                break;
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/weaponshop", "wshop", `${e}`);
    }
});

CustomEvent.register('client.weaponshop.buy', (weaponKey) => {  
    try
    {
        const now = new Date().getTime();
        if(now - global.lastCheck < 50) {
            weaponshopDebug('buy throttled client-side', { weaponKey, delta: now - global.lastCheck }, true);
            return;
        }
        global.lastCheck = now;
        weaponshopDebug('forwarding buy request to server', { weaponKey }, true);
        CustomEvent.callServer('server.weaponshop.buy', weaponKey);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/weaponshop", "client.weaponshop.buy", `${e}`);
        weaponshopDebug('buy handler exception', { error: `${e}` }, true);
    }
});

CustomEvent.register('client.weaponshop.buyAmmo', (category, value) => {
    try
    {
        const now = new Date().getTime();
        if(now - global.lastCheck < 50) {
            weaponshopDebug('ammo buy throttled client-side', { category, value, delta: now - global.lastCheck }, true);
            return;
        }
        global.lastCheck = now;
        weaponshopDebug('forwarding ammo purchase to server', { category, value }, false);
        CustomEvent.callServer('server.weaponshop.buyAmmo', category, value);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/weaponshop", "client.weaponshop.buyAmmo", `${e}`);
        weaponshopDebug('ammo handler exception', { error: `${e}` }, true);
    }
});

global.weaponComponentPrice = 0;
CustomEvent.register('client.gunshop.open', async (weaponJson, ammoJson, price) => {
    try {
        if (global.menuCheck()) return;
        global.menuOpen();

        global.weaponComponentPrice = price;
        weaponShopOpened = true;
        
        mp.gui.emmit(`window.router.setView("BusinessWeaponShop")`);
        await global.wait(250); 
        
        weaponshopDebug('calling window.weaponshop', { hasWeaponJson: !!weaponJson, hasAmmoJson: !!ammoJson }, false);
        mp.gui.emmit(`window.weaponshop('${weaponJson}','${ammoJson}')`);
        
        weaponshopDebug('weapon shop opened', { price }, false);
    } catch (e) {
        weaponshopDebug('open handler exception', { error: `${e}` }, true);
        CustomEvent.callServer("client_trycatch", "player/weaponshop", "client.gunshop.open", `${e}`);
    }
});

CustomEvent.register('client.weaponshop.close', () => {
    global.binderFunctions.c_weaponshop ();
});

global.binderFunctions.c_weaponshop = () => {
    if(weaponShopOpened) {
        global.menuClose();
        mp.gui.emmit(`window.router.setHud()`);
        weaponShopOpened = false;
    }
};