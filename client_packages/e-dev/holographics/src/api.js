window.isDevelopment = window.mp == undefined;

function registerEvent(eventName, callback) { 
    if (isDevelopment) return;
    mp.events.add(eventName, callback);
}

if (isDevelopment)
    document.body.style.background = "#333"