import CustomEvent from "../utils/customEvents/eventsHandler";

let weddingToggled = false;

CustomEvent.register('client.wedding.married', (name, typeSurname) => {
    CustomEvent.callServer("server.wedding.married", name, typeSurname);
    global.binderFunctions.closeWedding ();
});

CustomEvent.register('client.wedding.open', (type, price) => {
    if (global.menuCheck()) return;
    global.menuOpen();
    weddingToggled = true;
    mp.gui.emmit(`window.router.setView("PlayerWedding", {type: ${type}, price: ${price}});`);
    gm.discord(translateText("Общается со священником"));
});

global.binderFunctions.closeWedding = () => {
    if (!weddingToggled) 
        return;

    mp.gui.emmit(`window.router.setHud();`);
    weddingToggled = false;
    global.menuClose();
}