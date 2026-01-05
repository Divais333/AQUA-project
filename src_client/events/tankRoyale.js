import CustomEvent from "../utils/customEvents/eventsHandler";

let tanksJoinLobbyIndex = -1;

CustomEvent.register('tanks_createLobby_client', (lobby_name, lobby_price, lobby_password, lobby_map) => {
    CustomEvent.callServer('tanks_createLobby_server', lobby_name, lobby_price, lobby_password, lobby_map);
});

CustomEvent.register('tanks_joinLobby_client', (lobby_index) => {
    CustomEvent.callServer('tanks_joinLobby_server', lobby_index, 0);
});

CustomEvent.register('tanks_joinPrivateLobby_client', (state, value) => {
    try
    {
        if (state == 1) {
            tanksJoinLobbyIndex = value;
    
            global.menuClose();
            mp.gui.emmit(`window.router.setHud();`);
            global.lobbyMenuActive = false;
            
            global.input.set(translateText("Пароль для входа в лобби"), translateText("Введите пароль"), 4, "tanks_join_private_lobby");
        }
        else if (state == 2) {
            CustomEvent.callServer('tanks_joinLobby_server', tanksJoinLobbyIndex, value);
        }
    }
    catch (e) 
    {
        CustomEvent.callServer("client_trycatch", "events/tanksRoyale", "tanks_joinPrivateLobby_client", `${e}`);
    }
});