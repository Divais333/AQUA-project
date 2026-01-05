import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register("loadStupidInfoExchanger",(text) => {
    mp.console.logInfo(JSON.stringify(text), true, true);
    mp.gui.emmit(`window.router.setView("Exchanger", ${JSON.stringify(text)});`);
    global.gamemenu = true;
    global.menuOpen(true);
    mp.gui.cursor.show(true, true);
});

CustomEvent.register("clien.exchanger.getinfo", (index) => {
    CustomEvent.callServer("server.exchanger.getinfo", index)
});

CustomEvent.register("loadMoreInfoInfo",(resultitem, ingredient, shans, time) => {

    mp.console.logInfo(`${JSON.stringify(ingredient)} ${JSON.stringify(shans)} ${JSON.stringify(time)} ${JSON.stringify(resultitem)}`, true, true);
    mp.gui.emmit(`window.exchanger(${JSON.stringify(resultitem)}, ${JSON.stringify(ingredient)}, ${shans}, ${time});`);
});

CustomEvent.register('clien.exchanger.exit', () => {
    global.binderFunctions.GameMenuClose ();
});

var craftList = [];
var currentIndex = 0;
var isCrafting = false;

CustomEvent.register('clien.exchanger.allowcraft', (itemid, timeforone, value) => {
    for (let i = 0; i < value; i++) {
        var info = { "item": itemid, "count": 1, "time": timeforone }
        craftList.push(info);
    }
    if (!isCrafting) {
        isCrafting = true;
        startCrafting();
    }
});


CustomEvent.register('clien.exchanger.startcraft', (itemid, value) => {
    if (!isCrafting) {
        CustomEvent.callServer("server.exchanger.startcraft", itemid, value, true);
        CustomEvent.call('notify', 2, 9, "Вы начали обмен.", 3000);
    } else {
        CustomEvent.call('notify', 4, 9, "Вы не можете начать обмен  пока идёт другой обмен.", 3000);
    }
});

function startCrafting() {
    if (currentIndex < craftList.length) {
        var info = craftList[currentIndex];
        setTimeout(() => {
            craftItem(info.item, info.count);
            currentIndex++;
            startCrafting();
        }, info.time * 1000);
    } else {
        isCrafting = false;
        currentIndex = 0;
        craftList = [];
    }
}

function craftItem(itemid, value) {
    CustomEvent.callServer("server.exchanger.startcraft", itemid, value, false);
}