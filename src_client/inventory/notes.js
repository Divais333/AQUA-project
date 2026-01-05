import CustomEvent from "../utils/customEvents/eventsHandler";

let NotesVisible = false;
global.OpenNotes = (text) => {
    if (global.menuCheck()) return;
    else if (NotesVisible) return;
    if (!text) mp.gui.emmit(`window.router.setView("EventsValentine");`);
    else mp.gui.emmit(`window.router.setView("EventsValentine", '${text}');`);
    NotesVisible = true;
    global.menuOpen();
}

CustomEvent.register("client.note.close", () => {
    try
    {
        if (!NotesVisible) return;
        mp.gui.emmit(`window.router.setHud();`);
        NotesVisible = false;
        global.menuClose();
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "inventory/notes", "client.note.close", `${e}`);
    }
});

CustomEvent.register("client.note.create", (type, ItemId, nameValue, textValue) => {
    try
    {
        if (!NotesVisible) return;
        CustomEvent.call('client.note.close');
        CustomEvent.callServer('server.note.create', type, ItemId, nameValue, textValue);
        gm.discord(translateText("Пишет записку"));
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "inventory/notes", "client.note.create", `${e}`);
    }
});

CustomEvent.register("client.note.open", (json) => {
    global.OpenNotes (json);
    gm.discord(translateText("Читает записку"));
});