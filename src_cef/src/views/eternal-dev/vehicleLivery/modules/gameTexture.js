import { executeClient } from "@api/rage";

class VehicleLivery {
    constructor() {}

    cdn = "https://cdngta5aqua.b-cdn.net/vehicleLivery";

    loadImage(path) {
        return new Promise((resolve, reject) => {
            const img = new Image()
            img.src = path;
            img.crossOrigin = "anonymous"; 
    
            img.onload = () => {
                return resolve(img)
            }
            img.onerror = e => {
                return reject(e)
            }
        })
    }

    async createCanvas(stickers) {
        const size = 1024;

        var canvas = document.createElement("canvas");
        canvas.width = size;
        canvas.height = size;

        const ctx = canvas.getContext('2d');
        ctx.clearRect(0, 0, canvas.width, canvas.height);

        const getStickerData = async(sticker) => {
            const img = await this.loadImage(`${this.cdn}/stickers/${sticker.Path}`);

            return {
                image: img,
                id: sticker.Id,
    
                scaleX: sticker.ScaleX,
                scaleY: sticker.ScaleY,
                x: sticker.X,
                y: sticker.Y,
                rotate: sticker.Rotate,
                flipH: sticker.FlipH,
                flipV: sticker.FlipV,
            };
        }

        const drawSticker = (stickerData) => {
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
        };

        for (const sticker of stickers) {
            const stickerData = await getStickerData(sticker);
            drawSticker(stickerData);
        }

        return canvas;
    }

    async createTexture(stickers, name) {
        if (typeof stickers == "string")
            stickers = JSON.parse(stickers);

        const canvas = await this.createCanvas(stickers);
        const ctx = canvas.getContext("2d");

        const imageData = ctx.getImageData(0, 0, canvas.width, canvas.height);
        fetch("http://game-textures/put", {
            method: "POST",
            body: imageData.data,
            headers: {
                "texture-dict": "e-dev_livery",
                "texture-name": name.toLowerCase(),
                "texture-width": canvas.width,
                "texture-height": canvas.height
            }
        });

        // document.querySelector("body").appendChild(canvas)
    }

    removeTexture(name) {
        fetch("http://game-textures/put", {
            method: "POST",
            body: "[]",
            headers: {
                "texture-dict": "e-dev_livery",
                "texture-name": name.toLowerCase(),
            }
        });
    }
}

window.vehicleLivery = new VehicleLivery();