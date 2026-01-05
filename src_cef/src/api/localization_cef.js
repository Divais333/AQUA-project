import { writable, derived } from 'svelte/store'
import RU from '../json/localization/RU';
import EN from '../json/localization/EN';
import GB from '../json/localization/GB';

const translations = [
    RU,
    GB,
    EN
];

export const localizationSelected = writable(0);

// @ts-ignore
window.localzation = {
    set localizationSelected(value) {
        localizationSelected.set(value);
    },
    get localizationSelected() {
        return localizationSelected;
    }
};

function formatString(template, ...args) {
    return template.replace(/{(\d+)}/g, (match, index) => {
        return typeof args[index] !== 'undefined' ? args[index] : match;
    });
}

export const Loc = derived(localizationSelected, ($localizationSelected) => {
    return (phraseData) => {
        const split = phraseData.split("^^");
        const key = split[0];

        split.shift();

        if (translations[$localizationSelected]?.[key]) {            
            return formatString(translations[$localizationSelected][key], ...split);
        } else {
            return key;
        }
    };
});