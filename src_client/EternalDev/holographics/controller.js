import CustomEvent from "../../utils/customEvents/eventsHandler";

export const HOLOGRAPHIC_NAMES = {
    DROPPED_ITEM: "DROPPED_ITEM",
    VEHICLE_INTERACTION: "VEHICLE_INTERACTION",
    GAMERTAG: "GAMERTAG",
}

export const HolographicsController = new class {
    entities = new Map();

    constructor() {
        CustomEvent.register("render", this.onTick.bind(this));
        CustomEvent.register("browserDomReady", this.onBrowserDomReady.bind(this));
    }

    draw(type, drawPosition, params = null) {
        if (this.entities.has(type)) {
            const entity = this.entities.get(type);
            if (entity == null) return;

            entity.drawPosition = drawPosition;

            if ((entity.params == null && params != null) || entity.params.data != params.data) {
                mp.console.logInfo('action update');

                if (params.action != null)
                    params.action(entity.instance);
            }

            entity.params = params;
        }
        else {
            const {
                x,
                y
            } = mp.game.graphics.getScreenActiveResolution(0, 0);

            const instance = mp.browsers.newHeadless('package://e-dev/holographics/index.html', x, y, true);
            instance.__holographicName = type;
            instance.__holographicReady = false;

            this.entities.set(type, {
                instance,
                drawPosition,
                params
            });
        }
    }

    destroy(type) {
        if (!this.entities.has(type)) 
            return;

        const entity = this.entities.get(type);
        entity.instance.active = false;

        this.entities.delete(type);

        global.wait(100).then(() => {
            if (entity.instance && entity.instance.__holographicReady)
                entity.instance.destroy();
        })
    }

    onTick() {
        if (this.entities.size == 0) 
            return;

        const {
            x,
            y
        } = mp.game.graphics.getScreenActiveResolution(0, 0);

        const gameplayCamera = mp.cameras.new("gameplay");

        for (const [ name, entity ] of this.entities) {
            if (!entity || entity.instance == null || !entity.instance.active || entity.instance.__holographicReady == false) 
                continue;

            const position = entity.params.getPosition ? entity.params.getPosition(entity.params.source) : entity.drawPosition;
            const distance = entity.params.maxDistance != null 
                ? this.distanceToPos(gameplayCamera.getCoord(), entity.drawPosition) / entity.params.maxDistance
                : 1;

            const hologrammScale = entity.params.scale || (entity.params.isPoly ? 2 : 1);
            if (!entity.params.isPoly) {
                const scale = hologrammScale * (1 - (distance / entity.params.maxDistance)); 

                this.drawSprite(
                    entity.instance.headlessTextureDict, entity.instance.headlessTextureName,
                    position,
                    [ scale, scale ],
                    0, 
                    { r: 255, g: 255, b: 255, a: 255 },
                    { x: 0, y: 0 }
                );
            }
            else {
                const scale = hologrammScale * (x / y * 100);

                this.drawTexture3D(position, entity.instance.headlessTextureDict, entity.instance.headlessTextureName, {
                    scaleX: (x / scale),
                    scaleY: (y / scale),
                    heading: gameplayCamera.getRot(2).z,
                    alpha: 255,  
                });
            }
        } 
    }

    onBrowserDomReady(browser) {
        if (!browser.hasOwnProperty("__holographicName")) 
            return;

        const entity = this.entities.get(browser.__holographicName);
        if (entity == null) return browser.destroy();

        browser.call("__holo:call", "holo:set", browser.__holographicName);
        browser.__holographicReady = true;

        if (entity.params.action != null)
            entity.params.action(browser);
    }

    getObjectOffset(position, heading, offset) {
        return mp.game.object.getObjectOffsetFromCoords(
            position.x,
            position.y,
            position.z,
            heading,
            offset.x,
            offset.y,
            offset.z
        );
    }

    drawSprite(
        textureDict, 
        textureName, 
        { x, y, z }, 
        [ width, height ], 
        heading, 
        colour, 
        offset = { x: 0, y: 0 }
    ) {
        mp.game.graphics.setDrawOrigin(x, y, z, 0);
        
        let resolution = mp.game.graphics.getScreenActiveResolution(0, 0),
            textureResolution = mp.game.graphics.getTextureResolution(textureDict, textureName),
            textureScale = [width * textureResolution.x / resolution.x, height * textureResolution.y / resolution.y];
    
        if (mp.game.graphics.hasStreamedTextureDictLoaded(textureDict)) {                
            mp.game.graphics.drawSprite(
                textureDict, 
                textureName, 
                offset.x, 
                offset.y, 
                textureScale[0], 
                textureScale[1],
                heading, 
                colour.r, 
                colour.g, 
                colour.b, 
                colour.a,
                true
            );
        } 
        else 
            mp.game.graphics.requestStreamedTextureDict(textureDict, true);
        
        mp.game.graphics.clearDrawOrigin();
    }
    
    drawTexture3D(position, textureDict, textureName, {scaleX = 1, scaleY = 1, heading = 0, alpha = 255}) {
        if (!mp.game.graphics.hasStreamedTextureDictLoaded(textureDict)) {
            mp.game.graphics.requestStreamedTextureDict(textureDict, true);
            return;
        }
    
        let pos1 = new mp.Vector3(-0.5 * scaleX, 0, 0.5 * scaleY);
        let pos2 = new mp.Vector3(0.5 * scaleX, 0, 0.5 * scaleY);
        let pos3 = new mp.Vector3(-0.5 * scaleX, 0, -0.5 * scaleY);
        let pos4 = new mp.Vector3(0.5 * scaleX, 0, -0.5 * scaleY);
    
        let finalPos1 = this.getObjectOffset(position, heading, pos1);
        let finalPos2 = this.getObjectOffset(position, heading, pos2);
        let finalPos3 = this.getObjectOffset(position, heading, pos3);
        let finalPos4 = this.getObjectOffset(position, heading, pos4);
    
        mp.game.invoke('0x29280002282F1928', finalPos1.x, finalPos1.y, finalPos1.z, finalPos3.x, finalPos3.y, finalPos3.z, finalPos2.x, finalPos2.y, finalPos2.z, 255, 255, 255, alpha, textureDict, textureName, 0.000000001, 0.000000001, 0.000000001, 0.000000001, 0.999999999, 0.000000001, 0.999999999, 0.000000001, 0.000000001, );
        mp.game.invoke('0x29280002282F1928', finalPos3.x, finalPos3.y, finalPos3.z, finalPos4.x, finalPos4.y, finalPos4.z, finalPos2.x, finalPos2.y, finalPos2.z, 255, 255, 255, alpha, textureDict, textureName, 0.000000001, 0.999999999, 0.000000001, 0.999999999, 0.999999999, 0.000000001, 0.999999999, 0.000000001, 0.000000001, );
    }

    distanceToPos(v1, v2) {
        return Math.abs(Math.sqrt(Math.pow((v2.x - v1.x), 2) +
            Math.pow((v2.y - v1.y), 2) +
            Math.pow((v2.z - v1.z), 2)));
    }
}