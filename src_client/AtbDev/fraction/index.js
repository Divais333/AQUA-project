
import CustomEvent from "../../utils/customEvents/eventsHandler";



// CustomEvent.register("cef:client:submitItems", (items) => {
//     items.forEach(item => {
//         mp.console.logInfo(`Received: id=${item.id}, name=${item.name}`);
//         CustomEvent.callServer("server.submitItems", item.id, item.name);
//     });
// });


// CustomEvent.register("cef:client:submitItems", (items) => {
//     mp.console.logInfo(`Received items: ${JSON.stringify(items)}`);
//     mp.console.logInfo(`Received items: ${items}`);
//     const ids = items.map(item => item.id);
//     const names = items.map(item => item.name);

//     mp.console.logInfo(`Received IDs: ${JSON.stringify(ids)}`);
//     mp.console.logInfo(`Received Names: ${JSON.stringify(names)}`);
//     mp.console.logInfo(`Received IDs: ${ids}`);
//     mp.console.logInfo(`Received Names: ${names}`);

//     CustomEvent.callServer("server.submitItems", ids, names);
// });

CustomEvent.register("cef:client:submitItems", (a, b, c, w, v) => {
    CustomEvent.callServer("server.submitItems", a, b, c, w, v);
});



CustomEvent.register("client.open.disposal", (jsonData) => {
    try {
        global.menuOpen(true);
        mp.gui.emmit(`window.router.setView('ItemHanding');`);
        mp.gui.emmit(`window.updateItems(${jsonData})`);
        
        
        // Выводим массив items в консоль
       // mp.console.logInfo(JSON.stringify(items, null, 2));  // Используем JSON.stringify с отступами для красивого вывода
    } catch (error) {
        console.error('Error parsing JSON data:', error);
    }
});

CustomEvent.register("client.open.stock.fraction", (jsonData, fractionMaterials) => {
    try {
        global.menuOpen(true);
        mp.gui.emmit(`window.router.setView('Warehouse');`);
        mp.gui.emmit(`window.OpenStockFraction(${jsonData})`);
        mp.gui.emmit(`window.FractionMaterialsBalance(${fractionMaterials})`);
        
        
        // Выводим массив items в консоль
       // mp.console.logInfo(JSON.stringify(items, null, 2));  // Используем JSON.stringify с отступами для красивого вывода
    } catch (error) {
        console.error('Error parsing JSON data:', error);
    }
});

// CustomEvent.register("client.open.disposal", (jsonData) => {
//     try {
//         global.menuOpen(true);
//         mp.gui.emmit(`window.router.setView('ItemHanding');`);
//         mp.gui.emmit(`window.updateItems(${jsonData})`);  // передаем данные как строку JSON
        
//         // Выводим jsonData в консоль (если jsonData строка, можно её сразу вывести)
//       //  mp.console.logInfo(jsonData);  // Выводим строку JSON

//         // Если вы хотите вывести данные как объект с отступами:
//        // const parsedData = JSON.parse(jsonData); // Парсим строку в объект
//         //mp.console.logInfo(JSON.stringify(parsedData, null, 2));  // Форматируем вывод объекта
//     } catch (error) {
//         console.error('Error parsing JSON data:', error);
//     }
// });
