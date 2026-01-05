import CustomEvent from "../utils/customEvents/eventsHandler";

CustomEvent.register('client.rewardslist.day.load', () => {
    CustomEvent.callServer("server.rl.day.load");
});

CustomEvent.register('client.rewardslist.day.init', (json) => {

    json = JSON.parse(json);

    let awards = [];

    json.forEach((item) => {
        awards.push({
            day: item[0],
            //title: item[1],
            desc: item[1],
            type: item[2],
            itemId: item[3],
            data: item[4],
            image: item[5],
            status: item[6],
            time: item[7],
        })
    })

    mp.gui.emmit(`window.listernEvent ('rewardList.day.init', '${JSON.stringify(awards)}');`);
});

CustomEvent.register('client.rewardslist.day.take', (slotId) => {
    if (!global.antiFlood("rl_day", 250))
        return true;

    CustomEvent.callServer("server.rl.day.take", slotId);
});

//Донат

CustomEvent.register('client.rewardslist.donate.load', () => {
    CustomEvent.callServer("server.rl.donate.load");
});

CustomEvent.register('client.rewardslist.donate.init', (json) => {

    json = JSON.parse(json);

    let awards = [];

    json.forEach((item) => {
        awards.push({
            index: item[0],
            //title: item[1],
            desc: item[1],
            type: item[2],
            itemId: item[3],
            data: item[4],
            image: item[5],
            status: item[6],
            donate: item[7],
            maxDonate: item[8],
        })
    })

    mp.gui.emmit(`window.listernEvent ('rewardList.donate.init', '${JSON.stringify(awards)}');`);
});

CustomEvent.register('client.rewardslist.donate.take', (slotId) => {
    if (!global.antiFlood("rl_donate", 250))
        return true;

    CustomEvent.callServer("server.rl.donate.take", slotId);
});