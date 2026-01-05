import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register('mavrshop', (json) => {
	let data = JSON.parse(json);
    global.openSM(2, JSON.stringify(data));
});

CustomEvent.register('gangmis', () => {
    let data = [
        translateText("Угон автотранспорта"),
        translateText("Перевозка автотранспорта"),
    ];
    global.openSM(8, JSON.stringify(data));
});

CustomEvent.register('mafiamis', () => {
    let data = [
        translateText("Перевозка оружия"),
        translateText("Перевозка денег"),
        translateText("Перевозка трупов"),
    ];
    global.openSM(9, JSON.stringify(data));
});

CustomEvent.register('bikermis', () => {
    let data = [
        translateText("Перевозка оружия"),
        translateText("Перевозка денег"),
        translateText("Перевозка трупов"),
    ];
    global.openSM(10, JSON.stringify(data));
});

CustomEvent.register('shop', (json) => {
    let data = JSON.parse(json);
    global.openSM(1, JSON.stringify(data));
})
