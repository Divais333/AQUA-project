// let openedLivery = false;

// let textureDict = "";
// let textureName = "";

// let liveryBrowser = null;


// mp.keys.bind(0x74, true, function() { // 0x74 - код клавиши F5
//     mp.events.call('livery');
// });

// mp.events.add('livery', async () => {

//     mp.gui.cursor.visible = true;
//     mp.gui.emmit("window.router.setView('Stickers')");

//     liveryBrowser = mp.browsers.newHeadless("package://browser/index.html", 1024, 1024)

//     liveryBrowser.active = true;
//     textureDict = liveryBrowser.headlessTextureDict;
//     textureName = liveryBrowser.headlessTextureName;

//     openedLivery = true;

//     setTimeout(() => {
//         const vehicle = mp.players.local.vehicle;

//         vehicle.setDirtLevel(0.0);
//         vehicle.setLivery(0);
//         vehicle.setLiveryTexture(textureDict, textureName);
//     }, 1000)

// });

// mp.events.add('client:sticker:add', (url, name, idx) => {
//     liveryBrowser.execute(`window.addImage('${url}', '${name}', ${idx})`);
// });

// mp.events.add('client:sticker:current', (index) => {
//     liveryBrowser.execute(`window.setCurrent(${index})`);
// });

// mp.events.add('client:sticker:remove', (index) => {
//     liveryBrowser.execute(`window.removeImage(${index})`);
// });

// mp.events.add('client:sticker:move', (ids) => {
//     liveryBrowser.execute(`window.moveImages('${ids}')`);
// });

// mp.events.add('client:sticker:save', () => {
//     liveryBrowser.execute(`window.save()`);
// });

// mp.events.add('client:sticker:exit', () => {
//     const vehicle = mp.players.local.vehicle;
//     vehicle.setLiveryTexture("0", "0");
//     liveryBrowser.destroy();
//     liveryBrowser = null;
// });

// mp.events.add('client:sticker:set_vehicle_texture', (url) => {
//     const vehicle = mp.players.local.vehicle;
//     vehicle.setLiveryTexture("0", "0");
//     liveryBrowser.destroy();
//     liveryBrowser = null;
//     mp.gui.cursor.visible = false;
//     mp.gui.emmit(`window.router.setHud()`)

//     mp.events.callRemote("server:save_vehicle_texture", url.replace('.png', ''));
// });


// setInterval(() => {
//     if(liveryBrowser == null) return;

//     let x = 1;
//     if(mp.keys.isDown(16))
//         x = 3;

//     if(mp.keys.isDown(69))
//     {
//         x = x / 100;
//         if(mp.keys.isDown(38)){
//             //newBrowser.execute(`scaleY(${+x})`)
//             liveryBrowser.execute(`window.scaleY(${+x})`);
//         }
//         else if(mp.keys.isDown(40)){
//             //newBrowser.execute(`scaleY(${-x})`)
//             liveryBrowser.execute(`window.scaleY(${-x})`);
//         }
//         else if(mp.keys.isDown(37)){
//             //newBrowser.execute(`scaleX(${-x})`)
//             liveryBrowser.execute(`window.scaleX(${-x})`);
//         }
//         else if(mp.keys.isDown(39)){
//             //newBrowser.execute(`scaleX(${+x})`)
//             liveryBrowser.execute(`window.scaleX(${+x})`);
//         }
//         return;
//     }

//     if(mp.keys.isDown(81))
//     {
    
//         if(mp.keys.isDown(39)){
//             //newBrowser.execute(`rotate(${+x})`)
//             liveryBrowser.execute(`window.rotate(${+x})`);
//         }
//         else if(mp.keys.isDown(37)){
//             //newBrowser.execute(`rotate(${-x})`)
//             liveryBrowser.execute(`window.rotate(${-x})`);
//         }
//         return;
//     }

//     if(mp.keys.isDown(38)){
//         liveryBrowser.execute(`window.moveImage(0, ${-x})`);
//         //newBrowser.execute(`moveImage(0, ${-x})`)
//     }
//     else if(mp.keys.isDown(40)){
//         liveryBrowser.execute(`window.moveImage(0, ${+x})`);
//         //newBrowser.execute(`moveImage(0, ${+x})`)
//     }
//     else if(mp.keys.isDown(37)){
//         liveryBrowser.execute(`window.moveImage(${-x}, 0)`);
//         //newBrowser.execute(`moveImage(${-x}, 0)`)
//     }
//     else if(mp.keys.isDown(39)){
//         liveryBrowser.execute(`window.moveImage(${+x}, 0)`);
//         //newBrowser.execute(`moveImage(${+x}, 0)`)
//     }
//  }, 40);

// mp.keys.bind(0x58, true, function() {
//     if(liveryBrowser == null) return;

//     liveryBrowser.execute(`window.flipImageH()`);
// });


// mp.keys.bind(0x59, true, function() {
//     if(liveryBrowser == null) return;

//     liveryBrowser.execute(`window.flipImageV()`);
// });


// // 0x71 is the F2 key code
// mp.keys.bind(0x1B, true, function() {
//     if(openedLivery){
//         mp.gui.emmit("window.router.setHud()");
//         mp.gui.cursor.visible = !mp.gui.cursor.visible;
//         openedLivery = false;
//         const vehicle = mp.players.local.vehicle;

//         if(vehicle != null){
//             vehicle.setLiveryTexture("0", "0");
//         }

//         liveryBrowser.destroy();
//     }
// });
