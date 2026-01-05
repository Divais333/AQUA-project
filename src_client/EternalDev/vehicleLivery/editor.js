import CustomEvent from "../../utils/customEvents/eventsHandler";

export class LiveryEditor {
    renderEvent = null

    constructor(stickers) {
        this.browser = mp.browsers.newHeadless("package://e-dev/vehicleLivery/index.html", 1024, 1024, true);
        this.browser.active = true;     
        CustomEvent.registerBrowser(this.browser);

        this.browser.execute(`window.vehicleLivery.loadTextures('${
            JSON.stringify(stickers)
        }')`)
        
        this.renderEvent = new mp.Event("render", this.onTick.bind(this));
        this.interval = setInterval(() => this.worker(), 40);

        mp.keys.bind(0x58, true, () => this.flip(true));
        mp.keys.bind(0x5A, true, () => this.flip(false));
    }

    destroy() {
        if (this.browser != null) {
            this.browser.destroy();
            this.browser = null;
        }

        if (this.renderEvent != null) {
            this.renderEvent.destroy();
            this.renderEvent = null;
        }

        if (this.interval != null) {
            clearInterval(this.interval);
            this.interval = null;
        }

        mp.keys.unbind(0x58, true, () => this.flip(true));
        mp.keys.unbind(0x5A, true, () => this.flip(false));
    }

    onTick() {
        if (!this.browser) return;

        mp.game.controls.disableAllControlActions(0);

        if (!mp.gui.cursor.visible) {
            mp.game.controls.enableControlAction(0, 1, true);
            mp.game.controls.enableControlAction(0, 2, true);
            mp.game.controls.enableControlAction(0, 3, true);
            mp.game.controls.enableControlAction(0, 4, true);
            mp.game.controls.enableControlAction(0, 5, true);
            mp.game.controls.enableControlAction(0, 6, true);
        }
    }

    flip(isHorizontal) {
        if (!this.browser) 
            return;
        
        const type = isHorizontal ? 'h' : 'v';
        this.browser.execute(`window.vehicleLivery.flipImage('${type}')`);
    }

    worker() {
        if (!this.browser) 
            return;

        let x = 1;
        // SPEED - SHIFT
        if (mp.keys.isDown(16))
            x = 5;

        // SCALE - CTRL
        if (mp.keys.isDown(17))
        {
            x = x / 100;
            if (mp.keys.isDown(87)) {
                this.browser.execute(`window.vehicleLivery.scale(0, ${+x})`);
            }
            else if (mp.keys.isDown(83)) {
                this.browser.execute(`window.vehicleLivery.scale(0, ${-x})`);
            }
            else if (mp.keys.isDown(65)) {
                this.browser.execute(`window.vehicleLivery.scale(${-x}, 0)`);
            }
            else if (mp.keys.isDown(68)) {
                this.browser.execute(`window.vehicleLivery.scale(${+x}, 0)`);
            }

            return;
        }

        // ROTATE - Q
        if (mp.keys.isDown(81))
            return this.browser.execute(`window.vehicleLivery.rotate(${-x})`);

        // ROTATE - E
        if (mp.keys.isDown(69)) 
            return this.browser.execute(`window.vehicleLivery.rotate(${+x})`);

        // MOVE - W
        if (mp.keys.isDown(87)) {
            this.browser.execute(`window.vehicleLivery.moveImage(0, ${-x})`);
        }
        // MOVE - s
        else if (mp.keys.isDown(83)) {
            this.browser.execute(`window.vehicleLivery.moveImage(0, ${+x})`);
        }
        // MOVE - A
        else if (mp.keys.isDown(65)) {
            this.browser.execute(`window.vehicleLivery.moveImage(${-x}, 0)`);
        }
        // MOVE - D
        else if (mp.keys.isDown(68)) {
            this.browser.execute(`window.vehicleLivery.moveImage(${+x}, 0)`);
        }
    }
}