var client_secret_code = "";
const clientEvent = "ee8f3f8479b79"

var RAGE = {
    Server: (eventName, ...args) => {
        try {
            mp.trigger(clientEvent, 'rage.callServer', client_secret_code, eventName, ...args);
        }
        catch(e) { console.log(`callServer ${eventName} ${args}`); }
    },
    Client: (eventName, ...args) => {
        try {
            mp.trigger(clientEvent, eventName, client_secret_code,  ...args);
        }
        catch(e) { console.log(`call ${eventName} ${args}`); }
    }
}

mp.events.add('CustomEvent:setCode', (code) => {
	client_secret_code = code;
}); 