import CustomEvent from "../utils/customEvents/eventsHandler";

let isOpenRieltagency = false;

CustomEvent.register('client.rieltagency.open', (buyPrice, houseData, allHouse, businessData, allBusiness) => {

    if (global.menuCheck()) return;
    isOpenRieltagency = true;
    global.menuOpen();
    gm.discord(translateText("В риэлторском агентстве"));
    mp.gui.emmit(
        `window.router.setView("HouseRielt", {buyPrice: ${buyPrice}, houseData: '${houseData}', allHouse: ${allHouse}, businessData: '${businessData}', allBusiness: ${allBusiness}})`
    );
});

CustomEvent.register('client.rieltagency.close', (isServerRemote = true) => {
    if (!isOpenRieltagency)
        return;

    if (isServerRemote)
        CustomEvent.callServer('server.rieltagency.close');

    isOpenRieltagency = false;

    global.menuClose();
    mp.gui.emmit(`window.router.setHud()`);
});

CustomEvent.register('client.rieltagency.buy', (id, type) => {
    if (!isOpenRieltagency)
        return;
        
    CustomEvent.call('client.rieltagency.close');
    CustomEvent.callServer('server.rieltagency.buy', id, type);
});

CustomEvent.register('client.rieltagency.addRange', (houseData, businessData) => {
    if (!isOpenRieltagency)
        return;
        
	mp.gui.emmit(`window.events.callEvent("cef.rieltagency.addHouse", '${houseData}')`);
	mp.gui.emmit(`window.events.callEvent("cef.rieltagency.addBusiness", '${businessData}')`);
});

let rieltagencyBlips = {}
CustomEvent.register('client.rieltagency.addBlip', (blipId, color, id, posX, posY, name) => {
    CustomEvent.call('client.rieltagency.delBlip', blipId, id);

    rieltagencyBlips [`${blipId}_${id}`] = mp.blips.new(blipId, new mp.Vector3(posX, posY), { alpha: 255, color: color, name: name });
    CustomEvent.call('createWaypoint', posX, posY);
});

CustomEvent.register('client.rieltagency.delBlip', (blipId, id) => {
    if (rieltagencyBlips [`${blipId}_${id}`]) {
        rieltagencyBlips [`${blipId}_${id}`].destroy();
        delete rieltagencyBlips [`${blipId}_${id}`];
    }
});