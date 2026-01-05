import CustomEvent from "../utils/customEvents/eventsHandler";

global.dropEditor = false;

var resDrop = mp.game.graphics.getScreenActiveResolution(0, 0);

let MOVE_SENSITIVTY_DROP = 50;
let ROT_SENSITIVITY_DROP = 800;

let selObjDrop = null;
let oldPosDrop;
let oldRotDrop;
let modeDrop = 'Move';
let curBtnDrop;
let oldcursorPosDrop = [0, 0];

let xboxDrop;
let yboxDrop;
let zboxDrop;

let itemData = null;
const fireworkData = [
	-1611832715,
	-879052345,
	-1118757580,
	-1502580877]
	
CustomEvent.register('client.inventory.objecteditor', (objid, arrayName, index) => {
	try
	{
		global.binderFunctions.GameMenuClose ();
		global.OnObjectEditor (objid, null, (pos, rot, _) => {
			if (fireworkData.includes(objid) && global.isInSafeZone)
				return CustomEvent.call('notify', 1, 9, translateText("Фейерверк нельзя ставить в зеленой зоне"), 3000);
				
			CustomEvent.callServer('server.dropeditor.finish', arrayName, index, pos.x, pos.y, pos.z, 0, 0, rot.z);
		})
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "inventory/dropEditor", "client.inventory.objecteditor", `${e}`);
	}
});
