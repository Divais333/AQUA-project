Vue.filter('formatThousands', (x) => { return x.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") })

Number.prototype.formatZero = function() {
    return this > 9 ? this : '0' + this;
}