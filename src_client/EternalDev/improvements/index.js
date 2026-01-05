import CustomEvent from "../../utils/customEvents/eventsHandler";
import TimerManager from "./utils/timerManager";

export default new class Improvements {
    constructor() {
        this.register("start-timer", this.startTimer.bind(this));
        this.register("stop-timer", this.stopTimer.bind(this));
    }

    register(eventName, calback) { CustomEvent.register(`e-dev.improvements.${eventName}`, calback); }
    callServer(eventName, ...args) { CustomEvent.callServer(`e-dev.improvements.${eventName}`, ...args); }

    startTimer(type, time) {
        mp.console.logInfo(`${type}: ${time}`);

        TimerManager.create(`improvements:${type}`, time, 
            (time) => this.update(type, time), 
            () => this.stopTimer(type)
        );

        this.update(type, time);
    }

    update(type, time) {
        mp.gui.emmit(`window.improvements.set('${type}', ${time})`);
    }

    stopTimer(type) {
        mp.gui.emmit(`window.improvements.set('${type}', -1)`);
    }
}