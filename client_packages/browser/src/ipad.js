var wrapper = new Vue({
    el: '#iPadMenu',
    data: {
        active: false,
        page: 0,
        time: "18:38",
        day: "Воскресенье",
        houseowner: "quaraw",
        nameuser: "quaraw",
        date: "22",
        housestreet: "null",
        housearea: "null",
        houseid: 0,
        houseyes: false,
        fracyes: false,
        locked: false,
        month: "февраля",
        garagemax: -1,
        gos: "1 370 000",
        fraction: {
            name: "The Bloods Gang",
        },
        fracPage: 0,
        fractionMoney: 6564515,
        roommates: [],
        oncounter: 0,
        ofcounter: 0,
        counter: 0,
        activelock: false,
        activeunlock: true,
        fractionname: "null",
        fraclvlname: "null",
        fracPageName: 'null',
        categorActive: false,
        maxfracrank: -1,
        categor: 'Имя',
        moneyP: 0,
        members: [
            [true, "-1", "null","null","null","null","null", -1, "3/3"]
        ],
        financesLogs: [
//            ["quaraw", "1", "Chief LSPD", "Премия для quaraw #1", "145217", 1668678275]
        ],
        input: "",
        fractionPeople: [
            { name: "Maria Anders", UID: '1855', rang: 10, position: 'Oyabun', today: '9ч 48мин', month: '356ч 24мин', onlineTr: true },
            { name: "Maria Anders", UID: '1855', rang: 10, position: 'Oyabun', today: '9ч 48мин', month: '356ч 24мин', onlineTr: '25.03.2022 15:49' },
        ],
        fractionPeopleActive: [],
        modal: 0,
        prem1: 0,
        prem2: "",
        saveFractionPeopleIndex: -1,
    },
    computed: {
        sortedFinancesLogs: function() {
            this.financesLogs.sort(( a, b) => {
                return b[5] - a[5];
            });
            return this.financesLogs;
        }
    },
    methods: {
        getTime( time ) {
            let timeDate = new Date(time * 1000)
            return `${timeDate.toLocaleTimeString('en-GB')} - ${timeDate.toLocaleDateString('en-GB')}`;
        },
        Exit () {
            this.members = [];
            this.fracyes = false;
            this.houseyes = false;
            this.fractionname = "null";
        },
        pages: function(page) {
            if (page == 3) {
                if (this.fracyes == false) {
                    RAGE.Client("notify", 1, 9, "Вы не состоите во фракции", 3000);
                    return;
                }
                this.page = page;
                this.fracPage = 0;
                this.modalnull();
                return;
            }
            if (page == 2) {
                if (this.houseyes == false) {
                    RAGE.Client("notify", 1, 9, "У вас нет дома", 3000);
                    return;
                }
                this.page = page;
                this.fracPage = 0;
                this.modalnull();
                return;
            }
            this.page = page;
            this.fracPage = 0;
            this.modalnull();
        },
        set: function(json, count, on, off) {
            this.members = JSON.parse(json);
            if (this.saveFractionPeopleIndex != -1) {
                this.fractionPeopleActive = this.members[this.saveFractionPeopleIndex];
            }
            this.oncounter = on;
            this.ofcounter = off;
            this.counter = count;
        },
        set1: function(json) {
            this.financesLogs = JSON.parse(json);
        },
        lock: function() {
            this.activelock = true;
            this.activeunlock = false;
            RAGE.Client("lockhouse");
        },
        unlock: function() {
            this.activelock = false;
            this.activeunlock = true;
            RAGE.Client("unlockhouse");
        },
        uprank: function() {
            this.modal = 1;
        },
        plusMoney: function() {
            this.modal = 7;
        },
        minusMoney: function() {
            this.modal = 8;
        },
        downrank: function() {
            this.modal = 2;
        },
        uval: function() {
            this.modal = 3;
        },
        giveprem: function() {
            this.modal = 6;
        },
        takewarn: function(a) {
            RAGE.Client("client::takefracwarn", a, this.prem2);
            this.modalnull()
            this.prem2 = "";
        },
        minusM: function() {
            RAGE.Client("client.ipad.minusFracMoney", this.moneyP);
            this.modalnull()
            this.moneyP = 0;
        },
        plusM: function() {
            RAGE.Client("client.ipad.plusFracMoney", this.moneyP);
            this.modalnull()
            this.moneyP = 0;
        },
        givewarn: function(a) {
            RAGE.Client("client::givefracwarn", a, this.prem2);
            this.modalnull()
            this.prem2 = "";
        },
        givePremirovan: function() {
            RAGE.Client("client::givefracprem", this.fractionPeopleActive[2], this.prem1, this.prem2);
            this.modalnull()
            this.prem2 = "";
        },
        givewarnmodal: function() {
            this.modal = 4;
        },
        takewarnmodal: function() {
            this.modal = 5;
        },
        modalnull: function() {
            this.modal = 0;
            this.prem1 = "";
            this.prem2 = "";
        },
        modalPage (modal) {
            this.modal = modal;
        },
        homeM() {
            this.modal = 9;
        },
        fracPages: function(page, a) {
            this.fracPage = page;
            this.fracPageName = a;
        },
        uvol: function() {
            RAGE.Client("giveuvol", this.fractionPeopleActive[7]);
            this.modalnull()
            this.prem2 = "";
        },
        uprang: function() {
            RAGE.Client("uprankk", this.fractionPeopleActive[7], this.prem1);
            this.modalnull()
            this.prem1 = "";
        },
        categors: function(a) {
            this.categor = a;
            this.categorActive = false
        },
        fractionPeopleTransfer: function(a) {
            this.fractionPeopleActive = this.members[a];
            this.saveFractionPeopleIndex = a;
        }
    }
})