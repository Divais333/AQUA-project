import CustomEvent from "../utils/customEvents/eventsHandler";
import creator from "./creator";

let isMerger = false;

rpc.register("rpc.isMerger", () => isMerger);

CustomEvent.register('client.init', function (serverId, serverName, donatMultiplier, donateDoubleConvert, merger) {

    isMerger = merger;

    CustomEvent.call("setTraffic", 0);
    CustomEvent.call("cleartraffic");


    mp.game.gxt.set('PM_PAUSE_HDR', `AQUA  | ${serverName}`);
    mp.gui.emmit(`window.setServerName ('${serverName}')`);
    mp.gui.emmit(`window.serverStore.serverId (${parseInt(serverId)})`);
    mp.gui.emmit(`window.serverStore.serverDonatMultiplier (${donatMultiplier})`);
    mp.gui.emmit(`window.serverStore.serverDonateDoubleConvert (${donateDoubleConvert})`);
    global.menuOpen();
});

CustomEvent.register('client.closeAll', () => {
    global.FadeScreen (false, 500);
	mp.gui.emmit(`window.router.close()`);
});

let cameraIndex = 0;

global.setStartCam = async () => {
    CustomEvent.call("merumond.intro.start");
}

setTimeout(() => {
    global.setStartCam ();
    gm.discord(translateText("Восхищается окном логина"));
}, 150);

CustomEvent.register('client.auth', async (login) => {
    CustomEvent.call("client.merumond.intro.scene", "auth", 400);

    mp.gui.emitBrowser(`auth.open('${login}')`);
    mp.gui.emmit(`window.router.close()`);

    // mp.gui.emmit(`window.listernEvent ('queueText', false);`);
    // mp.gui.emmit(`window.accountStore.accountLogin('${login}')`);
});

global._creator_slot = -1;

CustomEvent.register("client.auth.creator_open", (slot) => {
    mp.gui.emitBrowser(`characterSelector.reset()`); 

    global._creator_slot = slot;
    creator.open(true);
});

var lastButAuth = 0;
var lastButSlots = 0;

// events from cef
CustomEvent.register('client:OnSignInv2', function (username, password) {
    try
    {
        if (new Date().getTime() - lastButAuth < 500) {
            CustomEvent.call('notify', 4, 9, translateText("Слишком быстро"), 3000);
            return;
        }
        lastButAuth = new Date().getTime();
        CustomEvent.callServer('signin', username, password)
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/auth", "client:OnSignInv2", `${e}`);
    }
});

CustomEvent.register('restorepass', function (state, authData) {
    try
    {
        if (new Date().getTime() - lastButAuth < 1000) {
            CustomEvent.call('notify', 4, 9, translateText("Слишком быстро"), 3000);
            return;
        }
        lastButAuth = new Date().getTime();

        var nameorcode = authData;
        CustomEvent.callServer('restorepass', state, nameorcode);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/auth", "restorepass", `${e}`);
    }
});

CustomEvent.register('restorepassstep', function (state) {
    mp.gui.emitBrowser(`auth.setRestoreStep(${state})`)
	mp.gui.emmit(`window.events.callEvent("cef.authentication.restoreStep", ${state})`);
});

CustomEvent.register('client:OnSignUpv2', function (username, email, promo, pass1, pass2) {
    try
    {
        if (new Date().getTime() - lastButAuth < 500) {
            CustomEvent.call('notify', 4, 9, translateText("Слишком быстро"), 3000);
            return;
        }
        lastButAuth = new Date().getTime();

        if (global.isInvalidLogin(username)) {
            CustomEvent.call('notify', 1, 9, translateText("Логин не соответствует формату или слишком длинный!"), 3000);
            return;
        }

        if (global.isInvalidEmail(email)) {
            CustomEvent.call('notify', 1, 9, translateText("Электронная почта не соответствует формату!"), 3000);
            return;
        }

        if(pass1 != pass2) {
            CustomEvent.call('notify', 1, 9, translateText("Пароли не совпадают!"), 3000);
            return;
        }
        
        if(pass1.length < 3) {
            CustomEvent.call('notify', 1, 9, translateText("Слишком короткий пароль!"), 3000);
            return;
        }

        CustomEvent.callServer('signup', username, pass1, email, promo);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/auth", "client:OnSignUpv2", `${e}`);
    }
});

CustomEvent.register('client.registration.error', function (message) {
    CustomEvent.call('notify', 1, 9, message, 3000);
    mp.gui.emmit(`window.listernEvent ('isSendEmailMessage', false);`);
});

CustomEvent.register('client.registration.sendEmail', function () {
    mp.gui.emmit(`window.listernEvent ('isSendEmailMessage', true);`);
});

CustomEvent.register('client:OnSelectCharacterv2', async function (uuid, spawnid) {
    try
    {
        if (new Date().getTime() - lastButSlots < 500) {
            CustomEvent.call('notify', 4, 9, translateText("Слишком быстро"), 3000);
            return;
        }

        mp.gui.emitBrowser(`SpawnSelector.reset()`);
        
        lastButSlots = new Date().getTime();
        mp.gui.emmit(`window.router.close()`);

        CustomEvent.call("moveSkyCamera", global.localplayer, "up", 1);
        CustomEvent.call('client.charcreate.close');


        await global.wait(1000);
        CustomEvent.callServer('selectchar', uuid, spawnid);

        CustomEvent.call("merumond.intro.stop");
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/auth", "client:OnSelectCharacterv2", `${e}`);
    }
});

CustomEvent.register('client:OnCreateCharacterv2', function (slot, name, lastname) {
    try
    {
        if (global.checkName(name) || !global.checkName2(name) || name.length > 25 || name.length <= 2) {
            CustomEvent.call('notify', 1, 9, translateText("Правильный формат имени: 3-25 символов и первая буква имени заглавная"), 3000);
            return;
        }

        if (global.checkName(lastname) || !global.checkName2(lastname) || lastname.length > 25 || lastname.length <= 2) {
            CustomEvent.call('notify', 1, 9, translateText("Правильный формат фамилии: 3-25 символов и первая буква фамилии заглавная"), 3000);
            return;
        }

        if (new Date().getTime() - lastButSlots < 500) {
            CustomEvent.call('notify', 4, 9, translateText("Слишком быстро"), 3000);
            return;
        }
        lastButSlots = new Date().getTime();

        CustomEvent.callServer('newchar', slot, name, lastname);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/auth", "client:OnCreateCharacterv2", `${e}`);
    }
});

CustomEvent.register('buyNewSlot', function (slotId) {
    try
    {
        if (new Date().getTime() - lastButSlots < 500) {
            CustomEvent.call('notify', 4, 9, translateText("Слишком быстро"), 3000);
            return;
        }
        lastButSlots = new Date().getTime();
        CustomEvent.callServer('server.buySlots', Number (slotId));
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/auth", "buyNewSlot", `${e}`);
    }
});

//***********************************Удаление */

CustomEvent.register('client.char.delete', function (slot) {
    CustomEvent.callServer('server.character.delete', slot);
});

CustomEvent.register('client.character.canceldelete', function (slot) {
    mp.gui.emmit(`window.accountStore.deleteCharacter(${slot}, "-")`);
});

CustomEvent.register('client.character.delete', function (slot, data) {
    mp.gui.emmit(`window.accountStore.deleteCharacter(${slot}, ${data})`);
});

CustomEvent.register('client.character.deleteSuccess', function (slot) {
    mp.gui.emmit(`window.accountStore.deleteSuccessCharacter(${slot})`);
});

CustomEvent.register('client.character.accountIsSession', function (toggled) {
    mp.gui.emmit(`window.accountStore.accountIsSession(${toggled})`);
});
//****************************************** */


CustomEvent.register('queue.text', (withkick, data) => {
    mp.gui.emmit(`window.listernEvent ('queueText', '${data}');`);

	if(withkick == true)
        CustomEvent.callServer('kickclient');
});

CustomEvent.register('unlockSlot', function (slotId) {
    mp.gui.emitBrowser(`characterSelector.unlockSlot(${slotId})`);
});

let useModel = -1;

CustomEvent.register(global.renderName ["2.5ms"], () => {
    if (global.loggedin && useModel !== global.localplayer.model) {
        useModel = global.localplayer.model;
        global.localplayer.setConfigFlag (429, true);
    }
});

CustomEvent.register('ready', async function (isSpawn = true) { //player ready to game
    try
    {
        CustomEvent.call("merumond.intro.stop");

        if (mp.game.streaming.isNewLoadSceneActive()) 
            mp.game.streaming.newLoadSceneStop();

        await global.sleep(1000);
        global.localplayer.position = new mp.Vector3(global.localplayer.position.x, global.localplayer.position.y, global.localplayer.position.z + .5);
        CustomEvent.call('freeze', true);

        CustomEvent.call("moveSkyCamera", global.localplayer, "down");
        await global.checkCamInAir();

        global.loggedin = true;
        global.menuClose();
        CustomEvent.call('showHUD', true);
        CustomEvent.call("client.donate.load");

        mp.gui.emmit(`window.serverStore.serverPlayerId (${global.localplayer.remoteId})`);
        global.localplayer.setInvincible(false);
        global.localplayer.setVisible(true, false);
        global.SetWalkStyle (global.localplayer, null);
        global.SetFacialClipset (global.localplayer, null);

        mp.gui.emmit(`window.router.setHud()`);

        CustomEvent.call('freeze', false);
        //global.setPlayerToGround();
        if (!global.isNewChar && isSpawn) {
            CustomEvent.callServer('IsCompensation');
        }

        CustomEvent.callServer('server.open.daily.rewards');
     //   CustomEvent.callServer("server.player.login.postavka");
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/auth", "ready", `${e}`);
    }
});

CustomEvent.register("initAwards", async (json) => {

    if (json) {
        json = JSON.parse(json);
        const award = {
            desc: json[0],
            type: json[1],
            itemId: json[2],
            data: json[3],
            image: json[4],
            time: json[5],
        }
        mp.gui.emmit(`window.listernEvent ('hud.award', true, '${JSON.stringify(award)}');`);

        await global.wait(1000 * 15);

        mp.gui.emmit(`window.listernEvent ('hud.award', false);`);

        await global.wait(500);
    }

    await global.wait(500);
    CustomEvent.call('initWarZone', null, true);
});

// events from cef
CustomEvent.register('client.merger.auntification', function (password, serverId) {
    try
    {
        if (new Date().getTime() - lastButAuth < 3000) {
            mp.gui.emmit(`window.events.callEvent("cef.merger.progress", -2)`);
            CustomEvent.call('notify', 4, 9, translateText("Слишком быстро"), 3000);
            return;
        }
        lastButAuth = new Date().getTime();
        CustomEvent.callServer('server.merger.auntification', password, serverId)
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/auth", "client.merger.auntification", `${e}`);
    }
});

CustomEvent.register('client.merger.progress', function (value) {
    if (value === 999) {
        global.FadeScreen (true, 0);
        CustomEvent.call('client.charcreate.close', true);
        mp.gui.emmit(`events.callEvent("cef.authentication.setView", "Start")`);
    } else mp.gui.emmit(`window.events.callEvent("cef.merger.progress", ${value})`);
});

//

CustomEvent.register('client.session.update', function () {
    CustomEvent.callServer('server.session.update');
});

//

CustomEvent.register('client.email.confirm', function (email) {
    if (global.isInvalidEmail(email)) {
        CustomEvent.call('notify', 1, 9, translateText("Электронная почта не соответствует формату!"), 3000);
        return;
    }

    CustomEvent.callServer('server.email.confirm', email);
});