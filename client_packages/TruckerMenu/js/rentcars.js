var Trucker = new Vue({
    el: "#app",
    data: {
        active: false,
        header: null,
        vehicle: "faggio",
        vehicles: [ { Model: "pounder", Price: 1200 } ],
        rentMinutes: 10,
        isModalOpen: false,
        hours: 1,
        money: 0,
        card: 0,
        cash: 5,
        maxSpeed: 0,
        maxPassengers: 0,
        selectID: 0,
        RealCarPrices: {
            "mule": 870,
            "pounder": 1200,
            "bison2": 1400,
        },
        getModelName(model) {
            return RealCarNames[model.toLowerCase()] || model;
        },
    },
    methods: {
        openMenu(json, cash, card) {
            this.active = true;
            this.header = json.header;
            this.money = json.money;
            this.vehicles = json.vehicles;
            this.cash = cash;
            this.card = card;
        },
        setHour(hour) {
            this.hours = hour;
        },
        openModalMenu(vehicle) {
            this.hours = 1;
            this.vehicle = vehicle;
            this.isModalOpen = true;
        },
        selectModel(vehicle, select) {
            this.selectID = select;
            this.vehicle = vehicle;
            this.isModalOpen = true;
            mp.trigger("CLIENT:::TRUCKER::GET_VEHICLE_INFORMATION", vehicle);
        },
        //Подгрузка данных машины
        loadVehicleInfo(speed, number) {
            this.maxSpeed = speed;
            this.maxPassengers = number;
        },
        rentVehicle: function(type) {
            if (this.vehicle != null) {
                mp.trigger("CLIENT:::TRUCKER::BUY_RENT_CAR", this.vehicle, this.hours, -1, type);
            }
        },
        modalClose() {
            this.isModalOpen = false;
            this.vehicle = null;
            this.hours = 1;
            this.maxSpeed = 0;
            this.maxPassengers = 0;
        },
        set1hour: function() {
            this.rentMinutes = 60;
        },
        set3hour: function() {
            this.rentMinutes = 180;
        },
        set12hour: function() {
            this.rentMinutes = 720;
        },
        reset() {
            this.modalClose();
            this.active = false;
        },
        closePanel: function() {
            this.reset();
            mp.trigger("TRUCKER::CLOSE_RENT_MENU");
        },
    },
    computed: {
        needMoney: function() {
            if (this.money >= (this.vehicles[this.vehicle] * (this.rentMinutes / 10))) return false;
            else return true;
        },
    }
})