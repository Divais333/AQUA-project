import CustomEvent from "../utils/customEvents/eventsHandler";


let isOpenWar = false;
let isInterface = false;

CustomEvent.register("client.openWar", (title, owner) => {
    if (isOpenWar) return;

    let popupData = {
        title: title,
        owner: owner,
        minHour: 14
    }

    mp.gui.emmit(`window.router.setPopUp("PopupWar", \`${JSON.stringify (popupData)}\`)`);
    isOpenWar = true;
    mp.gui.cursor.visible = true;
    if (!global.menuOpened) {
        global.menuOpen(true);
        isInterface = true;
        global.isPopup = true;
    }


});

CustomEvent.register("client.war", (typeBattle, composition, weaponsCategory, day, hour, min) => {
    if (!global.antiFlood("server.war", 250))
        return;

    CustomEvent.callServer("server.war", typeBattle, composition, weaponsCategory, day, hour, min);
});

CustomEvent.register("client.closeWar", () => {
    if (!isOpenWar)
        return;

    mp.gui.emmit('window.router.setPopUp()');

    if (isInterface)
        global.menuClose();

    isInterface = false;
    isOpenWar = false;
    global.isPopup = false;

});

//

CustomEvent.register("createWarZone", (id, posX, posY, posZ, range) => {
    CustomEvent.call("client.destroyWarZone", id);
    //
});

CustomEvent.register("render", () => {
    if (!global.loggedin)
        return;

});

CustomEvent.register("cl.capture.getNotifications", () => {
    CustomEvent.callServer("server.capture.getNotifications");
});

CustomEvent.register("destroyWarZone", (id) => {
    CustomEvent.call('deleteBlip', `captureZone_${id}`);

});

//

let warZone = {
    time: 0,
    intervalId : null
}

const warType =  {
    Gangs: 0,
    Mafia: 1,
    OrgWarZone: 2,
    OrgHouse: 3
}

global.weaponCategory = 0;

CustomEvent.register("inWarZone", (type, gripType, attackName, protectingName, time, attackingCount, protectingCount, weaponsCategory, attackingPlayersInZone, protectingPlayersInZone) => {

    global.weaponCategory = weaponsCategory;

    let title = ""

    switch (type) {
        case warType.Gangs:
            title = "Война за территорию"
            break;
        case warType.Mafia:
            title = "Война за бизнес"
            break;
        case warType.OrgWarZone:
            title = "Война за зону влияния"
            break;
        case warType.OrgHouse:
            title = "Захват дома"
            break;
    }

    warZone.time = time;
    timeWarZone ();
    warZone.intervalId = setInterval(() => {
        warZone.time--;
        timeWarZone ();
    }, 1000);

    mp.gui.emmit(`window.listernEvent ('hud.war.open', ${type}, ${gripType}, ${weaponsCategory}, '${title}', '${attackName}', '${protectingName}');`);

    CustomEvent.call('countWarZone', attackingCount, protectingCount);
    CustomEvent.call('playersWarZone', attackingPlayersInZone, protectingPlayersInZone);
});

CustomEvent.register("outWarZone", (id, isDestroy) => {

    if (isDestroy)
        CustomEvent.call('destroyWarZone', id);

    mp.gui.emmit(`window.listernEvent ('hud.war.close');`);

    if (warZone.intervalId !== null)
        clearInterval(warZone.intervalId);

    warZone.intervalId = null;
    warZone.time = 0;
    global.weaponCategory = 0;
});

const timeWarZone = () => {
    const minutes = Math.trunc(warZone.time / 60);
    const seconds = warZone.time % 60;

    const timeText = `${global.formatIntZero(minutes, 2)}:${global.formatIntZero(seconds, 2)}`

    mp.gui.emmit(`window.listernEvent ('hud.war.update', 'time', '${timeText}');`);

}

CustomEvent.register("playersWarZone", (attackingPlayersInZone, protectingPlayersInZone) => {

    mp.gui.emmit(`window.listernEvent ('hud.war.update', 'playersCount', ${attackingPlayersInZone}, ${protectingPlayersInZone});`);

});

CustomEvent.register("countWarZone", (attackingCount, protectingCount, killerId, victimId, weapon) => {

    mp.gui.emmit(`window.listernEvent ('hud.war.update', 'count', ${attackingCount}, ${protectingCount});`);

    if (typeof killName !== "undefined" && !global.adminLVL)
        CustomEvent.call('hud.kill', killerId, victimId, weapon);
});

let warZoneInfo = []

CustomEvent.register("initWarZone", async (json, isSend = false) => {
    if (!isSend) {
        warZoneInfo = JSON.parse(json);
    } else if (warZoneInfo.length) {
        for (const item of warZoneInfo) {
            CustomEvent.call('infoWarZone', true, item[0], item[1], item[2], item[3], item[4], item[5]);
            await global.wait(1000 * 10);
        }

        CustomEvent.call('infoWarZone', false);
    }

});

CustomEvent.register("infoWarZone", async (visible, isAttack, mapName, selectTypeBattle, time, selectComposition, selectWeaponsCategory, posX, posY) => {

    if (visible === -1) {
        if (posX || posY)
            CustomEvent.call('createWaypoint', posX, posY);
        else
            nativeInvoke ("_START_SCREEN_EFFECT", 'MP_SmugglerCheckpoint', 2000, true);
        //
        mp.game.audio.playSoundFrontend(-1, "Zone_Team_Capture", "DLC_Apartments_Drop_Zone_Sounds", true);
        mp.gui.emmit(`window.listernEvent ('hud.war.info', true, ${isAttack}, '${mapName}', ${selectTypeBattle}, '${time}', ${selectComposition}, ${selectWeaponsCategory});`);
        await global.wait(1000 * 10);
        mp.gui.emmit(`window.listernEvent ('hud.war.info', false);`);
        return;
    }

    mp.gui.emmit(`window.listernEvent ('hud.war.info', ${visible}, ${isAttack}, '${mapName}, ${selectTypeBattle}, '${time}', ${selectComposition}, ${selectWeaponsCategory});`);
});