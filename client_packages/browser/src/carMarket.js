var carMarket = new Vue({
    el: "#carMarket",
    data: {
        Opened: false,
        MarketId: 1,

        Data: {
            Name: "Tesla Model X",
            Components: {
                Engine: 3,
                Turbo: -1,
                Transmission: 3,
                Suspension: 3,
            },
            Number: "XXX777XX",
            Owner: "Ilya_Merumond",
            Price: 2000000,
            Phone: "-2",
        }
    },
    methods: {
        CallServer(eventName, ...args) {
            RAGE.Client("Carmarket.ToServer", eventName,  ...args);
        },
        Open(marketId, data) {
            this.MarketId = marketId;
            this.Data = data;

            this.Opened = true;
        },
        Close() {
            this.Opened = false;
        },

        Buy() {
            this.CallServer("Carmarket.Buy", this.MarketId, this.Data.Number);
        },
        Back() {
            this.CallServer("Carmarket.Back", this.MarketId, this.Data.Number);
        },

        ConvertComponent(value) {
            return value <= 0 ? 'Нет' : `${value + 1}ур.`
        },
        FormatPhone(value) {
            return value == -2 ? 'Игрок не в сети' : value == -1 ? 'Нет' : value;
        },

        KeyUp(event) {
            if (!this.Opened) return;
            switch(event.keyCode) {
                case 27: return RAGE.Client("Carmarket.Close");
            }
        }
    }
});

document.addEventListener("keyup", carMarket.KeyUp);