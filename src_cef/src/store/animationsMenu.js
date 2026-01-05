import { writable } from 'svelte/store';

window.animationMenuStore = {};

export const favouriteAnimations = writable(["animations.list.handsUp", "animations.list.handsUp1"]);
window.animationMenuStore.setFavourites = (favourites) => favouriteAnimations.set(favourites);

export const purchasedAnimations = writable([]);
window.animationMenuStore.setPurchasedAnimations = (list) => purchasedAnimations.set(list);