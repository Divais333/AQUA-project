import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.ipad.",
    rpcName = "rpc.ipad.",
    serverName = "server.ipad.";

/***
 * Recents - [{}...]
 *      Number - int
 *      Time - DateTime
 *      IsCall - Bolean,
 *      Duration - int
 */

ipadData.recents = [];

CustomEvent.register(clientName + "initRecents", (json) => {
    json = JSON.parse(json);

    json.forEach((item) => {
        const recentData = {
            number: item[0],
            time: item[1],
            isCall: item[2],
            duration: item[3]
        }

        ipadData.recents.push(recentData);
    })
});

const maxRecent = 35;

const addRecents = (number, isCall, time, duration = -1) => {

    const recentData = {
        number: number,
        time: JSON.parse(time),
        isCall: isCall,
        duration: duration
    }

    const index = ipadData.recents.findIndex(r => r.number === number);

    if (typeof ipadData.recents [index] === "object")
        ipadData.recents.splice(index, 1);

    ipadData.recents.push(recentData);

    if (ipadData.recents.length >= maxRecent)
        ipadData.recents.splice(ipadData.recents.length - 1, 1);
}

CustomEvent.register(clientName + "addRecent", addRecents);

const updateRecent = (duration) => {
    const index = ipadData.recents.length - 1;

    if (typeof ipadData.recents [index] === "object")
        ipadData.recents [index].duration = duration;
}
CustomEvent.register(clientName + "updateRecent", updateRecent);

const getRecents = () => {
    let contactsData = [];

    ipadData.recents.forEach((recent) => {
        contactsData.unshift({
            ...recent,
            ...global.getContact (recent.number),
        });
    });

    return contactsData;
}

rpc.register(rpcName + "getRecents", () => {
    return JSON.stringify (getRecents ());
});

rpc.register(rpcName + "recentsClear", () => {
    ipadData.recents = [];
    CustomEvent.callServer(serverName + "recentsClear");
    return true;
});