import CustomEvent from "../utils/customEvents/eventsHandler";
CustomEvent.register('rage.callServer', (eventName, ...args) => CustomEvent.callServer(eventName, ...args));

global.getSettingsSoundVolume = function(paramName = 'generalSoundVol', defaultParam = 100) {
    return 0.01 * defaultParam * 1;
};