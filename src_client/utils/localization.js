import EN from './json/EN'
import GB from './json/GB'
import RU from './json/RU'

global.SelectLanguage = 0;

const translations = [
    RU,
    GB,
    EN
];


// setInterval(() => {
//     if (!global.loggedin) 
//         return;
    
//     mp.blips.forEach(blip => {
//         mp.console.logInfo(JSON.stringify("1: "+blip.name));
//         if (blip.name.includes("::")){
//             blip.name = global.Loc(blip.name);
//             mp.console.logInfo(JSON.stringify("2: "+blip.name));
//         }
            
            
//     });
    
// }, 100);

function formatString(template, ...args) {
    return template.replace(/{(\d+)}/g, (match, index) => {
        return typeof args[index] !== 'undefined' ? args[index] : match;
    });
}

global.Loc = function (phraseData) {
    const split = phraseData.split("^^");
    const key = split[0];

    split.shift();

    if (translations[global.SelectLanguage]?.[key]) {
        return formatString(translations[global.SelectLanguage][key], ...split);
    } else {
        return key;
    }
}