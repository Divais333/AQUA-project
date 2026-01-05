import CustomEvent from "../utils/customEvents/eventsHandler";
const localPlayer = mp.players.local;

const activityWar = {
    isCaptured: false,
    blips: [],

    TIME_TO_WAR: 240,

    init() {
        CustomEvent.register({
            "playerWeaponShot": activityWar.onShoot, 
            "client.activityWar.open": activityWar.openUi,
            "client.activityWar.close": activityWar.closeUi,
            "client.activityWar.start": activityWar.startActivity,
            "client.activityWar.setCaptured": activityWar.setCaptured,
            "playerQuit": activityWar.onQuit,
            "render": activityWar.render,
            "client.activityWar.stop": activityWar.stopActivity
        });

       // mp.keys.bind(global.Keys.VK_P, false, () => activityWar.keyBind());
        setInterval(() => activityWar.interval(), 1000);
    },

    keyBind() {
        if (global.menuCheck() || global.chatActive || mp.players.local.getVariable('InDeath') == true) return;
        CustomEvent.callServer("server.activityWar.open");
    },

    onShoot(targetPosition, targetEntity) {
        if (targetEntity != null && targetEntity.type == 'player' && targetEntity.getVariable("IS_PLAYER_AW_CAPTURED") != null) {
            CustomEvent.callServer("server.activityWar.shootEvent", targetEntity.remoteId);
        }
    },

    openUi(count, price, pricerb, data) {
        global.menuOpen();

//        mp.gui.emmit(`window.router.setView('ActivityWar');`);
        mp.gui.emmit(`window.setActivityWarData(${count}, ${price}, ${pricerb}, ${data})`);
    },

    closeUi() {
        global.menuClose();
        mp.gui.emmit(`window.router.setHud();`);
    },

    setCaptured(toggle) {
        activityWar.isCaptured = toggle;
        localPlayer.freezePosition(toggle);
    },

    startActivity(id, x, y, z, radius, time, name, isDeff) {
        let prevBlip = activityWar.getActivityBlip(id);

        if (prevBlip == null) {
            let position = new mp.Vector3(x, y, z);
    
            let blip = mp.game.ui.addBlipForRadius(parseFloat(position.x), parseFloat(position.y), parseFloat(position.z), parseFloat(radius));
            mp.game.invoke("0xDF735600A4696DAF", blip, 9);
            mp.game.invoke("0x45FF974EEE1C8734", blip, 100);
            mp.game.invoke("0x03D7FB09E75D6B7E", blip, 1);
    
            if (prevBlip == null) {
                activityWar.blips.push({ID: id, Blip: blip, Time: time });
            }
            else {
                mp.game.ui.removeBlip(prevBlip.Blip);
                prevBlip.Blip = blip;    
            }
        }
    
        mp.gui.emmit(`window.hudStore.addActivityFamily(${id}, '${name}', ${!isDeff});`);
    },

    stopActivity(id) {
        let blip = activityWar.getActivityBlip(id);
        if (blip != null) {
            mp.game.ui.removeBlip(blip.Blip);
        }

        activityWar.blips.splice(activityWar.blips.indexOf(blip), 1);
        mp.gui.emmit(`window.hudStore.deleteActivity(${id})`);
    },

    interval() {
        activityWar.blips.forEach(element => {
            if (element.Time >= 0) {
                var minutes = Math.floor(element.Time / 60);
                var seconds = (element.Time % 60).toFixed();

                element.Time--;
        
                let text = minutes + ":" + (seconds < 10 ? "0" : "") + seconds;
                mp.gui.emmit(`window.hudStore.updateActivityTime(${element.ID}, '${text}');`);
            }
        });
    },
    
    onQuit(player) {
        if (player == localPlayer) {
            activityWar.blips.forEach(element => {
                if (element.Blip != null)
                    mp.game.ui.removeBlip(element.Blip);
            });
        }
    },

    getActivityBlip(id) {
        return activityWar.blips.find(x => x.ID == id);
    },

    render() {
        if (activityWar.isCaptured) {
            localPlayer.freezePosition(true);

            mp.game.controls.disableAllControlActions(2);

            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_LR, true);
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_UD, true);
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_UP_ONLY, true);
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_DOWN_ONLY, true);
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_LEFT_ONLY, true);
            mp.game.controls.enableControlAction(2, global.Inputs.LOOK_RIGHT_ONLY, true);
        }
    }
};

activityWar.init();