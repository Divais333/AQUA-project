import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register("entityStreamIn", (entity) => {
    if (entity) {
        if (entity.type === 'player' && mp.players.exists(entity)) {
            entity.setLodDist(global.getLodDist (global.DistancePlayer));
            CustomEvent.call('pPlayerStreamIn', entity);
            CustomEvent.call('playerStreamIn', entity);
        } else if (entity.type === 'vehicle' && mp.vehicles.exists(entity)) {
            entity.setLodDist(global.getLodDist (global.DistanceVehicle));
            CustomEvent.call('vehicleStreamIn', entity);
        } else if (entity.type === 'ped' && mp.peds.exists(entity)) {
            entity.setLodDist(global.getLodDist (global.DistancePlayer));
            CustomEvent.call('pedStreamIn', entity);
        } else if (entity.type === 'object' && mp.objects.exists(entity)) {
            CustomEvent.call('objectStreamIn', entity);
        }
    }
});

CustomEvent.register("entityStreamOut", (entity) => {
    if (entity) {
        if (entity.type === 'player' && mp.players.exists(entity)) {
            CustomEvent.call('playerStreamOut', entity);
        } else if (entity.type === 'vehicle' && mp.vehicles.exists(entity)) {
            CustomEvent.call('vehicleStreamOut', entity);
        } else if (entity.type === 'ped' && mp.peds.exists(entity)) {
            CustomEvent.call('pedStreamOut', entity);
        } else if (entity.type === 'object' && mp.objects.exists(entity)) {
            CustomEvent.call('objectStreamOut', entity);
        }
    }
});

mp.peds.newLegacy = (hash, position, heading, streamIn, dimension) => {
    let ped = mp.peds.new(hash, position, heading, dimension);
    ped.streamInHandler = streamIn;
    return ped;
};

CustomEvent.register("pedStreamIn", entity => {
    if (entity.streamInHandler) {
        entity.streamInHandler(entity);
    }
});

mp.vehicles.newLegacy = (hash, position, parameters, streamIn) => {
    let vehicle = mp.vehicles.new(hash, position, parameters);
    vehicle.streamInHandler = streamIn;
    return vehicle;
};

CustomEvent.register("vehicleStreamIn", entity => {
    if (entity.streamInHandler) {
        entity.streamInHandler(entity);
    }
});