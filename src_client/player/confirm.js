import CustomEvent from "../utils/customEvents/eventsHandler";

var text = "";
var canback = "";

let isInterface = false;
global.openDialog = () => {
    mp.gui.emmit(`window.router.setPopUp("PopupConfirm", {title: "${translateText("Подтверждение")}", text: "${text}"});`);
    mp.gui.cursor.visible = true;
    isInterface = false;    
    if (!global.menuOpened) {
        global.menuOpen(true);
        isInterface = true;
        global.isPopup = true;
    }
    //CustomEvent.call('startScreenEffect', "MenuMGHeistIn", 1, true);
}

global.closeDialog = () => {
    mp.gui.emmit('window.router.setPopUp()');

    if (isInterface)
        global.menuClose();
    else if (isOpenPopupList)
        CustomEvent.callServer('popup.list.callback', null);

    isInterface = false;
    global.isPopup = false;
    isOpenPopupList = false;
    //CustomEvent.call('stopScreenEffect', "MenuMGHeistIn");
}

CustomEvent.register('openDialog', (cback, ctext) => {
    // Добавить title!!!
    canback = cback;
    text = ctext;
    global.openDialog();
})

CustomEvent.register('client:OnDialogCallback', (state) => {
    if (canback == 'tuningbuy') CustomEvent.call('client.custom.sbuy', state);
    else CustomEvent.callServer('dialogCallback', canback, state);
    global.closeDialog();
})

//

// CustomEvent.register('openHospitalDialog', (ctext) => {
//     mp.gui.emmit(`window.router.setPopUp("PopupDeath", {title: "${translateText("Подтверждение")}", text: "${ctext}"});`);
//     mp.gui.cursor.visible = true;
//     isInterface = false;    
//     if (!global.menuOpened) {
//         global.menuOpen(true);
//         gm.discord('Общается с врачами в больнице');
//         isInterface = true;
//         global.isPopup = true;
//     }
// })

CustomEvent.register('openHospitalDialog', (ctext, killer, uuid , weapon , dis) => {
    // mp.gui.chat.push(`Received on client:`);
    // mp.gui.chat.push(`Text: ${ctext}`);
    // mp.gui.chat.push(`Killer: ${killer}`);
    // mp.gui.chat.push(`UUID: ${uuid}`);
    // mp.gui.chat.push(`Weapon: ${weapon}`);
    // mp.gui.chat.push(`Distance: ${dis}`);
    mp.gui.emmit(`window.router.setPopUp("PopupDeath", {title: "${translateText("Подтверждение")}", text: "${ctext}", killer: "${killer}", uuid: "${uuid}", weapon: "${weapon}", dis: "${dis}"});`);
    mp.gui.cursor.visible = true;
    isInterface = false;    
    if (!global.menuOpened) {
        global.menuOpen(true);
        gm.discord('Общается с врачами в больнице');
        isInterface = true;
        global.isPopup = true;
    }
})
CustomEvent.register("client.inventory.InitOtherDataStockMarket", (otherId, otherName, json, maxSlot, itemId, isArmyCar, isMyTent) => {
	mp.gui.emmit(`window.gta5devmenustockitemsmarket(${json})`);
});

// CustomEvent.register("client.inventory.InitOtherDataStockMarket", (otherId, otherName, json, maxSlot, itemId, isArmyCar, isMyTent) => {
//     try {
//         mp.gui.chat.push(`json (raw): ${json}`);
        
//         // Объявляем itemstock как пустой объект
//         let itemstock;

//         // Проверяем, если json существует и не пустой
//         if (json) {
//             try {
//                 // Попробуем разобрать json, если это строка
//                 itemstock = typeof json === "string" ? JSON.parse(json) : json;
//                 mp.gui.chat.push(`json (parsed): ${JSON.stringify(itemstock)}`);
//                 console.log(`json: ${itemstock}`);

//                 // Вызываем emmit с переданным itemstock
//                 mp.gui.emmit(`window.gta5devmenustockitemsmarket(${JSON.stringify(itemstock)})`);
//             } catch (error) {
//                 mp.gui.chat.push(`Error parsing json: ${error.message}`);
//                 console.log(`Error parsing json: ${error.stack}`);
//             }
//         } else {
//             mp.gui.chat.push(`Error: json is empty or undefined`);
//         }
//     } catch (error) {
//         mp.gui.chat.push(`Error: ${error.message}`);
//         console.log(`Error: ${error.stack}`);
//     }
// });



  CustomEvent.register('clien.gta5devmarketload', () => {
       CustomEvent.callServer("server.gta5devmarketload");
      CustomEvent.callServer("server.marketplace.sell.list");
  });

  CustomEvent.register('client.marketplace.sell.list', () => {
   CustomEvent.callServer("server.marketplace.sell.list");
});

CustomEvent.register('client.marketplace.sell.list.car', () => {
    CustomEvent.callServer("server.marketplace.sell.list.car");
 });

// Регистрация события для получения данных с сервера
CustomEvent.register("loadtovar", (jsonData) => {
    try {
        // Парсим JSON данные, полученные с сервера
        const items = JSON.parse(jsonData);

        // Логируем данные для отладки в чат и консоль браузера
       // mp.gui.chat.push(`Received JSON: ${JSON.stringify(items)}`);
      //  console.log(`Received JSON:`, items);

        // Передаем данные на CEF через window.gta5devmenutovar
        mp.gui.emmit(`window.gta5devmenutovar(${JSON.stringify(items)})`);
    } catch (error) {
        // Логируем ошибку парсинга, если она произошла
        console.error('Error parsing JSON data:', error);
    }
});

CustomEvent.register("loadDailyRewards", (jsonData, date, time, jsonDatasocialBlocks) => {
    try {
        // Парсим JSON данные, полученные с сервера
        const items = JSON.parse(jsonData);
        const items1 = JSON.parse(jsonDatasocialBlocks);

        // Логируем данные для отладки в чат и консоль браузера
        global.menuOpen(true);
        mp.gui.emmit(`window.router.setView('DailyReward');`);
        mp.gui.emmit(`window.updateReward(${JSON.stringify(items)})`);
        mp.gui.emmit(`window.updateDateInfo('${date}', '${time}')`);
        mp.gui.emmit(`window.sociallink(${JSON.stringify(items1)})`);
    } catch (error) {
        // Логируем ошибку парсинга, если она произошла
        console.error('Error parsing JSON data:', error);
    }
});


// CustomEvent.register("updateDateInfo", (date, time) => {
//     try {
//         mp.gui.emmit(`window.updateDateInfo('${date}', '${time}')`);
//     } catch (error) {
//         // Логируем ошибку, если она произошла
//         console.error('Error in updateDateInfo:', error);
//     }
// });

CustomEvent.register("client.claim.rewards", (id, currentImageIndex, type) => {  
   CustomEvent.callServer("server.claim.rewards", id, currentImageIndex, type);
});
CustomEvent.register("client.open.link.reward", (id, reward) => {  
    CustomEvent.callServer("server.open.link.reward", id, reward);
 });


CustomEvent.register("client.sell.rewards", (id, currentImageIndex, type) => { 
    CustomEvent.callServer("server.sell.item", id, currentImageIndex, type);
});

CustomEvent.register("client.buy.reward.pass", () => { 
    CustomEvent.callServer("server.buy.reward.pass");
});

CustomEvent.register("client.close.rewards", () => {
    try {

        mp.gui.emmit(`window.router.setHud();`);
        global.menuClose();
    } catch (error) {
    // Логируем ошибку парсинга, если она произошла
    console.error('Error parsing JSON data:', error);
    }
});

// CustomEvent.register("loadDailyRewards", (jsonData) => {
//     try {
//         // Парсим JSON данные, полученные с сервера
//         //const items = JSON.parse(jsonData);

//         // Логируем данные для отладки в чат и консоль браузера
//         mp.gui.chat.push(`Received JSON: ${JSON.stringify(items)}`);
//     //  console.logInfo(`Received JSON:`, items);
//         CustomEvent.callServer("servert.pd", JSON.stringify(items));
//         mp.gui.emmit(`window.router.setView('DailyReward');`);
// //        mp.gui.emmit(`window.updateReward('${jsonData})`);

//         mp.gui.emmit(`window.updateReward('${jsonData})`);
        

//         // Передаем данные на CEF через window.gta5devmenutovar
//        // mp.gui.emmit(`window.gta5devmenutovar(${JSON.stringify(items)})`);
//     } catch (error) {
//         // Логируем ошибку парсинга, если она произошла
//         console.error('Error parsing JSON data:', error);
//     }
// });

// CustomEvent.register("loadDailyRewards", (jsonData) => {
//     try {
//         // Парсим JSON данные, полученные с сервера
//         //const items = JSON.parse(jsonData);

//         // Логируем данные для отладки в чат и консоль браузера
//         mp.gui.chat.push(`Received JSON: ${JSON.stringify(items)}`);
//     //  console.logInfo(`Received JSON:`, items);
//         CustomEvent.callServer("servert.pd", JSON.stringify(items));
//         mp.gui.emmit(`window.router.setView('DailyReward');`);
// //        mp.gui.emmit(`window.updateReward('${jsonData})`);

//         mp.gui.emmit(`window.updateReward('${jsonData})`);
        

//         // Передаем данные на CEF через window.gta5devmenutovar
//        // mp.gui.emmit(`window.gta5devmenutovar(${JSON.stringify(items)})`);
//     } catch (error) {
//         // Логируем ошибку парсинга, если она произошла
//         console.error('Error parsing JSON data:', error);
//     }
// });

CustomEvent.register('client.marketplace.buy.id', (id) => {
    CustomEvent.callServer("server.marketplace.buy.id", id, 10);
});
  
//   CustomEvent.register("tovarselect",(text) => {
//       mp.gui.emmit(`window.gta5devmenutovarselect(${JSON.stringify(text)})`);
//   });

  CustomEvent.register("tovarselect", (jsonData) => {
    try {
        // Парсим JSON данные, полученные с сервера
        const items = JSON.parse(jsonData);

        // Логируем данные для отладки в чат и консоль браузера
     //   mp.gui.chat.push(`Received JSON: ${JSON.stringify(items)}`);
     //   console.log(`Received JSON:`, items);

        // Передаем данные на CEF через window.gta5devmenutovar
        mp.gui.emmit(`window.gta5devmenutovarselect(${JSON.stringify(items)})`);
    } catch (error) {
        // Логируем ошибку парсинга, если она произошла
        console.error('Error parsing JSON data:', error);
    }
});

CustomEvent.register('client.marketplace.myads', () => {
    CustomEvent.callServer("server.marketplace.myads");
});

CustomEvent.register('client.purchase.history', () => {
    CustomEvent.callServer("server.purchase.history");
});

CustomEvent.register('client.like.ads', () => {
    CustomEvent.callServer("server.like.ads");
});

CustomEvent.register('client.marketplace.add.like', (id) => {
    CustomEvent.callServer("server.marketplace.add.like", id);
});

CustomEvent.register('client.marketplace.add.view', (id) => {
    CustomEvent.callServer("server.marketplace.add.view", id);
});


CustomEvent.register('selectitems', (id) => {
      CustomEvent.callServer("server.marketplace.sell.get", id);
  });

//   CustomEvent.register('client.marketplace.sell.car', (itemindex0, itemindex1, itemindex2, priceValItems, textitems, valtime, type) => {
//     mp.gui.chat.push(`Received on client: ${itemindex0} ${itemindex1} ${itemindex2} ${priceValItems} ${textitems} ${valtime} ${type}`);
//     CustomEvent.callServer("server.marketplace.sell.car", itemindex0, itemindex1, itemindex2, priceValItems, textitems, valtime, type);
// });

CustomEvent.register('client.marketplace.sell.car', (itemindex1, itemindex2, priceValItems, textitems, valtime, type) => {
  //mp.gui.chat.push(`Received on client: ${itemindex0} ${itemindex1} ${itemindex2} ${priceValItems} ${textitems} ${valtime} ${type}`);
  CustomEvent.callServer("server.marketplace.sell.car", itemindex1, itemindex2, priceValItems, textitems, valtime, type);
});

CustomEvent.register('client.marketplace.sell.car1', (index) => {
    mp.gui.chat.push(`Received on client: ${index}`);
});

CustomEvent.register('client.marketplace.sell.item', (itemindex, count, priceValItems, textitems, valtime, type, totalprice) => {
    CustomEvent.callServer("server.marketplace.sell", itemindex, count, priceValItems, textitems, valtime, type, totalprice);
                                                        // itemindex, 1, priceValItems, textitems, valtime, type
});


CustomEvent.register('client:OnHospitalDialogCallback', (state) => {
    CustomEvent.callServer('server:OnHospitalDialogCallback', state);
    global.closeDialog();
})


CustomEvent.register('client.start.work.fraction', () => {
    CustomEvent.callServer('server.start.work.fraction', );
})

//list

let isOpenPopupList = false;

CustomEvent.register('popup.list.open', (header, list) => {
    mp.gui.emmit(`window.router.setPopUp("PopupSelect", {title: '${header}', elements: '${list}'});`);
    mp.gui.cursor.visible = true;
    isInterface = false;
    isOpenPopupList = true;
    if (!global.menuOpened) {
        global.menuOpen(true);
        isInterface = true;
        global.isPopup = true;
    }
})

CustomEvent.register('client.clothes.fraction', () => {
    CustomEvent.callServer('server.clothes.fraction');
})

CustomEvent.register('popup.list.selected', (listItem) => {
    CustomEvent.callServer('popup.list.callback', listItem);
    isOpenPopupList = false;
    global.closeDialog ();
})

