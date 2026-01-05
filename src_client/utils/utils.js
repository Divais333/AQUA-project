import CustomEvent from "../utils/customEvents/eventsHandler";

global.formatIntZero = (num, length) => { 
    return ("0" + num).slice(0 - length); 
}

global.utils = new class {
    fixHash(model) {
        return this.toInt64(model);
    }
    toInt32(model) {
        return model >= 2147483647 ? model - 4294967295 - 1 : model;
    }
    toInt64(model) {
        return model < 0 ? model + 4294967295 + 1 : model;
    }
    isFloatEqual(a, b, tol = 0.00001) {
        return Math.abs(a - b) < tol;
    }
    getCoordsInFront(fX, fY, fA, fDistance) {
        const degreesToRadians = this.degreesToRadians(fA);
        return { x: fX - fDistance * Math.sin(degreesToRadians), y: fY + fDistance * Math.cos(degreesToRadians) };
    }
    getFrontVector(matrix, r, v) {
        const { x: x, y: y } = this.getCoordsInFront(matrix.x, matrix.y, r, v);
        return new mp.Vector3(x, y, matrix.z);
    }
    radiansToDegrees(degrees) {
        return degrees * (180 / Math.PI);
    }
    degreesToRadians(degrees) {
        return degrees * (Math.PI / 180);
    }
    getDistance(pos1, pos2) {
        return Math.hypot(pos1.x - pos2.x, pos1.y - pos2.y, pos1.z - pos2.z);
    }
}

global.getObjectOffset = function(position, heading, offset) {
    return mp.game.object.getObjectOffsetFromCoords(
        position.x,
        position.y,
        position.z,
        heading,
        offset.x,
        offset.y,
        offset.z
    );
};

global.drawTexture3D = function(position, textureDict, textureName, {scaleX = 1, scaleY = 1, heading = 0, alpha = 255}) {
    if (!mp.game.graphics.hasStreamedTextureDictLoaded(textureDict)) {
        mp.game.graphics.requestStreamedTextureDict(textureDict, true);
        return;
    }

    let pos1 = new mp.Vector3(-0.5 * scaleX, 0, 0.5 * scaleY);
    let pos2 = new mp.Vector3(0.5 * scaleX, 0, 0.5 * scaleY);
    let pos3 = new mp.Vector3(-0.5 * scaleX, 0, -0.5 * scaleY);
    let pos4 = new mp.Vector3(0.5 * scaleX, 0, -0.5 * scaleY);

    let finalPos1 = global.getObjectOffset(position, heading, pos1);
    let finalPos2 = global.getObjectOffset(position, heading, pos2);
    let finalPos3 = global.getObjectOffset(position, heading, pos3);
    let finalPos4 = global.getObjectOffset(position, heading, pos4);

    mp.game.invoke('0x29280002282F1928', finalPos1.x, finalPos1.y, finalPos1.z, finalPos3.x, finalPos3.y, finalPos3.z, finalPos2.x, finalPos2.y, finalPos2.z, 255, 255, 255, alpha, textureDict, textureName, 0.000000001, 0.000000001, 0.000000001, 0.000000001, 0.999999999, 0.000000001, 0.999999999, 0.000000001, 0.000000001);
    mp.game.invoke('0x29280002282F1928', finalPos3.x, finalPos3.y, finalPos3.z, finalPos4.x, finalPos4.y, finalPos4.z, finalPos2.x, finalPos2.y, finalPos2.z, 255, 255, 255, alpha, textureDict, textureName, 0.000000001, 0.999999999, 0.000000001, 0.999999999, 0.999999999, 0.000000001, 0.999999999, 0.000000001, 0.000000001);
};