import CustomEvent from "../utils/customEvents/eventsHandler";

let IsCompensation = false;

CustomEvent.register("client.everydayawards", async (isInit, RealDay, json, WeekTime, donate) => {
    try
    {
		if (global.menuCheck() && !global.gamemenu) return;
        IsCompensation = isInit;
        mp.gui.emmit(`window.gameMenuView ("EverydayReward");`);
        gm.discord(translateText("Изучает ежедневные награды"));
        await global.wait(50);       
		mp.gui.emmit(`window.events.callEvent("cef.everydayreward.init", ${RealDay}, '${json}', ${WeekTime}, ${donate})`);
        if (!global.gamemenu) global.binderFunctions.GameMenuOpen ();
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/award", "client.everydayawards", `${e}`);
    }
});

CustomEvent.register("client.everydayawards.close", () => {
    try
    {
        if (IsCompensation)
            CustomEvent.callServer('IsCompensation');

        IsCompensation = false;
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/award", "client.everydayawards.close", `${e}`);
    }
});

CustomEvent.register("client.everydayawards.take", () => {
    CustomEvent.callServer('server.everydayaward.take')
    global.binderFunctions.GameMenuClose ()
});

CustomEvent.register("client.everydayawards.checkbox", () => {
    CustomEvent.callServer('server.everydayaward.checkbox')
});

CustomEvent.register("client.everydayawards.open", () => {
    CustomEvent.callServer('server.everydayaward.open', false)
});

