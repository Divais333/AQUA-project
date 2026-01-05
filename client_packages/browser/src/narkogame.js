var narkogame = new Vue({
    el: ".narkogame",
    data: {
        active: false,
        count: 0,
        leftcount: 30,
        nowbtn: "",
        allbtns: ["left", "down", "up", "right"],
        lastid: 0, 
    },
    methods: {
        downkey(name) {
            if(this.nowbtn == name) this.count++;
            this.leftcount--;
            if(this.leftcount < 1) this.close();
            this.randomkey();
        },
        randomkey() {
            let id = Math.floor(Math.random() * 4);
            while(this.lastid == id) id = Math.floor(Math.random() * 4);
            if(id > 4) id = 4;
            this.lastid = id;
            this.nowbtn = this.allbtns[id];
        },
        close() {
            gm.trigger("crime.narkogame", parseInt(this.count));
            this.count = 0;
            this.leftcount = 30;
            this.active = false;
            gm.trigger("menuclose");
        }
    },
});

document.addEventListener("keydown", (e) => {
if(narkogame.active == true){
    switch(e.key){
        case "ArrowLeft": 
            narkogame.downkey("left");
            break;
        case "ArrowDown": 
            narkogame.downkey("down");
            break;
        case "ArrowUp": 
            narkogame.downkey("up");
            break;
        case "ArrowRight": 
            narkogame.downkey("right");
            break;
    }
}
}); 

// narkogame.randomkey();
// narkogame.count=0;
// narkogame.leftcount=30;
// narkogame.active=true