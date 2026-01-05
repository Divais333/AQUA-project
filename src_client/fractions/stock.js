import CustomEvent from "../utils/customEvents/eventsHandler";

// STOCK //!
CustomEvent.register('openStock', (data) => {
	try 
	{
		if (global.menuCheck()) return;
		mp.gui.emmit(`window.router.setView("FractionsStock", '${data}');`);
		gm.discord(translateText("На фракционном складе"));
		global.menuOpen();
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/stock", "openStock", `${e}`);
	}
});

CustomEvent.register('closeStock', () => {
	try 
	{
		global.menuClose();
		mp.gui.emmit(`window.router.setHud()`);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/stock", "closeStock", `${e}`);
	}
});

CustomEvent.register('stockTake', (index) => {
	try 
	{
		global.menuClose();
		mp.gui.emmit(`window.router.setHud()`);

		switch (index) {
			case 0: //cash
				CustomEvent.callServer('setStock', "money");
				global.input.set(translateText("Взять деньги"), translateText("Введите кол-во денег"), 10, "take_stock");
				break;
			case 1: //healkit
				CustomEvent.callServer('setStock', "medkits");
				global.input.set(translateText("Взять аптечки"), translateText("Введите кол-во аптечек"), 10, "take_stock");
				break;
			case 2: //weed
				CustomEvent.callServer('setStock', "drugs");
				global.input.set(translateText("Взять наркотики"), translateText("Введите кол-во наркоты"), 10, "take_stock");
				break;
			case 3: //mats
				CustomEvent.callServer('setStock', "mats");
				global.input.set(translateText("Взять маты"), translateText("Введите кол-во матов"), 10, "take_stock");
				break;	
			case 4: //cash
				CustomEvent.callServer('setStock', "donate");
				global.input.set(translateText("Взять донат"), translateText("Введите кол-во доната"), 10, "take_stock");
				break;		
			case 5: //weapons stock
				CustomEvent.callServer('openWeaponStock');
				break;	
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/stock", "stockTake", `${e}`);
	}
});

CustomEvent.register('stockPut', (index) => {
	try 
	{
		global.menuClose();
		mp.gui.emmit(`window.router.setHud()`);

		switch (index) {
			case 3: //mats
				CustomEvent.callServer('setStock', "mats");
				global.input.set(translateText("Положить маты"), translateText("Введите кол-во матов"), 10, "put_stock");
				break;
			case 0: //cash
				CustomEvent.callServer('setStock', "money");
				global.input.set(translateText("Положить деньги"), translateText("Введите кол-во денег"), 10, "put_stock");
				break;
			case 1: //healkit
				CustomEvent.callServer('setStock', "medkits");
				global.input.set(translateText("Положить аптечки"), translateText("Введите кол-во аптечек"), 10, "put_stock");
				break;
			case 2: //weed
				CustomEvent.callServer('setStock', "drugs");
				global.input.set(translateText("Положить наркотики"), translateText("Введите кол-во наркоты"), 10, "put_stock");
				break;
			case 4: //cash
				CustomEvent.callServer('setStock', "donate");
				global.input.set(translateText("Положить доната"), translateText("Введите кол-во доната"), 10, "put_stock");
				break;	
			case 5: //weapons stock
				CustomEvent.callServer('openWeaponStock');
				break;
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/stock", "stockPut", `${e}`);
	}
});

CustomEvent.register('stockExit', () => {
	try 
	{
		global.menuClose();
		mp.gui.emmit(`window.router.setHud()`);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "fractions/stock", "stockExit", `${e}`);
	}
});