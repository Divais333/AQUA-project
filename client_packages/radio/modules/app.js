Vue.filter('formatThousands', (x) => { return x.toString().replace(/\B(?=(\d{3})+(?!\d))/g, " ") });

var _timeouts = {};
function IsTimeouted(name, ms) {
    ms = ms * 1000;
    
    var timeout = _timeouts[name];
    if (typeof(timeout) === 'undefined') {
        _timeouts[name] = new Date();
        return true;
    }

    if (new Date().getTime() - timeout.getTime() < ms) return false;

    _timeouts[name] = new Date();
    return true;
};

const convecotrs = {
    PxToVW(px) {
        return (px / window.innerWidth) * 100;
    },
    PxToVH(px) {
        return (px / window.innerHeight) * 100;
    }
}