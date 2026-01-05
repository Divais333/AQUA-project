import CustomEvent from "../utils/customEvents/eventsHandler";

const localPlayer = mp.players.local;
var lastflystate = false;

const AdminSpectate = {
	target: null,
	init() {
		CustomEvent.register({
			"render": AdminSpectate.render,
			"spmode": AdminSpectate.show,
		});
	},

	show(target, toggle) {
		if (toggle) {
			if (!target || !mp.players.exists(target) || !target.handle || target.handle == 0) {
				AdminSpectate.destroy();
				return;
			}

			lastflystate = global.flymode;
			if (global.flymode == true) 
				global.toggleFlyCam(false);

			AdminSpectate.target = target;
			localPlayer.setProofs(true, true, true, true, true, true, true, true);
		}
		else {
			AdminSpectate.target = null;
			AdminSpectate.destroy();
		}

		localPlayer.freezePosition(toggle);
		AdminSpectate.state = toggle;
	},

	destroy() {
		localPlayer.setProofs(false, false, false, false, false, false, false, false);
		AdminSpectate.state = false;

		CustomEvent.callServer("UnSpectate");
	},

	render() {
		if (!AdminSpectate.state) return;

		if (!AdminSpectate.target || !AdminSpectate.target.handle || AdminSpectate.target.handle === 0) {
			return AdminSpectate.destroy();
		}

		const targetPosition = AdminSpectate.target.position;

		localPlayer.freezePosition(true);
		localPlayer.setCoordsNoOffset(targetPosition.x, targetPosition.y, targetPosition.z - 3, false, false, false)
		mp.game.invoke("0x8BBACBF51DA047A8", AdminSpectate.target.handle);
	},

	get state() {
		return global.spectating;
	},

	set state(value) {
		global.spectating = value;
	}
};

AdminSpectate.init();