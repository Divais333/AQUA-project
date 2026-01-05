import CustomEvent from '../../utils/customEvents/eventsHandler';
import { LiveryEditor } from './editor';
import './sync';

const localPlayer = mp.players.local;
export default new class VehicleLivery {
    constructor() {
        this.register("open", this.open.bind(this));
        this.register("add_sticker", this.addSticker.bind(this));
        this.register("remove_currentLayer", this.removeCurrentLayer.bind(this));
        this.register("update_sticker", this.updateStickerPosition.bind(this));
        this.register("buy", this.onBuy.bind(this));
        this.register("reject.buy", this.rejectBuy.bind(this));
        this.register("remove_layer", this.removeLayer.bind(this));
        this.register("reject.remove_layer", this.rejectRemoveLayer.bind(this));

        this.register("close", this.close.bind(this));
    }

    register(eventName, callback) {
        CustomEvent.register(`e-dev.vehicleLivery.${eventName}`, callback);
    }

    callServer(eventName, ...args) {
        mp.console.logInfo(`[DEBUG] Calling server event: e-dev.vehicleLivery.${eventName} with arguments:`, ...args);
        CustomEvent.callServer(`e-dev.vehicleLivery.${eventName}`, ...args);
    }

    get headlessTextureDict() {
        if (this.editor == null)
            return null;

        return this.editor.browser.headlessTextureDict
    }

    get headlessTextureName() {
        if (this.editor == null)
            return null;

        return this.editor.browser.headlessTextureName
    }

    VIEW_NAME = "VehicleLivery"

    stickers = []
    opened = false
    open(jsonStickers) {
        this.stickers = JSON.parse(jsonStickers);
        
        const viewData = {
            stickers: this.stickers
        };

        this.editor = new LiveryEditor(this.stickers);   
        mp.gui.emmit(`window.router.setView('${this.VIEW_NAME}', '${JSON.stringify(viewData)}')`);
        global.menuOpen();
        
        this.opened = true;
        this.stickerPosition = null;

        const vehicle = localPlayer.vehicle;
        if (!vehicle) return;

        global.createCamera ("autoshop", vehicle);

        vehicle.setDirtLevel(0.0),
        vehicle.setLivery(0);
        vehicle.setLiveryTexture(this.headlessTextureDict, this.headlessTextureName)
    }

    tryClose() {
        if (!this.opened)
            return;

        const vehicle = localPlayer.vehicle;
        if (!vehicle) return;

        vehicle.setLivery(0);
        vehicle.setLiveryTexture("", "");

        this.callServer("close");
        this.opened = false;
    }

    close() {
        if (this.editor != null)
            this.editor.destroy();
        this.editor = null;

        mp.gui.emmit(`window.router.setHud()`);
        global.menuClose();

        global.cameraManager.stopCamera ();
    }

    removeCurrentLayer() {
        this.editor.browser.execute(`window.vehicleLivery.removeCurrentLayer()`);
    }

    addSticker(stickerData) {
        this.editor.browser.execute(`window.vehicleLivery.addImage(${stickerData})`);
    }

    stickerPosition = null;
    updateStickerPosition(selectedLayer, stickerPositionJson) {
        this.stickerPosition = JSON.parse(stickerPositionJson);
    }

    updateStickers(jsonStickers) {
        this.stickers = JSON.parse(jsonStickers);
        mp.gui.emmit(`window.vehicleLivery.updateLayers(${jsonStickers})`);
    }

    onBuy(id) {
        if (this.stickerPosition == null)
            return;

        this.callServer("buy", id, JSON.stringify(this.stickerPosition));
    }

    rejectBuy(toggle) {
        mp.gui.emmit(`window.vehicleLivery.onRejectBuy(${toggle})`);
    }

    removeLayer(index) {
        this.callServer("remove_layer", index);
    }

    rejectRemoveLayer(index) {
        this.editor.browser.execute(`window.vehicleLivery.removeImage(${index})`);
    }
}