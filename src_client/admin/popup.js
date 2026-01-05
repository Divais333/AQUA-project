import CustomEvent from "../utils/customEvents/eventsHandler";

let popupBrowser = null;
let popupActive = false;

// Register event to show full screen popup
CustomEvent.register("showFullScreenPopup", (message) => {
    if (popupActive) {
        // Close existing popup first
        closePopup();
    }

    // Create HTML content for the popup
    const popupHtml = `
    <!DOCTYPE html>
    <html>
    <head>
        <meta charset="utf-8">
        <style>
            * {
                margin: 0;
                padding: 0;
                box-sizing: border-box;
            }
            
            body {
                width: 100vw;
                height: 100vh;
                background-color: rgba(255, 193, 7, 0.4); /* Yellow background with 40% opacity */
                display: flex;
                justify-content: center;
                align-items: center;
                font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                overflow: hidden;
            }
            
            .popup-container {
                background-color: rgba(255, 255, 255, 0.95);
                border-radius: 15px;
                padding: 40px;
                max-width: 80%;
                max-height: 70%;
                box-shadow: 0 10px 30px rgba(0, 0, 0, 0.3);
                text-align: center;
                border: 3px solid #ffc107;
                animation: popupAnimation 0.5s ease-out;
            }
            
            @keyframes popupAnimation {
                from {
                    transform: scale(0.7);
                    opacity: 0;
                }
                to {
                    transform: scale(1);
                    opacity: 1;
                }
            }
            
            .popup-message {
                font-size: 28px;
                color: #333;
                font-weight: bold;
                margin-bottom: 30px;
                word-wrap: break-word;
                line-height: 1.4;
            }
            
            .popup-close {
                background-color: #dc3545;
                color: white;
                border: none;
                padding: 12px 30px;
                font-size: 18px;
                border-radius: 8px;
                cursor: pointer;
                font-weight: bold;
                transition: background-color 0.3s;
            }
            
            .popup-close:hover {
                background-color: #c82333;
            }
            
            .popup-info {
                font-size: 14px;
                color: #666;
                margin-top: 20px;
                font-style: italic;
            }
        </style>
    </head>
    <body>
        <div class="popup-container">
            <div class="popup-message">${message.replace(/\n/g, '<br>')}</div>
            <button class="popup-close" onclick="closePopup()">Закрыть</button>
            <div class="popup-info">Сообщение от администрации</div>
        </div>
        
        <script>
            function closePopup() {
                mp.trigger('closePopup');
            }
            
            // Disable all keyboard shortcuts - only button can close popup
            document.addEventListener('keydown', function(event) {
                event.preventDefault();
                event.stopPropagation();
                return false;
            });
        </script>
    </body>
    </html>`;

    // Create browser with the popup HTML
    const dataUri = 'data:text/html;charset=utf-8,' + encodeURIComponent(popupHtml);
    popupBrowser = mp.browsers.new(dataUri);
    
    if (popupBrowser) {
        popupActive = true;
        mp.gui.cursor.show(true, true);
        mp.game.ui.displayRadar(false);
        
        // Disable controls while popup is active
        mp.game.controls.disableAllControlActions(0);
    }
});

// Register event to close popup
CustomEvent.register("closePopup", () => {
    closePopup();
});

function closePopup() {
    if (popupBrowser && popupActive) {
        popupBrowser.destroy();
        popupBrowser = null;
        popupActive = false;
        
        mp.gui.cursor.show(false, false);
        mp.game.ui.displayRadar(true);
        
        // Re-enable controls
        mp.game.controls.enableAllControlActions(0);
    }
}

// Handle browser events
mp.events.add('closePopup', () => {
    closePopup();
});