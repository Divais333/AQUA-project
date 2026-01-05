import CustomEvent from "../utils/customEvents/eventsHandler";

const localPlayer = mp.players.local;
var soundPool = {};

class Sound3D {
    constructor(id, url, type, entity, data = {}) {
        if (!mp.players.exists(entity) && !mp.vehicles.exists(entity) && !mp.objects.exists(entity) && !mp.peds.exists(entity)) return;

        this.id = id;
        this.url = url;
        this.entity = entity;
        this._loop = data ? data.Looped : false;
        this._startOffset = data ? data.StartOffset : 0;
        this._volume = data ? data.Volume : 100;
        this._distance = data ? data.Distance : 10;
        this.soundType = type;

        this.muted = true;
        this.paused = false;

        this.hasLos = true;
        this.lastHasLos = true;

        const position = this.entity.getCoords(true);
        global.cef.execute(`SoundManager.Play3D('${id}', '${url}', 0, ${data.Looped}, ${data.StartOffset})`);

        if (data.IsPausing)
            SoundManager.SetPaused3d(this.id, data.IsPausing);

        soundPool[id] = this;

        global.updateVehicleRadio(this);
    }

    get volume() {
        let multiplayer = this.soundType == "VehicleAudio" ? localPlayer.vehicle != null && localPlayer.vehicle.handle == this.entity.handle ? 1 : 0.4 : 1; 
        return global.getSettingsSoundVolume(this.soundType, this._volume) * multiplayer;
    }

    processChecks() {
        if (!mp.players.exists(this.entity) && !mp.vehicles.exists(this.entity) && !mp.objects.exists(this.entity)) return;

        const position = this.entity.getCoords(true);
        const distance = mp.game.gameplay.getDistanceBetweenCoords(position.x, position.y, position.z, localPlayer.position.x, localPlayer.position.y, localPlayer.position.z);
        
        let volume = 0;
        if (distance > this._distance + 2) {
            this.setMuted(true)
            return;
        }

        this.setMuted(false);
        volume = this.volume * (1 - (distance / this._distance));


        let inCar = false;
        let lowPassStrength = 600;
        if (localPlayer.vehicle != null && this.entity == localPlayer.vehicle && this.soundType === 'VehicleAudio') {
            inCar = true;
        }
        else {
            if (this.entity.type === 'vehicle' && this.soundType === 'VehicleAudio') {
                if (this._distance < 150)
                {
                    const doorsCount = mp.game.vehicle.getVehicleModelMaxNumberOfPassengers(this.entity.model);
                    const maxStrengthDoor = (1200 / doorsCount) * 5;
                    const maxAddedVolume = .1 / doorsCount;

                    for(let i = 0; i < doorsCount; i++) {
                        const doorAngeRatio = this.entity.getDoorAngleRatio(i)
                        lowPassStrength += maxStrengthDoor * doorAngeRatio;
                        volume += maxAddedVolume * doorAngeRatio;
                    
                    }
                }
                else {
                    inCar = true;
                 //   volume = .8;
                    volume * 2.0;
                }
            }
        }

        let pan = inCar ? 0 : this.calculatePan();
        global.cef.execute(`SoundManager.UpdateSound3d('${this.id}', ${volume * volume}, ${pan}, ${!inCar}, ${lowPassStrength})`);
        // this.checkLos();
    }

    calculatePan() {
        let cam_pos = localPlayer.position;
        let cam_vector = global.cameraManager.gameplayCam().getDirection();
        let entityPosition = this.entity.getCoords(true);

        let target_pos = new mp.Vector3(entityPosition.x, entityPosition.y, entityPosition.z);
        let target_vector = {x: target_pos.x-cam_pos.x, y: target_pos.y-cam_pos.y};
       
        let dx = target_vector.x * cam_vector.x + target_vector.y * cam_vector.y;
        let dy = Math.sqrt(cam_vector.x * cam_vector.x + cam_vector.y * cam_vector.y) * Math.sqrt(target_vector.x * target_vector.x + target_vector.y * target_vector.y);
        let s = cam_vector.x * (target_pos.y - cam_pos.y) - cam_vector.y * (target_pos.x - cam_pos.x);
       
        let a = .9;

        if (s > 0) 
            a = -.9
        else if (s < 0) 
            a = .9
        else 
            a = 0;
        
        let pan = Math.sqrt(1 - dx / dy * (dx / dy)) * a;

        return pan;
    }

   /* checkLos(isUpdatePanner = true) {
        if (!mp.players.exists(this.entity) && !mp.vehicles.exists(this.entity) && !mp.objects.exists(this.entity)) return;
       
        let position = this.entity.getCoords(true);
        let _hasLos = true;
        _hasLos = !(Math.abs(position.z - mp.players.local.position.z) > 3) && (this.entity instanceof mp.Player ? this.entity.hasLosTo : mp.players.local.hasClearLosTo(this.entity.handle, 17));
        if (_hasLos != this.hasLos) {
            this.hasLos = _hasLos;
            isUpdatePanner && this.updatePannerAttr();
        }
    }*/

    setMuted(state) {
        if (this.muted == state) return;
        this.muted = state;

        global.cef.execute(`SoundManager.SetMuted3d('${this.id}', ${this.muted})`);
    }

    setPaused(state) {
        if (this.paused == state) return;
        this.paused = state;
        global.cef.execute(`SoundManager.SetPaused3d('${this.id}', ${this.paused})`);
        
        global.updateVehicleRadio(this);
    }

    destroy() {
        if (!soundPool[this.id]) return;

        global.cef.execute(`SoundManager.Stop3D('${this.id}')`);
        delete soundPool[this.id];

        global.updateVehicleRadio(this);
    }
}

global.updateVehicleRadio = function(handle3d) {
    if (localPlayer.vehicle != null && localPlayer.vehicle.handle == handle3d.entity.handle && global.vehicleRadioOpened) {
        CustomEvent.call("client.vehicleRadio.open", handle3d.id);
    }
}

global.getSoundByHandle = function(handle) {
    return Object.values(soundPool).find(x => x.entity.handle == handle)
}

setInterval(() => {
    if (!global.loggedin) return;

    for (let id of Object.keys(soundPool)) {
        let soundData = soundPool[id];
        if (!soundData || !soundData.entity || soundData.entity.handle == 0) {
            soundData.setMuted(true);
        } else {
            soundData.processChecks(); 
        }
    }
}, 10);

CustomEvent.register("client.soundManager.create3d", (entity, _data) => {
    var data = JSON.parse(_data);
    var sound = new Sound3D(data.Id, data.Url, data.SoundType, entity, { Looped: data.Looped, StartOffset: data.StartOffset, Volume: data.Volume, Distance: data.Distance });
});

CustomEvent.register("client.soundManager.stop3d", (id) => {
    var sound = soundPool[id];
    if (typeof(sound) == 'undefined') return;

    sound.destroy();
});

CustomEvent.register("client.soundManager.pause3d", (id, state) => {
    var sound = soundPool[id];
    if (typeof(sound) == 'undefined') return;

    sound.setPaused(state);
});

CustomEvent.register("client.soundManager.volume3d.change", (id, volume) => {
    var sound = soundPool[id];
    if (typeof(sound) == 'undefined') return;

    sound._volume = volume;
});