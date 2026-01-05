import CustomEvent from "../utils/customEvents/eventsHandler";
const
    clientName = "client.phone.tinder.",
    rpcName = "rpc.phone.tinder.",
    serverName = "server.phone.tinder.";

CustomEvent.register(clientName + "load", () => {
    CustomEvent.callServer(serverName + "load");
});

let profile = {}
let likes = []
let list = []

const addList = (json) => {
    json = JSON.parse(json);
    json.forEach((item) => {
        list.push({
            uuid: item[0],
            name: item[1],
            avatar: item[2],
            text: item[3],
        })
    })
}

CustomEvent.register(clientName + "init", (_profile, _likes, _list) => {
    _profile = JSON.parse(_profile);
    profile = {
        avatar: _profile[0],
        text: _profile[1],
        type: _profile[2],
        isVisible: _profile[3],
    }

    likes = []

    _likes = JSON.parse(_likes);
    _likes.forEach((item) => {
        likes.push({
            name: item[0],
            avatar: item[1],
            number: item[2],
        })
    })

    list = []
    addList (_list);

    mp.gui.emmit(`window.listernEvent ('phone.tinder.load', true);`);
});

CustomEvent.register(clientName + "create", () => {

    mp.gui.emmit(`window.listernEvent ('phone.tinder.load', false);`);
});

//

rpc.register(rpcName + "getList", () => {
    return JSON.stringify(list);
});

CustomEvent.register(clientName + "action", (uuid, isLove) => {
    list.splice(0, 1);
    CustomEvent.callServer(serverName + "action", uuid, isLove);
});

CustomEvent.register(clientName + "addList", (_list, isClear) => {
    if (isClear)
        list = [];

    addList (_list);
    mp.gui.emmit(`window.listernEvent ('phone.tinder.getList');`);
});

CustomEvent.register(clientName + "addLikes", (name, avatar, number) => {
    likes.push({
        name: name,
        avatar: avatar,
        number: number,
    })

    mp.gui.emmit(`window.listernEvent ('phone.tinder.getLikes');`);
});

//

rpc.register(rpcName + "getLikes", () => {
    return JSON.stringify(likes.reverse());
});

//

CustomEvent.register(clientName + "save", (avatar, text, type, isVisible) => {
    if (!global.antiFlood("tinder_save", 500))
        return true;

    profile = {
        avatar: avatar,
        text: text,
        type: type,
        isVisible: isVisible
    }

    mp.gui.emmit(`window.listernEvent ('phone.tinder.getProfile');`);
    CustomEvent.callServer(serverName + "save", avatar, text, type, isVisible);
});

//

rpc.register(rpcName + "getProfile", () => {
    return JSON.stringify(profile);
});