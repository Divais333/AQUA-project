import CustomEvent from "../utils/customEvents/eventsHandler";

global.cef = mp.browsers.new(`http://package/radio/index.html`);

const localPlayer = mp.players.local;

mp.game.audio.setUserRadioControlEnabled(false);
mp.game.audio.setFrontendRadioActive(false);

global.vehicleRadioOpened = false;

mp.keys.bind(global.Keys.VK_Q, false, () => {
    if (!global.loggedin || global.chatActive || (global.menuOpened && !global.vehicleRadioOpened) || !localPlayer.vehicle || localPlayer.vehicle.getPedInSeat(-1) != localPlayer.handle) return;
    
    if (!global.vehicleRadioOpened)
        CustomEvent.callServer("server.vehicleRadio.open");
    else
        CustomEvent.call("client.vehicleRadio.close");
});

CustomEvent.register("client.vehicleAudio.init", (list) =>
    global.cef.execute(`AudioPlayerUI.List = ${list}`));

CustomEvent.register("client.vehicleRadio.open", (id) => {
    if (localPlayer.vehicle == null || localPlayer.vehicle.getPedInSeat(-1) != localPlayer.handle) return;

    var soundData = global.getSoundByHandle(localPlayer.vehicle.handle);
    
    var volume = soundData ? soundData._volume : 100;
    var pausing = soundData ? soundData.paused : true;
    var loop = soundData ? soundData._loop : false;
    var url = soundData ? soundData.url : "";

    global.cef.execute(`AudioPlayerUI.Open('${id}', '${url}', ${volume}, ${pausing}, ${loop})`);
    global.vehicleRadioOpened = true;

    if (!global.menuOpened)
        global.menuOpen()
});

CustomEvent.register("client.vehicleRadio.close", () => {
    if (!global.vehicleRadioOpened) return;

    global.cef.execute(`AudioPlayerUI.Reset()`);
    global.menuClose();
    global.vehicleRadioOpened = false;
});