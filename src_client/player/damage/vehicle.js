import CustomEvent from "../../utils/customEvents/eventsHandler";

CustomEvent.register("client.vehicle.setEngineHealth", () => {
    //entity.setBodyHealth(-999);
    //entity.setEngineHealth(-999);
    //entity.setHealth(-999);
});

const isSomebodyInVehicle = (vehicle) => {
    const r = vehicle.getMaxNumberOfPassengers();
    for (let i = -1; i < r; i += 1) {
        const playerHandle = vehicle.getPedInSeat(i);
        if (0 === playerHandle)
            continue;
        if (mp.players.atHandle(playerHandle))
            return true;
    }
    return false;
}

CustomEvent.register("vehicleStreamIn", (entity) => {
    entity.setInvincible(false); // Allow all vehicles to take damage
    entity.isDamageTime = -1;
});

setInterval(() => {
    mp.vehicles.forEachInStreamRange((vehicle) => {
        if (!vehicle.handle)
            return;

        const isPassengers = isSomebodyInVehicle(vehicle);

        if (typeof vehicle.isDamageTime === "undefined")
            vehicle.isDamageTime = -1;

        // Always allow vehicle damage - remove invincibility logic
        vehicle.setInvincible(false);

        const
            getEngineHealth = vehicle.getEngineHealth(),
            getBodyHealth = vehicle.getBodyHealth();

        if (getEngineHealth < 0)
            vehicle.setEngineHealth(0);

        if (getBodyHealth < 0)
            vehicle.setBodyHealth(0);
    });
}, 1000);