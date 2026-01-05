function openMinigame_fish() {
    startFishingGame(1, 1);
}

function closeMinigame_fish() {
    $("#fishingGameContent").hide();
}

function startFishingGame(a, b) {
    function c() {
        v.removeClass("active").removeClass("block"), q ? v.addClass("active") : v.addClass("block");
        let a = "";
        a = 90 <= n ? "#A41111" : 70 <= n ? "#A43511" : 50 <= n ? "#DEBF18" : 30 <= n ? "#F6D730" : 20 <= n ? "#BBF630" : "#3FFF00", u.css("width", m + "%").css("background", a), t.css("left", h + m * g / 100 + "px")
    }

    function d() {
        const d = new Date().getTime();
        if (!(s + 160 > d && q)) {
            if (s = d, q ? m += f(1, 5 - (b - a - 1)) : n += l, 100 <= n) return void e(!1);
            if (100 <= m) return void e(!0);
            70 <= m && !r && (p = 0), c()
        }
    }

    function e(a) {
        clearInterval(w); 
        $("body").unbind("click", d); 
        $("#fishingGameContent").hide(); 
        callClient("client.fishing.minigame.end", a); 
    }

    var f = Math.max;
    (0 > b || 3 <= b) && (b = 3), (0 > a || 5 <= a) && (a = 5);
    const g = 200,
        h = -30,
        i = [150, 120, 95][b - 1],
        j = [33, 26, 24][b - 1],
        k = [.4, .5, .55][b - 1],
        l = [15, 24, 28][b - 1];
    let m = 0,
        n = 0,
        o = 0,
        p = j,
        q = !0,
        r = !1;
    var s = 0;
    const t = $("#fishingFishImage"),
        u = $("#fishingProgressValue"),
        v = $("#fishingMouseBlock");
    $("#fishingProgressBlock").css("width", "200px"), c(), $("body").bind("click", d);
    const w = setInterval(() => {
        if (p--, 0 >= p && (p = q ? Math.round(j * k) : j, q = !q, !r && !q && (r = !0)), q && 0 < n && (n -= f(1, a - 1)), 0 < m) m -= q ? 1 : .6;
        else if (o++, 50 <= o) return e(!1);
        c()
    }, i);
    $("#fishingGameContent").show()
}

function callClient(eventName, ...args) {
    try {
        RAGE.Client(eventName, ...args);
    }
    catch (e) { console.log(`${eventName}: ${args}`) }
}