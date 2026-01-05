import CustomEvent from "../../utils/customEvents/eventsHandler";

require("./business");
require("./house");


const
    clientName = "client.ipad.",
    rpcName = "rpc.ipad.",
    serverName = "server.ipad.";


CustomEvent.register(clientName + "loadProperty", () => {
    CustomEvent.callServer(serverName + "loadProperty");
});

let propertyList = [];

CustomEvent.register(clientName + "propertyInit", (json) => {
    json = JSON.parse(json);

    propertyList = [];
    json.forEach((item) => {
        propertyList.push({
            type: item[0],
            isOwner: item[1],
            id: item[2]
        })
    })

    mp.gui.emmit(`window.listernEvent ('ipadMainPropertyLoad');`);
});


rpc.register(rpcName + "getProperty", () => {
    return JSON.stringify(propertyList);
});
