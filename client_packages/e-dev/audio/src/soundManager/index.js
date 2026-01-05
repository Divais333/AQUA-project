const SoundManager = {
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

        sound.on("end", () => {
            if (isLooped)
                return;

            RAGE.Server("server.soundManager.tryStop", id);
        });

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
    }
}