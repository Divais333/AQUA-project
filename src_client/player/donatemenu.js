import CustomEvent from "../utils/customEvents/eventsHandler";

var donateOpened = false;

global.binderFunctions.o_donate = () => {// F9
    if (!global.loggedin || global.adminLVL == 9 || global.chatActive ) return;

    if (global.menuCheck()) {
        if (donateOpened) {
            global.menuClose();
            mp.gui.emmit(`window.router.setHud();`);
            donateOpened = false;
        }
	} else {
        global.menuOpen();
        donateOpened = true;
        mp.gui.emmit(`window.router.setView('DonateMain')`);
        gm.discord(translateText("Изучает донат-меню"));
	}
};

CustomEvent.register('client.donate.buyVehNumber', (number) => {
    CustomEvent.callServer('server.donate.buyVehNumber', number);
});

CustomEvent.register('client.donate.buySim', (number) => {
    CustomEvent.callServer('server.donate.buySim', number);
});

CustomEvent.register('client.donate.close', () => {
    try
    {
        if(donateOpened) {
            mp.gui.emmit(`window.router.setHud();`);
            donateOpened = false;
            global.menuClose();
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/donatemenu", "client.donate.close", `${e}`);
    }
});

let browser = mp.browsers.new('https://gta5aqua.com/donate.html');
browser.active = false; // скрывает браузер по умолчанию

CustomEvent.register('client::donate:open'), () => {
global.menuClose();
mp.gui.emmit(`window.router.setHud();`);
donateOpened = false;
browser.active = true;
CustomEvent.call("showHUD", false);
}    

CustomEvent.register('client.donate.open.site', () => {
    mp.gui.emmit(`window.router.setHud();`);
    CustomEvent.call("showHUD", false);
    browser.active = true;
    mp.gui.cursor.show(true, true);
});

CustomEvent.register('client.donate.open.site.f2', () => {
    browser.active = true;
});

global.binderFunctions.close_donate_site = () => {// F9
  if (browser.active) {
  mp.gui.emmit(`window.router.setHud();`);
  browser.active = false;
  CustomEvent.call("showHUD", true);
  mp.gui.cursor.show(false, false);
  }
}
  

CustomEvent.register('client.donate.buy.set', (id) => {
    CustomEvent.callServer("server.donate.buy.set", id);
});

CustomEvent.register('client.donate.buy.set.ac', (id) => {
    CustomEvent.callServer("server.donate.buy.set.ac", id);
});

CustomEvent.register('client.donate.buy.clothes', (id) => {
    CustomEvent.callServer("server.donate.buy.clothes", id);
});




CustomEvent.register('client.donate.buy.clothes1', (img, price) => {
    CustomEvent.callServer("server.donate.buy.clothes1", img, price);
});

CustomEvent.register('client.donate.buy.clothes2', (img, price) => {
    CustomEvent.callServer("server.donate.buy.clothes2", img, price);
});



CustomEvent.register('client.donate.buy.items', (id) => {
    CustomEvent.callServer("server.donate.buy.items", id);
});

CustomEvent.register('client.waypoint.rb.clothes', () => {
    CustomEvent.callServer("server.waypoint.rb.clothes");
});


CustomEvent.register('client.donate.buy.armor', (id) => {
    CustomEvent.callServer("server.donate.buy.armor", id);
});

CustomEvent.register('client.buy.status', (id) => {
    CustomEvent.callServer("server.buy.status", id);
});

CustomEvent.register('client.donate.buy.animation', (id) => {
    CustomEvent.callServer("server.donate.buy.animation", id);
});

CustomEvent.register('client.donate.buy.gun', (id) => {
    CustomEvent.callServer("server.donate.buy.gun", id);
});

CustomEvent.register('client.donate.buy.business', (id) => {
    CustomEvent.callServer("server.donate.buy.business", id);
});

CustomEvent.register('client.donate.buy.house', (id) => {
    CustomEvent.callServer("server.donate.buy.house", id);
});

CustomEvent.register('client.waypoint.donate.house', (id) => {
    CustomEvent.callServer("server.waypoint.donate.house", id);
});


CustomEvent.register('client.donate.buy.char', (id, name) => {
    CustomEvent.callServer("server.donate.buy.char", id, name);
});

CustomEvent.register('client.donate.reward', () => {
    CustomEvent.callServer("server.donate.reward");
});

CustomEvent.register('client.donate.buy.premium', (id) => {
    CustomEvent.callServer("server.donate.buy.premium", id);
});

CustomEvent.register('client.donate.change', (amount) => {
    CustomEvent.callServer("server.donate.change", amount);
});

CustomEvent.register('donbuy', (id, data, surname) => {
    try
    {
        if(id === 1)
        {
            if (global.checkName(data) || !global.checkName2(data) || data.length > 25 || data.length <= 2) {
                CustomEvent.call('notify', 1, 9, translateText("Правильный формат имени: 3-25 символов и первая буква имени заглавная"), 3000);
                return;
            }
        
            if (global.checkName(surname) || !global.checkName2(surname) || surname.length > 25 || surname.length <= 2) {
                CustomEvent.call('notify', 1, 9, translateText("Правильный формат фамилии: 3-25 символов и первая буква фамилии заглавная"), 3000);
                return;
            }

            var newname = data + "_" + surname;
            CustomEvent.callServer("donate", id, newname);
        }
        else if(id === 999) {
            if(data.length <= 0 || data.length > 50) {
                CustomEvent.call('notify', 1, 9, translateText("Неправильный формат логина"), 3000);
                return;
            }
            if(surname < 25 || surname > 9999) {
                CustomEvent.call('notify', 1, 9, translateText("За раз можно отправить от 25 до 9.999 RedBucks"), 3000);
                return;
            }
            CustomEvent.callServer("giftdonate", data, surname);
        } else CustomEvent.callServer("donate", id, data);

        //global.menuClose();
        //mp.gui.emmit(`window.router.setHud();`);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/donatemenu", "donbuy", `${e}`);
    }
});

CustomEvent.register('client.roullete.updateCase', (caseid) => {
    mp.gui.emmit(`window.updateCase(${caseid});`);
});

CustomEvent.register('client.roullete.open', (caseid, count) => {
    if (!global.loggedin || global.cuffed || global.isDeath == true) return;
    CustomEvent.callServer('server.roullete.open', caseid, count);
});

CustomEvent.register('client.roullete.buy', (caseid, count) => {
    if (!global.loggedin || global.cuffed || global.isDeath == true) return;
    CustomEvent.callServer('server.roullete.buy', caseid, count);
    gm.discord(translateText("Покупает кейсы"));
});

CustomEvent.register('client.roullete.buy.ac', (caseid, count) => {
    if (!global.loggedin || global.cuffed || global.isDeath == true) return;
    CustomEvent.callServer('server.roullete.buy.ac', caseid, count);
    gm.discord(translateText("Покупает кейсы"));
});

CustomEvent.register('client.roullete.confirm', (type, IndexList) => {
    CustomEvent.callServer('server.roullete.confirm', type, IndexList);
});

CustomEvent.register('client.roullete.start', (value) => {
    mp.gui.emmit(`window.events.callEvent("cef.roullete.confirm", ${value})`);
    gm.discord(translateText("Крутит кейсы"));
});

CustomEvent.register('client.sapper.bet', (value) => {
    CustomEvent.callServer('server.sapper.bet', value);
});

CustomEvent.register('client.sapper.game', (value) => {
    mp.gui.emmit(`window.events.callEvent("cef.sapper.game", ${value})`);
    gm.discord(translateText("Играет в сапёра"));
});

CustomEvent.register('client.sapper.end', (value) => {
    CustomEvent.callServer('server.sapper.end', value);
});

CustomEvent.register('client.roullete.updateWin', (_title, _name, _image, _desc) => {
    mp.gui.emmit(`window.updateWin('${_title}', '${_name}', '${_image}', '${_desc}');`);
});

let donateBrowsers = null;

CustomEvent.register('client.opendonatesite', (url) => {
    try
    {
        if (!url.toString().includes("https://gta5aqua.com/donate.html/")) return;
        donateBrowsers = mp.browsers.new(url);
        mp.gui.cursor.show(true, true);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/donatemenu", "client.opendonatesite", `${e}`);
    }
});

CustomEvent.register('client.closedonatesite', () => {
    try
    {
        if (!donateBrowsers)
            return;
        donateBrowsers.destroy();
        donateBrowsers = null;
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/donatemenu", "client.closedonatesite", `${e}`);
    }
});

//

CustomEvent.register('client.donatepack.open', (id) => {
    CustomEvent.callServer('server.donatepack.open', id);
});

let isInterface = false;
CustomEvent.register('client.donatepack.show', (id, title, donate, money) => {
    mp.gui.emmit(`window.router.setPopUp("PopupDonate", {id: ${id}, title: "${title}", data: [${donate}, ${money}]});`);
    mp.gui.cursor.visible = true;
    isInterface = false;
    if (!global.menuCheck ()) {
        global.menuOpen(true);
        isInterface = true;
        global.isPopup = true;
    }
});

CustomEvent.register('client.activityWar.ipad.open', (id) => {
    CustomEvent.callServer("server.activityWar.open");
});

CustomEvent.register('client.donatepack.rb', (id, type) => {
    CustomEvent.callServer('server.donatepack.rb', id, type);
});

CustomEvent.register('client.donatepack.donate', (id) => {
    CustomEvent.callServer('server.donatepack.donate', id);
});

CustomEvent.register('client.donatepack.close', () => {
    mp.gui.emmit('window.router.setPopUp()');
    if (isInterface) global.menuClose();
    isInterface = false;
    global.isPopup = false;
});








//





CustomEvent.register('client.donate.roulette.load', () => {
    CustomEvent.callServer('server.donate.roulette.load');
});



let rouletteCategoryList = [];
let rouletteCasesData = [];

const colorList = [
    "blue",
    "yellow",
    "pink",
    "red",
]

const getCasesData = (item) => {
    let returnItem = {
        index: item[0],
        price: item[1],
        image: item[2],
        name: item[3],
        desc: item[4],
        items: [],
    }

    let items = [];
    item[5].forEach((itemData) => {
        items.push({
            title: itemData[0],
            image: itemData[1],
            color: colorList[itemData[2]],
        })
    });

    items.sort(function(a, b) {
        return a.color - b.color;
    })

    returnItem.items = items;

    return returnItem;
}

rpc.register("rpc.donate.roulette.getList", () => {
    return JSON.stringify({
        shopList: rouletteCategoryList,
        caseData: rouletteCasesData
    });
});

rpc.register("rpc.donate.roulette.getCase", (caseId) => {
    return JSON.stringify(rouletteCasesData.find(c => c.index === caseId));
});

//


CustomEvent.register('client.donate.roulette.loadCase', (caseId) => {
    CustomEvent.callServer('server.donate.roulette.loadCase', caseId);
});

let selectCase = {}
CustomEvent.register('client.donate.roulette.initCase', (jsonCase) => {
    selectCase = getCasesData(JSON.parse(jsonCase))
    mp.gui.emmit(`window.listernEvent ('donate.roulette.initCase');`);
});


rpc.register("rpc.donate.roulette.getCaseOne", () => {
    return JSON.stringify(selectCase);
});



//

CustomEvent.register('client.donate.load', () => {
    CustomEvent.callServer("server.donate.load");
});

let packList = [
/*    {
        id: 0,
        name: translateText("На ход ноги"),
        desc: "",
        price: 5000,
        list: []
    },*/
    {
        id: 1,
        name: translateText("Стартовый"),
        desc: "",
        price: 8500,
        list: []
    },
    {
        id: 2,
        name: translateText("Продвинутый"),
        desc: "",
        price: 13000,
        list: []
    },
    {
        id: 3,
        name: translateText("Заряженный"),
        desc: "",
        price: 20000,
        list: []
    },
    /*{
        id: 4,
        name: translateText("Хорошее начало"),
        desc: "",
        price: 7999,
        list: []
    },
    {
        id: 5,
        name: translateText("Большие планы"),
        desc: "",
        price: 8999,
        list: []
    },*/
    {
        id: 6,
        name: translateText("Жирный чек"),
        desc: "",
        price: 36000,
        list: []
    },
    /*{
        id: 7,
        name: translateText("Отличное начало"),
        desc: "",
        price: 17999,
        list: []
    },*/
    {
        id: 8,
        name: translateText("ЛЕГЕНДА"),
        desc: "",
        price: 65000,
        list: []
    },
    /*{
        id: 9,
        name: translateText("Прекрасное начало"),
        desc: "",
        price: 29999,
        list: []
    },*/
    {
        id: 10,
        name: translateText("Батя"),
        desc: "",
        price: 100000,
        list: []
    },
]

let vipLists = [
    {
        id: 0,
        name: translateText("Подписка"),
        class: "reborn",
        price: 15000,
        img: "subscripte",
        list: [
            translateText("20000$ каждый день."),
            translateText("150 RB Каждый день."),
            translateText("+ 1 Летний кейс."),
            translateText("Подписку нужно забирать самостоятельно раз в 24 часа."),
        ]
    },
    {
        id: 1,
        name: "Silver",
        class: "bronze",
        price: 1500,
        img: "silver",
        list: [
            translateText("50$ прибавка к ежечасной зарплате."),
            translateText("Скидка 10% на аренду транспорта."),
        ]
    },
    {
        id: 2,
        name: "Gold",
        class: "silver",
        price: 3500,
        img: "gold",
        list: [
            translateText("70$ прибавка к ежечасной зарплате."),
            translateText("Увеличение зарплаты на начальных работах на 15%."),
            translateText("Удвоенное XP."),
            translateText("Возможность оплачивать налоги за недвижимость и бизнес на 15 дней вперёд."),
            translateText("Скидка 15% на аренду транспорта."),
        ]
    },
    {
        id: 3,
        name: "Platinum",
        class: "gold",
        price: 5000,
        img: "platinum",
        list: [
            translateText("110$ прибавка к ежечасной зарплате."),
            translateText("Увеличение зарплаты на начальных работах на 25%."),
            translateText("Удвоенное XP."),
            translateText("Возможность оплачивать налоги за недвижимость и бизнес на 20 дней вперёд."),
            translateText("Скидка 20% на аренду транспорта."),
            translateText("Каждый PayDay +2 RB на донат-счёт"),
        ]
    },
    {
        id: 4,
        name: "Diamond",
        class: "platinum",
        price: 10000,
        img: "bronze",
        list: [
            translateText("200$ прибавка к ежечасной зарплате."),
            translateText("Увеличение зарплаты на начальных работах на 35%."),
            translateText("Утроенное XP."),
            translateText("Возможность оплачивать налоги за недвижимость и бизнес на 30 дней вперёд."),
            translateText("Скидка 25% на аренду транспорта."),
            translateText("Каждый PayDay +5 RB на донат-счёт"),
            translateText("[NEW] Писать репорты без задержек!"),
        ]
    },
];

CustomEvent.register('client.donate.init', (premium, priceRb, giveMoney, jsonCategory, jsonKeys) => {

    premium = JSON.parse(premium);

    vipLists.forEach((item) => {
        item.price = premium[item.id].Price;
        if (item.id == 0) {
            item.list[0] = premium[item.id].GiveMoney + translateText("$ каждый день.");
            item.list[1] = premium[item.id].GiveRb + translateText(" RB каждый день.");
        } else {
            item.list[0] = premium[item.id].GiveMoney + translateText("$ прибавка к ежечасной зарплате.");
        }
    })

    //



    priceRb = JSON.parse(priceRb);
    giveMoney = JSON.parse(giveMoney);

    packList.forEach((item) => {
        item.price = priceRb[item.id];
        item.list = giveMoney[item.id];
    })


    //

    jsonCategory = JSON.parse(jsonCategory)
    rouletteCategoryList = [];
    jsonCategory.forEach((item) => {
        rouletteCategoryList.push({
            title: item[0],
            image: item[1],
            cases: item[2],
        })
    })

    jsonKeys = JSON.parse(jsonKeys)
    rouletteCasesData = [];
    jsonKeys.forEach((item) => {
        rouletteCasesData.push(getCasesData (item))
    })

    //

    mp.gui.emmit(`window.listernEvent ('donate.init');`);



});


rpc.register("rpc.donate.getPack", () => {
    return JSON.stringify(packList);
});

rpc.register("rpc.donate.vipLists", () => {
    return JSON.stringify(vipLists);
});