import CustomEvent from "../utils/customEvents/eventsHandler";

// This is for personal tests, if you don't need this one, just delete it

// Trigger this event when you need to display the lockpicking interface
CustomEvent.register("Client:LockBreak:Open", () => {
  mp.gui.emitBrowser(`startMinigame_Lockpick()`);
  global.menuOpen();
})

// Trigger this event yourself if you need to forcibly close the lock breaking
CustomEvent.register("Client:LockBreak:Canceled", () => {
 // closeMinigame();
//  mp.gui.chat.push("Lockbreak script canceled"); // Replace it with your code
  //CustomEvent.callServer("Lockpickbroken");
//  CustomEvent.callServer("Lockpixexit"); // вышел из мини игры
})

// Use it to issue a new lock pick if the old one is broken
CustomEvent.register("Client:LockBreak:CreateLockpick", () => {
    mp.gui.emitBrowser("createLockpick()");
})

CustomEvent.register("Client:LockBreak:KeyholeLockOpened", () => {
//  mp.gui.chat.push("Lock opened"); // Replace it with your code
//  CustomEvent.callServer("Lockpixexit");
// На стороне клиента
CustomEvent.callServer('LockpickOpen'); // Прошел мини игру
// closeMinigame();
})

CustomEvent.register("Client:LockBreak:LockpickBroken", () => {
//  mp.gui.chat.push("Lockpick broken"); 
  CustomEvent.callServer("Lockpickbroken"); // сломалась отмычка

  closeMinigame();
})



function closeMinigame() {
  global.menuClose();
  mp.gui.emitBrowser("closeMinigame_Lockpick()");
}

CustomEvent.register('playerReady', () => {
  mp.game.vehicle.setExperimentalAttachmentSyncEnabled(true);
});