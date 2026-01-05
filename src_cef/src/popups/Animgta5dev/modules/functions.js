import { executeClient } from "@api/rage";
import { favouriteAnimations } from "@store/animationsMenu";

export const playAnimation = (key) => {
    executeClient("e-dev.animations.play_animation", key);
}

// export const stopAnimation = () => {
//     executeClient("e-dev.animations.stop_animation");
// }

export const setFavourite = (key) => {
    executeClient("e-dev.animations.set_favourite", key);
}

export const buyAnimation = (key) => {
    executeClient("e-dev.animations.buy_animation", key);
}