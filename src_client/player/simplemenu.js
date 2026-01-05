import CustomEvent from "../utils/customEvents/eventsHandler";

let stType = 0;

CustomEvent.register('client.sm.open', async (title, titleIcon, json) => {
    try
    {
        if (global.menuCheck()) return;
        mp.gui.emmit(`window.router.setView("BusinessFraction")`);
        global.menuOpen()
        stType = 0;
        await global.wait(50); 
        mp.gui.emmit(`window.smOpenFraction('${title}', '${titleIcon}', 'blue', '${json}', 1);`);
        gm.discord(translateText("Закупается"));
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/simplemenu", "client.sm.open", `${e}`);
    }
});

CustomEvent.register('client.sm.openBlack', async (json) => {
    try
    {
        if (global.menuCheck()) return;
        mp.gui.emmit(`window.router.setView("BusinessBlackShop")`);
        global.menuOpen()
        stType = 1;
        await global.wait(50); 
        mp.gui.emmit(`window.smOpen('${translateText("Черный рынок")}', 'sm-icon-logo-gang', 'green', '${json}');`);
        gm.discord('Изучает черный рынок');
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/simplemenu", "client.sm.openBlack", `${e}`);
    }
});

CustomEvent.register('client.sm.openShop', async (json) => {
    try
    {
        if (global.menuCheck()) return;
        mp.gui.emmit(`window.router.setView("BusinessMarket")`);
        global.menuOpen()
        stType = 2;
        await global.wait(50); 
        mp.gui.emmit(`window.smOpen('${translateText("Магазин")}', 'sm-icon-logo-shop', 'green', '${json}');`);
        gm.discord('Закупается в 24/7');
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/simplemenu", "client.sm.openShop", `${e}`);
    }
});

CustomEvent.register('client.sm.openSaluteShop', async (json) => {
    try
    {
        if (global.menuCheck()) return;
        mp.gui.emmit(`window.router.setView("BusinessMenu")`);
        global.menuOpen()
        stType = 3;
        await global.wait(50); 
        mp.gui.emmit(`window.smOpen('${translateText("Магазин фейерверков")}', 'inv-item-Firework4', 'green', '${json}');`);
        gm.discord('Покупает салюты');
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/simplemenu", "client.sm.openSaluteShop", `${e}`);
    }
});

CustomEvent.register('client.sm.openHuntingShop', async (json) => {
    try
    {
        if (global.menuCheck()) return;
        mp.gui.emmit(`window.router.setView("BusinessMenu")`);
        global.menuOpen()
        stType = 4;
        await global.wait(50); 
        mp.gui.emmit(`window.smOpen('${translateText("Охотничий магазин")}', 'inv-item-pickaxe1', 'green', '${json}');`);
        gm.discord(translateText("В магазине охотника"));
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/simplemenu", "client.sm.openHuntingShop", `${e}`);
    }
});

CustomEvent.register('client.sm.click', (id) => {
    try
    {
        switch (stType) {
            case 0: //Фракционный обработчик
                CustomEvent.callServer('server.sm.fraction', id);
                break;
            case 1: //Черный рынок
                CustomEvent.callServer('server.sm.black', id);
                break;
            case 2: //Магазин
                CustomEvent.callServer('server.sm.shop', id);
                break;
            case 3: //Магазин
                CustomEvent.callServer('server.sm.saluteShop', id);
                break;
            case 4: //Охотничий магазин
                CustomEvent.callServer('server.sm.huntingShop', id);
                break;
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/simplemenu", "client.sm.click", `${e}`);
    }
});


CustomEvent.register('client.sm.exit', () => {
    global.closeSM();
});

global.closeSM = () => {
    global.mp.gui.emmit(`window.router.setHud();`)
    global.menuClose()
}
