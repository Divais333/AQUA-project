import CustomEvent from "../utils/customEvents/eventsHandler";
const
    clientName = "client.phone.settings.",
    rpcName = "rpc.phone.settings.",
    serverName = "server.phone.settings.";

let settingData = {}

CustomEvent.register(clientName + "init", (json) => {
    settingData = JSON.parse(json);
});

rpc.register(rpcName + "isAir", () => {
    return settingData.IsAir;
});

CustomEvent.register(clientName + "air", () => {
    settingData.IsAir = !settingData.IsAir;
    CustomEvent.callServer(serverName + "air");
});

//

rpc.register(rpcName + "forbesVisible", () => {
    return settingData.ForbesVisible;
});

CustomEvent.register(clientName + "forbesVisible", () => {
    settingData.ForbesVisible = !settingData.ForbesVisible;
    CustomEvent.callServer(serverName + "forbesVisible");
});
//


CustomEvent.register(clientName + "removeSim", () => {
    CustomEvent.callServer(serverName + "removeSim");
});

//

rpc.register(rpcName + "bellId", () => {
    return settingData.BellId;
});

CustomEvent.register(clientName + "bellId", (id) => {
    settingData.BellId = id;
    CustomEvent.callServer(serverName + "bellId", id);
});

//

rpc.register(rpcName + "smsId", () => {
    return settingData.SmsId;
});

CustomEvent.register(clientName + "smsId", (id) => {
    settingData.SmsId = id;
    CustomEvent.callServer(serverName + "smsId", id);
});

//

//

rpc.register(rpcName + "wallpaper", () => {
    return settingData.Wallpaper;
});

CustomEvent.register(clientName + "wallpaper", (url) => {
    settingData.Wallpaper = url;
    CustomEvent.callServer(serverName + "wallpaper", url);
});

//

CustomEvent.register(clientName + "play", (url) => {
    CustomEvent.call("sounds.stop", "phoneSound");

    CustomEvent.call("sounds.playAmbient", url, {
        id: "phoneSound",
        volume: 0.05,
    });
});

