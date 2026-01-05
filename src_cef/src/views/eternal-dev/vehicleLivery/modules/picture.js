const images = import.meta.glob('../images/**/*', { eager: true });

export const getStickerPicture = (stickerPath) => {
    return `https://cdngta5aqua.b-cdn.net/vehicleLivery/stickers/${stickerPath}`;

    //https://cdngta5aqua.b-cdn.net/vehicleLivery/stickers/graffiti_002.png
    // const globData = images["../images/" + stickerPath];
    // if (!globData)
    //     return images["../images/error.svg"].default;

    // return globData.default;
};