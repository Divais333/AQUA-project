import CustomEvent from "../../utils/customEvents/eventsHandler";
const
    clientName = "client.phone.taxijob.",
    rpcName = "rpc.phone.taxijob.",
    serverName = "server.phone.taxijob.";


let selectedOrders = {};
let orders = []
global.isInitTaxiList = false;

CustomEvent.register(clientName + "init", (json) => {
    orders = [];

    const playerPos = global.localplayer.position;

    json = JSON.parse(json);
    json.forEach((item) => {

        let newItem = {};

        newItem.id = item[0];
        newItem.name = item[1];
        newItem.pos = new mp.Vector3(item[2], item[3], item[4]);
        newItem.dist = Math.round(global.vdist2(newItem.pos, playerPos, true));
        newItem.aStreet = global.getStreetName(newItem.pos.x, newItem.pos.y, newItem.pos.z);
        newItem.aArea = global.getAreaName(newItem.pos.x, newItem.pos.y, newItem.pos.z);
        newItem.area = global.getStreetName(newItem.pos.x, newItem.pos.y, newItem.pos.z) + " - " + global.getAreaName(newItem.pos.x, newItem.pos.y, newItem.pos.z);

        orders.push(newItem);
    });

    global.isInitTaxiList = true;
    mp.gui.emmit(`window.listernEvent ('phone.taxi.getMenu');`);
})




CustomEvent.register(clientName + "jobEnd", () => {
    orders = [];

    global.isInitTaxiList = false;
    mp.gui.emmit(`window.listernEvent ('phone.taxi.getMenu');`);
})

CustomEvent.register(clientName + "add", (id, name, posX, posY, posZ) => {
    if (!global.isInitTaxiList)
        return;

    const playerPos = mp.players.local.position;

    let newItem = {};

    newItem.id = id;
    newItem.name = name;
    newItem.pos = new mp.Vector3(posX, posY, posZ);
    newItem.dist = Math.round(global.vdist2(newItem.pos, playerPos, true));
    newItem.aStreet = global.getStreetName(newItem.pos.x, newItem.pos.y, newItem.pos.z);
    newItem.aArea = global.getAreaName(newItem.pos.x, newItem.pos.y, newItem.pos.z);
    newItem.area = global.getStreetName(newItem.pos.x, newItem.pos.y, newItem.pos.z) + " - " + global.getAreaName(newItem.pos.x, newItem.pos.y, newItem.pos.z);

    orders.push(newItem);

    mp.gui.emmit(`window.listernEvent ('phone.taxijob.update');`);

    mp.gui.chat.push(translateText("!{#00a86b}[ДИСПЕТЧЕР]: !{#ffffff}Игрок {0} вызвал такси !{#ffcc00}({1}м)!{#ffffff}. Откройте телефон чтобы принять вызов", name, newItem.dist));
    CustomEvent.call('phone.notify', 228, translateText("Появился новый заказ! :)"), 4);
});

CustomEvent.register(clientName + "dell", (id) => {
    if (!global.isInitTaxiList)
        return;

    const index = orders.findIndex(o => o.id === id);

    if (orders [index])
        orders.splice(index, 1);

    mp.gui.emmit(`window.listernEvent ('phone.taxijob.update');`);
});

CustomEvent.register(clientName + "take", (id) => {
    if (!global.isInitTaxiList)
        return;

    const index = orders.findIndex(o => o.id === id);

    if (orders [index])
        CustomEvent.callServer(serverName + "take", id);
});

CustomEvent.register(clientName + "cancel", () => {
    CustomEvent.callServer("server.phone.taxi.cancel");
});


let DeliveryBlip = null;

CustomEvent.register("create.blip.delivery", (x, y, z) => {
    if (DeliveryBlip !== null) {
        DeliveryBlip.destroy();
    }
    const point = new mp.Vector3(x, y, z);
    DeliveryBlip = mp.blips.new(229, point, { shortRange: false });
});

CustomEvent.register("update.blip.delivery", (x, y, z) => {
    if (DeliveryBlip !== null) {
        DeliveryBlip.position = new mp.Vector3(x, y, z);
    }
});

CustomEvent.register("remove.blip.delivery", () => {
    if (DeliveryBlip !== null) {
        DeliveryBlip.destroy();
        DeliveryBlip = null;
    }
});


let truckBlip = null;

CustomEvent.register("create.blip.truck", (x, y, z) => {
    if (truckBlip !== null) {
        truckBlip.destroy();
    }
    const point = new mp.Vector3(x, y, z);
    truckBlip = mp.blips.new(67, point, { shortRange: false });
});

CustomEvent.register("remove.blip.truck", () => {
    if (truckBlip !== null) {
        truckBlip.destroy();
        truckBlip = null;
    }
});

let VzhBlip = null;

CustomEvent.register("create.blip.vzh", (x, y, z, name) => {
    if (VzhBlip !== null) {
        VzhBlip.destroy();
    }
    const point = new mp.Vector3(x, y, z);
    VzhBlip = mp.blips.new(818, point, { shortRange: false, name: name });
});


CustomEvent.register("remove.blip.vzh", () => {
    if (VzhBlip !== null) {
        VzhBlip.destroy();
        VzhBlip = null;
    }
});

CustomEvent.register(clientName + "successCancel", () => {
    selectedOrders = {};
    global.isTaxiOrder = false;
    mp.gui.emmit(`window.listernEvent ('phone.taxijob.load');`);
});

CustomEvent.register(clientName + "load", () => {
    CustomEvent.callServer(serverName + "load");
});

global.isTaxiOrder = false;

CustomEvent.register(clientName + "initSelect", (_selectedOrders, isTake) => {
    _selectedOrders = JSON.parse(_selectedOrders);

    selectedOrders = {};

    const playerPos = mp.players.local.position;

    if (_selectedOrders && _selectedOrders.length) {
        selectedOrders.name = _selectedOrders[0];
        global.isTaxiOrder = true;

        selectedOrders.pos = new mp.Vector3(_selectedOrders[1], _selectedOrders[2], _selectedOrders[3]);
        if (isTake)
            CustomEvent.call('createWaypoint', selectedOrders.pos.x, selectedOrders.pos.y);
        selectedOrders.dist = Math.round(global.vdist2(selectedOrders.pos, playerPos, true));

        selectedOrders.aStreet = global.getStreetName(selectedOrders.pos.x, selectedOrders.pos.y, selectedOrders.pos.z);
        selectedOrders.aArea = global.getAreaName(selectedOrders.pos.x, selectedOrders.pos.y, selectedOrders.pos.z);
        selectedOrders.area = global.getStreetName(selectedOrders.pos.x, selectedOrders.pos.y, selectedOrders.pos.z) + " - " + global.getAreaName(selectedOrders.pos.x, selectedOrders.pos.y, selectedOrders.pos.z);
    }

    mp.gui.emmit(`window.listernEvent ('phone.taxijob.load');`);
});


rpc.register(rpcName + "getList", () => {
    return JSON.stringify(orders);
});

rpc.register(rpcName + "getSelect", () => {
    return JSON.stringify(selectedOrders);
});