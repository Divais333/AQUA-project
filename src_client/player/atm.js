import CustomEvent from "../utils/customEvents/eventsHandler";

// ATM //
var atmIndex = 0;
var atmTcheck = 0;
let ATMTemp = "";

CustomEvent.register('openatm', () => {
    if (global.menuCheck()) return;
    global.menuOpen();
	gm.discord(translateText("Взаимодействует с банкоматом"));
});

CustomEvent.register('closeatm', () => {
    global.menuClose();
    mp.gui.emmit(
        `window.router.setHud();`
    );
});

CustomEvent.register('setatm', (num, name, bal, sub) => {
    mp.gui.emmit(
        `window.router.setView("PlayerAtm", {number: '${num}', holder: '${name}'})`
    );
});

CustomEvent.register('atmCB', (type, data) => {
    CustomEvent.callServer('atmCB', type, data);
});

var LTPressed = 0;
CustomEvent.register('atmVal', (data) => {
	try
	{
		if (new Date().getTime() - atmTcheck < 1000) {
			LTPressed++;
			if(LTPressed >= 10) {
				LTPressed = 0;
				CustomEvent.callServer('atmDP');
			}
		} 
		else if(data === 0) {
			LTPressed = 0;
			CustomEvent.call('notify', 1, 9, translateText("Введите корректное значение."), 3000);
		}
		else {
			LTPressed = 0;
			CustomEvent.callServer('atmVal', data);
			atmTcheck = new Date().getTime();
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/atm", "atmVal", `${e}`);
	}
});

CustomEvent.register('atmOpen', (data) => {
    mp.gui.emmit(`window.atm.open(${data})`);
});

CustomEvent.register('atmOpenBiz', (data1, data2) => {
    mp.gui.emmit(`window.atm.open([3, ${data1}, ${data2}])`);
});

CustomEvent.register('atm', (index, data) => 
{
	try
	{
		if (index == 4) {
			ATMTemp = data;
			//mp.gui.emmit('window.atm.change(44)');
		}
		else if (index == 44) {
			CustomEvent.callServer('atm', 4, data, ATMTemp);
			mp.gui.emmit('window.atm.reset()');
			return;
		}
		else if (index == 33) {
			CustomEvent.callServer('atm', 3, data, ATMTemp);
		}
		else {
			CustomEvent.callServer('atm', index, data);
			mp.gui.emmit('window.atm.reset()');
		}
	}
	catch (e) 
	{
		CustomEvent.callServer("client_trycatch", "player/atm", "atm", `${e}`);
	}
});