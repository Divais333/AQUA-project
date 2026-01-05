import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.policecomputer.",
    rpcName = "rpc.policecomputer.",
    serverName = "server.policecomputer.";

CustomEvent.register(clientName + "open", async () => {
    await global.awaitMenuCheck ();
    global.menuOpen();
    mp.gui.emmit(
        `window.router.setView("FractionsBortovoi")`
    );
    mp.discord.update('Изучает боттовой компьютер', `на gta5aqua.com под ID ${global.localplayer.remoteId}`);
});

CustomEvent.register(clientName + "close", async () => {
    mp.gui.emmit(`window.router.setHud();`);
    global.menuClose();
});

CustomEvent.register(clientName + "init", (json) => {
    personsArray = JSON.parse(json);
});

rpc.register(rpcName + "searchPerson", (name) => {
    const advert = adsArray.find(el => el.ID == addID)
    if (advert) {
        if(advert.Editor && advert.Editor.length && advert.Editor !== global.localplayer.name)
            return false;

        CustomEvent.callServer(serverName + "take", addID);
        selectedID = addID;
        return JSON.stringify (advert);
    }
    return false;
});