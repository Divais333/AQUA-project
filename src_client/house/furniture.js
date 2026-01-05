import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register('startEditing', (model) => {
	try
	{
		global.binderFunctions.GameMenuClose ();
		gm.discord(translateText("Расставляет мебель в доме"));
		global.OnObjectEditor (mp.game.joaat (model), null, (pos, rot, _) => {				
			CustomEvent.callServer('acceptEdit', pos.x, pos.y, pos.z, rot.x, rot.y, rot.z);
		},
		() => {			
			CustomEvent.callServer('cancelEdit');
			global.discordDefault ()
		}, true);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "house/furniture", "startEditing", `${e}`);
	}
});