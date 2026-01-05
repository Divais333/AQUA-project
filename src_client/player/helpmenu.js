import CustomEvent from "../utils/customEvents/eventsHandler";

let helpMenuState = false;

let isOpenEveryDayAward = false;

global.closeHelpMenu = () => {
    if(helpMenuState) {
        mp.gui.emmit(`window.router.setHud();`);
        helpMenuState = false;
        global.menuClose();
        mp.gui.cursor.visible = false;
    }

    if (isOpenEveryDayAward) {
        isOpenEveryDayAward = false;
        CustomEvent.call('client.battlepass.open');
        //CustomEvent.callServer('server.everydayaward.open', false);
    }
}

global.isNewChar = false;

CustomEvent.register('client:OnOpenHelpMenu', () => {
    global.isNewChar = true;
});


/*
CustomEvent.register('client:OnOpenHelpMenu', () => {
    try
    {
        CustomEvent.call('notify', 3, 9, translateText("Не забудь подойти к NPC Виталий ЗДебич, чтобы начать стартовую линейку квестов, которая познакомит тебя с нашим чудесным штатом!"), 3000);
        if (questNameToPeds [startActorName] && mp.peds.exists (questNameToPeds [startActorName])) {
            global.createCamera ("peds", questNameToPeds [startActorName]);
            global.localplayer.freezePosition(true);

            setTimeout(function() {
                mp.gui.chat.push(translateText("Не забудь подойти к !{#ff3333}NPC Виталий ЗДебич!{#FFF}, чтобы начать стартовую линейку квестов, которая познакомит тебя с нашим чудесным штатом!"));

                global.cameraManager.deleteCamera ('peds', true, 500);
                global.localplayer.freezePosition(false);

                global.binderFunctions.o_help ();
            }, 10000);
        } else
            global.binderFunctions.o_help ();
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/helpmenu", "client:OnOpenHelpMenu", `${e}`);
    }
});*/


CustomEvent.register('client:OnCloseHelpMenu', () => {
    closeHelpMenu();
});

global.binderFunctions.o_help = () => {
	if(global.chatActive) return;
    if(!global.menuCheck() && !helpMenuState)
    {
        global.menuOpen();
        mp.gui.emmit(`window.router.setView("PlayerHelp")`);
        gm.discord(translateText("Изучает меню помощи"));
        helpMenuState = true;
        mp.gui.cursor.visible = true;
    }
    else closeHelpMenu();
};

global.binderFunctions.c_help = () => {
    closeHelpMenu()
};

CustomEvent.register('client.help.waypoint', (waypoint) => {
    CustomEvent.callServer('server.help.waypoint', waypoint);
});