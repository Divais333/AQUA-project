import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register('client.parking.open', async () => {
	try
	{
        await global.awaitMenuCheck ();
        //

        global.menuOpen();
        mp.gui.emmit(
            `window.router.setView("HouseMenu")`
        );

	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "house/index", "client.house.open", `${e}`);
	}
});

CustomEvent.register('client.parking.close', () => {//+
    mp.gui.emmit(`window.router.setHud();`);
    global.menuClose();
})

CustomEvent.register('client.garage.parking', (number, place) => {//+
    CustomEvent.callServer('server.garage.parking', number, place);
});

//CustomEvent.register('client.parking.confirm', (sqlId, place) => {//+
//    mp.gui.emmit(`window.events.callEvent("cef.parking.confirm", ${sqlId}, ${place})`);
//});

CustomEvent.register('client.parking.updateCar', (json) => {//+
    mp.gui.emmit(`window.events.callEvent("cef.parking.carsData", '${json}')`);
    mp.gui.emmit(`window.events.callEvent("cef.parking.confirm")`);
});

CustomEvent.register('client.vehicle.action', (number, action) => {//+
    if (global.isInSafeZone)
    {
	    CustomEvent.call('notify', 1, 9, "Нельзя взаимодействовать с машиной в зеленой зоне", 3000);
        return;
    }

    if (action === "sell")
        CustomEvent.call('client.house.close');

    CustomEvent.callServer('server.vehicle.action', number, action);
});

CustomEvent.register('client.garage.update', () => {//+
    CustomEvent.call('client.house.close');
    CustomEvent.callServer('server.garage.update');
});

//

CustomEvent.register('client.houseinfo.open', (data) => {//+
    if (global.menuCheck()) return;

    global.menuOpen();
    gm.discord(translateText("Присматривает дом"));
    
    mp.gui.emmit(
        `window.router.setView("HouseBuy", '${data}')`
    );
});

CustomEvent.register('client.houseinfo.close', () => {//+
    global.menuClose();
    mp.gui.emmit(`window.router.setHud()`);
});

CustomEvent.register('client.houseinfo.action', (action) => {//+
    CustomEvent.call('client.houseinfo.close');
    CustomEvent.callServer('server.houseinfo.action', action);
});

//////////////////////

CustomEvent.register('client.furniture.open', (json) => {//+
    if (global.menuCheck()) return;
    global.menuOpen();
    gm.discord(translateText("Присматривает мебель"));
    mp.gui.emmit(
        `window.router.setView("HouseFurniture", '${json}')`
    );
});

CustomEvent.register('client.furniture.buy', (name, type) => {//+
    CustomEvent.callServer('server.furniture.buy', name, type);
});

CustomEvent.register('client.furniture.close', () => {//+
    global.menuClose();
    mp.gui.emmit(`window.router.setHud()`);
});

//


CustomEvent.register('client.vehicleair.open', (json) => {//+
    if (global.menuCheck()) return;
    global.menuOpen();
    gm.discord(translateText("В магазине вертолётов"));
    mp.gui.emmit(
        `window.router.setView("VehicleAir", '${json}')`
    );
});

CustomEvent.register('client.vehicleair.exit', () => {//+
    mp.gui.emmit(`window.router.setHud();`);
    global.menuClose();
})