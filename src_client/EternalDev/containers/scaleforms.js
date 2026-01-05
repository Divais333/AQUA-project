import CustomEvent from "../../utils/customEvents/eventsHandler";

class Scaleforms {
    static loadMovie(name) {
        const scaleform = mp.game.graphics.requestScaleformMovie(name);
        while (!mp.game.graphics.hasScaleformMovieLoaded(scaleform)) {
            mp.game.wait(0);
        }
        return scaleform;
    }

    static pushFloat(scaleform, method, value) {
        mp.game.graphics.pushScaleformMovieFunction(scaleform, method);
        mp.game.graphics.pushScaleformMovieFunctionParameterFloat(value);
        mp.game.graphics.popScaleformMovieFunctionVoid();
    }

    static pushVoid(scaleform, method) {
        mp.game.graphics.pushScaleformMovieFunction(scaleform, method);
        mp.game.graphics.popScaleformMovieFunctionVoid();
    }

    static unloadMovie(scaleform) {
        mp.game.graphics.setScaleformMovieAsNoLongerNeeded(scaleform);
    }
}

class Drilling {
    static active = false;
    static scaleform = null;
    static drillSpeed = 0.0;
    static drillPos = 0.0;
    static drillTemp = 0.0;
    static holeDepth = 0.0;
    static result = false;
    static disabledControls = [32, 33, 34, 35]; // W A S D controls
    static canRestart = true;
    
    // Game difficulty parameters
    static DRILL_SPEED_MULTIPLIER = 0.3;
    static TEMP_INCREASE_RATE = 0.005; // Reduced from 0.015 to 0.005 for slower temperature increase
    static TEMP_DECREASE_RATE = 0.012; // Increased from 0.008 to 0.012 for faster cooling
    static DRILL_POSITION_SPEED = 0.05;
    static TEMP_THRESHOLD = 0.85;
    static MIN_DRILL_SPEED_FOR_MOVEMENT = 0.2; // Minimum drill speed required to move forward

    // Updated DISC positions based on provided measurements
    static DISC_POSITIONS = [
        { min: 0.0788, max: 0.1938 }, // First disc
        { min: 0.2370, max: 0.3536 }, // Second disc
        { min: 0.3968, max: 0.5126 }, // Third disc
        { min: 0.5529, max: 0.6597 }, // Fourth disc
        { min: 0.7091, max: 0.8222 }, // Fifth disc
        { min: 0.8699, max: 0.9723 }  // Sixth disc
    ];

    static start(callback) {
        if (!this.active && this.canRestart) {
            this.active = true;
            this.canRestart = false;
            this.init();
            this.update(callback);
        }
    }

    static init() {
        if (this.scaleform) {
            Scaleforms.unloadMovie(this.scaleform);
        }

        this.scaleform = Scaleforms.loadMovie("VAULT_DRILL");
        this.drillSpeed = 0.0;
        this.drillPos = 0.0;
        this.drillTemp = 0.0;
        this.holeDepth = 0.0;
        this.result = false;

        Scaleforms.pushVoid(this.scaleform, "REVEAL");
        Scaleforms.pushFloat(this.scaleform, "SET_SPEED", 0.0);
        Scaleforms.pushFloat(this.scaleform, "SET_DRILL_POSITION", 0.0);
        Scaleforms.pushFloat(this.scaleform, "SET_TEMPERATURE", 0.0);
        Scaleforms.pushFloat(this.scaleform, "SET_HOLE_DEPTH", 0.0);
    }

    static update(callback) {
        const updateInterval = setInterval(() => {
            if (!this.active) {
                clearInterval(updateInterval);
                setTimeout(() => {
                    this.canRestart = true;
                }, 1500);
                callback(this.result);
                return;
            }

            this.draw();
            this.disableControls();
            this.handleControls();
        }, 0);
    }

    static draw() {
        mp.game.graphics.drawScaleformMovieFullscreen(this.scaleform, 255, 255, 255, 255, 255);
    }

    static isNearAnyDisc() {
        return this.DISC_POSITIONS.some(disc => 
            this.drillPos >= disc.min && this.drillPos <= disc.max
        );
    }

    static getCurrentDiscInfo() {
        const currentDisc = this.DISC_POSITIONS.findIndex(disc => 
            this.drillPos >= disc.min && this.drillPos <= disc.max
        );
        return currentDisc !== -1 ? `DISC ${currentDisc + 1}` : "Between discs";
    }

    static handleControls() {
        const frameTime = mp.game.misc.getFrameTime();

        // D and A keys for drill speed (right/left)
        if (mp.keys.isDown(68)) { // D key
            this.drillSpeed = Math.min(1.0, this.drillSpeed + (this.DRILL_SPEED_MULTIPLIER * frameTime));
        } else if (mp.keys.isDown(65)) { // A key
            this.drillSpeed = Math.max(0.0, this.drillSpeed - (this.DRILL_SPEED_MULTIPLIER * frameTime));
        } else {
            this.drillSpeed = Math.max(0.0, this.drillSpeed - (this.DRILL_SPEED_MULTIPLIER * 0.5 * frameTime));
        }

        // W and S keys for drill position (up/down)
        if (mp.keys.isDown(87)) { // W key
            const isInDisc = this.isNearAnyDisc();
            // Only allow movement if drill speed is sufficient when in a disc area
            if (!isInDisc || (isInDisc && this.drillSpeed >= this.MIN_DRILL_SPEED_FOR_MOVEMENT)) {
                const movementMultiplier = isInDisc ? 0.5 : 1.0;
                this.drillPos = Math.min(1.0, this.drillPos + 
                    (this.DRILL_POSITION_SPEED * frameTime * movementMultiplier));
            }
        } else if (mp.keys.isDown(83)) { // S key
            this.drillPos = Math.max(0.0, this.drillPos - (this.DRILL_POSITION_SPEED * frameTime));
        }

        // Temperature mechanics - only active in disc areas
        if (this.isNearAnyDisc()) {
            if (this.drillSpeed > 0) {
                this.drillTemp = Math.min(1.0, this.drillTemp + 
                    (this.drillSpeed * this.TEMP_INCREASE_RATE * 1.5));
            } else {
                this.drillTemp = Math.max(0.0, this.drillTemp - this.TEMP_DECREASE_RATE);
            }

            if (this.drillTemp >= this.TEMP_THRESHOLD) {
                // mp.game.graphics.screenFadeOut(50);
                // mp.game.graphics.screenFadeIn(50);
            }
        } else {
            // Outside disc areas, temperature decreases faster
            this.drillTemp = Math.max(0.0, this.drillTemp - this.TEMP_DECREASE_RATE * 2);
        }

        // Update Scaleform
        Scaleforms.pushFloat(this.scaleform, "SET_SPEED", this.drillSpeed);
        Scaleforms.pushFloat(this.scaleform, "SET_DRILL_POSITION", this.drillPos);
        Scaleforms.pushFloat(this.scaleform, "SET_TEMPERATURE", this.drillTemp);
        Scaleforms.pushFloat(this.scaleform, "SET_HOLE_DEPTH", this.drillPos);

        // Game end conditions
        if (this.drillTemp >= 1.0) {
            this.result = false;
            this.active = false;
            Scaleforms.pushVoid(this.scaleform, "RESET");
        } else if (this.drillPos >= 1.0) {
            this.result = true;
            this.active = false;
            Scaleforms.pushVoid(this.scaleform, "RESET");
        }
    }

    static disableControls() {
        this.disabledControls.forEach(control => {
            mp.game.controls.disableControlAction(0, control, true);
        });
    }
}

function startDrillInterface() {
    Drilling.start(result => {
        mp.gui.chat.push(result ? "Вы успешно пробурили!" : "Вы не справились с дрелью.");
        
        setTimeout(() => {
            mp.gui.chat.push("Нажмите E чтобы начать заново");
        }, 1500);
    });
}

// mp.keys.bind(69, false, () => { // 69 is the keycode for 'E'
//     if (Drilling.canRestart && !Drilling.active) {
//         startDrillInterface();
//     }
// });

CustomEvent.register("render", () => {
    try {
        if (!global.loggedin || !Drilling.active) return;

        const positionText = `Position: ${(Drilling.drillPos * 100).toFixed(2)}%`;
        const speedText = `Drill Speed: ${(Drilling.drillSpeed * 100).toFixed(2)}%`;
        const discInfo = `Current Area: ${Drilling.getCurrentDiscInfo()}`;
        const canMove = Drilling.drillSpeed >= Drilling.MIN_DRILL_SPEED_FOR_MOVEMENT ? "Yes" : "No";
        const moveText = `Can Move Forward: ${canMove}`;

        mp.game.graphics.drawText(positionText, [0.5, 0.85], {
            font: 0,
            color: [255, 255, 255, 255],
            scale: [0.4, 0.4],
            outline: true
        });

        mp.game.graphics.drawText(speedText, [0.5, 0.88], {
            font: 0,
            color: [255, 255, 255, 255],
            scale: [0.4, 0.4],
            outline: true
        });

        mp.game.graphics.drawText(discInfo, [0.5, 0.91], {
            font: 0,
            color: [255, 255, 255, 255],
            scale: [0.4, 0.4],
            outline: true
        });

        mp.game.graphics.drawText(moveText, [0.5, 0.94], {
            font: 0,
            color: canMove === "Yes" ? [0, 255, 0, 255] : [255, 0, 0, 255],
            scale: [0.4, 0.4],
            outline: true
        });
    } catch (e) {
        if(new Date().getTime() - global.trycatchtime["drilling/render"] < 60000) return;
        global.trycatchtime["drilling/render"] = new Date().getTime();
        CustomEvent.callServer("client_trycatch", "drilling/render", "render", `${e}`);
    }
});

CustomEvent.register({
    "client.drill.menu.open": startDrillInterface
});


export default Scaleforms;