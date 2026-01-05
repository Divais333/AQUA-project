
import CustomEvent from "../../utils/customEvents/eventsHandler";
import "./sync/animation";

const localPlayer = mp.players.local;

CustomEvent.register("e-dev.animations.stop_animation", () => {
    CustomEvent.callServer("e-dev.animations.stop_animation");
});

export default new class Animations {
    constructor() {
        this.register("open", this.open.bind(this));
        this.register("close", this.close.bind(this));

        this.register("buy_animation", this.buyAnimation.bind(this));
        this.register("set_favourite", this.setFavourite.bind(this));
        this.register("play_animation", this.playAnimation.bind(this));

        this.register("update_purchased", this.updatePurchased.bind(this));
        this.register("update_favourites", this.updateFavourites.bind(this));

        this.register("stop_animation", this.stopAnimation());

        CustomEvent.register("render", this.onTick.bind(this));

        mp.keys.bind(global.Keys.VK_SPACE, false, () => this.onBind_stopAnimation());
        mp.keys.bind(global.Keys.VK_E, false, () => this.onBind_pairedAnimations());

        global.binderFunctions.o_animation = () => this.open();

        // функция, которую нужно вставить в проверку на какое-либо действие, где это необходимо
        global.isAnimationPlaying = () => this.currentAnimation != null;
    }

    register(eventName, callback) {
        CustomEvent.register(`e-dev.animations.${eventName}`, callback);
    }

    callServer(eventName, ...args) {
        CustomEvent.callServer(`e-dev.animations.${eventName}`, ...args);
    }

    VIEW_NAME = "AnimationsMenu"
    opened = false

    open() {
        if (!global.loggedin || global.chatActive || global.editing || global.cuffed 
            || global.menuCheck() || global.isDeath === true || global.isDemorgan || global.localplayer.isInAnyVehicle(false)) 
            return;

        mp.gui.emmit(`window.router.setView('${this.VIEW_NAME}')`);
        global.menuOpen(true)

        this.opened = true;
    }

    close() {
        if (!this.opened)
            return;

        mp.gui.emmit(`window.router.setHud()`);
        global.menuClose();

        this.opened = true;
    }

    updatePurchased(purchasedAnimations) { mp.gui.emmit(`window.animationMenuStore.setPurchasedAnimations(${purchasedAnimations})`); }
    updateFavourites(favouriteAnimations) { mp.gui.emmit(`window.animationMenuStore.setFavourites(${favouriteAnimations})`); }

    buyAnimation(animationKey) {
        this.callServer("buy_animation", animationKey);
    }

    setFavourite(animationKey) {
        this.callServer("set_favourite", animationKey);
    }

    playAnimation(animationKey) {
        this.callServer("play_animation", animationKey);
    }

    stopAnimation() {
        if (this.currentAnimation == null)
            return;

        this.callServer("stop_animation");
    }

    get currentAnimation() {
        const data = localPlayer.getVariable("e-dev.animation");
        if (!data)
            return null;

        return JSON.parse(data);
    }

    BLOCKED_CONTROLS = [22, 24, 25, 32, 33, 34, 35, 69, 70, 92, 114, 257, 331];
    onTick() {
        if (this.currentAnimation == null)
            return;

        const disabledControls = [];
        if (this.currentAnimation.Flag == 33 && !this.currentAnimation.AllowSprint)
            disabledControls.push(21);

        disabledControls.push(22, 24, 25);

        for (const controlId of disabledControls) {
            mp.game.controls.disableControlAction(0, controlId, true);
        }

        if ([0, 1].includes(this.currentAnimation.Flag)) {
            for (const controlId of this.BLOCKED_CONTROLS) {
                if (mp.game.controls.isControlJustPressed(0, controlId)) {
                    this.stopAnimation();
                    break;
                }
            }
        } else {
            if (mp.game.player.isFreeAiming() || mp.players.local.isShooting() || mp.players.local.isClimbing() || mp.players.local.getConfigFlag(388, true)) {
                this.stopAnimation();
            }
        }
    }

    onBind_pairedAnimations() {
        if (!global.entity || global.entity.type != "player" || !global.loggedin || global.chatActive || global.editing || global.cuffed 
            || global.menuCheck() || global.isDeath === true || global.isDemorgan || global.localplayer.isInAnyVehicle(false))
            return;

        const avaliablePairedPlayers = entity.getVariable("e-dev.anim-pairs");
        if (!avaliablePairedPlayers && avaliablePairedPlayers <= 0) 
            return;

        this.callServer("paired.request", global.entity);
    }

    onBind_stopAnimation() {
        if (!global.loggedin || global.chatActive || global.editing || global.cuffed 
            || global.menuCheck() || global.isDeath === true || global.isDemorgan || global.localplayer.isInAnyVehicle(false)) 
            return;

        this.stopAnimation();
    }
}