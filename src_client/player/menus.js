import CustomEvent from "../utils/customEvents/eventsHandler";
global.menuOpened = true;
let timeMenuPause = 0;

global.menuCheck = () => {
    if (global.menuOpened || mp.game.ui.isPauseMenuActive() || global.isBind || global.isSartMetro/* || timeMenuPause > Date.now()*/) return true;
    return false;
};

global.awaitMenuCheck = () => new Promise(async (resolve, reject) => {
    try {
        if (!global.menuCheck())
            return resolve();
        let d = 0;
        while (global.menuCheck()) {
            if (d > 5000) return resolve(translateText("Ошибка awaitMenuCheck."));
            d++;
            await global.wait (0);
        }
        return resolve();
    } 
    catch (e) 
    {
		CustomEvent.callServer("client_trycatch", "player/menus", "render", `${e}`);
        resolve();
    }
});

let isControls = false;
global.menuOpen = function (_isControls = false) {
    mp.gui.cursor.visible = true;

    if (_isControls)
        mp.gui.cursor.show(false, true);

    isControls = _isControls;
    global.menuOpened = true;

    //CustomEvent.call('notify', 4, 9, translateText("Слишком быстро"), 3000);
}

global.menuClose = function () {
    mp.gui.cursor.show(true, true);

    mp.gui.cursor.visible = false;
    global.discordDefault ()
    global.menuOpened = false;
    isControls = false;
    global.isPopup = false;
}
/*
CustomEvent.register(global.renderName ["1s"], () => {
    if (mp.gui.cursor.visible && mp.game.ui.isPauseMenuActive()) {
        mp.gui.cursor.show(true, true);
        mp.gui.cursor.visible = false;
        mp.game.ui.setPauseMenuActive(false);

        mp.gui.emmit(`console.log ('renderName - ${mp.gui.cursor.visible} - ${mp.game.ui.isPauseMenuActive()}')`);
    }
});
*/

CustomEvent.register("render", () => {
    if (global.menuOpened && mp.game.ui.isPauseMenuActive())
        mp.game.ui.setPauseMenuActive(false);
    else if (global.ANTIANIM)
        mp.game.controls.disableControlAction(0, global.Inputs.LOOK_BEHIND, true);

    if (isControls) {
        mp.game.controls.disableAllControlActions(0);

        mp.game.controls.enableControlAction(0, global.Inputs.MOVE_LR, true);
        mp.game.controls.enableControlAction(0, global.Inputs.MOVE_UD, true);
        mp.game.controls.enableControlAction(0, global.Inputs.MOVE_UP_ONLY, true);
        mp.game.controls.enableControlAction(0, global.Inputs.MOVE_DOWN_ONLY, true);
        mp.game.controls.enableControlAction(0, global.Inputs.MOVE_LEFT_ONLY, true);
        mp.game.controls.enableControlAction(0, global.Inputs.MOVE_RIGHT_ONLY, true);
        mp.game.controls.enableControlAction(0, global.Inputs.JUMP, true);

        mp.game.controls.enableControlAction(0, global.Inputs.VEH_MOVE_LR, true);
        mp.game.controls.enableControlAction(0, global.Inputs.VEH_MOVE_UD, true);
        mp.game.controls.enableControlAction(0, global.Inputs.VEH_ACCELERATE, true);
        mp.game.controls.enableControlAction(0, global.Inputs.VEH_BRAKE, true);
        mp.game.controls.enableControlAction(0, global.Inputs.VEH_HANDBRAKE, true);

        if (mp.keys.isDown(global.Keys.VK_RBUTTON)) {
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_LR, true);
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_UD, true);
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_UP_ONLY, true);
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_DOWN_ONLY, true);
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_LEFT_ONLY, true);
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_RIGHT_ONLY, true);
        }
    }
});

/*CustomEvent.register("playerQuit", (player, exitType, reason) => {
    if (player.name === global.localplayer.name) {
        global.menuClose();
    }
});*/


var openedUserMenu = false;

//===========================================================

// mp.keys.bind(Keys.VK_F2, false, () => {
// 	if (global.menuCheck() || !global.loggedin || global.menuOpened || global.cuffed || global.chatActive || global.editing) return;
// 	if(!openedUserMenu) CustomEvent.callServer("server::playermenu:open");
//   else CustomEvent.call("client::playermenu:close")
//   browser.active = false;
// });
/*
global.binderFunctions.openPlayerMenuf2 = () => {// M key
  if (global.menuCheck() || !global.loggedin || global.menuOpened || global.cuffed || global.chatActive || global.editing) return;
	if(!openedUserMenu) CustomEvent.callServer("server::playermenu:open");
  else CustomEvent.call("client::playermenu:close")
  CustomEvent.call(clientName + "open")
};
*/
CustomEvent.register('client::playermenu:open', (a, b, c, d, e, f, g, h, i, j, k, l, m, n, o, p, q, r, s, t, u, v, w, x) => {
  if (global.menuCheck() || global.menuOpened || global.cuffed || global.chatActive || global.editing) return;
	mp.gui.emitBrowser(`UserMenu.Opened = true; UserMenu.PlayerData.CashMoney = ${a}; UserMenu.PlayerData.BankMoney = ${b}; UserMenu.PlayerData.RegisterDate = '${c}'; UserMenu.PlayerData.Level.Current = ${d}; UserMenu.PlayerData.Level.Exp = ${e}; UserMenu.PlayerData.InGameTime = '${f}'; UserMenu.PlayerData.House.Name = '${g}'; UserMenu.PlayerData.Organization.Name = '${h}'; UserMenu.PlayerData.Organization.NameRank = '${i}'; UserMenu.PlayerData.Work.Name = '${j}'; UserMenu.PlayerData.Work.NameRank = '${j}'; UserMenu.PlayerData.Premium.Name = '${k}'; UserMenu.PlayerData.Premium.UntilDate = '${l}'; UserMenu.OrleanPoints = '${m}'; UserMenu.Login = '${n}';UserMenu.AdminLVL = '${q}';UserMenu.StaticID = '${r}';UserMenu.PlayerData.MoneyLog.Earned = '${u}'; UserMenu.Vehicles=${w}; UserMenu.AquaCoins=${x};`); 
    openedUserMenu = true;
  	global.menuOpen(false);
    CustomEvent.call("showHUD", false);
});

CustomEvent.register('client::donate:open.svelte', () => {
  CustomEvent.call("client::playermenu:close")
  openedUserMenu = false;
  mp.gui.emmit(`window.router.setHud();`);
  CustomEvent.call("showHUD", false);
  browser.active = true;
  mp.gui.cursor.show(true, true);
});


// mp.gui.cursor.show(true, true);

const getJobSkillsInfo = (skillsData, nextLevelsData, currentLevelsInfo) => {
	if (!skillsData || !nextLevelsData || !currentLevelsInfo)
		return;

	if (skillsData.length < 1) return;

	let jobSkillsInfo = [
		{
			name: translateText("Электрик"),
			max: 15000,
			nextLevel: 700,
			currentLevel: 0,
			current: 0
		},
		{
			name: translateText("Газонокосильщик"),
			max: 40000,
			nextLevel: 2000,
			currentLevel: 0,
			current: 0
		},
		{
			name: translateText("Почтальон"),
			max: 4000,
			nextLevel: 200,
			currentLevel: 0,
			current: 0
		},
		{
			name: translateText("Водитель автобуса"),
			max: 70000,
			nextLevel: 3000,
			currentLevel: 0,
			current: 0
		},
		{
			name: translateText("Автомеханик"),
			max: 250,
			nextLevel: 10,
			currentLevel: 0,
			current: 0
		},
		{
			name: translateText("Дальнобойщик"),
			max: 700,
			nextLevel: 30,
			currentLevel: 0,
			current: 0
		},
		{
			name: translateText("Инкассатор"),
			max: 3000,
			nextLevel: 150,
			currentLevel: 0,
			current: 0
		}
	];

	for (let i = 0; i < jobSkillsInfo.length; i++) {
		if (skillsData[i] !== undefined) {
			jobSkillsInfo[i].current = skillsData[i];
		}

		if (nextLevelsData[i] !== undefined) {
			jobSkillsInfo[i].nextLevel = nextLevelsData[i];
		}

		if (currentLevelsInfo[i] !== undefined) {
			jobSkillsInfo[i].currentLevel = currentLevelsInfo[i];
		}
	}

	return jobSkillsInfo;
}

const getStatsData = (json) => {
	json = JSON.parse (json);

	return {
		Login: json[0],
		VipLvl: json[1],
		VipDate: json[2],
		Warns: json[3],
		Unwarn: json[4],
		TodayTime: json[5],
		MonthTime: json[6],
		YearTime: json[7],
		TotalTime: json[8],
		//
		jobSkillsInfo: getJobSkillsInfo (json[9], json[10], json[11]),
		//
		Name: json[12],
		isAdmin: json[13],
		WeddingName: json[14],
		Gender: json[15],
		LVL: json[16],
		EXP: json[17],
		Sim: json[18],
		WorkID: json[19],
		FractionID: json[20],
		FractionLVL: json[21],
		OrganizationID: json[22],
		OrganizationLVL: json[23],
		UUID: json[24],
		Bank: json[25],
		BankMoney: json[26],
		Money: json[27],
		CreateDate: json[28],
		//
		houseId: json[29],
		houseType: json[30],
		houseCash: json[31],
		houseCopiesHour: json[32],
		housePaid: json[33],
		maxcars: json[34],
		//
		BizId: json[35],
		BizCash: json[36],
		BizCopiesHour: json[37],
		BizPaid: json[38],
		//
		Licenses: json[39],
		Wanted: json[40],
	}
}

CustomEvent.register('client::playermenu:data', (json) => {
  const characterData = getStatsData (json);
  mp.gui.emitBrowser(`UserMenu.OtherData('${JSON.stringify(characterData)}')`);
})

CustomEvent.register("client::donate:buyClothes", (model) => {
    CustomEvent.callServer("server::donate:buyClothes", model)
});

CustomEvent.register('client::playermenu:close', () => {
	mp.gui.emitBrowser(`UserMenu.Opened = false; UserMenu.Reset();`);
    openedUserMenu = false;
	global.menuClose(false);
    CustomEvent.call("showHUD", true);
});
global.sleep = function(ms) {
  return new Promise(resolve => setTimeout(resolve, ms));
}

/*
CustomEvent.register('client.donate.open.cases', async () => {
  mp.gui.emitBrowser(`UserMenu.Opened = false; UserMenu.Reset();`);
  openedUserMenu = false;
  global.menuClose(false);
  CustomEvent.call("showHUD", true);
  await global.sleep(50)
  global.menuOpen();
  mp.gui.emmit(`window.router.setView('DonateMain')`);
  mp.gui.emmit(`window.listernEvent ('client.donate.setCases');`);
  gm.discord(translateText("Изучает донат-меню"));
})
*/
CustomEvent.register('client.settings.open', async () => {
  mp.gui.emitBrowser(`UserMenu.Opened = false; UserMenu.Reset();`);
  openedUserMenu = false;
  global.menuClose(false);
  CustomEvent.call("showHUD", true);
  await global.sleep(50)
  global.binderFunctions.GameMenuOpen();
  await global.sleep(500)
  mp.gui.emmit(`window.gameMenuView ("Settings");`);
})

let count = 0;

CustomEvent.register("client.addverts.reward", (stateadverts, timeadverts) => {
  if (count >= 3) {
    console.log("Вы уже выполнили этот код три раза");
    return;
  }
  stateadverts = true;
  CustomEvent.callServer("server.addverts.reward", stateadverts , timeadverts );
  count++;
});

CustomEvent.register('cnslg', (id) => {
  mp.console.logInfo(`${id}`);
});

CustomEvent.register('client::playermenu:update', (key, value) => {
  mp.gui.emitBrowser(`UserMenu.${key} = ${value}`);
});

CustomEvent.register('client::promocode:logic', (a,b) => {
  CustomEvent.callServer('server::promocode:logic', a,b);
});

CustomEvent.register("client::donate:buyShark", (coins) => {
  CustomEvent.callServer("server::donate:buyShark", coins)
});

//CustomEvent.register("client::donate:buyCar", (model) => {
//  CustomEvent.callServer("server::donate:buyCar", model)
//});

CustomEvent.register("client::donate:buyPrem", (coins) => {
  CustomEvent.callServer("server::donate:buyPrem", coins)
});


CustomEvent.register("client::donate:buyPacket", (coins) => {
  CustomEvent.callServer("server::donate:buyPacket", coins)
});


var bool = false;
var openTab = false;/*
mp.keys.bind(Keys.VK_DOWN, true, () => {
    if (!global.loggedin || global.chatActive || global.editing || global.menuCheck() && !openTab || global.cuffed || mp.players.local.isFalling() || mp.players.local.isShooting() || mp.players.local.isSwimming() || mp.players.local.isSwimmingUnderWater()) return;
    if (openTab) {
        openTab = false;
        mp.gui.emitBrowser(`wrapper.active = false`);
        mp.gui.emitBrowser(`wrapper.page = 0`);
        mp.gui.emitBrowser(`wrapper.fracPage = 0`);
        mp.gui.emitBrowser(`wrapper.Exit();`);
        mp.gui.cursor.visible = false;
        global.menuClose();
        CustomEvent.call("showHUD", true);
    } else {
        if (global.menuCheck()) return;
        mp.gui.emitBrowser(`wrapper.page = 0`);
        mp.gui.emitBrowser(`wrapper.fracPage = 0`);
        mp.gui.emitBrowser(`wrapper.active = true`);
        CustomEvent.callServer("openipad");
        openTab = true;
        CustomEvent.call("showHUD", false);
        mp.gui.cursor.visible = true;
        global.menuOpen(false);
    }
});
*/
var tabletstatus = {
	area: null
}

CustomEvent.register('lockhouse', function() {
    CustomEvent.callServer('lockhouse');
});

CustomEvent.register('unlockhouse', function() {
    CustomEvent.callServer('unlockhouse');
});

CustomEvent.register('giveuvol', function(uuid) {
  CustomEvent.callServer('server.frac.main.deletePlayer', uuid);
});

CustomEvent.register('uprankk', function(uuid, rank) {
  CustomEvent.callServer('server.frac.main.updatePlayerRank', uuid, rank);
});

CustomEvent.register('client::givefracwarn', function(namefa) {
    CustomEvent.callServer('server::givefracwarn', namefa);
});

CustomEvent.register('client::takefracwarn', function(namefa) {
    CustomEvent.callServer('server::takefracwarn', namefa);
});

CustomEvent.register("giveuvol", (act, data1, data2, data3) => {
    CustomEvent.callServer("giveuvol", act, data1, data2, data3);
});

CustomEvent.register('client::givefracprem', function(a, b, c) {
    CustomEvent.callServer('server::givefracprem', a, b, c);
});

CustomEvent.register("client.ipad.plusFracMoney", (a) => {
    CustomEvent.callServer('server.ipad.plusFracMoney', a);
});

CustomEvent.register("client.ipad.minusFracMoney", (a) => {
    CustomEvent.callServer('server.ipad.minusFracMoney', a);
});

CustomEvent.register('client::openipad', (namesended, fracyes, fracname, fraclvlname, houseyes, houseprice, garagem, houseid, houseroom, housePosX, housePosY, housePosZ, houselocked, maxfracrank, fractionMoney) => {
    mp.console.logInfo("client");
    var split = namesended.split("_");
    var playerName = split[0] + " " + split[1];
    if(houseyes != false) {
      var street =  mp.game.pathfind.getStreetNameAtCoord(housePosX, housePosY, housePosX, 0, 0);
      mp.gui.emitBrowser(`wrapper.housestreet = '${mp.game.ui.getStreetNameFromHashKey(street.streetName)}'`);
      
      let area  = mp.game.zone.getNameOfZone(housePosX, housePosY, housePosZ);
      tabletstatus.area = area; 
      mp.gui.emitBrowser(`wrapper.housearea ='${mp.game.ui.getLabelText(tabletstatus.area)}'`);
    }
    mp.console.logInfo("client 2");
    mp.gui.emitBrowser(`wrapper.nameuser = ${JSON.stringify(playerName)}`);
    mp.gui.emitBrowser(`wrapper.fracyes = ${JSON.stringify(fracyes)}`);
    mp.gui.emitBrowser(`wrapper.fractionname = ${JSON.stringify(fracname)}`);
    mp.gui.emitBrowser(`wrapper.fraclvlname = ${JSON.stringify(fraclvlname)}`);
    mp.gui.emitBrowser(`wrapper.houseyes = ${JSON.stringify(houseyes)}`);
    mp.gui.emitBrowser(`wrapper.gos = ${JSON.stringify(houseprice)}`);
    mp.gui.emitBrowser(`wrapper.garagemax = ${JSON.stringify(garagem)}`);
    mp.gui.emitBrowser(`wrapper.houseid = ${JSON.stringify(houseid)}`);
    mp.gui.emitBrowser(`wrapper.roommates = []`);
    mp.gui.emitBrowser(`wrapper.maxfracrank = ${JSON.stringify(maxfracrank)}`);
    mp.gui.emitBrowser(`wrapper.fractionMoney = ${JSON.stringify(fractionMoney)}`);
    if (houselocked == true) mp.gui.emitBrowser(`wrapper.activelock = ${JSON.stringify(houselocked)};wrapper.activeunlock = false`);
    if (houselocked == false) mp.gui.emitBrowser(`wrapper.activelock = false;wrapper.activeunlock = ${JSON.stringify(houselocked)}`);
    mp.console.logInfo("executed");
});

CustomEvent.register("setmempad", (json, count, on, off) => {
    mp.gui.emitBrowser(`wrapper.set('${json}',${count},${on},${off});`);
  });

CustomEvent.register("setipadfinlogs", (json) => {
    mp.gui.emitBrowser(`wrapper.set1('${json}');`);
});