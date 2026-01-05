import CustomEvent from "../utils/customEvents/eventsHandler";
var jobselectorOpened = false;

CustomEvent.register("showJobMenu", (lvlJson) => {
    try
    {
        if(!global.menuCheck() || jobselectorOpened == true)
        {
            global.menuOpen();
            mp.gui.cursor.visible = true;
            jobselectorOpened = true;
            gm.discord(translateText("Выбирает работу по душе"));

            mp.gui.emmit(
                `window.router.setView("PlayerJobSelector", '${lvlJson}')`
            );
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/jobselector", "showJobMenu", `${e}`);
    }
});

CustomEvent.register("closeJobMenu", () => 
{
    global.menuClose();
    mp.gui.cursor.visible = false;
    jobselectorOpened = false;
    mp.gui.emmit(`window.router.setHud()`);
});

CustomEvent.register("closeInput", () => 
{
    global.menuClose();
    mp.gui.cursor.visible = false;
    mp.gui.emmit(`window.router.setHud()`);
});

global.binderFunctions.jobselectorOpened = () => {
    if(jobselectorOpened)
    {
        mp.gui.emmit(`window.router.setHud()`);
        jobselectorOpened = false;
        global.menuClose();
    }
};

CustomEvent.register("selectJob", (jobid) => {
    try
    {
        if (new Date().getTime() - global.lastCheck < 1000) return;
        global.lastCheck = new Date().getTime();
        CustomEvent.callServer("jobjoin", jobid);
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "player/jobselector", "selectJob", `${e}`);
    }
});