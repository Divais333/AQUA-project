

// let VEHICLES_TEXTURES = {}

// const VEHICLE_SHARED_VARIABLE = {
//     TEXTURE: "V_TEXTURE"
// }

// mp.events.add('entityStreamIn', (entity) => {
//     if(entity.type == 'vehicle')
//     {
//         if(entity.hasVariable(VEHICLE_SHARED_VARIABLE.TEXTURE))
//         {
//             var name = entity.getVariable(VEHICLE_SHARED_VARIABLE.TEXTURE);

//             VEHICLES_TEXTURES[name] = entity;

//             mp.gui.emmit(`window.addVehicleTexture('${name}.png')`)
//         }
//     }
// });

// mp.events.add('entityStreamOut', (entity) => {
//     if(entity.type == 'vehicle')
//     {
//         entity.setLiveryTexture("0", "0");

//         if(entity.hasVariable(VEHICLE_SHARED_VARIABLE.TEXTURE)){
//             var name = entity.getVariable(VEHICLE_SHARED_VARIABLE.TEXTURE);

//             if(VEHICLES_TEXTURES.hasOwnProperty(name)){
//                 delete VEHICLES_TEXTURES[name];
//             }

//             mp.gui.emmit(`window.removeVehicleTexture('${name}')`)
//         }
//     }
// });


// mp.events.addDataHandler(VEHICLE_SHARED_VARIABLE.TEXTURE, (entity, value) => {
//     if (entity.type === "vehicle") {
//         var name = value;

//         VEHICLES_TEXTURES[name] = entity;

//         mp.gui.emmit(`window.addVehicleTexture('${name}.png')`)
//     }
// });

// mp.events.add('set_livery', (name) => {

//     if(VEHICLES_TEXTURES.hasOwnProperty(name))
//     {
//         const vehicle = VEHICLES_TEXTURES[name];

//         vehicle.setLivery(0);

//         setTimeout(() => {
//             vehicle.setLiveryTexture("crtxd_vehicle_livery", name.toLowerCase());
//         }, 150);
//     }
// });
