import CustomEvent from "../utils/customEvents/eventsHandler";

gm.discord = (detailedStatus) => {
    let state = "на gta5aqua.com";

    if (global.localplayer && typeof global.localplayer.remoteId !== "undefined")
        state = translateText('на gta5aqua.com под ID {0}', global.localplayer.remoteId);

    mp.discord.update(detailedStatus, state);
}

global.discordDefault = () => {
    gm.discord(translateText('Наслаждается жизнью'))
};

discordDefault ();