class VehicleLivery {
    canvas = null;
    cdn = "https://https://gta5aqua.eu/cdn/dropmefiles.com.ua_cloud/cloud/cloud/vehicleLivery";

    constructor() {}

    callClient(eventName, ...args) {
        try {
            RAGE.Client(`e-dev.vehicleLivery.${eventName}`, ...args);
        }
        catch { console.log(`[RAGE] trigger(${eventName}, ${args})`) }
    }

    stickers = [];
    currentLayer = 0;

    loadImage(path) {
        return new Promise((resolve, reject) => {
            const img = new Image()
            img.src = path;
            img.crossOrigin = "anonymous"; 
			
            img.onload = () => {
				resolve(img)
            }
            img.onerror = e => {
				reject(e)
            }
        });
    }

    async loadTextures(stickers) {
        if (typeof stickers == 'string')
            stickers = JSON.parse(stickers);

        for (const sticker of stickers) {
            const stickerData = await this.getStickerData(sticker);
            this.stickers.push(stickerData);
        }

        this.rewrite();
    }

    async getStickerData(sticker, isAdd = false) {
        const img = await this.loadImage(`${this.cdn}/stickers/${sticker.Path}`);
        return {
            image: img,
            id: sticker.Id,

            scaleX: isAdd ? 1.0 : sticker.ScaleX,
            scaleY: isAdd ? 1.0 : sticker.ScaleY,
            x: isAdd ? (this.canvas.width / 2) - (img.width / 2) : sticker.X,
            y: isAdd ? (this.canvas.height / 2) - (img.height / 2) : sticker.Y,
            rotate: isAdd ? 0 : sticker.Rotate,
            flipH: isAdd ? false : sticker.FlipH,
            flipV: isAdd ? true : sticker.FlipV,
        };
    }

    getStickerDataDTO(stickerData) {
        return {
            Id: stickerData.id,
            ScaleX: stickerData.scaleX,
            ScaleY: stickerData.scaleY,
            X: stickerData.x,
            Y: stickerData.y,
            Rotate: stickerData.rotate,
            FlipH: stickerData.flipH,
            FlipV: stickerData.flipV,
        }
    }

    async addImage(stickerData) {
        if (typeof stickerData === 'string')
            stickerData = JSON.parse(stickerData);

        const data = await this.getStickerData(stickerData, true);
        this.stickers.push(data);
        this.currentLayer = this.stickers.length - 1;

        this.rewrite();
        this.update();
    }

    removeCurrentLayer() {
        this.removeImage(this.currentLayer);
    }

    removeImage(index) {
        this.stickers.splice(index, 1);
        this.rewrite();
    }

    changeLayer(index, type = "up") {

    }

    selectLayer(index) {
        this.currentLayer = index;
    }

    moveImage(dx, dy) {
        const currentSticker = this.stickers[this.currentLayer];
        if (currentSticker == null)
            return;

        currentSticker.x += dx;
        currentSticker.y += dy;

        this.rewrite();
        this.update();
    }

    flipImage(type) {
        const currentSticker = this.stickers[this.currentLayer];
        if (currentSticker == null)
            return;

        switch(type) {
            case "h":
                currentSticker.flipH = !currentSticker.flipH;
                break;
            case "v":
                currentSticker.flipV = !currentSticker.flipV;
                break;
        }

        this.rewrite();
        this.update();
    }

    rotate(dec) {
        const currentSticker = this.stickers[this.currentLayer];
        if (currentSticker == null)
            return;

        currentSticker.rotate += dec;
        this.rewrite();
        this.update();
    }

    scale(x, y) {
        const currentSticker = this.stickers[this.currentLayer];
        if (currentSticker == null)
            return;

        const changeScale = (type, value) => {
            const adress = type == "width" ? "x" : "y";
            const scaleType = `scale${adress.toUpperCase()}`;

            const before = currentSticker.image[type] * currentSticker[scaleType];
            const after = currentSticker.image[type] * (currentSticker[scaleType] + value);
    
            const difference = (after - before) / 2;
            currentSticker[scaleType] += value;
            currentSticker[adress] -= difference;
        }

        changeScale("width", x);
        changeScale("height", y);

        this.rewrite();
        this.update();
    }

    rewrite() {
        const ctx = this.canvas.getContext('2d');
        ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);

        this.stickers.map(sticker => this.draw(sticker));
    }

    draw(stickerData) {
        let canvass = document.getElementsByTagName('canvas');

        const canvas = canvass[0];
        const ctx = canvas.getContext('2d');

        ctx.save();
        ctx.translate(stickerData.x + stickerData.image.width * 0.5 * stickerData.scaleX , stickerData.y + stickerData.image.height * 0.5 * stickerData.scaleY);  
        ctx.rotate(stickerData.rotate * 0.01745); 
        ctx.translate(-stickerData.x - stickerData.image.width * 0.5 * stickerData.scaleX, -stickerData.y -stickerData.image.height * 0.5 * stickerData.scaleY)

        let posX = stickerData.x;
        let posY = stickerData.y;

        if (stickerData.flipH || stickerData.flipV)
        {
            var scaleH = stickerData.flipH ? -1 : 1; // Set horizontal scale to -1 if flip horizontal
            var scaleV = stickerData.flipV ? -1 : 1; // Set verical scale to -1 if flip vertical

            ctx.scale(scaleH, scaleV);
            if (stickerData.flipH) {
                posX = (stickerData.x + (stickerData.image.width * stickerData.scaleX)) * -1;
            }

            if (stickerData.flipV) {
                posY = (stickerData.y + (stickerData.image.height * stickerData.scaleY)) * -1;
            }
        }

        ctx.drawImage(stickerData.image, posX, posY, 
            stickerData.image.width * stickerData.scaleX, 
            stickerData.image.height * stickerData.scaleY);
        ctx.restore()
    }

    update() {
        const currentSticker = this.stickers[this.currentLayer];
        if (currentSticker == null)
            return;

        this.callClient("update_sticker", this.currentSticker, JSON.stringify(this.getStickerDataDTO(currentSticker)))
    }

    onLoad() {
        const size = 1024;

        this.canvas = document.createElement("canvas");
        this.canvas.width = size;
        this.canvas.height = size;

        const ctx = this.canvas.getContext('2d');
        ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        
        const root = document.querySelector(".canvas-area");
        root.appendChild(this.canvas)
    }
}

window.vehicleLivery = new VehicleLivery();
document.body.onload = window.vehicleLivery.onLoad();