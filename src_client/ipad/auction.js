import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.ipad.auction.",
    rpcName = "rpc.ipad.auction.",
    serverName = "server.ipad.auction.";

CustomEvent.register(clientName + "load", () => {
    CustomEvent.callServer(serverName + "load");
});

CustomEvent.register(clientName + "close", () => {
    CustomEvent.callServer(serverName + "close");
    CustomEvent.callServer('IpadRemove');
});

const getData = (item) => {
    let betsList = [];

    item [11].forEach((betItem) => {
        betsList.push({
            name: betItem[0],
            bet: betItem[1],
        })
    });

    return {
        id: item [0],
        type: item [1],
        betCount: item [2],
        title: item [3],
        text: item [4],
        image: item [5],
        createPrice: item [6],
        lastPrice: item [7],
        createName: item [8],
        createUuid: item [9],
        time: item [10],
        betsList: betsList,
        lastBet: item [12]
    }
}

const unJson = (json) => {
    let returnJson = [];

    json = JSON.parse(json);

    json.forEach((item) => {
        returnJson.push(getData (item))
    });

    return returnJson;
}

let myAuctions = []
let auctions = []

CustomEvent.register(clientName + "init", (_myAuctions, _auctions) => {
    myAuctions = unJson (_myAuctions);
    auctions = unJson (_auctions);

    mp.gui.emmit(`window.listernEvent ('auction.load');`);
});

//

let selectCategory = 0;

CustomEvent.register(clientName + "selectCategory", (index) => {
    selectCategory = index;
});


CustomEvent.register(clientName + "getItem", (index) => {
    CustomEvent.callServer(serverName + "getItem", index);
});

rpc.register(rpcName + "getCategory", () => {
    return selectCategory;
});

let items = []
CustomEvent.register(clientName + "setItem", (json) => {
    items = []

    json = JSON.parse(json);
    json.forEach((item) => {
        items.push({
            id: item [0],
            name: item [1],
        })
    })

    mp.gui.emmit(`window.listernEvent ('auction.load');`);
    //mp.gui.emmit(`window.listernEvent ('auction.view', 'Main');`);
});

rpc.register(rpcName + "getItem", () => {
    return JSON.stringify(items);
});

//

let selectId = -1;

CustomEvent.register(clientName + "setItemId", (id) => {
    selectId = id;
});

CustomEvent.register(clientName + "add", (text, cameraLink, price) => {
    CustomEvent.callServer(serverName + "add", selectCategory, selectId, text, cameraLink, price);
    mp.gui.emmit(`window.listernEvent ('auction.view', 'Main');`);
    selectId = -1;
});

//

rpc.register(rpcName + "getMyList", () => {
    return JSON.stringify(myAuctions);
});

//

rpc.register(rpcName + "getList", () => {
    return JSON.stringify([
        ...myAuctions.filter(a => a.type === selectCategory),
        ...auctions.filter(a => a.type === selectCategory)
    ]);
});

rpc.register(rpcName + "getListItem", () => {
    let auction = myAuctions.find(a => a.id === selectId);
    if (auction) {
        selectCategory = auction.type;
        return JSON.stringify(auction);
    }

    auction = auctions.find(a => a.id === selectId);
    if (auction) {
        selectCategory = auction.type;
        return JSON.stringify(auction);
    }

    mp.gui.emmit(`window.listernEvent ('auction.view', 'Main');`);
    return false;
});

//


CustomEvent.register(clientName + "bet", (id, price) => {
    CustomEvent.callServer(serverName + "bet", id, price);
});


//

CustomEvent.register(clientName + "addMyItem", (json) => {
    json = JSON.parse(json);
    json = getData (json);

    myAuctions.push(json)

    mp.gui.emmit(`window.listernEvent ('auction.updateMyList');`);

    if (json.type === selectCategory && json.id === selectId)
        mp.gui.emmit(`window.listernEvent ('auction.updateItem');`);
    else if (selectId == -1) {
        selectId = json.id;
        selectCategory = json.type;
        mp.gui.emmit(`window.listernEvent ('auction.view', 'ListItem');`);
    }
});


CustomEvent.register(clientName + "addItem", (json) => {
    json = JSON.parse(json);
    auctions.push(getData (json))

    mp.gui.emmit(`window.listernEvent ('auction.updateList');`);
});


CustomEvent.register(clientName + "updateItem", (json) => {
    json = JSON.parse(json);

    json = getData (json);

    let index = myAuctions.findIndex(a => a.id === json.id);
    if (typeof myAuctions [index] === "object")
        myAuctions [index] = json;

    index = auctions.findIndex(a => a.id === json.id);
    if (typeof auctions [index] === "object")
        auctions [index] = json;

    if (json.type === selectCategory && json.id === selectId)
        mp.gui.emmit(`window.listernEvent ('auction.updateItem');`);
});

CustomEvent.register(clientName + "delItem", (id, isMain) => {

    let item = {};

    let index = myAuctions.findIndex(a => a.id === id);
    if (typeof myAuctions [index] === "object") {
        item = myAuctions [index];
        myAuctions.splice(index, 1);
        mp.gui.emmit(`window.listernEvent ('auction.updateMyList');`);
    }

    index = auctions.findIndex(a => a.id === id);
    if (typeof auctions [index] === "object") {
        item = auctions [index];
        auctions.splice(index, 1);
        mp.gui.emmit(`window.listernEvent ('auction.updateList');`);
    }

    if (!isMain && item.type === selectCategory && item.id === selectId) {
        selectId = -1;
        mp.gui.emmit(`window.listernEvent ('auction.view', 'Main');`);
    }
});