import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.businessmanage.",
    rpcName = "rpc.businessmanage.",
    serverName = "server.businessmanage.";

let businessStats = {}
let businessStock = []
let businessOrders = []

let getTopProd = []
let getTopPlayers = []

CustomEvent.register(clientName + "open", async (jsonStats, jsonStock, jsonOrders) => {
    businessStats = JSON.parse(jsonStats);
    businessStock = JSON.parse(jsonStock);
    businessOrders = JSON.parse(jsonOrders);
    await global.awaitMenuCheck ();
    global.menuOpen();
    mp.gui.emmit(
        `window.router.setView("BusinessManage")`
    );
    gm.discord(translateText("Verwaltet sein Geschäft"));
});

rpc.register(rpcName + "getStats", () => {
	return JSON.stringify (businessStats);
});

rpc.register(rpcName + "getOrders", () => {
	return JSON.stringify (businessOrders);
});

rpc.register(rpcName + "getStocks", () => {
	return JSON.stringify (businessStock);
});

CustomEvent.register(clientName + "getHistory", () => {
    CustomEvent.callServer(serverName + 'gethistory');
})

CustomEvent.register(clientName + "setHistory", (jsonProd, jsonUser) => {
    json = JSON.parse(json);

    json.forEach((data) => {
        getTopProd.push({
            name: data[4],
            price: data[5]
        })
        getTopPlayers.push({
            uuid: `${data[3]}`, //fix toString(); (data[3]).toString(36)
            name: data[4],
            price: data[5]
        })
    })

    mp.gui.emmit(`window.listernEvent.updateBusinessHistory ();`);

})

rpc.register(rpcName + "getTopProd", () => {
    return JSON.stringify (getTopProd);
});




























CustomEvent.register('client.businessmanage.cancelOrder', (id) => {
	try
	{
        if(id) CustomEvent.callServer('server.businessmanage.cancelOrder', id);
	}
	catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "fractions/businessmanage", "client.businessmanage.cancelOrder", `${e}`);
    }
})

CustomEvent.register('client.businessmanage.makeOrder', (id) => {
	try
	{
        if(id) CustomEvent.callServer('server.businessmanage.makeOrder', id);
	}
	catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "fractions/businessmanage", "client.businessmanage.makeOrder", `${e}`);
    }
})

CustomEvent.register('client.businessmanage.changePrice', (id, price) => {
	try
	{
        if(id) CustomEvent.callServer('server.businessmanage.changePrice', id);
	}
	catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "fractions/businessmanage", "client.businessmanage.changePrice", `${e}`);
    }
})

CustomEvent.register('client.businessmanage.fillStocks', (id) => {
	try
	{
        if(id) CustomEvent.callServer('server.businessmanage.fillStocks', id);
	}
	catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "fractions/businessmanage", "client.businessmanage.fillStocks", `${e}`);
    }
})

CustomEvent.register('client.businessmanage.sellBiz', () => {
	try
	{
        if(id) CustomEvent.callServer('server.businessmanage.sellBiz');
	}
	catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "fractions/businessmanage", "client.businessmanage.sellBiz", `${e}`);
    }
})