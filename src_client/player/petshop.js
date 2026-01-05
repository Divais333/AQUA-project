// PETSHOP
import CustomEvent from "../utils/customEvents/eventsHandler";

let petshopcam = null;
let petModels = null;
let petHashes = null;

let pet = {
    model: null,
    entity: null,
	dimension: 0,
}

CustomEvent.register('openPetshop', async (models, hashes, prices, dim) => {
    try
    {
        if (global.menuCheck()) return;
        
        petModels = JSON.parse(models);
        petHashes = JSON.parse(hashes);
        
        global.menuOpen();
        mp.gui.emmit(`window.router.setView("BusinessPetShop")`);
        await global.wait(50); 

        setPet('models', models);
        setPet('hashes', hashes);
        setPet('prices', prices);
        
        pet.entity = mp.peds.new(petHashes[0], new mp.Vector3(-758.2859, 320.9569, 175.2784), 218.8, dim);
        pet.dimension = dim;
        global.localplayer.setRotation(0, 0, 0, 2, true);
        pet.model = petModels[0];
        
        global.createCamera ("petshop");
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/petshop", "openPetshop", `${e}`);
    }
});

CustomEvent.register('closePetshop', () => {
    try
    {
        if(new Date().getTime() - global.lastCheck < 50) return; 
        global.lastCheck = new Date().getTime();

        CustomEvent.callServer('petshopCancel');

        destroyPetShop ();
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/petshop", "closePetshop", `${e}`);
    }
});

function setPet(type, jsonstr) {
    mp.gui.emmit(`window.petshop.setVariable("${type}", '${jsonstr}')`);
}

CustomEvent.register('petshop', (act, value) => {
    try
    {
        switch (act) {
            case "model":
                pet.model = petModels[value];
                if(pet.entity != null) {
                    pet.entity.destroy();
                    pet.entity = mp.peds.new(petHashes[value], new mp.Vector3(-758.2859, 320.9569, 175.2784), 218.8, pet.dimension);
                }
                break;
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/petshop", "petshop", `${e}`);
    }
});

CustomEvent.register('buyPet', () => {
    try
    {
        if(new Date().getTime() - global.lastCheck < 50) return; 
        global.lastCheck = new Date().getTime();

        CustomEvent.callServer('petshopBuy', pet.model);

        destroyPetShop ();
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/petshop", "buyPet", `${e}`);
    }
});


const destroyPetShop = () => {
    global.menuClose();
    mp.gui.emmit('window.router.setHud()');
    global.cameraManager.stopCamera ();
    if (pet.entity == null) return;
    pet.entity.destroy();
    pet.entity = null;
};