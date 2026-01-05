import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.org.create.",
    rpcName = "rpc.org.create.",
    serverName = "server.org.create.";

let isOpenCreateOrg = false;

CustomEvent.register(clientName + "init", (price) => {
    if (global.menuCheck() || isOpenCreateOrg) return;

    global.menuOpen();
    isOpenCreateOrg = true;

    mp.gui.emmit(`window.router.setView("FractionsCreate", ${price})`);


});

CustomEvent.register(clientName + "close", () => {
    if (!isOpenCreateOrg) return;

    global.menuClose();
    mp.gui.emmit('window.router.setHud()');
    isOpenCreateOrg = false;
});

CustomEvent.register(clientName + "buy", (isCrime, orgName) => {
    if (!global.antiFlood("table.missionUse", 500))
        return;

    CustomEvent.callServer(serverName + "buy", isCrime, orgName);
});