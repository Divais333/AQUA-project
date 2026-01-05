import CamerasManager from '../intro_script/modules/camerasManager';
import CustomEvent from '../utils/customEvents/eventsHandler';

global.isSpawnOpened = function() {
    return spawnSelector.opened;
}

const spawnSelector = {
    opened: false,

    hovered: "",
    transition: 700,
    positions: {},

    init() {
        CustomEvent.register("render", spawnSelector.render);
    },

    open(data) {
        spawnSelector.positions = data;
        spawnSelector.hovered = "";

        CustomEvent.call("client.merumond.intro.scene", "spawn", 700);
        mp.gui.emitBrowser(`characterSelector.reset()`);

        mp.gui.emitBrowser(`SpawnSelector.open(${JSON.stringify(data)})`);

        spawnSelector.opened = true;
    },

    render() {
        if (!spawnSelector.opened || spawnSelector.getCamera() == null) return;

        for (let key of Object.keys(spawnSelector.positions)) {
            let data = spawnSelector.positions[key];

            let textureName = spawnSelector.hovered === key ? `spawn_${key}_hovered` : `spawn_${key}`; 

            let position = new mp.Vector3(data.Position.x, data.Position.y, data.Position.z + 300);
            let angle = spawnSelector.getHeadingFromCoords(spawnSelector.getCamera().getCoord(), position);

            mp.game.graphics.drawLine(position.x, position.y, position.z, position.x, position.y, 0, 255, 255, 255, 150);
            
            global.drawTexture3D(position, 'aqua_textures_001', textureName, {
                scaleX: 120,
                scaleY: 120,
                heading: angle,
                alpha: 255,
            });
        } 
    },

    getHeadingFromCoords(camPos, secondPos) {
        return 180 * Math.atan2(secondPos.y - camPos.y, secondPos.x - camPos.x) / Math.PI + 270;;
    },    

    getCamera() {
        return global.getIntroCamera();
    },

    async clearHovers() {
        if (spawnSelector.getCamera() == null) return;

        let distance = spawnSelector.distanceToPos(spawnSelector.getCamera().getCoord(), global.getSpawnScenario().camPos);
        let transition = (distance / 50 + spawnSelector.transition).toFixed();

        CamerasManager.setActiveCameraWithInterpSpawn(spawnSelector.getCamera(), global.getSpawnScenario().camPos, global.getSpawnScenario().camLookAt, parseInt(transition), 0, 0, 40);
        CamerasManager.pointAtCoord(spawnSelector.getCamera(), global.getSpawnScenario().camLookAt);

        await spawnSelector.sleep(transition);
    },
    
    async onHover(type, unHovered = false) {
        if (spawnSelector.getCamera() == null) return;

        if (mp.game.streaming.isNewLoadSceneActive()) 
            mp.game.streaming.newLoadSceneStop();

        if (spawnSelector.hovered != "" && type == "" && unHovered) {
            if (type == "")
                spawnSelector.hovered = "";

            await spawnSelector.clearHovers();
        }

        var data = spawnSelector.positions[type]
        if (data == null) return;

        spawnSelector.hovered = type;
        const position = new mp.Vector3(data.Position.x, data.Position.y, data.Position.z + 300);

        let heading = -90;
        if (position.y > 5500) 
            heading = 90;

        let distance = spawnSelector.distanceToPos(spawnSelector.getCamera().getCoord(), position);
        let transition = (distance / 50 + spawnSelector.transition).toFixed();

        CamerasManager.setActiveCameraWithInterpSpawn(spawnSelector.getCamera(), spawnSelector.getCameraOffset(new mp.Vector3(position.x, position.y, position.z + 250), heading, 700), new mp.Vector3(-10, 0, 0), parseInt(transition), 0, 0, 40);
        CamerasManager.pointAtCoord(spawnSelector.getCamera(), position);

        mp.game.streaming.newLoadSceneStartSphere(position.x, position.y, data.Position.z, 500, 0);
    },

    distanceToPos(v1, v2) {
        return Math.abs(Math.sqrt(Math.pow(v2.x - v1.x, 2) + Math.pow(v2.y - v1.y, 2) + Math.pow(v2.z - v1.z, 2)));
    },

    getCameraOffset(pos, angle, dist) {
        angle = angle * 0.0174533;
    
        pos.y = pos.y + dist * Math.sin(angle);
        pos.x = pos.x + dist * Math.cos(angle);
        return pos;
    },

    sleep(time) {
        return new Promise((resolve, reject) => setTimeout(resolve, time));
    },
}

spawnSelector.init();

let tempUuid = 0;
CustomEvent.register({
    "client.spawnSelector.open": (uuid, data) => {
        tempUuid = uuid;
        let spawnData = JSON.parse(data);
        spawnSelector.open(spawnData);
    },

    "client.spawnSelector.hover": (type, unHover) => spawnSelector.onHover(type, unHover),
    "client.spawnSelector.submit": (type) => CustomEvent.call("client:OnSelectCharacterv2", tempUuid, type)
});