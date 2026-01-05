import CustomEvent from "../../utils/customEvents/eventsHandler";
require("./job");


const
    clientName = "client.phone.mech.",
    rpcName = "rpc.phone.mech.",
    serverName = "server.phone.mech.";


let orderMech = {};

const onCancelOrder = () => {

    const shape = orderMech.shape;

    orderMech = {};

    if (typeof shape !== "undefined")
        shape.destroy();

    CustomEvent.call('deleteBlip', "mech");
    CustomEvent.call('deleteBlip', "mechCircle");
}
const onSelectOrder = () => orderMech = {
    isOrder: true
};

rpc.register(rpcName + "getOrder", () => {
    return JSON.stringify(orderMech)
});

const onUpdateOrder = () => {

    mp.gui.emmit(`window.listernEvent ('phone.mech.load');`);

    if (orderMech.pos) {

        CustomEvent.call("createBlip", "mech", translateText("Такси"), 636, orderMech.pos, 1.25, 5);

        if (typeof orderMech.shape === "undefined") {
            const playerPos = mp.players.local.position;

            CustomEvent.call("createBlip", "mechCircle", "", 9, playerPos, false, 5, 155, undefined, 15);

            orderMech.shape = mp.colshapes.newSphere(playerPos.x, playerPos.y, playerPos.z, 15);
        }
    }
}

CustomEvent.register('playerExitColshape', (shape) => {
    if (orderMech && orderMech.shape && typeof orderMech.shape !== "undefined" && shape && shape === orderMech.shape) {
        CustomEvent.call(clientName + "cancel");
    }
});

CustomEvent.register(clientName + "order", () => {
    if (!orderMech.isOrder) {
        CustomEvent.callServer(serverName + "order");
    }
});

CustomEvent.register(clientName + "successOrder", () => {
    onSelectOrder ();

    onUpdateOrder ();
});

CustomEvent.register(clientName + "cancel", () => {
    if (orderMech.isOrder) {
        CustomEvent.callServer(serverName + "cancel");
    }
});

CustomEvent.register(clientName + "successCancel", () => {
    onCancelOrder ();

    onUpdateOrder ();
});

CustomEvent.register(clientName + "updateOrder", (driver, number, posX, posY, posZ) => {
    if (orderMech.isOrder) {
        orderMech.driver = driver;
        orderMech.number = number;
        orderMech.pos = new mp.Vector3(posX, posY, posZ);

        onUpdateOrder ();
    }
});

CustomEvent.register(clientName + "updatePosOrder", (posX, posY, posZ) => {
    if (orderMech.isOrder) {
        orderMech.pos = new mp.Vector3(posX, posY, posZ);

        onUpdateOrder ();
    }
});

rpc.register(rpcName + "getMenu", () => {

    if (global.isMechOrder)
        return "Driver"
    else if (global.isInitMechList)
        return "List"

    return "Client"
});



///global.isInitMechList
















/*

let isOpenMenumech = false;

CustomEvent.register(clientName + "open", () => {
    if (Natives.IS_WAYPOINT_ACTIVE ())
        Natives._DELETE_WAYPOINT ();

    isOpenMenumech = true;
});

CustomEvent.register(clientName + "close", () => {
    isOpenMenumech = false;
});























CustomEvent.register("render", () => {
    if (!global.loggedin || true)
        return;

    if (!global.isPhoneOpen)
        return;

    if (!isOpenMenumech)
        return;

    if (Natives.IS_WAYPOINT_ACTIVE ()) {
        let returnPosition = global.GetWaypointCoords ();
        if(returnPosition !== null)
            mp.gui.emmit(`window.listernEvent ('phonemechPos', '${JSON.stringify(returnPosition)}');`);
    }

});

rpc.register(rpcName + "getItem", () => {
    let returnList = {};

    const playerPos = mp.players.local.position;

    returnList.icon = "clubs";
    returnList.name = global.getStreetName(playerPos.x, playerPos.y, playerPos.z) + " | " + global.getAreaName(playerPos.x, playerPos.y, playerPos.z);
    returnList.pos = playerPos;

    returnList.dist = Math.round(global.vdist2(returnList.pos, playerPos, true));

    return JSON.stringify (returnList);
});*/