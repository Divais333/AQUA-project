import CustomEvent from "../utils/customEvents/eventsHandler";

const
    clientName = "client.frac.main.",
    rpcName = "rpc.frac.main.",
    serverName = "server.frac.main.";

CustomEvent.register(clientName + "mainLoad", () => {
    logs = [];
    CustomEvent.callServer(serverName + "mainLoad");
});

let leaderData = {};
let membersOnlineStats = {};
let stats = {};
let info = {};
let board = {};

CustomEvent.register(clientName + "mainInit", (_leaderData, _membersOnlineStats, _stats, _info, _board, _ranksName, _defaultAccess, _departmentsTag) => {
    table.setRanksName(_ranksName);
    table.setDefaultAccess(_defaultAccess);
    table.setDepartmentsTag(_departmentsTag);
    //
    leaderData = JSON.parse(_leaderData);
    membersOnlineStats = table.getOnline(_membersOnlineStats);
    stats = table.getStats(_stats);
    info = table.getInfo(_info);
    board = JSON.parse(_board);
    global.tableInFocus = false;

    mp.gui.emmit(`window.listernEvent ('table.online', '${JSON.stringify(membersOnlineStats)}');`);
    mp.gui.emmit(`window.listernEvent ('table.tableInfo', '${JSON.stringify(info)}');`);
    mp.gui.emmit(`window.listernEvent ('table.mainInit');`);
});

CustomEvent.register(clientName + "inputFocus", (toggled) => {
    global.tableInFocus = toggled;
    global.menuOpen(!inFocus);
});

rpc.register(rpcName + "getLeader", () => {
    return JSON.stringify(table.getMember(leaderData));
});


rpc.register(rpcName + "getSettings", () => {
    return JSON.stringify(info);
});

rpc.register(rpcName + "getStats", () => {
    return JSON.stringify(stats);
});

rpc.register(rpcName + "getStock", () => {
    return JSON.stringify({
        isAccessStock: info.isAccessStock,
        isStock: info.isStock,
        isGunAccessStock: info.isGunAccessStock,
        isGunStock: info.isGunStock,
    });
});

rpc.register(rpcName + "isOrgUpgrate", () => {
    return info.orgUpgrate;
});

//Table

rpc.register(rpcName + "getBoard", () => {
    return JSON.stringify(table.getBoard(board));
});

CustomEvent.register(clientName + "getBoard", (index) => {
    CustomEvent.callServer(serverName + "getBoard", index);
});

CustomEvent.register(clientName + "setBoard", (_board) => {
    board = JSON.parse(_board);

    mp.gui.emmit(`window.listernEvent ('table.board');`);
});

CustomEvent.register(clientName + "addBoard", (title, text) => {
    if (!global.antiFlood("table_addBoard", 1000))
        return;

    CustomEvent.callServer(serverName + "addBoard", title, text);
});

CustomEvent.register(clientName + "updateBoard", (id, title, text) => {
    if (!global.antiFlood("table_updateBoard", 1000))
        return;

    CustomEvent.callServer(serverName + "updateBoard", id, title, text);
});

CustomEvent.register(clientName + "deleteBoard", (id) => {
    if (!global.antiFlood("table_deleteBoard", 1000))
        return;

    CustomEvent.callServer(serverName + "deleteBoard", id);
});


//Upgrate

CustomEvent.register(clientName + "getUpgrate", () => {
    CustomEvent.callServer(serverName + "getUpgrate");
});

CustomEvent.register(clientName + "setUpgrate", (_upgrate) => {
    mp.gui.emmit(`window.listernEvent ('table.upgrate', '${_upgrate}');`);
});

CustomEvent.register(clientName + "buyUpgrate", (type) => {
    if (!global.antiFlood("table.buyUpgrate", 1000))
        return;

    CustomEvent.callServer(serverName + "buyUpgrate", type);
});

//updateStock

CustomEvent.register(clientName + "updateStock", () => {
    if (!global.antiFlood("table.updateStock", 1000))
        return;

    CustomEvent.callServer(serverName + "updateStock");
});


CustomEvent.register(clientName + "updateGunStock", () => {
    if (!global.antiFlood("table.updateGunStock", 1000))
        return;

    CustomEvent.callServer(serverName + "updateGunStock");
});

CustomEvent.register(clientName + "isStock", (value) => {
    info.isStock = value;
    mp.gui.emmit(`window.listernEvent ('table.isStock');`);
});

CustomEvent.register(clientName + "isGunStock", (value) => {
    info.isGunStock = value;
    mp.gui.emmit(`window.listernEvent ('table.isStock');`);
});


// Logs

const logsMax = 20;
let logs = [];

CustomEvent.register(clientName + "logs", (_logs) => {

    _logs = table.getLogs(_logs);

    logs = [
        ...logs,
        ..._logs
    ]

    mp.gui.emmit(`window.listernEvent ('table.logs');`);
});

CustomEvent.register(clientName + "getLog", (uuid, isStock, text, pageId) => {
    if (!global.antiFlood("table.getLog", 250))
        return;

    if (pageId == -1)
        pageId = Math.floor (logs.length / logsMax);

    if (!pageId)
        logs = [];

    CustomEvent.callServer(serverName + "getLog", uuid, isStock, text, pageId);
});

rpc.register(rpcName + "isLog", () => {
    return info.isLog;
});

rpc.register(rpcName + "getLogs", () => {
    return JSON.stringify(logs);
});

//Members

CustomEvent.register(clientName + "membersLoad", () => {
    CustomEvent.callServer(serverName + "membersLoad");
});

CustomEvent.register(clientName + "members", (_member, _members) => {
    _member = table.getMember(_member);
    _members = table.getMembers(_members);

    mp.gui.emmit(`window.listernEvent ('table.members', \`${JSON.stringify(_member)}\`, \`${JSON.stringify(_members)}\`, \`${JSON.stringify(membersOnlineStats)}\`);`);
});

CustomEvent.register(clientName + "updateMember", (_member) => {
    _member = table.getMember(_member);

    mp.gui.emmit(`window.listernEvent ('table.updateMember', \`${JSON.stringify(_member)}\`);`);
});



CustomEvent.register(clientName + "invitePlayer", (name) => {
    if (!global.antiFlood("table.invitePlayer", 250))
        return;
    CustomEvent.callServer(serverName + "invitePlayer", name);
});

CustomEvent.register(clientName + "deletePlayer", (uuid) => {
    if (!global.antiFlood("table.deletePlayer", 250))
        return;
    CustomEvent.callServer(serverName + "deletePlayer", uuid);
});

CustomEvent.register(clientName + "addPlayerScore", (uuid, value) => {
    if (!global.antiFlood("table.addPlayerScore", 250))
        return;
    CustomEvent.callServer(serverName + "addPlayerScore", uuid, value);
});

CustomEvent.register(clientName + "reprimand", (uuid, name, text) => {
    if (!global.antiFlood("table.addPlayerScore", 250))
        return;

    CustomEvent.callServer(serverName + "reprimand", uuid, name, text);
});

CustomEvent.register(clientName + "updateMemberRankAccess", (uuid, json) => {
    CustomEvent.callServer(serverName + "updateMemberRankAccess", uuid, json);
});

CustomEvent.register(clientName + "updatePlayerRank", (uuid, rank) => {
    if (!global.antiFlood("table.updatePlayerRank", 250))
        return;
    CustomEvent.callServer(serverName + "updatePlayerRank", uuid, rank);
});

CustomEvent.register(clientName + "defaultRanks", () => {
    if (!global.antiFlood("table.defaultRanks", 250))
        return;
    CustomEvent.callServer(serverName + "defaultRanks");
});


//updateMemberRankAccess








//
CustomEvent.register(clientName + "rankAccessLoad", (id) => {
    CustomEvent.callServer(serverName + "rankAccessLoad", id);
});

CustomEvent.register(clientName + "rankAccessInit", (_access, _lock) => {
    const access = table.getAccess(_access, _lock);
    mp.gui.emmit(`window.listernEvent ('table.rankAccess', \`${JSON.stringify(access)}\`);`);
});

rpc.register(rpcName + "getRanks", () => {
    return JSON.stringify(table.ranksName);
});

CustomEvent.register(clientName + "setRanks", (_ranksName) => {
    table.setRanksName(_ranksName);
    mp.gui.emmit(`window.listernEvent ('table.ranks');`);
});


CustomEvent.register(clientName + "updateRanksId", (json) => {
    CustomEvent.callServer(serverName + "updateRanksId",  json);
});

CustomEvent.register(clientName + "updateRankAccess", (id, json) => {
    CustomEvent.callServer(serverName + "updateRankAccess", id, json);
});

CustomEvent.register(clientName + "createRank", (name, score) => {
    CustomEvent.callServer(serverName + "createRank", name, score);
});
CustomEvent.register(clientName + "removeRank", (id) => {
    CustomEvent.callServer(serverName + "removeRank", id);
});

CustomEvent.register(clientName + "updateRankName", (id, name) => {
    CustomEvent.callServer(serverName + "updateRankName", id, name);
});

CustomEvent.register(clientName + "updateRankScore", (id, score) => {
    CustomEvent.callServer(serverName + "updateRankScore", id, score);
});

//depart

CustomEvent.register(clientName + "departmentsLoad", () => {
    CustomEvent.callServer(serverName + "departmentsLoad");
});

CustomEvent.register(clientName + "departmentsInit", (_departments) => {
    _departments = table.getDepartments(_departments);

    mp.gui.emmit(`window.listernEvent ('table.departments', \`${JSON.stringify(_departments)}\`);`);
});

CustomEvent.register(clientName + "createDepartment", (name, tag) => {
    if (!global.antiFlood("table.createDepartment", 1000))
        return;

    CustomEvent.callServer(serverName + "createDepartment", name, tag);
});

CustomEvent.register(clientName + "removeDepartment", (id) => {
    if (!global.antiFlood("table.removeDepartment", 1000))
        return;

    CustomEvent.callServer(serverName + "removeDepartment", id);
});


rpc.register(rpcName + "getDepartments", () => {
    return JSON.stringify(Object.values(table.departmentsTag));
});

CustomEvent.register(clientName + "departmentLoad", (id) => {
    CustomEvent.callServer(serverName + "departmentLoad", id);
});

const departmentRankId = {
    chief: 3,
    zam1: 2,
    zam2: 1,
}

CustomEvent.register(clientName + "departmentInit", (_department, _members, _membersOnlineStats) => {
    _members = table.getMembers(_members);
    _department = JSON.parse(_department);

    let
        chief = "Нет",
        zam1 = "Нет",
        zam2 = "Нет";

    _members.forEach((member) => {
        if (member.departmentRank === departmentRankId.chief)
            chief = member.name;
        if (member.departmentRank === departmentRankId.zam1)
            zam1 = member.name;
        if (member.departmentRank === departmentRankId.zam2)
            zam2 = member.name;
    })

    let department = {
        id: _department[0],
        name: _department[1],
        tag: _department[2],
        date: _department[3],
        playerCount: _department[4],
        ranks: table.getDepartmentRanks(_department[5]),
        isSettings: _department[6],
        myRank: _department[7],
        chief: chief,
        zam1: zam1,
        zam2: zam2,
    };

    _membersOnlineStats = table.getOnline(_membersOnlineStats);

    mp.gui.emmit(`window.listernEvent ('table.department', \`${JSON.stringify(department)}\`, \`${JSON.stringify(_members)}\`, \`${JSON.stringify(_membersOnlineStats)}\`);`);
});

CustomEvent.register(clientName + "departmentRankLoad", (departmentId) => {
    CustomEvent.callServer(serverName + "departmentRankLoad", departmentId);
});

CustomEvent.register(clientName + "departmentRankInit", (_ranks) => {
    _ranks = table.getDepartmentRanks(_ranks);

    mp.gui.emmit(`window.listernEvent ('table.departmentRankInit', \`${JSON.stringify(_ranks)}\`);`);
});

CustomEvent.register(clientName + "departmentRankAccessLoad", (departmentId, rank) => {
    CustomEvent.callServer(serverName + "departmentRankAccessLoad", departmentId, rank);
});



CustomEvent.register(clientName + "setLeadersDepartment", (departmentId, json) => {
    if (!global.antiFlood("table.setLeadersDepartment", 1000))
        return;

    CustomEvent.callServer(serverName + "setLeadersDepartment", departmentId, json);
});


CustomEvent.register(clientName + "invitePlayerDepartment", (departmentId, uuid) => {
    if (!global.antiFlood("table.invitePlayerDepartment", 1000))
        return;

    CustomEvent.callServer(serverName + "invitePlayerDepartment", departmentId, uuid);
});

CustomEvent.register(clientName + "deletePlayerDepartment", (departmentId, uuid) => {
    if (!global.antiFlood("table.deletePlayerDepartment", 1000))
        return;

    CustomEvent.callServer(serverName + "deletePlayerDepartment", departmentId, uuid);
});

CustomEvent.register(clientName + "updateDepartment", (departmentId, name, tag) => {
    CustomEvent.callServer(serverName + "updateDepartment", departmentId, name, tag);
});

CustomEvent.register(clientName + "updateDepartmentRankName", (departmentId, id, name) => {
    CustomEvent.callServer(serverName + "updateDepartmentRankName", departmentId, id, name);
});

CustomEvent.register(clientName + "updateDepartmentRankAccess", (jsonId, json) => {//+

    if (jsonId && jsonId.split('|') && jsonId.split('|').length > 0) {
        jsonId = jsonId.split('|');

        CustomEvent.callServer(serverName + "updateDepartmentRankAccess", Number (jsonId[0]), Number (jsonId[1]), json);
    }
});

//vehicle


CustomEvent.register(clientName + "vehiclesLoad", () => {
    CustomEvent.callServer(serverName + "vehiclesLoad");
});

CustomEvent.register(clientName + "vehicles", (isVehicleUpdateRank, _vehicles) => {

    _vehicles = table.getVehicles(_vehicles);

    mp.gui.emmit(`window.listernEvent ('table.vehicles', ${isVehicleUpdateRank}, \`${JSON.stringify(_vehicles)}\`);`);
});

CustomEvent.register(clientName + "evacuation", (number) => {
    if (!global.antiFlood("table.evacuation", 500))
        return;

    CustomEvent.callServer(serverName + "evacuation", number);
});

CustomEvent.register(clientName + "gps", (number) => {
    if (!global.antiFlood("table.gps", 500))
        return;

    CustomEvent.callServer(serverName + "gps", number);
});

CustomEvent.register(clientName + "updateVehicleRank", (number, rank) => {
    if (!global.antiFlood("table.updateVehicleRank", 1000))
        return;

    CustomEvent.callServer(serverName + "updateVehicleRank", number, rank);
});


//Clothes


CustomEvent.register(clientName + "clothesLoad", () => {
    CustomEvent.callServer(serverName + "clothesLoad");
});

CustomEvent.register(clientName + "clothes", (json) => {
    json = JSON.parse(json);

    let clothes = [];

    json.forEach((item) => {
        clothes.push({
            gender: item[0],
            name: item[1],
            rank: item[2],
            rankName: table.getRankName(item[2])
        })
    })

    mp.gui.emmit(`window.listernEvent ('table.clothes', \`${JSON.stringify(clothes)}\`);`);
});



CustomEvent.register(clientName + "clothesUpdate", (name, newName, rank, gender) => {
    global.binderFunctions.GameMenuClose ();
    CustomEvent.callServer(serverName + "clothesUpdate", name, newName, rank, gender);
});


CustomEvent.register(clientName + "avatar", (url) => {
    CustomEvent.callServer(serverName + "avatar", url);
});


CustomEvent.register(clientName + "leave", () => {
    global.binderFunctions.GameMenuClose ();
    CustomEvent.callServer(serverName + "leave");
});

//Tasks

CustomEvent.register(clientName + "tasksMyLoad", () => {
    CustomEvent.callServer(serverName + "tasksMyLoad");
});

CustomEvent.register(clientName + "tasksLoad", () => {
    CustomEvent.callServer(serverName + "tasksLoad");
});

CustomEvent.register(clientName + "tasks", (_tasks) => {

    _tasks = table.getTasks(_tasks);

    mp.gui.emmit(`window.listernEvent ('table.tasks', \`${JSON.stringify(_tasks)}\`);`);
});

//missions

CustomEvent.register(clientName + "missionsLoad", () => {
    CustomEvent.callServer(serverName + "missionsLoad");
});

CustomEvent.register(clientName + "missions", (_missions) => {
    _missions = table.getMissions(_missions);

    mp.gui.emmit(`window.listernEvent ('table.missions', \`${JSON.stringify(_missions)}\`);`);
});

CustomEvent.register(clientName + "missionUse", (index) => {
    if (!global.antiFlood("table.missionUse", 500))
        return;

    CustomEvent.callServer(serverName + "missionUse", index);
});
