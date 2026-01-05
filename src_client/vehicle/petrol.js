// PETROL //
import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register('openPetrol', (price, id, fuel, datainfo, maxfuel) => {
	try
	{
		if (global.menuCheck()) return;
		global.menuOpen();
		mp.gui.emmit(`window.router.setView("PlayerGasStation");`);
		mp.gui.emmit(`window.petrolprice(${JSON.stringify(price)}, ${JSON.stringify(id)}, ${JSON.stringify(fuel)}, ${JSON.stringify(datainfo)}, ${JSON.stringify(maxfuel)});`);
		gm.discord(translateText("Заправляется"));
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "vehicle/petrol", "openPetrol", e.toString());
	}
});

// mp.events.add('playerEnterVehicle', (vehicle, seat) => {
//     // Получаем модель автомобиля
//     const vehicleModel = mp.game.vehicle.getDisplayNameFromVehicleModel(vehicle.model);
    
//     // Выводим сообщение в чат
//     mp.gui.chat.push(`Вы сели в транспортное средство: ${vehicleModel}`);
// });


// CustomEvent.register('requestVehicleModel', (price, id, fuel, maxfuel) => {
// 	try
// 	{
// 		const vehicleModel = mp.game.vehicle.getDisplayNameFromVehicleModel(vehicle.model);
    
// 		// Выводим сообщение в чат
// 		mp.gui.chat.push(`Вы сели в транспортное средство: ${vehicleModel}`);
// 		mp.gui.chat.push(`Вы сели в автомобиль: ${price}, ${id}, ${fuel}, ${maxfuel}`);
// 		mp.console.logInfo(`Вы сели в автомобиль: ${price}, ${id}, ${fuel}, ${maxfuel}`);
//         const model = mp.game.vehicle.getDisplayNameFromVehicleModel(vehicle.model);
//         // Отредактируем модель для вывода в чат
//         let formattedModel = model.charAt(0).toUpperCase() + model.slice(1).toLowerCase();
// 		mp.console.logInfo(`Вы сели в автомобиль: ${formattedModel}`);
//         // Отправляем сообщение в обычном регистре
//         mp.gui.chat.push(`Вы сели в автомобиль: ${formattedModel}`);

// 		// if (global.menuCheck()) return;
// 		global.menuOpen();
// 		mp.gui.emmit(`window.router.setView("PlayerGasStation");`);
// 		mp.gui.emmit(`window.petrolprice(${JSON.stringify(price)}, ${JSON.stringify(id)}, ${JSON.stringify(fuel)}, ${JSON.stringify(formattedModel)}, ${JSON.stringify(maxfuel)});`);
// 		gm.discord(translateText("Заправляется"));
// 	}
// 	catch (e) 
// 	{
// 		CustomEvent.callServer("client_trycatch", "vehicle/petrol", "openPetrol", e.toString());
// 	}
// });

CustomEvent.register("playerEnterVehicle1111", (vehicle, seat) => {
	let model = mp.game.vehicle.getDisplayNameFromVehicleModel(vehicle.model);
	// Отправляем сообщение в обычном регистре
	mp.gui.chat.push(`Вы сели в автомобиль: ${model.charAt(0).toUpperCase() + model.slice(1).toLowerCase()}`);

});

CustomEvent.register('client.gasinfo', (price, id, fuel, datainfo, maxfuel) => {
	try
	{
		mp.gui.emmit(`window.petrolprice(${JSON.stringify(price)}, ${JSON.stringify(id)}, ${JSON.stringify(fuel)}, ${JSON.stringify(datainfo)}, ${JSON.stringify(maxfuel)});`);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "vehicle/petrol", "openPetrol", e.toString());
	}
});

CustomEvent.register('petrol', (data) => {
	try
	{
		CustomEvent.callServer('petrol', data);
		CustomEvent.callServer('server.aqua.gasifo');
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "vehicle/petrol", "petrol", e.toString());
	}
});

CustomEvent.register('petrol.full', () => {
	try
	{
		CustomEvent.callServer('petrol', 9999);
		CustomEvent.callServer('server.aqua.gasifo');
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "vehicle/petrol", "petrol.full", e.toString());
	}
});

CustomEvent.register('petrol.gov', () => {
	try
	{
		CustomEvent.callServer('petrol', 99999);
		CustomEvent.callServer('server.aqua.gasifo');
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "vehicle/petrol", "petrol.gov", e.toString());
	}
});

CustomEvent.register('closePetrol', () => {
	try
	{
		global.menuClose();
		mp.gui.emmit(`window.router.setHud();`);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "vehicle/petrol", "closePetrol", e.toString());
	}
});