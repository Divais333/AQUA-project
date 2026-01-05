import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.ipad.",
    rpcName = "rpc.ipad.",
    serverName = "server.ipad.";

ipadData.coming = {};

const maxCallTime = 45;

let callTime = null;

const stopSound = () => CustomEvent.call("sounds.stop", "call");

const closeCallView = () => mp.gui.emmit(`window.listernEvent ('downipad');`);
const isipadCall = () => mp.gui.emmit(`window.listernEvent ('isipadCall');`);

const clearTimeOut = (isEndTimeOut = false) => {
    if (!isEndTimeOut && callTime !== null)
        clearTimeout (callTime);

    if (isEndTimeOut)
        CustomEvent.call(clientName + "put");

    callTime = null;
}

const clearData = () => {
    ipadData.coming = {};
}

CustomEvent.register(clientName + "take", () => {//Поднять телефон
    CustomEvent.callServer(serverName + "take");
});

CustomEvent.register(clientName + "put", () => {//Отклонить

    CustomEvent.callServer(serverName + "put");

    clearTimeOut ();
    clearData ();
    closeCallView ();
    stopSound ();
});

CustomEvent.register(clientName + "callError", () => {
    //if (ipadData.coming.callStart)
    //    CustomEvent.callServer(serverName + "take");

    clearTimeOut ();
    clearData ();
    closeCallView ();
    stopSound ();
    global.ipadSound ("msgReceived", "abonentdaun.ogg");
});


CustomEvent.register(clientName + "call", (number) => {
    const contact = global.getContact(number);

    if (contact && contact.IsSystem) {
        mp.gui.emmit(`window.listernEvent ('ipad.call.onMessage', ${number});`);
        return;
    }

    CustomEvent.callServer(serverName + "call", number);

    //

    ipadData.coming = {
        Number: number,
        isCall: true,
        isComing: false,
    };

    //

    callTime = setTimeout(() => {
        clearTimeOut (true);
        clearData ();
        closeCallView ();
        stopSound ();
    }, maxCallTime * 1000);
});

CustomEvent.register(clientName + "callStart", () => {
    ipadData.coming.callStart = true; // Сбросить телефон

    //CustomEvent.call("sounds.stop", "call");

    global.ipadSound("call", "call.ogg", 0.25, true)
});

CustomEvent.register(clientName + "callAccept", () => {//Начали говорить
    ipadData.coming.isComing = true;

    if (ipadData.coming.callStart)
        delete ipadData.coming.callStart;

    clearTimeOut ();
    stopSound ();

    mp.gui.emmit(`window.listernEvent ('callAccept');`);
});

CustomEvent.register(clientName + "bell", (number) => {
    //
    ipadData.coming = {
        Number: number,
        isCall: false,
        isComing: false,
    };

    isipadCall ();

    CustomEvent.call('ipad.notify', number, translateText("Звонит вам.."), 5);
});

rpc.register(rpcName + "getComingipad", () => {
    if (ipadData.coming && ipadData.coming.Number) {
        const comingData = {
            ...ipadData.coming,
            ...getContact(ipadData.coming.Number),

        }
        return JSON.stringify(comingData);
    }

    return false;
});

rpc.register(rpcName + "isCall", () => {
    if (ipadData.coming && typeof ipadData.coming.Number !== "undefined")
        return true;
    else
        return false;
});

//

global.ipadMute = false;
CustomEvent.register(clientName + "mute", (toggled) => {
    global.ipadMute = toggled;
});
