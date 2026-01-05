import CustomEvent from "./utils/customEvents/eventsHandler";

CustomEvent.register("client.christmas.gift.open", (type, name, data) => {
    mp.gui.emitBrowser(`GiftUI.open('${type}', '${name}', '${data}')`); 
    global.menuOpen();
});

CustomEvent.register("client.christmas.gift.close", () => {
    mp.gui.emitBrowser(`GiftUI.reset()`);
    global.menuClose();
});



CustomEvent.register("client.christmas.exChanger.action", (inedx) => CustomEvent.callServer("server.christmas.exChanger.action", inedx));

CustomEvent.register("client.christmas.exChanger.open", (name, items, type, date) => {
    mp.gui.emitBrowser(`ExChangerUI.open('${name}', ${items}, ${type}, ${date})`);
    global.menuOpen();
});

CustomEvent.register("client.christmas.exChanger.close", () => {
    mp.gui.emitBrowser(`ExChangerUI.reset()`);
    global.menuClose();
});