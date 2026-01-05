import { HOLOGRAPHIC_NAMES, HolographicsController } from "../../controller";

export default new class VehicleInteraction {
    MAX_DISTANCE = 5;

    constructor() {
        setInterval(() => this.worker(), 10);
    }

    worker() {
        if (!global.loggedin) 
            return;

        if (global.menuCheck() || global.entity == null || global.entity == global.localplayer.vehicle || global.entity.type != "vehicle" || global.entity.getVariable("vEngine") == null)
            return HolographicsController.destroy(HOLOGRAPHIC_NAMES.VEHICLE_INTERACTION);

        const vehicle = global.entity;

        const position = vehicle.getCoords(true);
        const vehicleData = {
            model: vehicle.model,
            modelName: mp.game.vehicle.getDisplayNameFromVehicleModel(vehicle.model),

            fuel: Number(vehicle.getVariable('PETROL')),
            passengers: Number(mp.game.vehicle.getVehicleModelMaxNumberOfPassengers(vehicle.model)),

            engine: vehicle.getVariable("vEngine") == 1,
            lock: vehicle.getVariable("vLock") == 1,

            health: (vehicle.getEngineHealth() / 10).toFixed()
        };

        HolographicsController.draw(HOLOGRAPHIC_NAMES.VEHICLE_INTERACTION, position, {
            source: vehicle,
            data: JSON.stringify(vehicleData),
            
            isPoly: false,
            scale: 1,

            maxDistance: this.MAX_DISTANCE,

            getPosition(entity) {
                if (entity == null)
                    return new mp.Vector3(0, 0, 0);

                return entity.getCoords(true);
            },

            action: (browser) => {
                browser.call("HOLO::VEHICLE_INTERACTION:INIT", JSON.stringify(vehicleData), global.Keys[global.userBinder[31].keyCode]);
            }
        })
    }
}