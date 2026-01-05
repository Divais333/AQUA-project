
import CustomEvent from "../../../utils/customEvents/eventsHandler";
import { AnimationObject } from "./object";

const pool = {};

class AnimationController {
    constructor(player, animationData) {
        this.player = player;
        this.animationData = animationData;

        this.objects = [];
    }

    waiting = false;

    get owner() {
        const targetId = this.animationData.Owner;
        if (targetId == this.player.remoteId)
            return this;

        const target = mp.players.atRemoteId(targetId);
        if (target == null || !target.handle || !pool.hasOwnProperty(target.handle))
            return null;

        return pool[target.handle];
    }

    async init() {
        this.waiting = true;

        await this.playAnimation();
        await this.createObjects();

        this.waiting = false;
    }

    async playAnimation() {
        const currentAnimation = this.animationData;
        if (this.animationData.Owner != this.player.remoteId) {
            const target = this.owner;
            if (target != null) {
                currentAnimation.Duration = mp.game.entity.getAnimCurrentTime(target.player.handle, target.animationData.Dictionary, target.animationData.Name);
            }
        }

        await global.requestAnimDict(currentAnimation.Dictionary);

        this.player.taskPlayAnim(currentAnimation.Dictionary, currentAnimation.Name, 8.0, 1.0, -1, Number(currentAnimation.Flag), currentAnimation.Duration || 0, false, false, false);
        this.player.setConfigFlag(104, false);
    }

    async createObjects() {
        const propsData = this.animationData.PropsData;
        if (propsData == null)
            return;

        for (const prop of propsData) {
            var object = new AnimationObject(this.player, prop, this);
            this.objects.push(await object.create());
        }
    }

    async destroy() {
        while (this.waiting) {
            await global.wait(1);
        }

        this.objects.forEach(obj => obj.destroy());
    }
}

export default new class AnimationSync {
    constructor() {
        mp.events.addDataHandler("e-dev.animation", this.onDataHandler.bind(this));
        CustomEvent.register("entityStreamIn", this.onStreamIn.bind(this));
        CustomEvent.register("entityStreamOut", this.onStreamOut.bind(this));
    }

    async onDataHandler(entity, data) {
        await this.subscribe(entity, data);
    }

    async onStreamIn(entity) {
        await this.subscribe(entity);
    }

    async onStreamOut(entity) {
        await this.unSubscribe(entity);
    }

    async subscribe(entity, data = null) {
        if (!entity || entity.type != "player")
            return;

        const clearAnimation = () => {
            if (pool.hasOwnProperty(entity.handle))
                pool[entity.handle].destroy();

            entity.setConfigFlag(104, true);
        };

        const jsonAnimationData = data == null ? entity.getVariable("e-dev.animation") : data;
        if (!jsonAnimationData)
            return clearAnimation();

        clearAnimation();

        const animationData = JSON.parse(jsonAnimationData);
        var animation = new AnimationController(entity, animationData);
        pool[entity.handle] = animation;

        await animation.init();
    }

    async unSubscribe(entity) {
        if (!pool.hasOwnProperty(entity.handle)) 
            return;

        await pool[entity.handle].destroy();

        pool[entity.handle] = null;
        delete pool[entity.handle]
    }
}