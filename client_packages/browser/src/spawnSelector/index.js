var SpawnSelector = new Vue({
    el: "#spawnSelector",
    data: {
        opened: false,

        hovered: "",
        data: {
            house: { Name: "Дом" }
        }
    },

    methods: {
        open(data) {
            this.data = data;
            this.hovered = '';

            this.opened = true;
        },

        reset() {
            this.opened = false;
        },

        onHover(type) {
            this.hovered = type;
            RAGE.Client("client.spawnSelector.hover", type, false);
        },
        onUnhover() {
            this.hovered = "";
            RAGE.Client("client.spawnSelector.hover", '', true);
        },

        onClick(type) {
            if (this.hovered !== type) return;
            RAGE.Client("client.spawnSelector.submit", this.hovered);
        }
    }
});