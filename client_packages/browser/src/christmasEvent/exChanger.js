var ExChangerUI = new Vue({
    el: "#exChanger",
    data: {
        opened: false,
        name: "Новогодний ивент",
        items: [
            {
                Name:  "Звезды",
                ItemId: 660,
                Type: "Bag",
                Date: "120_0",
                Count: 1,
                NeedItemsUI: {
                    "Шарики": 10
                },
            },
        ]
    },
    methods: {
        getPicture(item) {
            var url = '';
        
            switch(item.Type) {
                case 'Vehicle':
                    url = './assets/pictures/items/vehicle/' + (item.Date ? item.Date.toLowerCase() : '') + '.png';
                    break;
                case 'Money':
                    url = './assets/pictures/items/money/money.png';
                    break;
                case 'Animation':
                    url = './assets/pictures/items/animation/' + (item.Date ? item.Date.toLowerCase() : '') + '.png';
                    break;
                case 'Bag':
                    if (item.Date === '120_0') {
                        url = './assets/pictures/bag/120_0.png';
                    } else {
                        url = CLOUD_URL + 'cloud/inventoryItems/clothes/male/bags/' + (item.Date ? item.Date.toLowerCase() : '') + '.png';
                    }
                    break;
                default:
                    url = CLOUD_URL + 'cloud/inventoryItems/items/' + (item.ItemId ? item.ItemId : 'default') + '.png';
                    break;
            }
        
            return url;
        },               
        keyUp(event) {
            if (!this.opened) return;

            switch(event.keyCode) {
                case 27: 
                    return this.close();
            }
        },
        open(name, items, type, date) {
            console.log('Received data:', { name, items, type, date });
            this.name = name;
            this.items = items;
            this.type = type;
            this.date = date;
            this.opened = true;
        
            this.$forceUpdate();
        },        
        close() {
            RAGE.Client("client.christmas.exChanger.close");
        },
        reset() {
            this.opened = false;
        },
        action(index) {
            RAGE.Client("client.christmas.exChanger.action", index);
        }
    }
});

document.addEventListener('keyup', ExChangerUI.keyUp);
