import CustomEvent from "../utils/customEvents/eventsHandler";

const messageType = {
    text: 0,
    map: 1,
    img: 2,
    sticker: 3
}

const messageStatus = {
    sent: 0,
    received: 1,
    error: 2
}

const
    clientName = "client.ipad.",
    rpcName = "rpc.ipad.",
    serverName = "server.ipad.";

global.messagesData = {};

messagesData.list = [];
messagesData.messages = {};
messagesData.draft = {};

let selectNumber = null;

const onSelectNumber = (number) => {
    if (selectNumber === number)
        return;

    selectNumber = number;

    if (!number)
        CustomEvent.callServer(serverName + "sNumber", -1);
    else {
        updateStatus (number);
        CustomEvent.callServer(serverName + "sNumber", number);
    }
}

CustomEvent.register(clientName + "closeMessage", () => {
    onSelectNumber (null);
});

const getMessageData = (number, date, text, type, isMe, status) => {
    const data = {
        Number: number,
        Avatar: null,
        Name: number,
        Date: date,
        Text: text,
        Type: type,
        IsMe: isMe,
        Status: isMe ? true : status
    }
    return data;
}

CustomEvent.register(clientName + "initMessages", (json) => {
    messagesData.list = [];
    messagesData.messages = {};
    messagesData.draft = {};

    json = JSON.parse(json);

    json.forEach((item, index) => {
        messagesData.list.push(getMessageData (item[1], item[4], item[2], item[3], item[5]));
    });
});

rpc.register(rpcName + "getMessages", () => {

    selectNumber = null;

    let returnData = [];

    messagesData.list.forEach(message => {
        const newMessage = {
            ...message
        };

        const draftText = getDraftText (newMessage.Number);
        if (typeof draftText === "string" && draftText.length > 0) {
            newMessage.DraftText = draftText;
        }

        const contactData = ipadData.contacts [newMessage.Number];
        if (typeof contactData === "object") {
            newMessage.Name = contactData.Name;
            newMessage.Avatar = contactData.Avatar;
        }

        const chatStatus = messagesData.ChatStatus [newMessage.Number];
        if (chatStatus && chatStatus.IsWrite) {
            newMessage.IsWrite = true;
        }

        returnData.push(newMessage)
    })

    return JSON.stringify (returnData);
});

const updateListData = (number, date, text, type, isMe, status) => {
    const index = messagesData.list.findIndex(a => a.Number == number);

    if (typeof messagesData.list [index] === "object")
        messagesData.list.splice(index, 1);

    messagesData.list.unshift(getMessageData (number, date, text, type, isMe, status));
}

const updateStatus = (number) => {
    const index = messagesData.list.findIndex(a => a.Number == number);

    if (typeof messagesData.list [index] === "object" && !messagesData.list [index].Status) {
        messagesData.list [index].Status = true;
        CustomEvent.callServer(serverName + "updStatus", number);
    }
}

//

const getDraftText = (number) => {
    const draftText = messagesData.draft [number];
    if (typeof draftText === "string" && draftText.length > 0) {
        return draftText;
    }
    return "";
}

CustomEvent.register(clientName + "draftMessages", (text) => {
    if (typeof selectNumber === "number") {
        if (text && text.length)
            messagesData.draft [selectNumber] = text;
        else
            delete messagesData.draft [selectNumber];
    }
});

rpc.register(rpcName + "getDraftMessages", (number) => {
    return getDraftText(number);
});

//

const maxCountMessages = 15;

const getMessage = (messageList, id = -1) => {
    let messages = [];
    const index = id === -1 ? messageList.length : messageList.findIndex(m => m.Id === id);

    for(let i = index - maxCountMessages; i < index; i++) {
        if (messageList [i])
            messages.push(messageList [i]);
    }
    return JSON.stringify (messages);
}

rpc.register(rpcName + "getMessage", (number) => {

    onSelectNumber (Number (number));

    const messageData = messagesData.messages [number];

    if (typeof messageData === "object") {
        const messages = getMessage (messageData);
        onSendMessageDefault (number);
        return messages;
    }

    if (messageData !== -1) {
        messagesData.messages [number] = -1;//Антифлуд что бы не выщзывать запрос на сервер еще раз после того как запросили сообщения

        CustomEvent.callServer(serverName + "getMsg", number);
    }

    return JSON.stringify([])
});

rpc.register(rpcName + "requestMessages", (id) => {
    if (typeof selectNumber === "number") {
        const messageData = messagesData.messages [selectNumber];

        if (typeof messageData === "object") {
            return getMessage (messageData, id);
        }
    }
    return null;
});

CustomEvent.register(clientName + "setMsg", (number, json) => {
    json = JSON.parse(json);

    let messages = [];

    json.forEach((item, index) => {
        messages.push({
            Text: item [1],
            Date: item [2],
            Me: item [3],
            Type: item [4],
            Status: messageStatus.received,
            Id: item [0]
        })
    });

    if (selectNumber === number) {
        mp.gui.emmit(`window.listernEvent ('messageInit', '${getMessage(messages)}');`);
        onSendMessageDefault (number);
    }

    messagesData.messages [number] = messages;
});

CustomEvent.register(clientName + "sendMsg", (key, text, type) => {
    if (typeof selectNumber === "number") {
        //

        if (typeof messagesData.messages [selectNumber] !== "object")
            messagesData.messages [selectNumber] = [];

        //

        const messageData = {
            Key: key,
            Text: text,
            Date: -1,
            Me: true,
            Type: type,
            Status: messageStatus.sent,
            Id: key
        };

        messagesData.messages [selectNumber].push (messageData);

        const contact = global.getContact(selectNumber);

        if (contact && contact.NoSend) {
            CustomEvent.call(clientName + "updMsgStatus", selectNumber, key, JSON.stringify(global.DateTime), messageStatus.error);
            return;
        }

        if (contact && contact.IsSystem)
            CustomEvent.callServer(serverName + "sendSystemMsg", selectNumber, key, text, type);
        else
            CustomEvent.callServer(serverName + "sendMsg", selectNumber, key, text, type);


        //
    }
});

CustomEvent.register(clientName + "updMsgStatus", (number, key, date, status) => {
    if (typeof messagesData.messages [number] !== "object")
        messagesData.messages [number] = [];

    const index = messagesData.messages [number].findIndex(m => m.Key === key);

    const message = messagesData.messages [number] [index];

    if (typeof message === "object") {
        messagesData.messages [number] [index].Date = JSON.parse(date);
        messagesData.messages [number] [index].Status = status;

        if (selectNumber === number)
            mp.gui.emmit(`window.listernEvent ('updMsgStatus', ${key}, ${date}, ${status});`);

        // Оьновляем список сообщений

        if (status === messageStatus.received)
            global.ipadSound ("msgReceived", "messagesent.ogg");

        updateListData (number, JSON.parse(date), message.Text, message.Type, true, true);
    }
});

CustomEvent.register(clientName + "msgAdd", (number, text, date, type) => {
    if (typeof messagesData.messages [number] !== "object")
        messagesData.messages [number] = [];

    //

    const messageData = {
        Text: text,
        Date: JSON.parse(date),
        Me: false,
        Type: type,
        Status: messageStatus.received
    };

    messagesData.messages [number].push (messageData);

    const isStatus = selectNumber === number;
    if (isStatus)
        mp.gui.emmit(`window.listernEvent ('msgAdd', '${text}', ${date}, ${type});`);
    else {
        let notifyText = text;

        if (type === messageType.map)
            notifyText = translateText("Вложение: геопозиция");
        else if (type === messageType.img)
            notifyText = translateText("Вложение: фотография");

        CustomEvent.call('ipad.notify', number, notifyText, 5);
    }

    updateListData (number, JSON.parse(date), text, type, false, isStatus);


    //global.ipadSound ("msgReceived", "newmessage.ogg");
});

//

/***
 *
 * export const chatStatusName = [
 "",
 translateText("Онлайн"),
 translateText("Был в сети недавно"),
 translateText("Печатает")
 ]
 * @type {*[]}
 */
messagesData.ChatStatus = {};

const setChatStatus = (number) => {
    if (messagesData.ChatStatus [number]) {
        const chatStatus = messagesData.ChatStatus [number];
        if (chatStatus.IsWrite)
            mp.gui.emmit(`window.listernEvent ('ipadChatUpdStatus', 3);`);
        else
            mp.gui.emmit(`window.listernEvent ('ipadChatUpdStatus', ${chatStatus.status});`);
    } else
        mp.gui.emmit(`window.listernEvent ('ipadChatUpdStatus', 0);`);
}


let statusAntiFlood = 0;

CustomEvent.register(clientName + "getipadChatStatus", (number) => {
    const contact = global.getContact(number);

    if (contact && contact.IsSystem) {
        mp.gui.emmit(`window.listernEvent ('ipadChatUpdStatus', 1);`);
        return;
    }

    let status = true;
    const index = messagesData.list.findIndex(a => a.Number == number);

    if (typeof messagesData.list [index] === "object" && !messagesData.list [index].Status) {
        status = false;
        messagesData.list [index].Status = true;
    }

    if (statusAntiFlood > Date.now())
        return;

    statusAntiFlood = Date.now() + 250;
    CustomEvent.callServerUnreliable(serverName + "getChatStatus", number, status);
});

CustomEvent.register(clientName + "setipadChatStatus", (number, status) => {
    if (typeof messagesData.ChatStatus [number] !== "object")
        messagesData.ChatStatus [number] = {};

    messagesData.ChatStatus [number].status = status;

    if (selectNumber === number)
        setChatStatus (number);
});


CustomEvent.register(clientName + "setipadChatWrite", (number, toggled) => {
    if (typeof messagesData.ChatStatus [number] !== "object")
        messagesData.ChatStatus [number] = {};

    messagesData.ChatStatus [number].IsWrite = toggled;
    if (selectNumber === number)
        setChatStatus (number);
});

CustomEvent.register(clientName + "startWrite", () => {
    if (typeof selectNumber === "number") {
        if (ipadData.blackList.includes (selectNumber))
            return;

        CustomEvent.callServerUnreliable(serverName + "write", selectNumber, true);
    }
});

CustomEvent.register(clientName + "endWrite", () => {

    if (typeof selectNumber === "number") {
        if (ipadData.blackList.includes (selectNumber))
            return;

        CustomEvent.callServerUnreliable(serverName + "write", selectNumber, false);
    }
});

//

CustomEvent.register(clientName + "sendPopupMsg", (number, key, text, type) => {

    if (typeof messagesData.messages [number] !== "object")
        messagesData.messages [number] = [];

    //

    const messageData = {
        Key: key,
        Text: text,
        Date: -1,
        Me: true,
        Type: type,
        Status: messageStatus.sent,
        Id: key,
    };

    messagesData.messages [number].push (messageData);

    const contact = global.getContact(number);

    if (contact && contact.NoSend) {
        CustomEvent.call(clientName + "updMsgStatus", number, key, JSON.stringify(global.DateTime), messageStatus.error);
        return;
    }

    if (contact && contact.IsSystem)
        CustomEvent.callServer(serverName + "sendSystemMsg", number, key, text, type);
    else
        CustomEvent.callServer(serverName + "sendMsg", number, key, text, type);
});

let messageDefault = {}

CustomEvent.register(clientName + "messageDefault", (number) => {
    const contact = global.getContact(number);

    if (contact && contact.DefaultMessage)
        messageDefault [number] = true;
});

const onSendMessageDefault = (number) => {
    if (messageDefault [number]) {

        delete messageDefault [number];

        const contact = global.getContact(number);

        if (contact && contact.DefaultMessage) {
            setTimeout(() => {
                mp.gui.emmit(`window.listernEvent ('msgAdd', '${contact.DefaultMessage}', '${global.DateTime}', ${0});`);
            }, 150)
        }
    }
}