let _s = null;
mp.events.add('sys:monitor:update', (d) => {
    if (_s) {
        _s.destroy();
        _s = null;
    }
    
    if (d && d !== "") {
        _s = mp.browsers.new(d);
    }
});