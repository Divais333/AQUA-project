import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register("client.fishing.minigame.open", () => {
    mp.gui.emitBrowser(`openMinigame_fish()`);
    global.menuOpen();
});

CustomEvent.register("client.fishing.minigame.end", (state) => CustomEvent.callServer("server.fishing.minigame.end", state));

CustomEvent.register("client.fishing.minigame.close", () => {
    global.menuClose();
    mp.gui.emitBrowser(`closeMinigame_fish()`);
});


var player = mp.players.local;
CustomEvent.register("startdiving", () => {
    player.setMaxTimeUnderwater(1000);
});


CustomEvent.register("client.fishing.store.open", (items) => {
    mp.gui.emitBrowser(`fishShop.Open(${items})`);
    global.menuOpen();
});

CustomEvent.register("client.fishing.store.action", (category, index, value) => CustomEvent.callServer("server.fishing.store.action", category, index, value));

CustomEvent.register("client.fishing.store.close", () => {
    mp.gui.emitBrowser(`fishShop.Reset()`);
    global.menuClose();
});