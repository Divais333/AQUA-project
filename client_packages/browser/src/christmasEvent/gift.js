var GiftUI = new Vue({
    el: "#gift",
    data: {
        opened: !true,
        
        type: "Vehicle",
        name: "Asea",
        data: "Asea"
    },
    methods: {
        getPicture() {
            var url = "";

            switch(this.type) {
                case "Vehicle":
                    url = CLOUD_URL + 'cloud/inventoryItems/vehicle/' + this.data.toLowerCase() + ".png";
                    break;
                case "Money":
                    url = CLOUD_URL + 'cloud/inventoryItems/money/money.png';
                    break;    
                case "Animation":
                        url = CLOUD_URL + 'cloud/inventoryItems/animation/' + this.data.toLowerCase() + ".png";
                        break;    
            }

            return url;
        },

        open(type, name, data) {
            this.type = type;
            this.name = name;
            this.data = data;

            this.opened = true;
        },
        reset() {
            this.opened = false;
        },
        close() {
            RAGE.Client("client.christmas.gift.close");
        }
    },
});