import CustomEvent from "../../utils/customEvents/eventsHandler";

export default new class CarSpawner {
    VIEW_NAME = "CarSpawner"

    constructor() {
        this.register("open", this.open.bind(this));
        this.register("close", this.close.bind(this));
        this.register("call-server", this.callServer.bind(this));

        CustomEvent.register("global:escape", this.close.bind(this));
    }

    register(eventName, callback) { CustomEvent.register(`e-dev.car-spawner.${eventName}`, callback); }
    callServer(eventName, ...args) { CustomEvent.callServer(`e-dev.car-spawner.${eventName}`, ...args); }

    opened = false
    open(vehicles) {
        const viewData = {
            vehicles: JSON.parse(vehicles)
        }

        mp.gui.emmit(`window.router.setView('${this.VIEW_NAME}', '${JSON.stringify(viewData)}')`);
        global.menuOpen();
        this.opened = true;
    }

    close() {
        if (!this.opened) return;

        mp.gui.emmit(`window.router.setHud()`);
        global.menuClose();
        this.opened = false;
    }
}