import RAGEMP_GAME_EVENTS from "./data/RAGEMP_GAME_EVENTS";

const _tempCallRemote = mp.events.callRemote;
const _tempCall = mp.events.call;

const rageEvent = "ee8f3f8479b79";

let events = new Map();

const CustomEvent = {
    isCodeSet: false,

    secretCode: null,
    callBack: null,

    initialize() {
        mp.events.add(rageEvent, (...args) => {
            var eventName = args[0],
                secretCode = args[1];
        
            args.splice(0, 2);

            if (!CustomEvent.isValidCode(secretCode)) return;
            CustomEvent.call.apply(this, [eventName, ...args]);

            //mp.console.logInfo(`${eventName} | ${secretCode} | ${args}`)
        });

        mp.events.call = function(e, ...args) {
            try {
                CustomEvent.callServer("server.events.detected", `cc: ${e} | ${args};`);
                mp.game.misc.restartGame();
            }
            catch(ex) { mp.console.logInfo("Ахуел вызывать сам ивенты?"); }
        };
        
        mp.events.callRemote = function(e, ...args) {
            try {
                CustomEvent.callServer("server.events.detected", `cs: ${e};`);
                mp.game.misc.restartGame();
            }
            catch(ex) { mp.console.logInfo("Ахуел вызывать сам ивенты?"); }
        };

        const _newCall = mp.events.call;
        const _newCallRemote = mp.events.callRemote;

        setInterval(() => {
            if (mp.events.call != _newCall || mp.events.callRemote != _newCallRemote) {
                CustomEvent.callServer("server.events.detected", `Change events`);
                mp.game.misc.restartGame();
            }
        }, 500);
    },

    onTick(eventFunction) {
        return new mp.Event("render", eventFunction);
    },

    register(eventName, eventFunction) {
        if (arguments.length == 1) {
            var arrayEvents = arguments[0];
            if (typeof(arrayEvents) !== 'object') return;

            Object.keys(arrayEvents).forEach(eventName => {
                var eventFunction = arrayEvents[eventName];
                CustomEvent.register(eventName, eventFunction);
            });

            return;
        }

        if (RAGEMP_GAME_EVENTS.includes(eventName)) {
            gm.events.add(eventName, eventFunction); 
            return;
        }

        if (events.has(eventName)) {
            const event = events.get(eventName);

            if (!event.has(eventFunction)) {
                event.add(eventFunction);
            }
        } else {
            events.set(eventName, new Set([eventFunction]));
        }
    },
    
    call(eventName, ...args) {
        if (!Object.values(global.renderName).includes(eventName)) {
    //   mp.console.logInfo(`call: ${eventName} | ${args}`);
        }

        if (events.has(eventName)) {
            const event = events.get(eventName);

            event.forEach(eventFunction => {
                try {
                    if (args != null && typeof args[0] == 'object' && args.length == 1) eventFunction.apply(this, args);
                    else eventFunction(...args);
                }
                catch(e) { mp.console.logError(`call: ${eventName} error: ` + `${e}`) }
            });
        }
    },

    callServer(eventName, ...args) {
      //  mp.console.logInfo(`callServer: ${eventName} | ${args}`);

        if (typeof eventName !== 'string') return;

        if (args != null && typeof args[0] == 'object' && args.length == 1)
            _tempCallRemote.apply(this, [CustomEvent.callBack, eventName, CustomEvent.secretCode, ...args]);
        else
            _tempCallRemote(CustomEvent.callBack, eventName, CustomEvent.secretCode, ...args);
    },

    isValidCode(clientCode) {
        if (!CustomEvent.isCodeSet) return true;
        return clientCode == CustomEvent.secretCode;
    },

    setCode(callbackCode, secretCode) {
        if (CustomEvent.isCodeSet) return;

        CustomEvent.secretCode = secretCode;
        CustomEvent.callBack = callbackCode;

        CustomEvent._browsersPool.forEach(browser => CustomEvent.registerBrowser(browser));
        CustomEvent._browsersPool = [];

        CustomEvent.isCodeSet = true;
    },

    _browsersPool: [],
    registerBrowser(browser) {
        if (CustomEvent.secretCode == null) 
        {
            CustomEvent._browsersPool.push(browser);
            return;
        }

        browser.call("CustomEvent:setCode", CustomEvent.secretCode);
        // mp.console.logInfo(`set code to main_browser`);
    }
};

export default CustomEvent;