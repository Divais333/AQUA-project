import CustomEvent from "../utils/customEvents/eventsHandler";

const positions = [
  { position: { x: -200.8397, y: -1431.556, z: 30.18104 }, color: 10 },
  { position: { x: -100.8397, y: -1431.556, z: 30.18104 }, color: 10 },
  { position: { x: -0.8397, y: -1431.556, z: 30.18104 }, color: 10 },
  { position: { x: 99.1603, y: -1431.556, z: 30.18104 }, color: 10 },
  { position: { x: -200.8397, y: -1531.556, z: 30.18104 }, color: 10 },
  { position: { x: -100.8397, y: -1531.556, z: 30.18104 }, color: 10 },
  { position: { x: -0.8397, y: -1531.556, z: 30.18104 }, color: 10 },
  { position: { x: 99.1603, y: -1531.556, z: 30.18104 }, color: 10 },
  { position: { x: 199.1603, y: -1531.556, z: 30.18104 }, color: 10 },
  { position: { x: 299.1603, y: -1531.556, z: 30.18104 }, color: 10 },
  { position: { x: 399.1603, y: -1531.556, z: 30.18104 }, color: 10 },
  { position: { x: 499.1603, y: -1531.556, z: 30.18104 }, color: 10 },
  { position: { x: -200.8397, y: -1631.556, z: 30.18104 }, color: 10 },
  { position: { x: -100.8397, y: -1631.556, z: 30.18104 }, color: 10 },
  { position: { x: -0.8397, y: -1631.556, z: 30.18104 }, color: 10 },
  { position: { x: 99.1603, y: -1631.556, z: 30.18104 }, color: 10 },
  { position: { x: 199.1603, y: -1631.556, z: 30.18104 }, color: 10 },
  { position: { x: 299.1603, y: -1631.556, z: 30.18104 }, color: 10 },
  { position: { x: 399.1603, y: -1631.556, z: 30.18104 }, color: 10 },
  { position: { x: 499.1603, y: -1631.556, z: 30.18104 }, color: 10 },
  { position: { x: 599.1603, y: -1631.556, z: 30.18104 }, color: 10 },
  { position: { x: -100.8397, y: -1731.556, z: 30.18104 }, color: 10 },
  { position: { x: -0.8397, y: -1731.556, z: 30.18104 }, color: 10 },
  { position: { x: 99.1603, y: -1731.556, z: 30.18104 }, color: 10 },
  { position: { x: 199.1603, y: -1731.556, z: 30.18104 }, color: 10 },
  { position: { x: 299.1603, y: -1731.556, z: 30.18104 }, color: 10 },
  { position: { x: 399.1603, y: -1731.556, z: 30.18104 }, color: 10 },
  { position: { x: 499.1603, y: -1731.556, z: 30.18104 }, color: 10 },
  { position: { x: 599.1603, y: -1731.556, z: 30.18104 }, color: 10 },
  { position: { x: -0.8397, y: -1831.556, z: 30.18104 }, color: 10 },
  { position: { x: 99.1603, y: -1831.556, z: 30.18104 }, color: 10 },
  { position: { x: 199.1603, y: -1831.556, z: 30.18104 }, color: 10 },
  { position: { x: 299.1603, y: -1831.556, z: 30.18104 }, color: 10 },
  { position: { x: 399.1603, y: -1831.556, z: 30.18104 }, color: 10 },
  { position: { x: 499.1603, y: -1831.556, z: 30.18104 }, color: 10 },
  { position: { x: 599.1603, y: -1831.556, z: 30.18104 }, color: 10 },
  { position: { x: 99.1603, y: -1931.556, z: 30.18104 }, color: 10 },
  { position: { x: 199.1603, y: -1931.556, z: 30.18104 }, color: 10 },
  { position: { x: 299.1603, y: -1931.556, z: 30.18104 }, color: 10 },
  { position: { x: 399.1603, y: -1931.556, z: 30.18104 }, color: 10 },
  { position: { x: 499.1603, y: -1931.556, z: 30.18104 }, color: 10 },
  { position: { x: 599.1603, y: -1931.556, z: 30.18104 }, color: 10 },
  { position: { x: 199.1603, y: -2031.556, z: 30.18104 }, color: 10 },
  { position: { x: 299.1603, y: -2031.556, z: 30.18104 }, color: 10 },
  { position: { x: 399.1603, y: -2031.556, z: 30.18104 }, color: 10 },
  { position: { x: 499.1603, y: -2031.556, z: 30.18104 }, color: 10 },
  { position: { x: 299.1603, y: -2131.556, z: 30.18104 }, color: 10 },
  { position: { x: 399.1603, y: -2131.556, z: 30.18104 }, color: 10 },

  //RIGHT
  { position: { x: 1368.898, y: -1501.556, z: 28.17772 }, color: 10 },
  { position: { x: 1268.898, y: -1501.556, z: 28.17772 }, color: 10 },
  { position: { x: 1368.898, y: -1601.556, z: 28.17772 }, color: 10 },
  { position: { x: 1268.898, y: -1601.556, z: 28.17772 }, color: 10 },
  { position: { x: 1168.898, y: -1601.556, z: 28.17772 }, color: 10 },
  { position: { x: 868.8984, y: -1601.556, z: 28.17772 }, color: 10 },
  { position: { x: 768.8984, y: -1601.556, z: 28.17772 }, color: 10 },
  { position: { x: 1368.898, y: -1701.556, z: 28.17772 }, color: 10 },
  { position: { x: 1268.898, y: -1701.556, z: 28.17772 }, color: 10 },
  { position: { x: 1168.898, y: -1701.556, z: 28.17772 }, color: 10 },
  { position: { x: 968.8984, y: -1701.556, z: 28.17772 }, color: 10 },
  { position: { x: 868.8984, y: -1701.556, z: 28.17772 }, color: 10 },
  { position: { x: 768.8984, y: -1701.556, z: 28.17772 }, color: 10 },
  { position: { x: 1268.898, y: -1801.556, z: 28.17772 }, color: 10 },
  { position: { x: 1168.898, y: -1801.556, z: 28.17772 }, color: 10 },
  { position: { x: 968.8984, y: -1801.556, z: 28.17772 }, color: 10 },
  { position: { x: 868.8984, y: -1801.556, z: 28.17772 }, color: 10 },
  { position: { x: 768.8984, y: -1801.556, z: 28.17772 }, color: 10 },
  { position: { x: 1068.898, y: -1901.556, z: 28.17772 }, color: 10 },
  { position: { x: 968.8984, y: -1901.556, z: 28.17772 }, color: 10 },
  { position: { x: 868.8984, y: -1901.556, z: 28.17772 }, color: 10 },
  { position: { x: 768.8984, y: -1901.556, z: 28.17772 }, color: 10 },
  { position: { x: 1068.898, y: -2001.556, z: 28.17772 }, color: 10 },
  { position: { x: 968.8984, y: -2001.556, z: 28.17772 }, color: 10 },
  { position: { x: 868.8984, y: -2001.556, z: 28.17772 }, color: 10 },
  { position: { x: 768.8984, y: -2001.556, z: 28.17772 }, color: 10 },
  { position: { x: 1068.898, y: -2101.556, z: 28.17772 }, color: 10 },
  { position: { x: 968.8984, y: -2101.556, z: 28.17772 }, color: 10 },
  { position: { x: 868.8984, y: -2101.556, z: 28.17772 }, color: 10 },
  { position: { x: 768.8984, y: -2101.556, z: 28.17772 }, color: 10 },
  { position: { x: 1068.898, y: -2201.556, z: 28.17772 }, color: 10 },
  { position: { x: 968.8984, y: -2201.556, z: 28.17772 }, color: 10 },
  { position: { x: 868.8984, y: -2201.556, z: 28.17772 }, color: 10 },
  { position: { x: 768.8984, y: -2201.556, z: 28.17772 }, color: 10 },
  { position: { x: 1068.898, y: -2301.556, z: 28.17772 }, color: 10 },
  { position: { x: 968.8984, y: -2301.556, z: 28.17772 }, color: 10 },
  { position: { x: 868.8984, y: -2301.556, z: 28.17772 }, color: 10 },
  { position: { x: 768.8984, y: -2301.556, z: 28.17772 }, color: 10 },
  { position: { x: 1068.898, y: -2401.556, z: 28.17772 }, color: 10 },
  { position: { x: 968.8984, y: -2401.556, z: 28.17772 }, color: 10 },
  { position: { x: 868.8984, y: -2401.556, z: 28.17772 }, color: 10 },
  { position: { x: 768.8984, y: -2401.556, z: 28.17772 }, color: 10 },
];

const blips = [];

CustomEvent.register("client.capture.loadBlips", function (json) {
  try {
    json = JSON.parse(json);

    for (let i = 0; i < json.length; i++) {
      positions[i].color = json[i];
    }

    positions.forEach((element) => {
      const blip = mp.blips.new(5, element.position, {
        name: "",
        radius: 50,
        color: element.color,
        alpha: 100,
        drawDistance: 100,
        shortRange: false,
        rotation: 0,
        dimension: -1,
      });

      blips.push(blip);
    });
  } catch (e) {
    CustomEvent.callServer(
      "client_trycatch",
      "player/gangzones",
      "loadCaptureBlips",
      e.toString()
    );
  }
});

CustomEvent.register("setZoneColor", function (id, color) {
  if (!global.loggedin) return;

  if (!blips[id]) return;

  nativeInvoke("SET_BLIP_COLOUR", blips[id].handle, color);
});

CustomEvent.register("setZoneFlash", function (id, state, color) {
  if (!global.loggedin) return;

  if (!blips[id]) return;

  nativeInvoke("SET_BLIP_FLASH_TIMER", blips[id].handle, 1000);
  nativeInvoke("SET_BLIP_FLASHES", blips[id].handle, state);
});

CustomEvent.register("render", () => {
  if (!global.loggedin) return;

  if (blips.length !== 0) {
    blips.forEach((blip) => {
      nativeInvoke("SET_BLIP_ROTATION", blip.handle, 0);
    });
  }
});

CustomEvent.register("quitcmd", function () {
  try {
    setTimeout(function () {
      CustomEvent.callServer("kickclient");
    }, 500);
  } catch (e) {
    CustomEvent.callServer(
      "client_trycatch",
      "player/gangzones",
      "quitcmd",
      e.toString()
    );
  }
});



CustomEvent.register(
  "client.capture.open",
  (squaresInControl, squaresInfo, myFractionName) => {
	global.menuOpen();
	mp.gui.emmit(
		`window.router.setView("CaptureTablet", [${true}, ${squaresInControl}, '${squaresInfo}', '${myFractionName}']);`
	  )
  }
);
CustomEvent.register(
  "client.capture.load",
  (squaresInControl, squaresInfo, myFractionName) => {
	mp.gui.emmit(
		`window.listernEvent ('cef.capture.load', ${squaresInControl}, '${squaresInfo}', '${myFractionName}');`
	  )
  }
);
CustomEvent.register("client.capture.close", () => {
  global.menuClose();
  mp.gui.emmit(`window.router.setHud();`);
});

CustomEvent.register("client.capture.getNotifications", (data) =>
  mp.gui.emmit(
    `window.listernEvent ('cef.capture.getNotifications', '${data}');`
  )
);

CustomEvent.register("client.capture.getInfoCapture", (data) =>
  mp.gui.emmit(`window.listernEvent ('cef.capture.getInfoCapture', '${data}');`)
);

CustomEvent.register("client.capture.getMembers", (data) =>
  mp.gui.emmit(`window.listernEvent ('cef.capture.getMembers', '${data}');`)
);

CustomEvent.register("client.toserver.capture.getMembers", (squareId) =>
  CustomEvent.callServer("server.capture.getMembers", squareId)
);

CustomEvent.register(
  "client.toserver.capture.beatCapture",
  (
    squareId,
    countMembers,
    hour,
    minute,
    calibre,
    selectedMembers,
    armor,
    resist,
    calibreIndex
  ) =>
    CustomEvent.callServer(
      "server.capture.beatCapture",
      squareId,
      countMembers,
      hour,
      minute,
      calibre,
      selectedMembers,
      armor,
      resist,
      calibreIndex
    )
);

CustomEvent.register("client.toserver.capture.getInfoCapture", (squareId) =>
  CustomEvent.callServer("server.capture.getInfoCapture", squareId)
);
CustomEvent.register("client.toserver.capture.cancel", (squareId) =>
  CustomEvent.callServer("server.capture.cancel", squareId)
);


CustomEvent.register("client.tablet.load", () => {
  // Вызов клиентского ивента для закрытия iPad
  CustomEvent.call("client.ipad.close");

  // Задержка перед вызовом серверного ивента
  setTimeout(() => {
    CustomEvent.callServer("server.tablet.load");
  }, 200); // Установите нужную задержку в миллисекундах (например, 1000 = 1 секунда)
});
