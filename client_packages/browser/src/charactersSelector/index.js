var characterSelector = new Vue({
    el: "#charactersSelector",
    data: {
        opened: false,

        charsSlot: [1, 2, -2],
        
        aquaCoins: 34243,
        redBucks: 224,

        socialClub: "bandanchek",
        login: "merumond",

        selectedSlot: -1,

        chars: {
            1: {
                Type: "char",
                TypeData: "Игрок",
                Data: {
                    UUID: 1,
                    DeleteData: "-",
                    FirstName: "Ilya",
                    LastName: "Merumond",
                    LVL: 2,
                    EXP: 3,
                    Money: 100000,
                    Bank: 1000,
                    Fraction: "LSPD",
                    PlayTime: "156ч. 46мин."
                }
            },

            2: {
                Type: "ban",
                ban: {
                    Reason: "Причина говна",
                    Admin: "ragempdev",
                    Time: "20 дней",
                    Until: "20.02.0222"
                },

                TypeData: "Игрок",

                Data: {
                    UUID: 1,
                    DeleteData: "-",
                    FirstName: "Ilya",
                    LastName: "Merumond",
                    LVL: 2,
                    EXP: 3,
                    Money: 100000,
                    Bank: 1000,
                    Fraction: "LSPD",
                    PlayTime: "156ч. 46мин."
                }
            },
        }
    },

    methods: {
        getCharacterData(uuid) {
            return this.chars[uuid];
        },

        selectCharacter(uuid) {
            var characterData = this.getCharacterData(uuid);
            if (!characterData || characterData.Type === "ban") return;

            RAGE.Client("client:spawnSelector:tryOpen", uuid);
        },

        onClick_Character(uuid, slotIndex) {
            switch(uuid) {
                case -1:
                    RAGE.Client("client.auth.creator_open", slotIndex);
                    return;
                case -2:
                    RAGE.Client('buyNewSlot', slotIndex);
                    return;
            }  

            if (this.selectedSlot == slotIndex) return;
			
			// console.log(`${uuid} | ${slotIndex}`);
            this.selectedSlot = slotIndex;
			RAGE.Client("client.characterSelector.select", uuid, slotIndex + 1);
        },

        unlockSlot(slot) {
            this.charsSlot[slot] = -1;
            this.$forceUpdate();
        },

        open() {
            this.opened = true;
        },

        reset() {
            this.opened = false;
            this.selectedSlot = -1;
        },

        initData(data) {
            this.chars = data.chars;
            this.aquaCoins = data.Aquacoins;
            this.redBucks = data.Redbucks;
            this.login = data.Login;
            this.charsSlot = data.charsSlot;
        }
    }
});