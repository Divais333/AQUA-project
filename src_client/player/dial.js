import CustomEvent from "../utils/customEvents/eventsHandler";

// DIAL //
var vall, off;

CustomEvent.register('dial', (act, val, reset) => {
    try
    {
        switch (act) {
            case "open":
                if (reset == true) 
                {
                    mp.gui.emmit('window.router.setHud()');
                    global.menuClose();
                }
                var off = Math.random(2, 5);

                val = val;
                off = off;
                mp.gui.emmit(
                    `window.router.setView("PlayerBreakingLock", {value: ${val}, off: ${off}})`
                );
                global.menuOpen();
                break;
            case "close":
                mp.gui.emmit('window.router.setHud()');
                global.menuClose();
                break;
            case "call":
                CustomEvent.callServer('dialPress', val);
                global.menuClose();
                break;
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/dial", "dial", `${e}`);
    }
});