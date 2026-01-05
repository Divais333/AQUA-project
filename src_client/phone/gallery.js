import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.phone.",
    rpcName = "rpc.phone.",
    serverName = "server.phone.";

phoneData.gallery = [];

CustomEvent.register(clientName + "initGallery", (galleryJson) => {
    phoneData.gallery = JSON.parse(galleryJson);
});

rpc.register(rpcName + "getGallery", () => {
    return JSON.stringify(phoneData.gallery.reverse());
});

CustomEvent.register(clientName + "addGallery", (link) => {
    CustomEvent.callServer(serverName + "addGallery", link);
})

CustomEvent.register(clientName + "dellGallery", (link) => {

    const index = phoneData.gallery.findIndex(a => a[0] === link);
    if (phoneData.gallery [index])
        phoneData.gallery.splice(index, 1);

    CustomEvent.callServer(serverName + "dellGallery", link);
});

CustomEvent.register(clientName + "pushGallery", (json) => {

    json = JSON.parse(json);

    phoneData.gallery.push(json);

    //mp.gui.emmit(`window.events.callEvent("cef.phone.confirm", ${value})`);
});

