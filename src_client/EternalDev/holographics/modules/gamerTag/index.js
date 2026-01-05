import CustomEvent from "../../../../utils/customEvents/eventsHandler";
import { HOLOGRAPHIC_NAMES, HolographicsController } from "../../controller";
import { VEHICLE_SEATS_BONE } from "./vehicleSeats";

const localPlayer = mp.players.local;

export default new class GamerTag {
    MAX_DISTANCE = 20;

    constructor() {
        CustomEvent.register({
            "render": this.onTick.bind(this),
            "entityStreamOut": this.onStreamOut.bind(this),
            "playerQuit": this.onQuit.bind(this)
        });
    }

    pool = [];

    onStreamOut(enitty) {
        if (!entity || !entity.handle || entity.type != "player")
            return;

        this.destroyGamertag(entity);
    }

    onQuit(player) {
        if (player == localPlayer) 
            return;

        this.destroyGamertag(player);
    }

    destroyGamertag(player) {
        const id = player.remoteId;
        if (!this.pool.includes(id)) return;

        HolographicsController.destroy(`${HOLOGRAPHIC_NAMES.GAMERTAG}_${id}`);
        this.pool.splice(this.pool.indexOf(id), 1);
    }

    getPlayerName(player) {
        return player.name.replace("_", " ");
    }

    onTick() {
        if (!global.loggedin || !global.isTagsHead) 
            return;

        mp.players.forEachInStreamRange(player => {
            try {
                if (player == localPlayer) 
                    return;

                const playerPosition = player.getCoords(true);
                const distance = global.vdist2(playerPosition, localPlayer.getCoords(true));
                if (distance > this.MAX_DISTANCE || player['INVISIBLE'] || player.getAlpha() <= 0)
                    return this.destroyGamertag(player);

                const playerData = {
                    voice: player.isVoiceActive,
                    name: this.getPlayerName(player),
                    id: /* player.remoteId */ player.getVariable("UUID"),
                    dynamicId: player.remoteId,
                    clan: player.getVariable("FAMILY_NAME") || null,

                    isMuted: player.getVariable("vMuted")
                }

                HolographicsController.draw(`${HOLOGRAPHIC_NAMES.GAMERTAG}_${player.remoteId}`, playerPosition, {
                    source: player,
                    data: JSON.stringify(playerData),
                    isPoly: true,
                    scale: 4,

                    maxDistance: this.MAX_DISTANCE,

                    getPosition(entity) {
                        var pos = entity.getWorldPositionOfBone(98);
                        pos.z += .35;

                        if (entity.vehicle && !entity.getIsTaskActive(2)) {
                            const vehicle = entity.vehicle;

                            for (let seatIndex = -1; seatIndex < mp.game.vehicle.getVehicleModelMaxNumberOfPassengers(vehicle.model) - 2; seatIndex++) {
                                if (vehicle.getPedInSeat(seatIndex) != entity.handle) 
                                    continue;
                                pos = entity.vehicle.getWorldPositionOfBone(entity.vehicle.getBoneIndexByName(VEHICLE_SEATS_BONE[seatIndex]));
                                pos.z += 1;
                                break;
                            }
                        }

                        return pos;
                    },

                    action: (browser) => {
                        browser.call("HOLO::GAMERTAG:INIT", JSON.stringify(playerData));
                    }
                });

                this.pool.push(player.remoteId);
            }
            catch(e) { mp.gui.chat.push(`GAMERTAG: ${e.toString()}`) }
        });
    }
}