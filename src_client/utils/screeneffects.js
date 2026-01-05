import CustomEvent from "../utils/customEvents/eventsHandler";

var lastScreenEffect = "";
CustomEvent.register('startScreenEffect', function (effectName, duration, looped) {
	try {
		lastScreenEffect = effectName;
		mp.game.graphics.startScreenEffect(effectName, duration, looped);
	} catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/screeneffects", "startScreenEffect", `${e}`);
	}
});

CustomEvent.register('stopScreenEffect', function (effectName) {
	try {
		var effect = (effectName == undefined) ? lastScreenEffect : effectName;
		mp.game.graphics.stopScreenEffect(effect);
	} catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/screeneffects", "stopScreenEffect", `${e}`);
	}
});

CustomEvent.register('stopAndStartScreenEffect', function (stopEffect, startEffect, duration, looped) {
	try {
		mp.game.graphics.stopScreenEffect(stopEffect);
		mp.game.graphics.startScreenEffect(startEffect, duration, looped);
	} catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/screeneffects", "stopAndStartScreenEffect", `${e}`);
	}
});

CustomEvent.register('screenFadeOut', function (duration) {
	try
	{
		global.FadeScreen (true, duration);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/screeneffects", "screenFadeOut", `${e}`);
	}
});

CustomEvent.register('screenFadeIn', function (duration) {
	try
	{
		global.FadeScreen (false, duration);
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "utils/screeneffects", "screenFadeIn", `${e}`);
	}
});