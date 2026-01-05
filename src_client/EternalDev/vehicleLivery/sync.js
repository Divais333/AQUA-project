
import CustomEvent from "../../utils/customEvents/eventsHandler";

import vehicleLivery from ".";


export default new class VehicleLiverySync {
    TEXTURE_DICT = "crtxd_e-dev_livery";
    
    constructor() {
        CustomEvent.register("entityStreamIn", this.onStreamIn.bind(this));
        CustomEvent.register("entityStreamOut", this.onStreamIn.bind(this));
        mp.events.addDataHandler("e-dev.stickers", this.onDataHandler.bind(this));
    }

    onStreamIn(entity) {
        this.sync(entity);
    }

    onStreamOut() {
        // Maybe need this?
    }

    getLiveryName(entity) {
        return entity.getVariable("e-dev.livery_name");
    }

    onDataHandler(entity, stickers) {
        this.sync(entity, stickers)
    }

    sync(entity, stickers = null) {
        if (entity.type != "vehicle") 
            return;

        const liveryName = this.getLiveryName(entity);
        if (!liveryName)
            return;

        stickers = stickers == null ? entity.getVariable("e-dev.stickers") : stickers;
        if (!stickers) return;

        if (entity == mp.players.local.vehicle && vehicleLivery.opened)
            return vehicleLivery.updateStickers(stickers);

        mp.gui.emmit(`window.vehicleLivery.createTexture(${stickers}, '${liveryName}')`);
        entity.setLiveryTexture(this.TEXTURE_DICT, liveryName);
    }
}