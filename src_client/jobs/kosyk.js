 import CustomEvent from "../utils/customEvents/eventsHandler";

// const browserUrl = "package://kosyak/index.html"; // Replace it with your path
// let browser = null;

// // This is for personal tests, if you don't need this one, just delete it


// // Trigger this event when you need to display the lockpicking interface
// CustomEvent.register("Client:Kosyk:Open", () => {
//   if (browser) {
//     browser.destroy();
//     browser = null;
// //    CustomEvent.callServer("Starthackingcar");
// //
//   }

//   browser = mp.browsers.new(browserUrl);
//   setTimeout(() => { // The mp.gui.cursor.show method does not want to work without delay
//     mp.gui.cursor.show(true, true);
//   }, 500)
// })

// // Trigger this event yourself if you need to forcibly close the lock breaking
// CustomEvent.register("Client:Kosyk:Canceled", () => {
//   if (browser) {
//     browser.destroy();
//     browser = null;
//     setTimeout(() => { // The mp.gui.cursor.show method does not want to work without delay
//       mp.gui.cursor.show(false, false);
//     }, 500)
//   }

//   mp.gui.chat.push("Lockbreak script canceled"); // Replace it with your code
//   //CustomEvent.callServer("Lockpickbroken");
//   CustomEvent.callServer("Lockpixexit"); // вышел из мини игры
// })

// // Use it to issue a new lock pick if the old one is broken 
// /*
// CustomEvent.register("Client:LockBreak:CreateLockpick", () => {
//   mp.gui.chat.push("Lockpick created");
//   if (browser) {
//     browser.execute("createLockpick()");
//   }
// })*/

// CustomEvent.register("Client:Kosyk:KeyholeLockOpened", () => {
//   mp.gui.chat.push("Lock opened"); // Replace it with your code
// //  CustomEvent.callServer("Lockpixexit");
// // На стороне клиента
// CustomEvent.callServer('LockpickOpen'); // Прошел мини игру
// })

// CustomEvent.register("Client:Kosyk:LockpickBroken", () => {
//   mp.gui.chat.push("Lockpick broken"); 
//   CustomEvent.callServer("Lockpickbroken"); // сломалась отмычка
// })
