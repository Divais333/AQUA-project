import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.ipad.",
    rpcName = "rpc.ipad.",
    serverName = "server.ipad.";

ipadData.gallery = [];

CustomEvent.register(clientName + "initGallery", (galleryJson) => {
    ipadData.gallery = JSON.parse(galleryJson);
});

rpc.register(rpcName + "getGallery", () => {
    return JSON.stringify(ipadData.gallery.reverse());
});

CustomEvent.register(clientName + "addGallery", (link) => {
    CustomEvent.callServer(serverName + "addGallery", link);
})

CustomEvent.register(clientName + "dellGallery", (link) => {

    const index = ipadData.gallery.findIndex(a => a[0] === link);
    if (ipadData.gallery [index])
        ipadData.gallery.splice(index, 1);

    CustomEvent.callServer(serverName + "dellGallery", link);
});

CustomEvent.register(clientName + "pushGallery", (json) => {

    json = JSON.parse(json);

    ipadData.gallery.push(json);

    //mp.gui.emmit(`window.events.callEvent("cef.ipad.confirm", ${value})`);
});

