import CustomEvent from "../utils/customEvents/eventsHandler";

const boomboxInfo = {
    startedBoomboxMusic: false,
    isBoomboxOwner: false,
    boomboxCoords: undefined
};

CustomEvent.register("setBoomboxInfo", (_isOwner, _coords = undefined) => {
	try
	{
        boomboxInfo.isBoomboxOwner = _isOwner;
        boomboxInfo.boomboxCoords = _coords;
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/boombox", "setBoomboxInfo", `${e}`);
    }
});

CustomEvent.register("playBoomboxMusic", (_url) => {
	try
	{
        if (!boomboxInfo.startedBoomboxMusic) {
            boomboxInfo.startedBoomboxMusic = true;
            CustomEvent.call('client.sounds.play2d', _url, global.MaxVolumeBoombox * 0.01 * (100 * 0.01));
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/boombox", "playBoomboxMusic", `${e}`);
    }
});

CustomEvent.register("stopBoomboxMusic", () => {
	try
	{
        if (boomboxInfo.startedBoomboxMusic === true) {
            CustomEvent.call('client.sounds.stop2d');
            boomboxInfo.startedBoomboxMusic = false;
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/boombox", "stopBoomboxMusic", `${e}`);
    }
});

let updateBoomboxTimer = 0;
mp.keys.bind(0x45, true, () => {
    if (global.menuCheck() || !boomboxInfo.isBoomboxOwner || boomboxInfo.boomboxCoords === undefined || mp.game.gameplay.getDistanceBetweenCoords(global.localplayer.position.x, global.localplayer.position.y, global.localplayer.position.z, boomboxInfo.boomboxCoords.x, boomboxInfo.boomboxCoords.y, boomboxInfo.boomboxCoords.z, true) > 3) {
        return;
    }

    if (new Date().getTime() - updateBoomboxTimer >= 1000) {
        CustomEvent.callServer("boomboxManageMenu");
        updateBoomboxTimer = new Date().getTime();
    }
});