import CustomEvent from "../utils/customEvents/eventsHandler";

// CustomEvent.register("Carmarket.Open", (marketId, data) => {
//     mp.gui.emitBrowser(`carMarket.Open(${marketId}, ${data})`);
//     global.menuOpen();
// });

CustomEvent.register("Carmarket.Close", () => {
    mp.gui.emmit(`window.router.setHud();`);
    global.menuClose();
});

CustomEvent.register("client.carmarket.back", (marketId, number) => {
    mp.gui.emmit(`window.router.setHud();`);
    global.menuClose();
    CustomEvent.callServer('Carmarket.Back', marketId, number);
});


CustomEvent.register("client.carmarket.buy", (marketId, number) => {
    mp.gui.emmit(`window.router.setHud();`);
    global.menuClose();
    CustomEvent.callServer('Carmarket.Buy', marketId, number);
});


CustomEvent.register("Carmarket.ToServer", (eventName, ...args) => CustomEvent.callServer(eventName, ...args));

const vehicleTimers = new Map();

setInterval(() => {
    mp.vehicles.forEachInStreamRange(veh => {
        if (veh.getVariable("IS_CARMARKET_VEHICLE") === true) {
            // Проверяем, есть ли запись для машины в vehicleTimers
            if (!vehicleTimers.has(veh)) {
                // Сохраняем текущее время для отсчета 10 секунд
                vehicleTimers.set(veh, Date.now());
            } else {
                // Проверяем, прошло ли 10 секунд с момента появления машины в стриме
                const elapsedTime = Date.now() - vehicleTimers.get(veh);
                if (elapsedTime >= 5000) {
                    // Устанавливаем заморозку каждую секунду после первых 10 секунд
                    veh.freezePosition(true);
                }
            }
        }
    });

    // Очищаем машины из Map, которые вышли из стрима
    for (const [veh] of vehicleTimers) {
        if (!mp.vehicles.exists(veh) || !mp.vehicles.streamed.includes(veh)) {
            vehicleTimers.delete(veh);
        }
    }
}, 1000);


CustomEvent.register("Carmarket.Open", (marketId, data) => {
    mp.console.logInfo(data);

    // Объединение marketId и data в один объект
    let combinedData = {
        MarketId: marketId,
        Data: JSON.parse(data) // Если data это строка, то её нужно распарсить
    };

    mp.gui.emmit(`window.router.setView('VehAutoBazar');`);
    mp.gui.emmit(`window.OpenAutoBazarMenu(${JSON.stringify(combinedData)});`); // Отправляем объект как строку
    global.menuOpen();
});


// veh sell menu
CustomEvent.register("open.veh.sellmenu", (data) => {
 //   mp.console.logInfo(data)
    mp.gui.emmit(`window.router.setView('VehSellMenu');`);
    mp.gui.emmit(`window.OpenSellMenu(${data});`);
    global.menuOpen();
});

CustomEvent.register("open.winter.events", (data) => {
    try {
        mp.gui.emmit(`window.NewYearEvents(${data});`);
    } catch (e) {
        console.error('Error processing event data:', e);
    }
});

CustomEvent.register("open.winter.events1", () => {
   CustomEvent.callServer("open.christman.events");
});

// cef:client:updateReward


// veh sell menu
CustomEvent.register("cef:client:updateReward", (id, link, reward) => {
    mp.console.logInfo(`${id}, ${link}, ${reward}`)
   });
   

   CustomEvent.register("open.reward.menu", () => {
    mp.console.logInfo(`${id}, ${link}, ${reward}`)
   });

CustomEvent.register("client.open.keyaqua",(text) => {
    mp.gui.emmit(`window.router.setView("AquaKey", ${text});`);
    global.gamemenu = true;
    global.menuOpen(true);
    mp.gui.cursor.show(true, true);
});

CustomEvent.register("clien.aquakey.selectcar",(number, type) => {
    mp.gui.emmit(`window.router.setHud();`);
    global.menuClose();
    CustomEvent.callServer('server.spawn.keyaqua.car', number, type);
});



CustomEvent.register("client.nobuy.sellmenu", (a) => {
    mp.gui.emmit(`window.router.setHud();`);
    global.menuClose();
    CustomEvent.callServer('dialogCallback', 'BUY_CAR', a);
});