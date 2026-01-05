import CustomEvent from "../../utils/customEvents/eventsHandler";

require('./weaponComponentsData.js');
require('./weaponNameToHash.js');

CustomEvent.register('client.weaponshop.components', (weaponName) => {
    try{
        if (!weaponName) {
            CustomEvent.call('notify', 4, 9, translateText("На данное оружие нет модификаций!"), 3000);
            return;
        }

        const weaponHash = global.WeaponNameToHash[weaponName];
        if (!weaponHash || !global.ComponentsData[weaponHash]) {
            CustomEvent.call('notify', 4, 9, translateText("На данное оружие нет модификаций!"), 3000);
            return;
        }
        else if (!global.ComponentsData[weaponHash].Components) {
            CustomEvent.call('notify', 4, 9, translateText("На данное оружие нет модификаций!"), 3000);
            return;
        }

        let componentsData = [];
        let componentsType = [];
        for (let key in global.ComponentsData [weaponHash].Components) {
            const cData = global.ComponentsData [weaponHash].Components[key];
            if (!componentsType.includes(cData.Type)) componentsType.push(cData.Type);
            componentsData.push({
                Name: global.escapeHtml (mp.game.ui.getLabelText(cData.Name)),
                Desc: global.escapeHtml (mp.game.ui.getLabelText(cData.Desc)),
                Mats: Math.round(cData.Price / 100 * global.weaponComponentPrice),
                type: cData.Type,
                hash: key
            });        
        }

        mp.gui.emmit(`window.weaponshopcomponents('${JSON.stringify(componentsData)}','${JSON.stringify(componentsType)}')`);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "shop/weapon/weaponComponents", "client.weaponshop.components", `${e}`);
    }
});

CustomEvent.register('client.weaponshop.buyComponent', (weaponName, componentId) => {
    try
    {
        if(new Date().getTime() - global.lastCheck < 50) return;
        global.lastCheck = new Date().getTime();
        if (!weaponName) return;
        CustomEvent.callServer('server.weaponshop.buyComponent', weaponName.toString(), componentId.toString());
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "shop/weapon/weaponComponents", "client.weaponshop.buyComponent", `${e}`);
    }
});

