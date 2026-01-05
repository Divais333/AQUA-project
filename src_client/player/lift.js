// ELEVATOR //
import CustomEvent from "../utils/customEvents/eventsHandler";
var liftcBack = "";

function openLift(type, cBack) {
    if (global.menuCheck()) return;
    let floors = [
        [translateText("Гараж"), translateText("1 этаж"), translateText("49 этаж"), translateText("Крыша")],
        [translateText("Гараж"), translateText("Бункер"), translateText("Крыша"), translateText("Склад")]
    ];
    mp.gui.emmit(`window.router.setView("PlayerLift", ${JSON.stringify (floors[type])})`);
    global.menuOpen();
    liftcBack = cBack;
}

function closeLift() {
    global.menuClose();
    mp.gui.emmit(`window.router.setHud();`);
    liftcBack = "";
}

CustomEvent.register('openlift', (type, cBack) => {
    openLift(type, cBack);
});

CustomEvent.register('lift', (act, data) => {
    switch (act) {
        case "stop":
            closeLift();
            break;
        case "start":
            CustomEvent.callServer(liftcBack, data);
            closeLift();
            break;
    }
});