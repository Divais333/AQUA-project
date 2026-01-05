import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.ipad.",
    rpcName = "rpc.ipad.",
    serverName = "server.ipad.";
    
ipadData.weatherList = [];

CustomEvent.register(clientName + "initWeather", (json) => {
    ipadData.weatherList = [];

    json = JSON.parse(json);

    let weatherList = [];

    json.forEach((item) => {
        weatherList.push({
            weatherId: item[0],
            hour: item[1],
            minute: item[2],
            temp: item[3]
        });
    });

    ipadData.weatherList = weatherList;

    mp.gui.emmit(`window.hudStore.weatherId (${weatherList[0].weatherId})`);
    mp.gui.emmit(`window.hudStore.weatherTemp (${weatherList[0].temp})`);
});

rpc.register(rpcName + "getWeather", () => {
    return JSON.stringify(ipadData.weatherList.slice(0, 6));
});

rpc.register(rpcName + "getCurrentWeather", () => {
    return JSON.stringify(ipadData.weatherList [0]);
});

CustomEvent.register(clientName + "addWeather", (weatherId, hour, minute, temp) => {
    ipadData.weatherList.splice(0, 1);

    ipadData.weatherList.push({
        weatherId: weatherId,
        hour: hour,
        minute: minute,
        temp: temp
    });
});

CustomEvent.register(clientName + "updWeather", (weatherId, temp) => {
    ipadData.weatherList [0].weatherId = weatherId;
    ipadData.weatherList [0].temp = temp;

    mp.gui.emmit(`window.hudStore.weatherId (${weatherId})`);
    mp.gui.emmit(`window.hudStore.weatherTemp (${temp})`);
});