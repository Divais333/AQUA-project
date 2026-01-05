const RAGE = new class {
    Server(eventName, ...args) {
        try {
            mp.trigger("e-dev.sound_manager.server", eventName, ...args);
        }
        catch { console.log(`[RAGE] Server: ${eventName} | ${args}`) }
    }

    Client(eventName, ...args) {
        try {
            mp.trigger(eventName, ...args);
        }
        catch { console.log(`[RAGE] Client: ${eventName} | ${args}`) }
    }
}