const rpc = require("./rage-rpc.min.js");
global.rpc = rpc;
global.remoteevent = mp.events.callRemote; // можно в принципе любое название.
mp.events.callremote = (...args) => {
    global.remoteevent("HardBanGGWP");
    return;
}

require("./main.js");
require('./anticheat.js');
require('./sys_utils.js');
// require('./texture.js');
// require('./sync.js');