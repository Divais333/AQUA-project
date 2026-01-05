import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.phone.",
    rpcName = "rpc.phone.",
    serverName = "server.phone.";

phoneData.coming = {};

const maxCallTime = 45;

let callTime = null;

const stopSound = () => CustomEvent.call("sounds.stop", "call");

const closeCallView = () => mp.gui.emmit(`window.listernEvent ('downPhone');`);
const isPhoneCall = () => mp.gui.emmit(`window.listernEvent ('isPhoneCall');`);

const clearTimeOut = (isEndTimeOut = false) => {
    if (!isEndTimeOut && callTime !== null)
        clearTimeout (callTime);

    if (isEndTimeOut)
        CustomEvent.call(clientName + "put");

    callTime = null;
}

const clearData = () => {
    phoneData.coming = {};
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
    //if (phoneData.coming.callStart)
    //    CustomEvent.callServer(serverName + "take");

    clearTimeOut ();
    clearData ();
    closeCallView ();
    stopSound ();
    global.phoneSound ("msgReceived", "abonentdaun.ogg");
});


CustomEvent.register(clientName + "call", (number) => {
    const contact = global.getContact(number);

    if (contact && contact.IsSystem) {
        mp.gui.emmit(`window.listernEvent ('phone.call.onMessage', ${number});`);
        return;
    }

    CustomEvent.callServer(serverName + "call", number);

    //

    phoneData.coming = {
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
    phoneData.coming.callStart = true; // Сбросить телефон

    //CustomEvent.call("sounds.stop", "call");

    global.phoneSound("call", "call.ogg", 0.25, true)
});

CustomEvent.register(clientName + "callAccept", () => {//Начали говорить
    phoneData.coming.isComing = true;

    if (phoneData.coming.callStart)
        delete phoneData.coming.callStart;

    clearTimeOut ();
    stopSound ();

    mp.gui.emmit(`window.listernEvent ('callAccept');`);
});

CustomEvent.register(clientName + "bell", (number) => {
    //
    phoneData.coming = {
        Number: number,
        isCall: false,
        isComing: false,
    };

    isPhoneCall ();

    CustomEvent.call('phone.notify', number, translateText("Звонит вам.."), 5);
});

rpc.register(rpcName + "getComingPhone", () => {
    if (phoneData.coming && phoneData.coming.Number) {
        const comingData = {
            ...phoneData.coming,
            ...getContact(phoneData.coming.Number),

        }
        return JSON.stringify(comingData);
    }

    return false;
});

rpc.register(rpcName + "isCall", () => {
    if (phoneData.coming && typeof phoneData.coming.Number !== "undefined")
        return true;
    else
        return false;
});

//

global.phoneMute = false;
CustomEvent.register(clientName + "mute", (toggled) => {
    global.phoneMute = toggled;
});
