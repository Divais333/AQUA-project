import CustomEvent from "../utils/customEvents/eventsHandler";
//import encryptedEvents from '../utils/encryptedEvents'

require('./rewardslist')

global.gamemenu = false
global.myStats = false

let openOtherToggled = false
let DropIntervalId = 0

global.pInt = (value) => {
	value = Math.round(value)
	return !value ? 0 : value
}

global.binderFunctions.GameMenuOpen = () => {
	if (global.tableInFocus) return

	if (!global.gamemenu) OpenGameMenu()
	else global.binderFunctions.GameMenuClose()
}

global.binderFunctions.InventoryOpen = () => {
	if (global.tableInFocus) return

	if (!global.gamemenu) OpenInventory()
	else global.binderFunctions.InventoryClose()
}

const OpenInventory = () => {
	try {
		if (
			!global.loggedin ||
			global.chatActive ||
			global.editing ||
			global.cuffed ||
			global.isDeath == true ||
			global.isDemorgan == true ||
			global.attachedtotrunk ||
			global.menuCheck() ||
			(global.inAirsoftLobby !== undefined && global.inAirsoftLobby >= 0)
		)
			return
		if (!global.myStats) CustomEvent.callServer('server.gamemenu.updatestats') //CustomEvent.callServer
		mp.gui.emmit(`window.router.updateStatic("PlayerInventory");`)
		global.gamemenu = true
		global.menuOpen(true)
		CustomEvent.call('sounds.playInterface', 'inventory/open_inv', 0.005)
//		CustomEvent.callServer('SoundInventoryOpen');
		gm.discord(translateText('Исследует инвентарь'))
		mp.gui.emmit(`window.events.callEvent("cef.inventory.UpdateSpecialVars", ${global.localplayer.vehicle ? true : false})`)
	} catch (e) {
		CustomEvent.callServer('client_trycatch', 'inventory/index', 'OpenInventory', `${e}`)
	}
}

const OpenGameMenu = () => {
	try {
		if (
			!global.loggedin ||
			global.chatActive ||
			global.editing ||
			global.cuffed ||
			global.isDeath == true ||
			global.isDemorgan == true ||
			global.attachedtotrunk ||
			global.menuCheck() ||
			(global.inAirsoftLobby !== undefined && global.inAirsoftLobby >= 0)
		)
			return
		if (!global.myStats) CustomEvent.callServer('server.gamemenu.updatestats')
		mp.gui.emmit(`window.router.updateStatic("PlayerGameMenu");`)
		global.gamemenu = true
		global.menuOpen(true)
		CustomEvent.call('sounds.playInterface', 'inventory/open_inv', 0.005)
		gm.discord(translateText('Исследует инвентарь'))
		mp.gui.emmit(`window.events.callEvent("cef.inventory.UpdateSpecialVars", ${global.localplayer.vehicle ? true : false})`)
	} catch (e) {
		CustomEvent.callServer('client_trycatch', 'inventory/index', 'OpenGameMenu', `${e}`)
	}
}

CustomEvent.register(global.renderName['500ms'], () => {
	getDrops();
})

const getDrops = () => {
	try {
		if (openOtherToggled) return
		else if (global.localplayer.vehicle) return
		else if (!global.gamemenu) return
		let DropsObject = []

		const playerPosition = global.localplayer.position

		let distance,
			jsonData,
			Index = 0;

		mp.objects.forEachInStreamRange((object) => {
			if (object && mp.objects.exists(object) && object['dropData']) {
				distance = mp.game.gameplay.getDistanceBetweenCoords(playerPosition.x, playerPosition.y, playerPosition.z, object.position.x, object.position.y, object.position.z, true)
				if (distance < 3) {
					jsonData = object['dropData']
					if (jsonData && jsonData.ItemId) {
						jsonData.Index = Index
						jsonData.remoteId = object.remoteId

						DropsObject = [...DropsObject, jsonData]
						Index++
					}
				}
			}
		})

		if (DropsObject.length > 0) {
			mp.gui.emmit(`window.events.callEvent("cef.inventory.InitOtherData", 8, '${translateText('На земле')}', '${JSON.stringify(DropsObject)}', ${DropsObject.length}, 0, false, false, '[]', 0)`)
		} else {
			mp.gui.emmit(`window.events.callEvent("cef.inventory.InitOtherData", 0)`)
		}
	} catch (e) {
		CustomEvent.callServer('client_trycatch', 'inventory/index', 'getDrops', `${e}`)
	}
}

CustomEvent.register('client.inventory.InitBackpack', (maxSlot, json, use, maxWeight) => {
	mp.gui.emmit(`window.events.callEvent("cef.inventory.InitMyData", ${maxSlot}, '${json}', ${use}, ${maxWeight})`)
})

CustomEvent.register('client.inventory.InitData', (json, use) => {
	mp.gui.emmit(`window.events.callEvent("cef.inventory.InitData", '${json}', ${use})`)
})

CustomEvent.register('client.inventory.InitOtherData', (otherId, otherName, json, maxSlot, itemId, isArmyCar, isMyTent, maxWeight) => {
	mp.gui.emmit(`window.events.callEvent("cef.inventory.InitOtherData", ${otherId}, '${otherName}', '${json}', ${maxSlot}, '${itemId}', ${isArmyCar}, ${isMyTent}, '[]', ${maxWeight})`)
	openOtherToggled = true
	if (!global.gamemenu) global.binderFunctions.InventoryOpen()
})

CustomEvent.register('client.inventory.SlotToPrice', (json) => {
	mp.gui.emmit(`window.events.callEvent("cef.inventory.SlotToPrice", '${json}')`)
})

CustomEvent.register('client.inventory.OtherClose', () => {
	CustomEvent.callServer('server.gamemenu.inventory.otherclose')
	openOtherToggled = false
	getDrops()
})

CustomEvent.register('client.inventory.InitTradeData', (Name) => {
	mp.gui.emmit(`window.events.callEvent("cef.inventory.InitTradeData", '${Name}')`)

	openOtherToggled = true
	if (!global.gamemenu) global.binderFunctions.InventoryOpen()
})

CustomEvent.register('client.inventory.UpdateSlot', (Location, SlotId, json, isInfo) => {
	mp.gui.emmit(`window.events.callEvent("cef.inventory.UpdateSlot", '${Location}', ${SlotId}, '${json}', ${isInfo})`)
})

CustomEvent.register('client.inventory.TradeUpdate', (status) => {
	mp.gui.emmit(`window.events.callEvent("cef.inventory.TradeUpdate", ${status})`)
})

CustomEvent.register('client.inventory.tradeMoney', (name, value) => {
	mp.gui.emmit(`window.events.callEvent("cef.inventory.tradeMoney", "${name}", "${value}")`)
})

CustomEvent.register('client.inventory.Close', () => {
	global.binderFunctions.InventoryClose()
})

CustomEvent.register('client.inventory.Open', async () => {
	global.myStats = true

	await global.wait(50)
	global.binderFunctions.InventoryOpen()
})

CustomEvent.register('client.gamemenu.inventory.move', (selectArrayName, selectIndex, hoverArrayName, hoverIndex) => {
	CustomEvent.callServer('server.gamemenu.inventory.move', String(selectArrayName), global.pInt(selectIndex), String(hoverArrayName), global.pInt(hoverIndex))
})

CustomEvent.register('client.gamemenu.inventory.move.stack', (selectArrayName, selectIndex, hoverArrayName, hoverIndex, count) => {
	CustomEvent.callServer('server.gamemenu.inventory.move.stack', String(selectArrayName), global.pInt(selectIndex), String(hoverArrayName), global.pInt(hoverIndex), global.pInt(count))
})

CustomEvent.register('client.gamemenu.inventory.use', (ArrayName, Index) => {
	CustomEvent.callServer('server.gamemenu.inventory.use', String(ArrayName), global.pInt(Index))
})

CustomEvent.register('client.gamemenu.inventory.drop', (ArrayName, Index) => {
	let position = global.localplayer.position
	position.z = mp.game.gameplay.getGroundZFor3dCoord(position.x, position.y, position.z, 0.0, false)
	CustomEvent.callServer('server.gamemenu.inventory.drop', String(ArrayName), global.pInt(Index), position.z)
})

CustomEvent.register('client.gamemenu.inventory.stack', (ArrayName, Index, id, value) => {
	CustomEvent.callServer('server.gamemenu.inventory.stack', String(ArrayName), global.pInt(Index), global.pInt(id), global.pInt(value))
})

CustomEvent.register('client.gamemenu.inventory.buy', (ArrayName, Index, value) => {
	CustomEvent.callServer('server.gamemenu.inventory.buy', String(ArrayName), global.pInt(Index), global.pInt(value))
})

CustomEvent.register('client.gamemenu.inventory.trade', (status) => {
	CustomEvent.callServer('server.gamemenu.inventory.trade', global.pInt(status))
})

CustomEvent.register('client.gamemenu.inventory.tradeMoney', (value) => {
	CustomEvent.callServer('server.gamemenu.inventory.tradeMoney', global.pInt(value))
})

CustomEvent.register('client.gamemenu.inventory.toput', (ArrayName, Index) => {
	CustomEvent.callServer('server.gamemenu.inventory.toput', String(ArrayName), global.pInt(Index))
})

CustomEvent.register('client.gamemenu.inventory.nearby', (remoteId) => {
	const object = mp.objects.atRemoteId(remoteId)
	if (object && object.doesExist() && object.handle) {
		CustomEvent.callServer('server.raise', object)
	}
})

CustomEvent.register('checkClientSpecialVars', () => {
	if (!global.menuCheck()) return
	mp.gui.emmit(`window.events.callEvent("cef.inventory.UpdateSpecialVars", ${global.localplayer.vehicle ? true : false})`)
})

global.binderFunctions.GameMenuClose = (toggled = true) => {
	try {
		if (!global.gamemenu) return

		DropIntervalId = 0
		if (toggled) {
			CustomEvent.callServer('server.gamemenu.inventory.close')
			mp.gui.emmit(`window.accountStore.otherStatsData ('{}')`)
		}
		global.myStats = false
		mp.gui.emmit(`window.router.setHud();`)
		mp.gui.emmit(`window.events.callEvent("cef.inventory.Close")`)
		global.gamemenu = false
		global.menuClose()
		openOtherToggled = false
		CustomEvent.call('sounds.playInterface', 'inventory/open_inv', 0.005)
		CustomEvent.call('client.everydayawards.close')
	} catch (e) {
		CustomEvent.callServer('client_trycatch', 'inventory/index', 'global.binderFunctions.GameMenuClose', `${e}`)
	}
}

global.binderFunctions.InventoryClose = (toggled = true) => {
	try {
		if (!global.gamemenu) return

		DropIntervalId = 0
		if (toggled) {
			CustomEvent.callServer('server.gamemenu.inventory.close')
			mp.gui.emmit(`window.accountStore.otherStatsData ('{}')`)
		}
		global.myStats = false
		mp.gui.emmit(`window.router.setHud();`)
		mp.gui.emmit(`window.events.callEvent("cef.inventory.Close")`)
		global.gamemenu = false
		global.menuClose()
		openOtherToggled = false
//		CustomEvent.call('sounds.playInterface', 'inventory/open_inv', 0.005)
		CustomEvent.call('client.everydayawards.close')
	} catch (e) {
		CustomEvent.callServer('client_trycatch', 'inventory/index', 'global.binderFunctions.GameMenuClose', `${e}`)
	}
}

global.GetItemData = (entity) => {
	try {
		if (entity == null || entity.type != 'object' || !mp.objects.exists(entity)) return
		if (entity['dropData'] && entity['dropData'].ItemId != undefined) {
			mp.gui.emmit(`window.hudItem.drop (${entity['dropData'].ItemId}, ${entity['dropData'].Count}, '${entity['dropData'].Data}')`)
		} //else if () {
		//	ObjectName
		//}
	} catch (e) {
		CustomEvent.callServer('client_trycatch', 'inventory/index', 'global.GetItemData', `${e}`)
	}
}

global.GetItem = (ItemId) => {
	mp.gui.emmit(`window.isItem([${ItemId}])`)
}

global.GetItems = (ItemsId) => {
	mp.gui.emmit(`window.isItem('${JSON.stringify(ItemsId)}')`)
}

// Fix für Warehouse schließen Problem
CustomEvent.register('cef:client:closeWarehouse', () => {
	try {
		// Schließe das Warehouse und setze den State korrekt zurück
		if (global.gamemenu) {
			global.binderFunctions.InventoryClose(true);
		}
		// Setze openOtherToggled explizit zurück
		openOtherToggled = false;
	} catch (e) {
		CustomEvent.callServer('client_trycatch', 'inventory/index', 'cef:client:closeWarehouse', `${e}`)
	}
})

CustomEvent.register('client.inventory.forceClose', () => {
	try {
		// Force close inventory system completely
		global.binderFunctions.InventoryClose(true);
	} catch (e) {
		CustomEvent.callServer('client_trycatch', 'inventory/index', 'client.inventory.forceClose', `${e}`)
	}
})
