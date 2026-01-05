import CustomEvent from "../utils/customEvents/eventsHandler";

global.reportactive = false;

CustomEvent.register('addreport', (id_, author_, quest_) => {
    mp.gui.emmit(`window.reportsStore.addReport(${id_},'${author_}','${quest_}')`);
//	if(global.adminLVL <= 1) 
 //   CustomEvent.call('notify', 0, 2, translateText("Пришел новый репорт!"), 3000);
})

CustomEvent.register('setreport', (id, name) => {
    mp.gui.emmit(`window.reportsStore.setStatus(${id}, '${name}')`);
})

CustomEvent.register('delreport', (id) => {
    mp.gui.emmit(`window.reportsStore.deleteReport(${id})`);
})

CustomEvent.register('takereport', (id) => {
    CustomEvent.callServer('takereport', id);
})

CustomEvent.register('sendreport', (id, a) => {
    CustomEvent.callServer('sendreport', id, a);
})

CustomEvent.register('funcreport', (id, a) => {
    global.binderFunctions.c_reports ();
    CustomEvent.callServer('funcreport', id, a);
})

CustomEvent.register('exitreport', () => {
    global.binderFunctions.c_reports ();
})

global.binderFunctions.c_reports = () => {
    mp.gui.emmit(`window.router.setHud();`)
    global.menuClose();
    global.reportactive = false;
    mp.gui.cursor.visible = false;
}

global.binderFunctions.o_reports = () => {// F6 key report menu
    if (!global.loggedin || global.chatActive || global.editing || global.advertsactive || new Date().getTime() - global.lastCheck < 1000) return;
    if (global.isAdmin != true) return;
    //global.lastCheck = new Date().getTime();
    if (!global.menuCheck ()) 
    {
        global.menuOpen();
        mp.gui.cursor.visible = true;
        global.reportactive = true;
        mp.gui.emmit(`window.router.setView('PlayerReports');`);
    } 
    else if(global.reportactive) global.binderFunctions.c_reports ();
};

var f10rep = new Date().getTime();

CustomEvent.register('f10report', (report) => {
	if (!global.loggedin || new Date().getTime() - f10rep < 3000) return;
    f10rep = new Date().getTime();

    CustomEvent.callServer('f10helpreport', report);
    global.closeHelpMenu();
});