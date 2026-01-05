import { writable } from "svelte/store";

export const improvements = writable({});

// @ts-ignore
window.improvements = {
    set(type, time) {
        improvements.update(improvementsData => {
            if (time < 0)
                delete improvementsData[type];
            else
                improvementsData[type] = time;
            
            return improvementsData;
        });
    }
}