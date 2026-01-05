import { HOLOGRAPHIC_NAMES, HolographicsController } from "../../controller";

export default new class DroppedItem {
    MAX_DISTANCE = 5;

    constructor() {
        setInterval(() => this.worker(), 10);
    }

    getNearestObject() {
        const pool = [];
	
        const playerPosition = global.localplayer.getCoords(true);
        mp.objects.forEachInStreamRange(object => {
            const objectPosition = object.getCoords(true);
            const distance = global.vdist2(playerPosition, objectPosition);

            if (distance <= 3) {
                pool.push({
                    distance,
                    entity: object
                });
            }
        });

        const object = pool.sort((object1, object2) => object1.distance - object2.distance)[0];
        return object ? object.entity : null;
    }

    worker() {
        if (!global.loggedin) 
            return;

        const object = this.getNearestObject();
        if (global.menuCheck() || object == null || object.type != "object" || !object["dropData"])
            return HolographicsController.destroy(HOLOGRAPHIC_NAMES.DROPPED_ITEM);

        const position = object.getCoords(true);
        const itemData = {
            ...object["dropData"]
        }

        HolographicsController.draw(HOLOGRAPHIC_NAMES.DROPPED_ITEM, position, {
            source: object,
            data: JSON.stringify(itemData),
            
            isPoly: true,
            scale: 3,

            maxDistance: this.MAX_DISTANCE,

            getPosition(entity) {
                const { x, y, z } = entity.getCoords(true);
                return new mp.Vector3(x, y, z + 1);
            },

            action: (browser) => {
                browser.call("HOLO::DROPPED_ITEM:INIT", JSON.stringify(itemData), global.Keys[global.userBinder[32].keyCode]);
            }
        })
    }
}