import weaponsComponentsData from "../../../synchronization/weaponsComponentsData";
import objectRotator from "./modules/objectRotator";
import { SCENE_CONFIG } from "./config/scenario";
import { waitForEntity, waitForIpl } from "./modules/utils";
import { WEAPON_NAME_TO_HASH } from "./config/weaponNameToHash";
import CustomEvent from "../../../utils/customEvents/eventsHandler";

const localPlayer = mp.players.local;
export default new class GunShop {
    constructor() {
        this.register("exit", this.exit.bind(this));
        this.register("open", this.open.bind(this));
        this.register("close", this.close.bind(this));
        this.register("select-weapon", this.selectWeapon.bind(this));

        this.register("buy", this.buy.bind(this));
        this.register("buy-modification", this.buyModification.bind(this));

        this.register("get-modifications", this.getModifications.bind(this));
        this.register("set-weapon_component", this.setWeaponComponent.bind(this));

        CustomEvent.register("global:escape", () => {
            this.exit();
        });
    }

    register(eventName, callback) { CustomEvent.register(`e-dev.gun-shop.${eventName}`, callback); }
    callServer(eventName, ...args) { CustomEvent.callServer(`e-dev.gun-shop.${eventName}`, ...args); }

    opened = false
    modificationPrice = 0
    async open(productsData, modificationPrice) {
        mp.game.cam.doScreenFadeOut(500);

        await global.wait(500);

        const products = JSON.parse(productsData);
        this.modificationPrice = modificationPrice;

        localPlayer.position = new mp.Vector3(SCENE_CONFIG.playerPosition.x, SCENE_CONFIG.playerPosition.y, SCENE_CONFIG.playerPosition.z);
        localPlayer.freezePosition(true); 
        localPlayer.setAlpha(0);

        mp.game.streaming.requestIpl(SCENE_CONFIG.ipl);
        await waitForIpl(SCENE_CONFIG.ipl);

        mp.game.streaming.requestCollisionAtCoord(SCENE_CONFIG.playerPosition.x, SCENE_CONFIG.playerPosition.y, SCENE_CONFIG.playerPosition.z);

        const viewData = {
            Products: products,
        };

        mp.gui.emmit(`window.router.setView('MajesticWeaponShop', '${JSON.stringify(viewData)}')`); 
        global.menuOpen();

        mp.game.cam.doScreenFadeIn(500);
        this.opened = true;
    }

    /** Weapon objects */
    waiting = false
    weaponObject = null
    async selectWeapon(productData, cameraToggled = false) {
        productData = JSON.parse(productData);
        if (productData == null)
            return;

        if (this.waiting)
            return CustomEvent.call("notify", 1, 9, "Не так быстро!", 3000);
        
        this.waiting = true;
        this.destroyWeapon();
        const modelHash = mp.game.joaat(productData.model);

        if (productData.isWeaponObject) {
            this.weaponObject = mp.objects.newWeaponObject(modelHash, SCENE_CONFIG.weaponPosition, {
                ammo: 2,
                scale: 1,
                rotation: new mp.Vector3(0, 0, 0),
                showWorldObject: true,
                dimension: -1
            });
        }
        else {
            this.weaponObject = mp.objects.new(modelHash, SCENE_CONFIG.weaponPosition, {
                dimension: -1
            });
        }

        this.weaponObject.isWeapon = productData.isWeaponObject;
        this.weaponObject.notifyStreaming = true;

        await waitForEntity(this.weaponObject);

        const dimensions = mp.game.gameplay.getModelDimensions(modelHash);
        objectRotator.startRotation({
            target: this.weaponObject,
            minRadius: .4,
            maxRadius: 1,
            changeRadiusValue: .1,
            changeRadius: true,
            radius: .7,
            rotateEntity: true,
            rotateEntityPitch: true,
            azimuthAngleDeg: 90,
            polarAngleDeg: 90,
            zStartOffset: -dimensions.min.z,
            positionOffset: productData.positionOffset ? 
                new mp.Vector3(productData.positionOffset.x, productData.positionOffset.y, productData.positionOffset.z) : new mp.Vector3(0, 0, 0)
        });
    
        if (productData.isWeaponObject) {
            const weaponData = (weaponsComponentsData[modelHash] || Object.values(weaponsComponentsData).find(x => x.HashKey == productData.model));
            const componentsData = weaponData ? Object.values(weaponData.Components).filter(x => x.IsDefault) : [];

            if (componentsData && componentsData.length) {
                componentsData.forEach(async componentData => {
                    const componentHash = mp.game.joaat(componentData.HashKey);
                    const componentType = mp.game.weapon.getWeaponComponentTypeModel(componentHash | 0);

                    mp.game.streaming.requestModel(componentType)
                    if (!mp.game.streaming.hasModelLoaded(componentType)) {
                        for (let i = 0; !mp.game.streaming.hasModelLoaded(componentType) && i < 50; i++) {
                            await global.wait(10);
                        }
                    }

                    if (!this.weaponObject || !this.weaponObject.handle)
                        return;

                    mp.game.weapon.giveWeaponComponentToWeaponObject(this.weaponObject.handle, componentHash | 0);
                });
            }
        }

        CustomEvent.call("e-dev.object-rotator.toggle", cameraToggled);
        this.waiting = false;
    }

    async setWeaponComponent(componentHash) {
        if (!this.weaponObject || !this.weaponObject.handle || !this.weaponObject.isWeapon)
            return;

        componentHash = Number(componentHash);
        const weaponComponentModel = mp.game.weapon.getWeaponComponentTypeModel(componentHash | 0);
        
        mp.game.streaming.requestModel(weaponComponentModel);
        
        for (let attempt = 0; !mp.game.streaming.hasModelLoaded(weaponComponentModel) && attempt < 50; attempt++) {
            await global.wait(10);
        }

        mp.game.weapon.giveWeaponComponentToWeaponObject(this.weaponObject.handle, componentHash | 0);
        mp.game.weapon.requestWeaponHighDetailModel(this.weaponObject.handle);
    }

    destroyWeapon() {
        if (this.weaponObject && this.weaponObject.handle && mp.objects.exists(this.weaponObject)) {
            this.weaponObject.destroy();
        }

        this.weaponObject = null;
    }

    async close() {
        mp.game.streaming.removeIpl(SCENE_CONFIG.ipl);

        mp.gui.emmit(`window.router.setHud()`);
        global.menuClose();

        objectRotator.stopRotation(0, true);

        this.destroyWeapon();
        this.waiting = false;

        localPlayer.freezePosition(false); 
        localPlayer.resetAlpha();

        mp.game.cam.doScreenFadeIn(500);
    }

    async exit() {
        if (!this.opened)
            return;
        
        this.opened = false;

        mp.gui.emmit(`window.router.close()`);
        mp.game.cam.doScreenFadeOut(500);

        await global.wait(500);

        this.callServer("exit");
    }

    buy(prodName, paymentType, count) {
        this.callServer("buy", prodName, paymentType, count);
    }

    buyModification(weaponName, modificationType, componentHash, paymentType) {
        this.callServer("buy-modification", weaponName, modificationType, componentHash, paymentType);
    }

    getModifications(weaponName) {
        var weaponHash = WEAPON_NAME_TO_HASH[weaponName];

        const componentsData = [];

        if (!global.ComponentsData.hasOwnProperty(weaponHash)) {
            CustomEvent.call("notify", 1, 9, "На данное оружие нет модификаций", 3000);
            return;
        }
        
        for (let key in global.ComponentsData [weaponHash].Components) {
            const cData = global.ComponentsData [weaponHash].Components[key];

            componentsData.push({
                Name: global.escapeHtml (mp.game.ui.getLabelText(cData.Name)).replace("&quot;", ""),
                Price: Math.round(cData.Price / 100 * this.modificationPrice),
                Type: cData.Type,
                Hash: key
            });        
        }

        mp.gui.emmit(`window.weaponShop.setModifications('${JSON.stringify(componentsData)}')`);
    }
}