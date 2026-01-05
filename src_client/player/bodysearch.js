import CustomEvent from "../utils/customEvents/eventsHandler";

// BODY SEARCH //
global.isBSearchActive = false;

CustomEvent.register('bsearch', (act) => {

    switch (act) {
        case 1:
            CustomEvent.callServer('pSelected', global.entity, translateText("Посмотреть лицензии"));
            break;
        case 2:
            CustomEvent.callServer('pSelected', global.entity, translateText("Посмотреть паспорт"));
            break;
        default:
            global.isBSearchActive = false;
            global.menuClose();
            mp.gui.emmit(`window.router.setHud();`);
            break;
    }
});

CustomEvent.register('bsearchOpen', (data) => {
    if (global.menuCheck()) return;
    global.menuOpen();
    global.isBSearchActive = data;
    mp.gui.emmit(`window.router.setView("FractionsBSearch", ${data});`);
})