import CustomEvent from "../utils/customEvents/eventsHandler";
let isInterface = false;

global.input = {
    head: "",
    desc: "",
    len: "",
    cBack: "",
    set: function (h, d, l, c) {
        this.head = h, this.desc = d;
        this.len = l, this.cBack = c;
        //if (global.menuCheck()) return;
        mp.gui.emmit(
            `window.router.setPopUp("PopupInput", {title: '${this.head}', plholder: '${this.desc}', length: ${this.len}});`
        );
        mp.gui.cursor.visible = true;
        isInterface = false;
        if (!global.menuCheck ()) {
            global.menuOpen();
            isInterface = true;
            global.isPopup = true;
        }
    },
    open: function () {
        if (global.menuCheck()) return;
        mp.gui.emmit(`window.router.setPopUp("PopupInput")`);
        global.menuOpen();
        //CustomEvent.call('startScreenEffect', "MenuMGHeistIn", 1, true);
    },
    close: function () {
        mp.gui.emmit(`window.router.setPopUp()`);
        if (isInterface) 
            global.menuClose();
        isInterface = false;
        global.isPopup = false;
        //CustomEvent.call('stopScreenEffect', "MenuMGHeistIn");
    }
};

CustomEvent.register('input', (text) => {
    try
    {
        if (input.cBack == "") return;

        if (input.cBack == "join_private_lobby")
            CustomEvent.call('airsoft_joinPrivateLobby_client', 2, text);
        else if (input.cBack == "mafia_join_private_lobby")
            CustomEvent.call('mafia_joinPrivateLobby_client', 2, text);
        else if (input.cBack == "tanks_join_private_lobby")
            CustomEvent.call('tanks_joinPrivateLobby_client', 2, text);
        else if (input.cBack == "setCruise")
            CustomEvent.call('setCruiseSpeed', text);
        else if (input.cBack == "boombox")
            CustomEvent.callServer('setFirstBoomboxURL', text);
        else if (input.cBack == "update_boombox_url")
            CustomEvent.callServer('updateBoomboxURL', text);
        else if (input.cBack == 'take_frac_ammo')
            CustomEvent.callServer('server.takeFractionAmmo', text);
        else if (input.cBack == "sendReportFromClientInput")
            CustomEvent.callServer('sendReportFromClient', text);
        else 
            CustomEvent.callServer('inputCallback', input.cBack, text);
        
            input.cBack = "";
        input.close();
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/input", "input", `${e}`);
    }
});

CustomEvent.register('openInput', (h, d, l, c) => {
    //if (global.menuCheck()) return;
    input.set(h, d, l, c);
    //input.open();
})

CustomEvent.register('closeInput', () => {
    input.close();
})