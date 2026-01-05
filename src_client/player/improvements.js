import CustomEvent from "../utils/customEvents/eventsHandler";
import TimerManager from "../utils/timerManager";

class PlayerImprovementClass {
    constructor() {
        CustomEvent.register("client.improvements.timer", (time) => this.start(time));
        CustomEvent.register("client.improvements.timerStop", () => this.onStop());
    }

    start(time) {
        TimerManager.create("improvement", time, this.update, this.onStop);
        mp.gui.emmit(`window.hudStore.setImprovementTime(${time})`);
    }

    update(time) {
        mp.gui.emmit(`window.hudStore.setImprovementTime(${time})`);
    }

    onStop() {
        mp.gui.emmit(`window.hudStore.setImprovementTime(-1)`);
    }
}

const PlayerImprovement = new PlayerImprovementClass();
export default PlayerImprovement;