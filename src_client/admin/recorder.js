import CustomEvent from "../utils/customEvents/eventsHandler";

// Track recording state
let isRecording = false;

// Event handler for starting recording
CustomEvent.register('startRecording', () => {
    try {
        if (isRecording) {
            CustomEvent.call('notify', 2, 9, "Запись уже идет!", 3000);
            return;
        }
        
        // Start Rockstar Editor recording
        mp.game.recorder.start(1);
        isRecording = true;
        
        CustomEvent.call('notify', 1, 9, "Запись Rockstar Editor запущена", 3000);
    } catch (e) {
        CustomEvent.callServer("client_trycatch", "admin/recorder", "startRecording", `${e}`);
    }
});

// Event handler for stopping recording
CustomEvent.register('stopRecording', () => {
    try {
        if (!isRecording) {
            CustomEvent.call('notify', 2, 9, "Запись не активна!", 3000);
            return;
        }
        
        // Stop Rockstar Editor recording
        mp.game.recorder.stop();
        isRecording = false;
        
        CustomEvent.call('notify', 1, 9, "Запись Rockstar Editor остановлена", 3000);
    } catch (e) {
        CustomEvent.callServer("client_trycatch", "admin/recorder", "stopRecording", `${e}`);
    }
});

// Optional: Handle recording state on player spawn/disconnect
CustomEvent.register('playerSpawn', () => {
    try {
        // Reset recording state when player spawns
        isRecording = false;
    } catch (e) {
        CustomEvent.callServer("client_trycatch", "admin/recorder", "playerSpawn", `${e}`);
    }
});