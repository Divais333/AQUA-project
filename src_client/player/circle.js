import CustomEvent from "../utils/customEvents/eventsHandler";

global.circleOpen = false;

let selectCategory = "";

const categoryData = {
	//[translateText("Я")]: ["inv", "phone", "fraction_table", "org_table", "anim", "battlepass", "donate"],
	//
	[translateText("Игрок")]: ["sell", "offer", "fraction", "documents", "healMenu", "house", "paired_animations", "family"],
	[translateText("Документы")]: ["passport", "licenses", "idcard", "badge", "lspdbadge", "fibbadge"],
	[translateText("Взаимодействия")]: [ "handshake", "tinter", "givemoney", "bald", "dice" /*, "tradehouse", "tradebiz", "tradecar"*/, "vmuted"/*, "whisper"*/  ],
	[translateText("Парные анимации")]: [ "embrace", "kiss", "paired_five", "paired_slap", "carry_0", "carry_1", "carry_2", "carry_3" ],
	[translateText("Вылечить")]: [ "heal", "epinephrine", "defibrillator" ],
	//
	[translateText("Машина")]: ["hood", "doors", "carinv", "trunkAction", "ticketveh", "breaking_trunk", "veh_fix", "veheject", "vehincar"], 
	[translateText("Взаимодействие с багажником")]: [ "intrunk", "fromtrunk", "newnumber", "ammobox", "trunk"],
	[translateText("В машине")]: ["belt", "hood", "trunk", "doors",/* "streetrace"*/ "SUSPECT", "megafon", "veheject", "vehincar"],
	[translateText("Недвижимость")]: ["sellcar", "sellhouse", "roommate", "invitehouse"],
	[translateText("Фракционное взаимодействие")]: ["sellcar", "sellhouse", "roommate", "invitehouse"],
	["MEGAFON"]: ["LSPD1",  "LSPD2", "LSPD3", "LSPD4", "EMS1", "FIB1", "FIB2", "FIB3", "FIB4", "GOV1", "GOV2", "GOV3", "GOV4", "SANG1", "SANG2", "SANG3", "SANG4", "LSSD1", "LSSD2", "LSSD3", "LSSD4"],
	[translateText("Фракция")]:
	[
		[],
		["leadaway", "handsup", "rob", "robguns", "pocket"],
		["leadaway", "handsup", "rob", "robguns", "pocket"],
		["leadaway", "handsup", "rob", "robguns", "pocket"],
		["leadaway", "handsup", "rob", "robguns", "pocket"],
		["leadaway", "handsup", "rob", "robguns", "pocket"],
		["leadaway", "search"],
		["leadaway", "search", "takegun", "takeillegal", "takemask", "ticket"],
		["sellkit", "offerheal"],
		["leadaway", "search", "takegun", "takeillegal", "takemask"],
		["leadaway", "pocket", "handsup", "rob", "robguns"],
		["leadaway", "pocket", "handsup", "rob", "robguns"],
		["leadaway", "pocket", "handsup", "rob", "robguns"],
		["leadaway", "pocket", "handsup", "rob", "robguns"],
		["leadaway", "search", "takegun"],
		[],
		["leadaway", "rob", "robguns", "pocket"],
		["leadaway", "search", "pocket", "takemask"],
		["leadaway", "search", "takegun", "takeillegal", "takemask", "ticket"],
	],
	[translateText("Семья")]: ["handsup", "rob", "robguns", "pocket", "leadaway"],
	[translateText("Кальян")]: ["use_hookah", "take_hookah"],
	[translateText("Лифт 1")]: ["f_lift_0", "f_lift_1", "f_lift_2", "f_lift_3"],
	[translateText("Лифт 2")]: ["s_lift_0", "s_lift_1", "s_lift_2", "s_lift_3", "s_lift_4"],
	[translateText("Лифт")]: ["c_lift_0", "c_lift_1"],
	[translateText("Лифт FIB")]: ["gov_lift_1", "gov_lift_3", "gov_lift_4"],
	[translateText("Лифт News 1")]: ["news_f_lift_1", "news_f_lift_2", "news_f_lift_3"],
	[translateText("Лифт News 2")]: ["news_s_lift_1", "news_s_lift_2", "news_s_lift_3"],
	[translateText("Покинуть фракцию/семью")]: ["leave_fraction", "leave_org"]
	
};


const categoryDesc = {
	"inv": translateText("Инвентарь"),
	"phone": translateText("Телефон"),
	"anim": translateText("Анимации"),
	"awards": translateText("Награды"),
	"house_table": translateText("Меню дома"),
	"donate": translateText("Донат"),
	"battlepass": translateText("Боевой пропуск"),

	"fraction_mayormenu": translateText("Управление казной"),

	"veh_fix": translateText("Починить транспорт"),
	"breaking_trunk": translateText("Взломать транспорт"),
	"belt": "Ремень",
	"sell": translateText("Взаимодействия"),
	"paired_animations": translateText("Парные анимации"),
	"whisper": translateText("Шептаться"),
	"intrunk": translateText("Залезть в багажник"),
	"ammobox": translateText("Положить ящик"),
	"trunkAction": translateText("Взаимодействие с багажником"),
	"fromtrunk": translateText("Выкинуть из багажника"),
	"newnumber": translateText("Установить номер"),
	"tradehouse": translateText("Обмен недвижимостью"),
	"tradebiz": translateText("Обмен бизнесами"),
	"tradecar": translateText("Обмен машинами"),
	"streetrace": translateText("Уличная гонка"),

	"LSPD1": translateText("LSPD 1"),
    "LSPD2": translateText("LSPD 2"),
	"LSPD3": translateText("LSPD 3"),
	"LSPD4": translateText("LSPD 4"),
	"EMS1": translateText("EMS 1"),
	"FIB1": translateText("FIB 1"),
	"FIB2": translateText("FIB 2"),
	"FIB3": translateText("FIB 3"),	
	"FIB4": translateText("FIB 4"),
	"GOV1": translateText("GOV 1"),
	"GOV2": translateText("GOV 2"),
	"GOV3": translateText("GOV 3"),
	"GOV4": translateText("GOV 4"),
	"SANG1": translateText("SANG 1"),
	"SANG2": translateText("SANG 2"),
	"SANG3": translateText("SANG 3"),
	"SANG4": translateText("SANG 4"),
	"LSSD1": translateText("LSSD 1"),
	"LSSD2": translateText("LSSD 2"),
	"LSSD3": translateText("LSSD 3"),
	"LSSD4": translateText("LSSD 4"),
	"SUSPECT": "BELT::CRICLE",
    "dice": translateText("Кинуть кости"),
	"handshake": translateText("Пожать руку"),
	"licenses": translateText("Показать лицензии"),
	"documents": translateText("Документы"),
	"idcard": translateText("Показать ID-карту"),
	"badge": translateText("Показать удостоверение"),
	"lspdbadge": translateText("Посмотреть значок"),
	"fibbadge": translateText("Посмотреть бейджик"),
	"carinv":translateText("Инвентарь"),
	"doors":translateText("Открыть/Закрыть двери"),
	"fraction":translateText("Фракция"),
	"megafon":"MEGAFON",
	"family":translateText("Семья"),
	"offer":translateText("Предложить обмен"),
	"givemoney":translateText("Передать деньги"),
	"bald":translateText("Подстричь налысо"),
	"healMenu":translateText("Вылечить"),
	"heal":translateText("Аптечкой"),
	"epinephrine":translateText("Адреналином"),
	"defibrillator":translateText("Дефибриллятором"),
	"hood":translateText("Открыть/Закрыть капот"),
	"leadaway":translateText("Вести за собой"),
	"offerheal":translateText("Предложить лечение"),
	"passport":translateText("Показать паспорт"),
	"search":translateText("Обыскать"),
	"sellkit":translateText("Продать аптечку"),
	"takegun":translateText("Изъять оружие"),
	"takeillegal":translateText("Изъять нелегал"),
	"trunk":translateText("Открыть/Закрыть багажник"),
	"pocket": translateText("Надеть/снять мешок"),
	"takemask": translateText("Сорвать маску/мешок"),
	"handsup": translateText("Заставить поднять руки"),
	"rob": translateText("Ограбить"),
	"robguns": translateText("Украсть оружие"),
	"house": translateText("Недвижимость"),
	"ticket": translateText("Выписать штраф"),
	"ticketveh": translateText("Выписать штраф"),
	"veheject": translateText("Вытащить игрока из машины"),
	"vehincar": translateText("Посадить игрока в машину"),
	"sellcar": translateText("Продать машину"),
	"sellhouse": translateText("Продать недвижимость"),
	"roommate": translateText("Заселить в дом"),
	"invitehouse": translateText("Пригласить в дом"),

	"embrace" : translateText("Обнять"),
	"kiss" : translateText("Поцеловать"),
	"paired_five" : translateText("Дать пять"),
	"paired_slap" : translateText("Дать пощечину"),
	"carry_0" : translateText("Взять на руки"),
	"carry_1" : translateText("Закинуть на шею"),
	"carry_2" : translateText("Закинуть на плечо"),
	"carry_3" : translateText("Взять в заложники"),

	"tinter": translateText("Повторить анимацию"),

	"use_hookah": translateText("Использовать кальян"),
	"take_hookah": translateText("Убрать кальян"),

	"f_lift_0": translateText("0 этаж"),
	"f_lift_1": translateText("1 этаж"),
	"f_lift_2": translateText("2 этаж"),
	"f_lift_3": translateText("3 этаж"),

	"s_lift_0": translateText("0 этаж"),
	"s_lift_1": translateText("1 этаж"),
	"s_lift_2": translateText("2 этаж"),
	"s_lift_3": translateText("3 этаж"),
	"s_lift_4": translateText("4 этаж"),
	
	"c_lift_0": translateText("1 этаж"),
	"c_lift_1": translateText("2 этаж"),

	"gov_lift_1": translateText("1 этаж"),
	"gov_lift_3": translateText("3 этаж"),
	"gov_lift_4": translateText("4 этаж"),

	"news_f_lift_1": translateText("1 этаж"),
	"news_f_lift_2": translateText("2 этаж"),
	"news_f_lift_3": translateText("3 этаж"),

	"news_s_lift_1": translateText("1 этаж"),
	"news_s_lift_2": translateText("2 этаж"),
	"news_s_lift_3": translateText("3 этаж"),

	"leave_fraction": translateText("Покинуть фракцию"),
	"leave_org": translateText("Покинуть семью")
}


const getCircleName = (func, title) => {



	/*if (title === translateText("В машине") && global.localplayer.isInAnyPlane())
		return false;

	if (title === translateText("В машине") && func !== "belt") {
		const veh = global.localplayer.vehicle;
		if (veh.getPedInSeat(-1) != global.localplayer.handle)
			return false;
	}*/

	//
// breaking_trunk
	if (func === "megafon" && ![6, 7, 8, 9, 14, 18].includes(global.fractionId)) {
		return false;
	}

	if (func === "ticketveh" && ![6, 7, 8, 9, 14].includes(global.fractionId)) {
		return false;
	}

    if (func === "vehincar" && ![6, 7, 8, 9, 14].includes(global.fractionId)) {
	return false;
	}

	if (func === "SUSPECT" && ![6, 7, 9, 14].includes(global.fractionId)) {
		return false;
		}

	if (func === "breaking_trunk" && ![1, 2, 3, 4, 5, 10, 11, 12, 13].includes(global.fractionId)) {
		return false;
	}

	if (func === "LSPD1" && global.fractionId !== 7)
		return false;

    if (func === "LSPD2" && global.fractionId !== 7)
	return false;

	if (func === "LSPD3" && global.fractionId !== 7)
	return false;

	if (func === "LSPD4" && global.fractionId !== 7)
	return false;

	if (func === "EMS1" && global.fractionId !== 8)
	return false;

	if (func === "FIB1" && global.fractionId !== 9)
	return false;

	if (func === "FIB2" && global.fractionId !== 9)
	return false;

	if (func === "FIB3" && global.fractionId !== 9)
	return false;

	if (func === "FIB4" && global.fractionId !== 9)
	return false;

	if (func === "GOV1" && global.fractionId !== 6)
	return false;

	if (func === "GOV2" && global.fractionId !== 6)
	return false;

	if (func === "GOV3" && global.fractionId !== 6)
	return false;

	if (func === "GOV4" && global.fractionId !== 6)
	return false;

	if (func === "SANG1" && global.fractionId !== 14)
	return false;

	if (func === "SANG2" && global.fractionId !== 14)
	return false;

	if (func === "SANG3" && global.fractionId !== 14)
	return false;

	if (func === "SANG4" && global.fractionId !== 14)
	return false;

	if (func === "LSSD1" && global.fractionId !== 18)
	return false;

	if (func === "LSSD2" && global.fractionId !== 18)
	return false;

	if (func === "LSSD3" && global.fractionId !== 18)
	return false;

	if (func === "LSSD4" && global.fractionId !== 18)
	return false;

	
	if (func === "belt")
		return isBelt ? 'Снять ремень' : 'Пристегнуть ремень';

	// if (func === "SUSPECT")
	// 	return global.Loc('Unfasten::you::seat::bel');

	if (func === "doors" && selectEntity !== null && selectEntity.doesExist())
		return selectEntity.getVariable("vLock") ? translateText("Открыть дверной замок") : translateText("Закрыть дверной замок");

	if (func === "fraction" && (global.fractionId == 0 || global.fractionId == 15))
		return false;

	if (func === "family" && global.organizationId == 0)
		return false;

	if (func === "handshake" && selectEntity !== null && global.friends[selectEntity.name] != undefined && global.friends[selectEntity.name] == true)
		return false;

	if (func === "take_hookah" && (selectEntity === null || !selectEntity.doesExist() || selectEntity['dropData'].pId !== global.localplayer.remoteId))
		return false;

	return categoryDesc [func];
}

const getCategory = (title, id) => {
	selectCategory = title;

	let useCategory = [];

	if (typeof categoryData [title] [0] === "string")
		useCategory = categoryData [title];
	else
		useCategory = categoryData [title] [id];

	let data = [];

	useCategory.forEach((func, index) => {
		const name = getCircleName (func, title);

		if (name) {

			data.push({
				name: name,
				func: func,
				index: index,
			})
		}
	});
	
	return data;
}

let selectEntity = null;
let circleSelect = [];

global.OpenCircle = (title, id, entity = null) => {
	try
	{
		if (global.menuCheck() && !global.circleOpen) return;

		if (entity !== -1)
			selectEntity = entity;

		const useCategory = getCategory (title, id);

		if (useCategory.length === 0) {
			selectEntity = null;
			return;
		}

		const isUpdateEntity = !!((entity !== -1 && selectEntity !== entity) || title === translateText("В машине"));
		if (!global.circleOpen || isUpdateEntity) {
			circleSelect = [];
			mp.gui.emmit(`window.router.setPopUp("CircleMenu", '${JSON.stringify (useCategory)}')`);
		} else {
			mp.gui.emmit(`window.events.callEvent("cef.circle.updateCategory", '${JSON.stringify (useCategory)}');`);
		}

		circleSelect.push ({
			title: title,
			id: id
		});
		
		if (!global.circleOpen) {
			global.circleOpen = true;
			global.isPopup = true;
			global.menuOpen(true);

			mp.game.graphics.transitionToBlurred(50);
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "global.OpenCircle", `${e}`);
	}
}



global.UpdateCircle = (entity) => {
	if (!global.circleOpen)
		return;

	if (selectCategory === translateText("В машине") && selectEntity === global.localplayer.vehicle)
		return;

	if ([translateText("Кальян"), translateText("Лифт 1"), translateText("Лифт 2"), translateText("Лифт"), translateText("Лифт FIB"), translateText("Лифт News 1"), translateText("Лифт News 2"), translateText("Открыть планшет"), translateText("Покинуть фракцию/семью")].includes (selectCategory))
		return;
	

	if ([translateText("Взаимодействие с багажником"), translateText("Машина")/*, translateText("Я")*/].includes (selectCategory) && global.localplayer.vehicle) 
		return global.OpenCircle(translateText("В машине"), 0, global.localplayer.vehicle);


	if (/*selectCategory === translateText("Я") &&*/ entity === null && selectEntity === null)
		return;

	if (entity == null) {
		selectEntity = null;
		//global.OpenCircle(translateText("Я"), 0);
		return;
	}

	const isUpdateEntity = !!(selectEntity !== entity || (selectCategory === translateText("В машине") && !global.localplayer.vehicle));
	
	selectEntity = entity;

	if ([translateText("Игрок"), translateText("Документы"), translateText("Взаимодействия"), translateText("Парные анимации"), translateText("Машина"), translateText("Взаимодействие с багажником"), translateText("В машине"), translateText("Фракция"), translateText("Семья"), translateText("Недвижимость")/*, translateText("Я")*/].includes (selectCategory)) {
		
		const ePosition = entity.position;
		const pPosition = global.localplayer.position;

		if (mp.game.gameplay.getDistanceBetweenCoords(ePosition.x, ePosition.y, ePosition.z, pPosition.x, pPosition.y, pPosition.z, true) > 8) 
		{
			selectEntity = null;
			//global.OpenCircle(translateText("Я"), 0);
			return;
		}

		if (isUpdateEntity) {
			switch (entity.type) {
				case "player":
					global.OpenCircle(translateText("Игрок"), 0, entity);
					break;
				case "vehicle":
					if (translateText("Взаимодействие с багажником") === selectCategory)
						global.OpenCircle(selectCategory, 0, entity);
					else
						global.OpenCircle(translateText("Машина"), 0, entity);
					break;
				default:
					selectEntity = null;
					//global.OpenCircle(translateText("Я"), 0);
					break;
			}
		}

	}
}

let isInitCircle = false;

CustomEvent.register('client.circle.initCircle', (percentWidth, percentHeight) => {
	isInitCircle = [
		percentWidth,
		percentHeight
	];
});

let isBack = false;

CustomEvent.register('client.circle.isBack', (_isBack) => {
	isBack = _isBack;
});


const OnRenderCircle = () => {
	try {
		if (!isInitCircle)
			return;

		const [ cursorX, cursorY ] = mp.gui.cursor.position;
		const ratio = mp.game.graphics.getScreenAspectRatio(true);

		const res = mp.game.graphics.getScreenActiveResolution(0, 0);
		const centerX = cursorX - res.x / 2;
		const centerY = cursorY - res.y / 2;
		let heading = Math.atan2(centerY, centerX) * (180 / Math.PI);
		if (heading < 0)
			heading = Math.abs(heading);
		else if (heading > 0)
			heading = heading - heading - heading;

		mp.game.graphics.drawSprite("redage_textures_001", isBack ? "noCircleMenu" : "circleMenu", 0.5, 0.5, 0.175 * isInitCircle [0], 0.175 * isInitCircle [0] * ratio, 90 - heading, 255, 255, 255, 255);
	}
	catch (e)
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "OnRenderCircle", `${e}`);
	}
}

mp.game.graphics.transitionFromBlurred(0);
global.CloseCircle = () => {
	try
	{
		mp.gui.emmit(`window.router.setPopUp();`);
		global.circleOpen = false;
		global.isPopup = false;
		selectCategory = "";
		selectEntity = null;
		circleSelect = [];
		global.menuClose();

		mp.game.graphics.transitionFromBlurred(250);
	}
	catch (e)
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "global.CloseCircle", `${e}`);
	}
}

CustomEvent.register('client.circle.select', (funcName, index) => {
	switch (funcName) {
		case 'back':
			index = circleSelect.length - 2;

			if (circleSelect.length > 0 && circleSelect [index]) {
				const data = circleSelect [index];
				circleSelect.splice(index, 2);
				global.OpenCircle (data.title, data.id, -1);
			} else {
				global.CloseCircle ();
			}
			break;
		case 'trunkAction':
			global.OpenCircle (translateText("Взаимодействие с багажником"), 0, -1);
			break;
		case 'sell':
			CustomEvent.call ("client.circle.events", Number(index));
			global.OpenCircle (translateText("Взаимодействия"), 0, -1)
			break;
		case 'paired_animations':
			global.OpenCircle (translateText("Парные анимации"), 0, -1);
			break;
		case 'fraction':
			if (global.fractionId == 0 || global.fractionId == 15) return;
			global.OpenCircle (translateText("Фракция"), global.fractionId, -1);
			break;
		case 'family':
			if (global.organizationId == 0) return;
			global.OpenCircle (translateText("Семья"), 0, -1);
			break;
		case 'documents': 
			global.OpenCircle (translateText("Документы"), 0, -1);
			break;
		case 'house': 
			global.OpenCircle (translateText("Недвижимость"), 0, -1);
			break;
		case 'healMenu':
			global.OpenCircle (translateText("Вылечить"), 0, -1);
			break;
		case 'megafon':
			global.OpenCircle (translateText("Мегафон"), 0, -1);
			break;	
		default:
			CustomEvent.call ("client.circle.events", funcName, Number(index));
			break;

	}
});

let circleEventRefresh = [ new Date().getTime(), new Date().getTime() ];
CustomEvent.register('client.circle.events', (func, index) => {
	try
	{
		const category = selectCategory;
		if (category !== translateText("Игрок") || (category === translateText("Игрок") && (index === 1 || index === 4))) global.CloseCircle(false);

		switch (category) {
			/*
			case translateText("Я"):
				switch (index) {
					case 0:
						global.binderFunctions.GameMenuOpen ();
						break;
					case 1:
						global.binderFunctions.openPlayerMenu ();
						break;
					case 2:
						if (global.fractionId !== 0) {
							mp.gui.emmit(`window.gameMenuView ("Fractions");`);
							if (!global.gamemenu)
								global.binderFunctions.GameMenuOpen ();
						}
						break;
					case 3:
						if (global.organizationId !== 0) {
							mp.gui.emmit(`window.gameMenuView ("Organization");`);
							if (!global.gamemenu)
								global.binderFunctions.GameMenuOpen ();
						}
						break;
					case 4:
						global.binderFunctions.o_animation(true);
						break;
					case 5:
						CustomEvent.call('client.battlepass.open');
						break;
					case 6:
						global.binderFunctions.o_donate ();
						break;
				}
				return;
				*/
			case translateText("В машине"):
				const veh = global.localplayer.vehicle;
				if (!veh || global.localplayer.isInAnyPlane()) return;
				switch (index) {
					case 0:
						let vehclass = veh.getClass();
						if(vehclass == 8 || vehclass == 13 || vehclass == 14)
						{
							CustomEvent.call('notify', 4, 9, translateText("В этом типе транспортных средств нет ремней безопасности."), 3000);
							return;
						}
						if (!isBelt) global.localplayer.setConfigFlag (32, false);
						else global.localplayer.setConfigFlag (32, true);
						CustomEvent.callServer('beltSelected', isBelt);
						isBelt = !isBelt;
						mp.gui.emmit(`window.vehicleState.belt (${isBelt})`);
						break;
					case 1:
					case 2:
					case 3:
						if(veh.getPedInSeat(-1) != global.localplayer.handle) {
							CustomEvent.call('notify', 4, 9, translateText("Вы должны быть на водительском месте"), 3000);
							return;
						}
						CustomEvent.callServer('vehicleSelected', veh, index - 1);
						return;
/*					case 4:
						if(veh.getPedInSeat(-1) != global.localplayer.handle) {
							CustomEvent.call('notify', 4, 9, translateText("Вы должны быть на водительском месте"), 3000);
							return;
							
						}
						CustomEvent.callServer('server.streetrace.open');
						return;*/
						case 4:
							CustomEvent.callServer("SUSPECT", 0);
							break;	
						case 5:
							global.OpenCircle ("MEGAFON", 0, -1);
							break;		
						case 6:							
						    CustomEvent.callServer("vehejects");							
							break;	
						case 7:							
						    CustomEvent.callServer("vehincar");							
							break;					    
							}	
						return;
			    case "MEGAFON": 
				const veh2 = global.localplayer.vehicle;
				if (!veh2 || global.localplayer.isInAnyPlane()) return;
				switch (index) {
						case 0:
							if (global.fractionId === 7) {
								let looped = false;
								CustomEvent.callServer('LSPD1', looped);
							}
							break;
						case 1:
								if (global.fractionId === 7) {
									let looped = false;
									CustomEvent.callServer('LSPD2', looped);
								}
								break;
						case 2:
							if (global.fractionId === 7) {
								let looped = false;
								CustomEvent.callServer('LSPD3', looped);
							}
							break;
						case 3:
							if (global.fractionId === 7) {
									let looped = false;
									CustomEvent.callServer('LSPD4', looped);
							}
							break;	
						case 4:
							if (global.fractionId === 8) {
									let looped = false;
									CustomEvent.callServer('EMS1', looped);
							}
						break;	
						case 5:
							if (global.fractionId === 9) {
									let looped = false;
									CustomEvent.callServer('FIB1', looped);
							}
						break;
						case 6:
							if (global.fractionId === 9) {
									let looped = false;
									CustomEvent.callServer('FIB2', looped);
							}
						break;
						case 7:
							if (global.fractionId === 9) {
									let looped = false;
									CustomEvent.callServer('FIB3', looped);
							}
						break;	
						case 8:
							if (global.fractionId === 9) {
									let looped = false;
									CustomEvent.callServer('FIB4', looped);
							}
						break;	
						case 9:
							if (global.fractionId === 6) {
									let looped = false;
									CustomEvent.callServer('GOV1', looped);
							}
						break;	
						case 10:
							if (global.fractionId === 6) {
									let looped = false;
									CustomEvent.callServer('GOV2', looped);
							}
						break;	
						case 11:
							if (global.fractionId === 6) {
									let looped = false;
									CustomEvent.callServer('GOV3', looped);
							}
						break;	
						case 12:
							if (global.fractionId === 6) {
									let looped = false;
									CustomEvent.callServer('GOV4', looped);
							}
						break;	
						case 13:
							if (global.fractionId === 14) {
									let looped = false;
									CustomEvent.callServer('SANG1', looped);
							}
						break;	
						case 14:
							if (global.fractionId === 14) {
									let looped = false;
									CustomEvent.callServer('SANG2', looped);
							}
						break;	
						case 15:
							if (global.fractionId === 14) {
									let looped = false;
									CustomEvent.callServer('SANG3', looped);
							}
						break;	
						case 16:
							if (global.fractionId === 14) {
									let looped = false;
									CustomEvent.callServer('SANG4', looped);
							}
						break;
						case 17:
							if (global.fractionId === 18) {
									let looped = false;
									CustomEvent.callServer('LSSD1', looped);
							}
						break;
						case 18:
							if (global.fractionId === 18) {
									let looped = false;
									CustomEvent.callServer('LSSD2', looped);
							}
						break;
						case 19:
							if (global.fractionId === 18) {
									let looped = false;
									CustomEvent.callServer('LSSD3', looped);
							}
						break;
						case 20:
							if (global.fractionId === 18) {
								let looped = false;
								CustomEvent.callServer('LSSD4', looped);
							}
							break;
				         	}		
					    return;						
				case translateText("Взаимодействие с багажником"): 
					if (global.entity == null) return;
					switch (index) {
						case 0:
						case 1:
							const vehclass = global.entity.getClass();
							if (vehclass != 1 && vehclass != 2 && vehclass != 3 && vehclass != 4 && vehclass != 5 && vehclass != 6)
							{
								CustomEvent.call('notify', 4, 9, translateText("В багажник этого т/с нельзя залезть."), 3000);
								return;
							}
							CustomEvent.callServer('vehicleSelected', global.entity, index + 10);
							return;
						case 2:
							CustomEvent.callServer('vehicleSelected', global.entity, index + 10);
							return;
						case 3:
							CustomEvent.callServer("OnPutMilitaryBox");
							return;
						case 4:
							CustomEvent.callServer('vehicleSelected', global.entity, index - 3);
							return;	
					}				
				return;
			case translateText("Машина"):
				if (global.entity == null) return;
				switch (index) {
					case 0:	
					    CustomEvent.callServer('vehicleSelected', global.entity, index = 0);	
					    return;	
					case 1:
						CustomEvent.callServer('vehicleSelected', global.entity, index + 1);	
						return;	
					case 2:
						CustomEvent.callServer('vehicleSelected', global.entity, index + 1);	
						return;	
					case 3:
						CustomEvent.callServer('vehicleSelected', global.entity, index + 1);	
						return;	
					case 4:
						CustomEvent.callServer('vehicleSelected', global.entity, index + 1);	
						return;	
					case 5:
						CustomEvent.callServer('vehicleSelected', global.entity, index + 1);	
						return;	
					case 6:
						CustomEvent.callServer('vehicleSelected', global.entity, index + 1);	
						return;	
					case 7:
                        CustomEvent.callServer("vehejects");
						return;	
					case 8:
						CustomEvent.callServer("vehincar");
						return;	
					/*case 8:
						CustomEvent.callServer('vehicleSelected', index + 5);
						return;	*/

						//vehejects
				}
				return;
			case translateText("Вылечить"):
				if (global.entity == null) return;
				CustomEvent.callServer('pSelected', global.entity, func);
				return;
			case translateText("Игрок"):
				if (global.entity == null) return;
				switch (index) {
					/*case 0:
						if(global.pplMuted[global.entity.name] === true) global.updateDynamicIcon('vmuted', false);
						else global.updateDynamicIcon('vmuted', true);
						return;*/
					case 1:
						CustomEvent.callServer('pSelected', global.entity, "offer");
						return;
					case 4:
						CustomEvent.callServer('pSelected', global.entity, "heal");
						return;
				}
				return;
			case translateText("Документы"):
				if (global.entity == null) return;
				switch (index) {
					case 0:
						CustomEvent.callServer('passport', global.entity);
						return;
					case 1:
						CustomEvent.callServer('licenses', global.entity);
						return;
					case 2:
						CustomEvent.callServer('idcard', global.entity);
						return;
					case 3:
						CustomEvent.callServer('certificate', global.entity);
						return;
					case 4:
						if (new Date().getTime() - circleEventRefresh[0] < 15000) {
							CustomEvent.call('notify', 4, 9, translateText("Попробуйте через 15 секунд"), 3000);
							return;
						}

						circleEventRefresh[0] = new Date().getTime();
						CustomEvent.callServer('viewBadge', global.entity, translateText("Посмотреть значок"));
						return;
					case 5:
						if (new Date().getTime() - circleEventRefresh[1] < 15000) {
							CustomEvent.call('notify', 4, 9, translateText("Попробуйте через 15 секунд"), 3000);
							return;
						}

						circleEventRefresh[1] = new Date().getTime();
						CustomEvent.callServer('viewBadge', global.entity, translateText("Посмотреть бейджик"));
						return;
				}
				return;
			case translateText("Недвижимость"):
				switch (index) {
					case 0:
						CustomEvent.callServer('pSelected', global.entity, "sellcar");
						return;
					case 1:
						CustomEvent.callServer('pSelected', global.entity, "sellhouse");
						return;
					case 2:
						CustomEvent.callServer('pSelected', global.entity, "roommate");
						return;
					case 3:
						CustomEvent.callServer('pSelected', global.entity, "invitehouse");
						return;
				}
				return;
			case translateText("Взаимодействия"):
				if (global.entity == null) return;
				switch (index)
				{
					case 0:
						CustomEvent.callServer('pSelected', global.entity, "handshake");
						return;
					case 1:
						CustomEvent.callServer('pSelected', global.entity, "tinter");
						return;
					case 2:
						CustomEvent.callServer('pSelected', global.entity, "givemoney");
						return;
					case 3:
						CustomEvent.callServer('pSelected', global.entity, "bald");
						return;	
					case 4:
						CustomEvent.callServer('pSelected', global.entity, "dice");
						return;		
					case 5:
						CustomEvent.callServer('server.character.trade', global.entity, "house");
						return;
					case 6:
						CustomEvent.callServer('server.character.trade', global.entity, "business");
						return;
					case 7:
						CustomEvent.callServer('server.character.trade', global.entity, "vehicle");
						return;
					case 8:
						if(global.pplMuted.length >= 10)
						{
							CustomEvent.call('notify', 4, 9, translateText("За одну сессию можно отключить микрофон только 10 игрокам."), 3000);
							return;
						}
						CustomEvent.callServer('pSelected', global.entity, "vmuted");
						return;
				}
				return;
			case translateText("Парные анимации"):
				if (global.entity == null) return;
				switch (index)
				{
					case 0:
						CustomEvent.callServer('pairedAnimations', global.entity, "PAIRED_EMBRACE");
						return;
					case 1:
						CustomEvent.callServer('pairedAnimations', global.entity, "PAIRED_KISS");
						return;
					case 2:
						CustomEvent.callServer('pairedAnimations', global.entity, "PAIRED_FIVE");
						return;
					case 3:
						CustomEvent.callServer('pairedAnimations', global.entity, "PAIRED_SLAP");
						return;
					case 4:
					case 5:
					case 6:
					case 7:
						CustomEvent.callServer('carryAnimations', global.entity, (index - 4));
						break;
				}
				return;
			case translateText("Фракция"):
				if (global.entity == null) return;
				if (categoryData[translateText("Фракция")][global.fractionId] == undefined) return;
				CustomEvent.callServer('pSelected', global.entity, categoryData[translateText("Фракция")][global.fractionId][index]);
				return;
			case translateText("Семья"):
				if (global.entity == null) return;
				CustomEvent.callServer('pOrgSelected', global.entity, index);
				return;
			case translateText("Кальян"):
				switch (index) {
					case 0:
						CustomEvent.callServer('server.hookahManage', global.entity);
						break;
					case 1:
						CustomEvent.callServer('server.raise', global.entity);
						break;
				}
				return;
			case translateText("Лифт 1"):
				CustomEvent.callServer('server.useCityhallLift', 1, index);
				return;
			case translateText("Лифт 2"):
				CustomEvent.callServer('server.useCityhallLift', 2, index);
				return;
			case translateText("Лифт"):
				CustomEvent.callServer('server.useCityhallLift', 3, index);
				return;
			case translateText("Лифт FIB"):
				CustomEvent.callServer('server.useCityhallLift', 4, index);
				return;
			case translateText("Лифт News 1"):
				CustomEvent.callServer('server.useNewsLift', 1, index);
				return;
			case translateText("Лифт News 2"):
				CustomEvent.callServer('server.useNewsLift', 2, index);
				return;
			case translateText("Открыть планшет"):
				switch (func) {
					case "fraction_news":
						CustomEvent.call('client.advert.open');
						break;
					case "fraction_mayormenu":
						CustomEvent.callServer('server.mayormenu.open');
						break;
				}
				return;
			case translateText("Покинуть фракцию/семью"):
				CustomEvent.callServer('server.LeaveFractionOrg', index);
				return;
		}
	}
	catch (e)
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "client.circle.events", `${e}`);
	}
});




//////////////////////////////////////////////////////////////





global.attachedtotrunk = false;


global.getVehicleWidth = (vehicle) => {
	try
	{
		if (vehicle && mp.vehicles.exists(vehicle)) 
		{
			const getModelDimensions = mp.game.gameplay.getModelDimensions(vehicle.model);
			return getModelDimensions.max.y - getModelDimensions.min.y;
		}
		return 1; // Если вдруг какая-то ошибка, то стоит здесь что-то возвращать, пока хз что
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "getVehicleWidth", `${e}`);
		return 1;
	}
}

const attachPlayerToTrunk = (playerId, vehicleId) => {
	try
	{
		let player = mp.players.atRemoteId(playerId);
		let vehicle = mp.vehicles.atRemoteId(vehicleId);
		if (!player || !mp.players.exists(player) || "player" !== player.type || !vehicle || !mp.vehicles.exists(vehicle)) return;
		const _getVehicleWidth = global.getVehicleWidth (vehicle);
		player.attachTo (vehicle.handle, -1, 0, -_getVehicleWidth / 2 + 0.5, 0.4, 0, 0, 0, false, false, false, false, 20, true);
		if(player == global.localplayer) global.attachedtotrunk = true;
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "attachPlayerToTrunk", `${e}`);
	}
};

CustomEvent.register("client.vehicle.trunk.attachPlayer", attachPlayerToTrunk);

CustomEvent.register("client.vehicle.trunk.detachPlayer", (playerId, vehicleId, isDeath = true) => {
	try
	{
		let player = mp.players.atRemoteId(playerId);
		if (!player || "player" !== player.type || !mp.players.exists(player)) return;
		let pos = player.position;
		let vehicle = mp.vehicles.atRemoteId(vehicleId);
		if (vehicle && mp.vehicles.exists(vehicle)) pos = vehicle.getOffsetFromInWorldCoords(0, -3, 0);
		player.detach (true, true);
		if (player == global.localplayer) 
		{
			if(isDeath) 
			{
				player.position = pos;
				player.posX = pos.x;
				player.posY = pos.y;
				player.posZ = pos.z;
			}
			global.attachedtotrunk = false;
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "client.vehicle.trunk.detachPlayer", `${e}`);
	}
});

CustomEvent.register("openCityhallLiftMenu", (index) => {
	try
	{
		if (global.circleOpen) {
			global.CloseCircle();
			return;
		}
		
		if (index == 10) global.OpenCircle(translateText("Лифт 1"), 0);
		else if (index == 11) global.OpenCircle(translateText("Лифт 2"), 0);
		else if (index == 12) global.OpenCircle(translateText("Лифт"), 0);
		else if (index == 13) global.OpenCircle(translateText("Лифт FIB"), 0);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "openCityhallLiftMenu", `${e}`);
	}
});


CustomEvent.register("openNewsLiftMenu", (index) => {
	try
	{
		if (global.circleOpen) {
			global.CloseCircle();
			return;
		}
		
		if (index == 2) global.OpenCircle(translateText("Лифт News 1"), 0);
		else if (index == 3) global.OpenCircle(translateText("Лифт News 2"), 0);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "openCityhallLiftMenu", `${e}`);
	}
});

CustomEvent.register("openSpecialChooseMenu", (index) => {
	try
	{
		if (global.circleOpen) {
			global.CloseCircle();
			return;
		}
		
		if (index == 0) global.OpenCircle(translateText("Открыть планшет"), 0);
		else if (index == 1) global.OpenCircle(translateText("Покинуть фракцию/семью"), 0);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "openTableChooseMenu", `${e}`);
	}
});

CustomEvent.register("playerStreamIn", (entity) => {
	let atttoveh = entity.getVariable('AttachToVehicle');
	if (atttoveh)
	{
		setTimeout(function () {
			if(entity && mp.players.exists(entity))
				attachPlayerToTrunk(entity.remoteId, Number(atttoveh));
		}, 2500);
	}
});

CustomEvent.register("render", () => {
	try 
	{
		if (!global.loggedin) return;
		if (global.attachedtotrunk == true) 
		{
			mp.game.graphics.drawText(translateText("Нажмите 'F', чтобы вылезти из багажника."), [0.5, 0.8], {
				font: 0,
				color: [255, 255, 255, 185],
				scale: [0.35, 0.35],
				outline: true
			});
			global.ToggleMovementControls ()
		}
	}
	catch (e) 
	{
		if(new Date().getTime() - global.trycatchtime["player/circle"] < 60000) return;
		global.trycatchtime["player/circle"] = new Date().getTime();
		CustomEvent.callServer("client_trycatch", "player/circle", "render", `${e}`);
	}
});

let isBelt = false;
CustomEvent.register("playerEnterVehicle", (entity, seat) => {
	try
	{
		isBelt = false;
		mp.gui.emmit(`window.vehicleState.belt (false)`);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "playerEnterVehicle", `${e}`);
	}
});
CustomEvent.register("playerLeaveVehicle", () => {
	try
	{
		isBelt = false;
		mp.gui.emmit(`window.vehicleState.belt (false)`);
		global.localplayer.setConfigFlag (32, true);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "playerLeaveVehicle", `${e}`);
	}
})

global.binderFunctions.onBelt = () => {
	try
	{
		const veh = global.localplayer.vehicle;
		if (!veh || global.localplayer.isInAnyPlane()) return;
		let vehclass = veh.getClass();
		if(vehclass == 8 || vehclass == 13 || vehclass == 14) 
		{
			CustomEvent.call('notify', 4, 9, translateText("В этом типе транспортных средств нет ремней безопасности."), 3000);
			return;
		}
		if (!isBelt) global.localplayer.setConfigFlag (32, false);
		else global.localplayer.setConfigFlag (32, true);
		CustomEvent.callServer('beltSelected', isBelt);
		isBelt = !isBelt;
		mp.gui.emmit(`window.vehicleState.belt (${isBelt})`);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "global.binderFunctions.onBelt", `${e}`);
	}
}


global.pplMuted = []; // Список тех, кого я замутил
CustomEvent.register('MutePlayer', function (playername) {
	try
	{
		pplMuted[playername] = true;
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "MutePlayer", `${e}`);
	}
});
CustomEvent.register('unMutePlayer', function (playername) {
	try
	{
		if(pplMuted[playername] === true) delete pplMuted[playername];
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "unMutePlayer", `${e}`);
	}
});


global.pplMutedMe = []; // Список тех, кто меня замутил
CustomEvent.register('MutedMePlayer', function (playername) {
	try
	{
		pplMutedMe[playername] = true;
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "MutedMePlayer", `${e}`);
	}
});
CustomEvent.register('unMuteMeForPlayer', function (playername) {
	try
	{
		if(pplMutedMe[playername] === true) delete pplMutedMe[playername];
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/circle", "unMuteMeForPlayer", `${e}`);
	}
});


CustomEvent.register('test.2', function (name) {
	if (categoryData[name])
		global.OpenCircle(name, 0);
});