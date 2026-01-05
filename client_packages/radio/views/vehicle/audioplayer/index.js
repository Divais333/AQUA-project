var AudioPlayerUI = new Vue({
    el: "#audioplayer",
    data: {
        Opened: false,
        Page: "All",

        List: [
            // { Id: 1, Name: "F*CK OFF", Description: "NEWLIGHTCHILD", Url: "./assets/sounds/chill.mp3", Duration: "01:43" },
            // { Id: 2, Name: "Dying 2 Live", Description: "Big Baby Tape", Url: "./assets/sounds/dying2live.mp3", Duration: "02:41" },
            // { Id: 3, Name: "Just Wanna Rock", Description: "Lil Uzi Vert ", Url: "./assets/sounds/music/just-wanna-rock.mp3", Duration: "02:03" }
        ],

        Favorites: [],

        CurrentAudio: {
            Id: -1,
            GlobalSoundId: "",
            SoundName: "???",
            SoundDescription: "Неизвестно",
        },

        CustomData: {
            url: "",
        },

        TimeData: { Current: 0, Max: 1 },

        Volume: {
            Opened: false,
            Value: 12
        },

        IsPlaying: false,
        Looped: false,
    },
    watch: {
        "Volume.Value": (value, oldValue) => {
            setTimeout(() => {
                if (AudioPlayerUI.Volume.Value != value) return;
                RAGE.callServer("server.vehicleRadio.volume.change", AudioPlayerUI.CurrentAudio.GlobalSoundId, AudioPlayerUI.Volume.Value);
            }, 500);
        }
    },
    methods: {
        KeyUp(event) {
            if (!this.Opened) return;

            switch(event.keyCode) {
                case 27: return this.Close();
            }
        },

        Open(soundId, url, volume, pausing, isLooped) {
            var sound = this.GetSoundByUrl(url);
            if (sound != null) {
                this.CurrentAudio.Id = sound.Id;
                if (sound.Id == -1)
                    this.CustomData.url = sound.Url;
            }
            else {
                this.CurrentAudio.Id = -1;
                this.CustomData.url = "";
            }

            this.CurrentAudio.GlobalSoundId = soundId

            this.Volume.Value = volume;
            this.IsPlaying = !pausing;
            this.Looped = isLooped;

            if (!this.Opened)
                this.Page = "List";

            this.Opened = true;
            this.$forceUpdate();
        },

        Close() {
            RAGE.callClient("client.vehicleRadio.close");
        },
        
        Reset() {
            this.Opened = false;
        },

        SetPage(page) {
            this.Page = page;
            this.CustomData.url = "";

            this.$forceUpdate();
        },

        GetSoundByID(id) {
            return this.List.find(x => x.Id == id);
        },

        GetSoundByUrl(url) {
            var data = this.List.find(x => x.Url == url);
            if (data != null) return data;

            let urlSplit = url.replace('\"', '/').split("/");
            return { Id: -1, Name: "Custom Music", Description: urlSplit[urlSplit.length - 1], Url: url, Duration: "00:00" };
        },

        GetList() {
            var list = this.List;
            if (this.Page == 'Favorites') 
                list = list.filter(x => this.Favorites.includes(x.Id));
            
            return list;
        },

        FavoriteAction(id) {
            var sound = this.GetSoundByID(id);
            if (sound == null) return;

            if (this.Favorites.includes(id)) {
                // remove
                this.Favorites.splice(this.Favorites.indexOf(id), 1);
            }
            else {
                this.Favorites.push(id);
            }
        },

        StateVolume() {
            this.Volume.Opened = !this.Volume.Opened;
        },

        AudioPlayOrPause(id) {
            if (id == -1) return;
            
            var sound = this.GetSoundByID(id);
            if (!sound) return;

            RAGE.callServer("server.vehicleRadio.playOrPause", sound.Url, this.Looped);
        },

        CustomAudioPlay() {
            RAGE.callServer("server.vehicleRadio.playOrPause", this.CustomData.url, this.Looped);
        },

        Worker() {
            if (this.CurrentAudio.GlobalSoundId != "") {
                this.TimeData = SoundManager.GetTimeData3D(this.CurrentAudio.GlobalSoundId);
                var soundData = this.GetSoundByID(this.CurrentAudio.Id);
                if (soundData) {
                    this.CurrentAudio.SoundName = soundData.Name;
                    this.CurrentAudio.SoundDescription = soundData.Description;
                }

                this.$forceUpdate();
            }
            else {
                if (this.CurrentAudio.SoundName != "???") {
                    this.CurrentAudio.SoundName = "???";
                    this.CurrentAudio.SoundDescription = "Неизвестно";
                    this.$forceUpdate();
                }
            }
        }
    }
});

setInterval(() => AudioPlayerUI.Worker(), 50);
document.addEventListener("keyup", AudioPlayerUI.KeyUp);

// function TestPlay() {
//     AudioPlayerUI.CurrentAudio.Name = "chill";
//     AudioPlayerUI.CurrentAudio.Id = 1;
//     SoundManager.Play3D("chill", "./assets/sounds/music/fuckoff_nlc.mp3", 1, true, 0, JSON.stringify({}), 100, 0, 0);
// }