var SoundManager = {
    _2dSoundsData: {
        "intro": "./assets/sounds/intro.mp3",  
    },

    _2dSounds: {},
    Play2D(id, volume, isLooped) {
        var link = SoundManager._2dSoundsData[id];
        if (typeof(link) === 'undefined') return;

        var sound = new Pz.Sound(link, () => {
            sound.volume = volume;
            sound.loop = isLooped;
            
            sound.play();
        });

        SoundManager._2dSounds[id] = sound;
    },

    Stop2D(id, release) {
        var sound = SoundManager._2dSounds[id];
        if (!sound) return;

        sound.release = release;
        sound.stop();
        delete SoundManager._2dSounds[id];
    },

    /* ******* 3D Звук ******* */
    // Честно, я очень заебался

    _3dSounds: {}, 
    Play3D(id, link, volume, isLooped, seek) {
        var sound = new Pizzicato.Sound(link, () => {
            sound.volume = volume;
            sound.loop = isLooped;
            
            sound.play(0, seek);
        });

        var lowPassFilter = new Pizzicato.Effects.LowPassFilter({
            frequency: 600,
            peak: 10
        });

        sound._soundMngrExtra = {};
        sound._soundMngrExtra.lowpassEffect = lowPassFilter;
        sound._soundMngrExtra.isLowpassEnabled = false;

        var stereoPanner = new Pizzicato.Effects.StereoPanner({ pan: 0 });
        sound.addEffect(stereoPanner);

        sound.on("end", () => RAGE.callServer('server.soundManager.tryStop', id));

        SoundManager._3dSounds[id] = sound;
    },

    Stop3D(id) {
        var sound = SoundManager._3dSounds[id];
        if (!sound) return;

        sound.stop();
        delete SoundManager._3dSounds[id];
    },

    UpdateSound3d(id, volume, pan, useLowpassEffect, strength) {
        var sound = SoundManager._3dSounds[id];
        if (typeof(sound) === 'undefined') return;

        if (sound._soundMngrExtra.isLowpassEnabled != useLowpassEffect) {
            sound._soundMngrExtra.isLowpassEnabled = useLowpassEffect;
            if (useLowpassEffect) 
                sound.addEffect(sound._soundMngrExtra.lowpassEffect)
            else
                sound.removeEffect(sound._soundMngrExtra.lowpassEffect)
        }

        sound.volume = volume;

        var panning = sound.effects.find(x => x.pan !== undefined);
        if (panning)
            panning.pan = pan;

        var lowPass = sound.effects.find(x => x.filterNode !== undefined && x.filterNode.type === 'lowpass');
        if (lowPass && lowPass.frequency != strength)
            lowPass.frequency = strength;
    },

    SetLoop3d(id, state) {
        var sound = SoundManager._3dSounds[id];
        if (typeof(sound) === 'undefined') return;

        sound.loop = state;
    },

    SetPaused3d(id, state) {
        var sound = SoundManager._3dSounds[id];
        if (!sound) return;
        
        state == true ? sound.pause() : sound.play();
    },

    SetMuted3d(id, state) {
        var sound = SoundManager._3dSounds[id];
        if (!sound) return;

        if (state) {
            sound._tempVolume = sound.volume;
            sound.volume = 0;
        }
        else {
            sound.volume = sound._tempVolume;
        }
    },

    GetTimeData3D(name) {
        var sound3d = SoundManager._3dSounds[name];
        if (typeof(sound3d) === 'undefined' || sound3d == null) return { Current: 0, Max: 1 };

        return { Current: sound3d.paused ? sound3d.offsetTime : sound3d.getRawSourceNode().context.currentTime - sound3d.lastTimePlayed, Max: sound3d.getRawSourceNode().buffer.duration };
    },
}

/*Howler.html5 = true;

var SoundManager = {
    _lists: {
        "intro": "./assets/sounds/intro.mp3",  
    },

    _frontedSounds: {},
    Play2D(name, volume, isLooped) {
        var url = SoundManager._lists[name];
        if (typeof(url) === 'undefined') return;

        let playedSound = SoundManager._frontedSounds[name];
        if (playedSound) {
            playedSound.Handle.stop();
            playedSound.Handle.unload();
        }

        SoundManager._frontedSounds[name] = { Handle: null, Id: -1 };
        SoundManager._frontedSounds[name].Handle = new Howl({
            src: [url],
            loop: isLooped,
            html5: true,
            autoplay: false,
            onend: function () {
                this.stop();
				this.unload();
            },
            onloaderror: function (errCode, desc) {
                return RAGE.callClient("client.soundManager.error", name, JSON.stringify({
                    code: errCode,
                    error: desc
                }))
            },
            onload: function() {
                SoundManager._frontedSounds[name].Id = this.play();
            },
            volume: volume,
        });
    },

    Stop2D(name, transition) {
        let playedSound = SoundManager._frontedSounds[name];
        if (playedSound) {
            playedSound.Handle.fade(.05, 0, transition, playedSound.Id);
            setTimeout(() => {
                playedSound.Handle.stop();
                playedSound.Handle.unload();
            }, transition);

            delete SoundManager._frontedSounds[name];
        } 
    },

    _3dSounds: {}, 
    Play3D(name, link, volume, isLooped, seek) {
        console.log(`${name}; ${link}; ${volume}; ${isLooped}; ${seek}`);

        SoundManager._3dSounds[name] = { Handle: null, Id: -1 };
        SoundManager._3dSounds[name].Handle = new Howl({
            src: [link],
            loop: isLooped,
            autoplay: false,
            onend: function () {
                return RAGE.callServer('server.sounds3d.tryStop', name);
            },
            onloaderror: function (errCode, desc) {
                return RAGE.callClient('client.soundManager.error', name, JSON.stringify({
                    code: errCode,
                    error: desc
                }));
            },
            onload: function() {
                SoundManager._3dSounds[name].Id = this.play();
                // this.seek(seek / 1000);

                var soundIds = this._soundById(SoundManager._3dSounds[name].Id);
                var underwaterEffect = soundIds._node.context.createBiquadFilter();

                underwaterEffect.type = 'lowpass'; // Нижняя частотная граница
                underwaterEffect.frequency.value = 1000; // Частота среза
                underwaterEffect.Q.value = 1; // Коэффициент резонанса
                underwaterEffect.gain.value = 0;
        
                // underwaterEffect.connect(soundIds._node.context.destination);
                // soundIds._node.bufferSource.connect(underwaterEffect);

                this._inCarEffectHandle = underwaterEffect;
                this._inCarEffectSet = false;
            },
            volume: volume,
        });
    },

    SetLooped3D(name, state) {
        var sound3d = SoundManager._3dSounds[name];
        if (typeof(sound3d) === 'undefined') return;

        sound3d.Handle.loop = state;
    },

    SetPaused3D(name, state) {
        var sound3d = SoundManager._3dSounds[name];
        if (!sound3d) return;
        
        state == true ? sound3d.Handle.pause() : sound3d.Handle.play();
    },

    SetMuted3D(name, state) {
        var sound3d = SoundManager._3dSounds[name];
        if (!sound3d) return;

        sound3d.Handle.mute(state);
    },

    SetVolume3D(name, volume, pan) {
        var sound3d = SoundManager._3dSounds[name];
        if (!sound3d || volume < 0 || volume > 1) return;

        sound3d.Handle.volume(volume);
        sound3d.Handle.stereo(pan);
    },

    GetTimeData3D(name) {
        var sound3d = SoundManager._3dSounds[name];
        if (typeof(sound3d) === 'undefined') return { Current: 0, Max: 1 };

        return { Current: sound3d.Handle.seek(), Max: sound3d.Handle.duration() };
    },
    
    Stop3D(name) {
        var sound3d = SoundManager._3dSounds[name];
        if (!sound3d) return;

        sound3d.Handle.stop();
        sound3d.Handle.unload();

        delete SoundManager._3dSounds[name];
    },

    UpdateSound3DPos(name, volume, pan, inCar) {
        var sound3d = SoundManager._3dSounds[name];
        if (!sound3d) return;

        if (sound3d.Handle._inCarEffectHandle && sound3d.Handle._inCarEffectSet != inCar) {
            var soundIds = sound3d.Handle._soundById(SoundManager._3dSounds[name].Id);
            sound3d.Handle._inCarEffectSet = inCar;
            
            sound3d.Handle._inCarEffectHandle.gain.setValueAtTime(volume, sound3d.Handle.seek());
            // sound3d.Handle._inCarEffectHandle.connect(soundIds._node.context.destination);
            
            if (inCar) 
                soundIds._node.bufferSource.connect(sound3d.Handle._inCarEffectHandle);
            else 
                soundIds._node.bufferSource.disconnect(sound3d.Handle._inCarEffectHandle);
        }

        sound3d.Handle.volume(volume);
        sound3d.Handle.stereo(pan);
    },
}*/