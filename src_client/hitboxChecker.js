import CustomEvent from "./utils/customEvents/eventsHandler";

var playerHitbox = mp.game.gameplay.getModelDimensions(mp.game.joaat("mp_m_freemode_01"));
var defaultHitbox = {
    min: { x: -0.61, y: -0.25, z: -1.29 },
    max: { x: 0.61, y: 0.25, z: 0.94 }
};

function checkSize(type) {
    if (playerHitbox[type].x.toFixed(2) > defaultHitbox[type].x ||
        playerHitbox[type].y.toFixed(2) > defaultHitbox[type].y ||
        playerHitbox[type].z.toFixed(2) > defaultHitbox[type].z) return true;
    return false;
}
setTimeout(() => {
    if (checkSize("min") || checkSize("max")) {
        CustomEvent.callServer("anticheat.hitBox");    
    }
}, 5000);

