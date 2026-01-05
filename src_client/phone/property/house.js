import CustomEvent from "../../utils/customEvents/eventsHandler";

const
    clientName = "client.phone.house.",
    rpcName = "rpc.phone.house.",
    serverName = "server.phone.house.";

CustomEvent.register(clientName + "load", () => {
    CustomEvent.callServer(serverName + "load");
});

let menuAccess = {};
let residentsData = {};
let houseData = {};
let garagesData = {};
let houseFurnitures = [];

let isCloseRemote = false;

CustomEvent.register(clientName + "init", (_menuAccess, carsData, _residentsData, _houseData, housePos, _garagesData, _houseFurnitures) => {
    menuAccess = JSON.parse(_menuAccess)
    residentsData = JSON.parse(_residentsData);
    houseData = JSON.parse(_houseData);
    garagesData = JSON.parse(_garagesData);
    houseFurnitures = JSON.parse(_houseFurnitures);


    houseData = JSON.parse (_houseData);
    if (houseData && Object.values (houseData) && Object.values (houseData).length) {
        housePos = JSON.parse (housePos);

        houseData.area = global.getAreaName (housePos.x, housePos.y, housePos.z);
    }

    mp.gui.emmit(`window.listernEvent ('phoneHouseInit');`);


    //
    CustomEvent.call("client.phone.cars.init", carsData, menuAccess.includes("inGarage"), menuAccess.includes("sell"));
    CustomEvent.call("client.gamemenu.cars.init", carsData, menuAccess.includes("inGarage"), menuAccess.includes("sell"));

    isCloseRemote = menuAccess.includes("inPark")
});


CustomEvent.register(clientName + "close", () => {//+
    if (isCloseRemote)
        CustomEvent.callServer('server.house.close');

    isCloseRemote = false;
});

rpc.register(rpcName + "getStats", () => {
    return JSON.stringify(menuAccess);
});

rpc.register(rpcName + "houseData", () => {
    return JSON.stringify(houseData);
});

rpc.register(rpcName + "houseFurnitures", () => {
    return JSON.stringify(houseFurnitures);
});

rpc.register(rpcName + "residentsData", () => {
    return JSON.stringify(residentsData);
});

rpc.register(rpcName + "garagesData", () => {
    return JSON.stringify(garagesData);
});

//


CustomEvent.register(clientName + "fUse", (id, type) => {//+

    if (type)
        CustomEvent.call('client.phone.close');

    CustomEvent.callServer('server.house.furniture.use', id, type);
    gm.discord(translateText("Пользуется мебелью"));
});

CustomEvent.register(clientName + "action", (action) => {//+
    CustomEvent.call('client.phone.close');

    CustomEvent.callServer('server.house.action', action);
});

CustomEvent.register(clientName + "openPark", () => {//+
    CustomEvent.call('client.phone.close');

    CustomEvent.call('client.parking.open');
});


CustomEvent.register(clientName + "fBuy", (name) => {//+
    CustomEvent.call('client.phone.close');
    CustomEvent.callServer('server.house.furniture.buy', name);
    gm.discord(translateText("Покупает мебель в дом"));
});

CustomEvent.register(clientName + "rAccess", (name, action) => {//+
    CustomEvent.callServer('server.house.resident.access', name, action);
});

CustomEvent.register(clientName + "rDell", (name) => {//+
    CustomEvent.call('client.phone.close');
    CustomEvent.callServer('server.house.resident.dell', name);
});