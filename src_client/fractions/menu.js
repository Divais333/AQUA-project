import CustomEvent from "../utils/customEvents/eventsHandler";

let isFractionMenu = false;

global.binderFunctions.open_Table = () => {
    if (global.menuCheck() || global.fractionId != 15) return;
    CustomEvent.callServer("server.advert.request-menu");
}

CustomEvent.register('client.table.open', async (usersList, vehiclesList, boardList, settings, defaultAccess, access, updateInfo, clothesList, isOrgTable = false) => {
    try 
    {
        //if (global.menuCheck()) return;
        await global.awaitMenuCheck ();
        global.menuOpen();
        mp.gui.emmit(
            `window.router.setView("FractionsMenu", {usersList: '${usersList}', vehiclesList: '${vehiclesList}', boardList: '${boardList}', settings: '${settings}', defaultAccess: '${defaultAccess}', access: '${access}', updateInfo: '${updateInfo}', clothesList: '${clothesList}', isOrgTable: '${isOrgTable}'})`
        );
        isFractionMenu = true;
        gm.discord(translateText("Изучает фракционный планшет"));
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "fractions/mats", "matsOpen", `${e}`);
    }
});

global.closeFractionTableMenu = () => {
    if (!isFractionMenu)
        return;
    mp.gui.emmit(`window.router.setHud();`);
    global.menuClose();
    isFractionMenu = false;
}

CustomEvent.register('client.table.rank', (isUp, name) => {//+
    CustomEvent.callServer('server.table.rank', isUp, name);
});

CustomEvent.register('client.table.irank', (rank, name) => {//+
    CustomEvent.callServer('server.table.irank', rank, name);
});

CustomEvent.register('client.table.call', (text, name) => {//+
    CustomEvent.callServer('server.table.call', text, name);
});

CustomEvent.register('client.table.uninvite', (name) => {//+
    CustomEvent.callServer('server.table.uninvite', name);
});

CustomEvent.register('client.table.invite', (text) => {//+
    CustomEvent.callServer('server.table.invite', text);
});

CustomEvent.register('client.table.fracad', (text) => {//+
    CustomEvent.callServer('server.table.fracad', text);
});

CustomEvent.register('client.table.ufracad', (index, text) => {//+
    CustomEvent.callServer('server.table.ufracad', index, text);
});

CustomEvent.register('client.table.dfracad', (index) => {//+
    CustomEvent.callServer('server.table.dfracad', index);
});

CustomEvent.register('client.table.gps', (number) => {//+
    CustomEvent.callServer('server.table.gps', number);
});

CustomEvent.register('client.table.evacuation', (number) => {//+
    CustomEvent.callServer('server.table.evacuation', number);
});

CustomEvent.register('client.table.gethistory', (name, pageId) => {
    CustomEvent.callServer('server.table.gethistory', name, pageId);
});

CustomEvent.register('client.table.logs', (json) => {
    mp.gui.emmit(`window.events.callEvent("cef.table.hget", '${json}')`);
});

CustomEvent.register('client.table.vrank', (isUp, number) => {//+
    CustomEvent.callServer('server.table.vrank', isUp, number);
});

CustomEvent.register('client.table.clothingSetRank', (isUp, name, gender) => {
    CustomEvent.callServer('server.table.clothingSetRank', isUp, name, gender);
});

CustomEvent.register('client.table.startEditClothingSet', (oldName, newName, gender) => {
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.startEditClothingSet', oldName, newName, gender);
});

CustomEvent.register('client.table.editClothingSet', (dictionary, id, texture) => {
    CustomEvent.callServer('server.table.editClothingSet', dictionary, id, texture);
});





CustomEvent.register('client.table.createrank', (rankName) => {//+
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.createrank', rankName);
});

CustomEvent.register('client.table.editrank', (index, rankName) => {//+
    CustomEvent.callServer('server.table.editrank', index, rankName);
});

CustomEvent.register('client.table.accessdelete', (index, accessIndex) => {//+
    CustomEvent.callServer('server.table.accessdelete', index, accessIndex);
});

CustomEvent.register('client.table.accessadd', (index, accessIndex) => {//+
    CustomEvent.callServer('server.table.accessadd', index, accessIndex);
});

CustomEvent.register('client.table.event', (index) => {//+
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.event', index);
});




CustomEvent.register('client.table.dellorg', () => {//+
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.dellorg');
});



CustomEvent.register('client.table.dellrank', (index) => {//+
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.dellrank', index);
});

CustomEvent.register('client.table.sellcar', (number) => {//+
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.sellcar', number);
});

CustomEvent.register('client.table.leave', () => {//+
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.leave');
});

CustomEvent.register('client.table.defaultrank', () => {//+
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.defaultrank');
});

CustomEvent.register('client.table.defaultvrank', () => {//+
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.defaultvrank');
});

CustomEvent.register('client.table.upgrade', (type) => {//+
    CustomEvent.callServer('server.table.upgrade', type);
});

CustomEvent.register('client.table.tuning', () => {//+
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.tuning');
});

CustomEvent.register('client.table.dron', () => {//+
    global.closeFractionTableMenu ();
    CustomEvent.callServer('server.table.dron');
});

CustomEvent.register('client.table.reprimand', (uuid, name, text) => {
    CustomEvent.callServer('server.table.reprimand', uuid, name, text);
});