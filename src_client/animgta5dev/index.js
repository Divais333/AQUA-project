import CustomEvent from "../utils/customEvents/eventsHandler";


global.binderFunctions.animgta5dev = (event) => {
    mp.console.logInfo(event);
    if (global.tableInFocus)
        return;

    if (!global.gamemenu) animgta5dev ();
};

let menuKeyHold = false;
let animationMenuOpen = false;  // Флаг для отслеживания состояния меню анимаций


mp.keys.bind(0x58, true, () => {
    menuKeyHold = true;
    animgta5dev();
});

mp.keys.bind(0x58, false, () => {
    if (animationMenuOpen) {
        global.binderFunctions.GameMenuClose();  // Закрытие меню анимаций
        animationMenuOpen = false;  // Сбрасываем флаг
        menuKeyHold = false;
    }
});

const animgta5dev = () => {
    if (!loggedin || chatActive || cuffed) return;
    if (!global.loggedin || global.chatActive || global.editing || global.cuffed || global.isDeath == true || global.isDemorgan == true || global.attachedtotrunk || global.menuCheck() || (global.inAirsoftLobby !== undefined && global.inAirsoftLobby >= 0) || global.localplayer.vehicle) {
        return;
    }
    animationMenuOpen = true;
    mp.gui.emmit(`window.router.setPopUp("Animgta5dev")`);
    global.gamemenu = true;
    global.menuOpen(true);
}