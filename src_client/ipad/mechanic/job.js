import CustomEvent from "../../utils/customEvents/eventsHandler";

const
    clientName = "client.ipad.mechjob.",
    rpcName = "rpc.ipad.mechjob.",
    serverName = "server.ipad.mechjob.";


let selectedOrders = {};
let orders = []
global.isInitMechList = false;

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

    global.isInitMechList = true;
    mp.gui.emmit(`window.listernEvent ('ipad.mech.getMenu');`);
})




CustomEvent.register(clientName + "jobEnd", () => {
    orders = [];

    global.isInitMechList = false;
    mp.gui.emmit(`window.listernEvent ('ipad.mech.getMenu');`);
})

CustomEvent.register(clientName + "add", (id, name, posX, posY, posZ) => {
    if (!global.isInitMechList)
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

    mp.gui.emmit(`window.listernEvent ('ipad.mechjob.update');`);

    mp.gui.chat.push(translateText("!{#00a86b}[ДИСПЕТЧЕР]: !{#ffffff}Игрок {0} вызвал автомеханика !{#ffcc00}({1}м)!{#ffffff}. Откройте телефон чтобы принять вызов", name, newItem.dist));
    CustomEvent.call('ipad.notify', 333, translateText("Появился новый заказ! :)"), 4);
});

CustomEvent.register(clientName + "dell", (id) => {
    if (!global.isInitMechList)
        return;

    const index = orders.findIndex(o => o.id === id);

    if (orders [index])
        orders.splice(index, 1);

    mp.gui.emmit(`window.listernEvent ('ipad.mechjob.update');`);
});

CustomEvent.register(clientName + "take", (id) => {
    if (!global.isInitMechList)
        return;

    const index = orders.findIndex(o => o.id === id);

    if (orders [index])
        CustomEvent.callServer(serverName + "take", id);
});

CustomEvent.register(clientName + "cancel", () => {
    CustomEvent.callServer("server.ipad.mech.cancel");
});


CustomEvent.register(clientName + "successCancel", () => {
    selectedOrders = {};
    global.isMechOrder = false;
    mp.gui.emmit(`window.listernEvent ('ipad.mechjob.load');`);
});


CustomEvent.register(clientName + "load", () => {
    CustomEvent.callServer(serverName + "load");
});


// Создайте массив для хранения маркеров

CustomEvent.register('createMarkerAndColshape', (x, y, z) => {
    let marker = mp.markers.new(40, new mp.Vector3(x, y, z + 10), 3,
    {
        direction: new mp.Vector3(0, 0, 0),
        rotation: new mp.Vector3(0, 0, 0),
        color: [255, 0, 0, 255],
        visible: true,
        dimension: 0
    });

   // NAPI.Marker.CreateMarker(MarkerType.Circle, new Vector3(-1055.6528, 6500.8403, -33.446693), new Vector3(0, 0, 0), new Vector3(0, 0, 0), 5.0, new Color(255, 0, 0));

/*
    setTimeout(() => {
        marker.destroy();
    }, 600000); // Удаление маркера через 10 минут
    */
});


/*
CustomEvent.register("deleteMarkers", () => {
    for (const marker of createdMarkers) {
        marker.destroy();
    }
    createdMarkers.length = 0; // Очищаем массив маркеров
});
*/

global.isMechOrder = false;

CustomEvent.register(clientName + "initSelect", (_selectedOrders, isTake) => {
    _selectedOrders = JSON.parse(_selectedOrders);

    selectedOrders = {};

    const playerPos = mp.players.local.position;

    if (_selectedOrders && _selectedOrders.length) {
        selectedOrders.name = _selectedOrders[0];
        global.isMechOrder = true;

        selectedOrders.pos = new mp.Vector3(_selectedOrders[1], _selectedOrders[2], _selectedOrders[3]);
        if (isTake)
            CustomEvent.call('createWaypoint', selectedOrders.pos.x, selectedOrders.pos.y);
        selectedOrders.dist = Math.round(global.vdist2(selectedOrders.pos, playerPos, true));

        selectedOrders.aStreet = global.getStreetName(selectedOrders.pos.x, selectedOrders.pos.y, selectedOrders.pos.z);
        selectedOrders.aArea = global.getAreaName(selectedOrders.pos.x, selectedOrders.pos.y, selectedOrders.pos.z);
        selectedOrders.area = global.getStreetName(selectedOrders.pos.x, selectedOrders.pos.y, selectedOrders.pos.z) + " - " + global.getAreaName(selectedOrders.pos.x, selectedOrders.pos.y, selectedOrders.pos.z);
    }

    mp.gui.emmit(`window.listernEvent ('ipad.mechjob.load');`);
});


rpc.register(rpcName + "getList", () => {
    return JSON.stringify(orders);
});

rpc.register(rpcName + "getSelect", () => {
    return JSON.stringify(selectedOrders);
});