export class AnimationObject {
    constructor(player, propData, controller) {
        this.player = player;
        this.propData = propData;
        this.controller = controller;

        this.entity = mp.objects.new(mp.game.joaat(this.propData.Model), this.player.position, {
            rotation: new mp.Vector3(0, 0, 0),
            alpha: 255,
            dimension: this.player.dimension,
            notifyStreaming: true,
        });
    }

    async create() {
        await global.IsLoadEntity (this.entity);

        if (this.propData.Dictionary) {
            await global.requestAnimDict(this.propData.Dictionary)
        }

        if (this.entity && this.entity.handle) {
            this.entity.attachTo(this.player.handle,
                this.player.getBoneIndex(this.propData.Bone),
                this.propData.OffsetPosition.x, this.propData.OffsetPosition.y, this.propData.OffsetPosition.z, 
                this.propData.OffsetRotation.x, this.propData.OffsetRotation.y, this.propData.OffsetRotation.z, 
                false, false, false, false, 2, true);

            this.play();
            this.entity.setLodDist(global.getLodDist (global.DistancePlayer));	
        }
        else if (mp.objects.exists(this.entity)) {
            this.entity.destroy();
            this.entity = null;
        }

        return this;
    }

    destroy() {
        if (this.entity && mp.objects.exists(this.entity))
            this.entity.destroy();
    }

    play() {
        if (this.player == null)
            return;

        const duration = mp.game.entity.getAnimCurrentTime(this.player.handle, this.controller.animationData.Dictionary, this.controller.animationData.Name);
        if (this.propData.Dictionary != "" && this.propData.Name != "") {
            this.entity.playAnim(this.propData.Name, this.propData.Dictionary, 8.0, true, true, true, duration, 0);
            this.entity.setAnimCurrentTime(this.propData.Dictionary, this.propData.Name, duration)
        }
    }
}