import CustomEvent from "../../utils/customEvents/eventsHandler";

CustomEvent.register({
    "merumond.music.play": () => mp.gui.emitBrowser(`playMusic()`),
    "merumond.music.stop": () => mp.gui.emitBrowser(`stopMusic()`)
});