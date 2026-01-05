<script>
	// @ts-nocheck

	import { Loc } from '@api/localization_cef'
	import { TimeFormat } from '@api/moment'
	import { serverDateTime, serverPlayerId, serverOnline } from '@store/server'
	import { itemsInfo } from '@json/itemsInfo.js'
	import { serverDonatMultiplier } from '@store/server'
	import { charMoney, charBankMoney, charData, charTime, charALVL } from '@store/chars'
	//    import CountUp from 'api/countup';
	import { format } from '@api/formatter'
	import moment from 'moment'
	import { isWaterMark, isPlayer, activitiesWar } from '@store/hud'
	import { inVehicle } from '@store/hud'
	import { charIsPet } from '@store/chars'
	import { isHelp } from '@store/hud'
	import { executeClient } from '@api/rage'
	import { fly } from 'svelte/transition'
	import { getQuest } from '@json/quests/quests.js'
	import { storeQuests, selectQuest } from '@store/quest'
	import keys from '@store/keys'
	import CustomKey from './Key.svelte'
	import keysName from '@json/keys.js'
	import './exo-style.css'

	import logoMajestic from '../ExtazyImg/majestic.svg'
	//import { selected, reportsData, text } from './report.js';

	// let selectCharData = $charData

	let reportCounter = 0
	window.hudStore.setReports = (count) => (reportCounter = count)

	let microphone = 0

	let userData = {
		targetMoney: 0,
		changeMoney: 0,
		timerIdMoney: 0,
		Money: 0,
		targetBank: 0,
		changeBank: 0,
		timerIdBank: 0,
		Bank: 0
	}

	var activities = {}
	activitiesWar.subscribe((value) => {
		activities = value
	})

	var timeData = {
		TotalTime: 0,
		Day: 0,
		TodayTime: 0,
		Month: 0,
		MonthTime: 0,
		Year: 0,
		YearTime: 0
	}
	charTime.subscribe((value) => {
		timeData = value
	})

	let HideHelp = false
	window.hudStore.HideHelp = (value) => (HideHelp = value)

	let kills = []
	window.kill = {
		show: (killName, Icon, Name, kColor, vColor) => {
			kills.unshift({
				killName: killName,
				Icon: Icon,
				Name: Name,
				killerColor: kColor,
				victimColor: vColor
			})

			if (kills.length > 4) kills.splice(5, 1)
			kills = kills
		},
		clear: () => {
			kills = []
			kills = kills
		}
	}

	let adminLvl = 0

	import { onMount, onDestroy } from 'svelte'

	let interval

	onMount(async () => {
		charMoney.subscribe((value) => {
			if (userData.Money !== value) {
				userData.Money = value
			}
		})
		charBankMoney.subscribe((value) => {
			if (userData.Bank !== value) {
				userData.Bank = value
			}
		})

		interval = setInterval(() => {
			executeClient('client.hud.requestdata')
		}, 1000)
	})

	onDestroy(() => {
		if (interval) {
			clearInterval(interval)
		}
	})

	let QuestsList = []
	let OldQuest = []

	let quest = false
	const onSelectQuest = (actorName) => {
		const listIndex = QuestsList.findIndex((q) => q.ActorName == actorName)
		if (QuestsList[listIndex]) {
			quest = QuestsList[listIndex]
			return
		}
		quest = false
	}

	storeQuests.subscribe((value) => {
		if (value && value.length && OldQuest != value) {
			executeClient('client.quest.selectQuest.Clear')

			OldQuest = value
			QuestsList = []

			value.forEach((questData) => {
				const questInfo = getQuest(questData.ActorName, questData.Line)

				if (questInfo && questInfo.Title && questInfo.Tasks && questInfo.Tasks[questData.Stage]) {
					executeClient('client.quest.selectQuest.Add', questData.ActorName, questInfo.Tasks.length - 1 === questData.Stage)

					QuestsList.push({
						ActorName: questData.ActorName,
						Title: questInfo.Title,
						Text: questInfo.Tasks[questData.Stage]
					})
				}
			})
			QuestsList = QuestsList

			if (!quest && QuestsList.length && typeof QuestsList[0] === 'object' && typeof $selectQuest !== 'string') {
				quest = QuestsList[0]
				selectQuest.set(quest.ActorName)
				return
			}

			onSelectQuest($selectQuest)
		}
	})

	selectQuest.subscribe((value) => {
		onSelectQuest(value)
	})

	charALVL.subscribe((value) => {
		adminLvl = value
	})

	let FuelProcent = 0

	window.vehicleState = {}

	window.vehicleState.speed = (value) => {
		speed = value
	}

	window.vehicleState.maxSpeed = (value) => {
		maxSpeed = value * 1.15
	}

	window.vehicleState.fuel = (value) => {
		fuel = value
		FuelProcent = value
	}

	let isMute = false
	window.hudStore.isMute = (value) => {
		isMute = value
		UpdateMicrophoneIcon()
	}

	const UpdateMicrophoneIcon = () => {
		if (isMute) micIcon = 'hud__icon-micmute'
		else if (microphone) micIcon = 'hud__icon-micon'
		else micIcon = 'hud__icon-micoff'
	}

	// Simple color interpolator for Speed.
	const InterpolateColor = (start, end, steps, count) => {
		var s = start,
			e = end,
			final = s + ((e - s) / steps) * count
		return Math.floor(final)
	}

	const Color = (_r, _g, _b) => {
		return {
			r: _r,
			g: _g,
			b: _b
		}
	}

	const getSpeedColor = (value, max) => {
		let speed_percent = Math.floor((value / max) * 100)
		if (speed_percent > 100) speed_percent = 100

		let start = Color(255, 255, 255),
			end = Color(225, 228, 66)

		if (speed_percent > 50) {
			speed_percent = speed_percent % 51
			start = Color(225, 228, 66)
			end = Color(228, 66, 66)
		}

		const start_colors = start
		const end_colors = end

		const r = InterpolateColor(start_colors.r, end_colors.r, 50, speed_percent),
			g = InterpolateColor(start_colors.g, end_colors.g, 50, speed_percent),
			b = InterpolateColor(start_colors.b, end_colors.b, 50, speed_percent)

		return `rgb(${r}, ${g}, ${b})`
	}

	let autoPilot = false
	window.vehicleState.autoPilot = (value) => (autoPilot = value)

	let belt = false
	window.vehicleState.belt = (value) => (belt = value)

	let cruiseControl = false
	window.vehicleState.cruiseControl = (value) => (cruiseControl = value)

	let rightIL = false
	window.vehicleState.rightIL = (value) => (rightIL = value)

	let leftIL = false
	window.vehicleState.leftIL = (value) => (leftIL = value)

	let doors = false
	window.vehicleState.doors = (value) => (doors = value)

	let engine = false
	window.vehicleState.engine = (value) => (engine = value)

	let isToggledVehicleHud = true
	window.vehicleState.isToggledVehicleHud = (value) => (isToggledVehicleHud = value)

	const CounterUpdate = (args, value) => {
		if (userData['timerId' + args]) clearTimeout(userData['timerId' + args])
		userData['change' + args] = userData[args] > value ? 0 - (userData[args] - value) : value - userData[args]
		userData[args] = value
		userData['timerId' + args] = setTimeout(
			() => {
				userData['timerId' + args] = 0
				userData['change' + args] = 0
				if (!userData['target' + args]) {
					userData['target' + args] = new CountUp('target' + args, value)
				} else userData['target' + args].update(value)
			},
			!userData['target' + args] ? 0 : 1000
		)
	}

	let serverName = ''
	window.setServerName = (name) => (serverName = name)

	let isRotate = false

	const secretFunction = () => {
		isRotate = !isRotate
	}

	// Remove local variable declarations - use imported stores instead
	// serverPlayerId and serverOnline are now imported from @store/server

	let weaponItemId = 0
	window.hudStore.weaponItemId = (value) => (weaponItemId = value)

	let clipSize = 0
	window.hudStore.clipSize = (value) => (clipSize = value)

	let ammo = 0
	window.hudStore.ammo = (value) => (ammo = value)

	let serverPlayerUUID = 0
	window.charStore.charUUID = (value) => (serverPlayerUUID = value)

	let greenZone = false
	window.hudStore.greenZone = (value) => (greenZone = value)

	let adminGm = false
	window.hudStore.adminGm = (value) => (adminGm = value)

	let isShow = false

	const BonusTime = '22:33'

	serverDonatMultiplier.subscribe((value) => {
		if (value > 1) {
			isShow = true

			setTimeout(() => {
				isShow = false
			}, 1000 * 30)
		}
	})
</script>

<link href="https://cdn.jsdelivr.net/npm/font-proxima-nova@1.0.1/style.min.css" rel="stylesheet" />
<!--  -->

<div class="hud_up_block">
	<div class="hud-logo-exo">
		<div class="container-exo">
			<div class="exo-player-id">
				<h6>ID:{$serverPlayerId} #{serverPlayerUUID}</h6>
			</div>
			<div class="exo-player-online">
				<img src="" alt="" />
				<h6>
					<svg width="8" height="10" viewBox="0 0 8 10" fill="none" xmlns="http://www.w3.org/2000/svg">
						<path
							fill-rule="evenodd"
							clip-rule="evenodd"
							d="M3.59616 0.018537C3.32023 0.0642739 3.02148 0.169092 2.81271 0.293447C2.41896 0.527933 2.00926 0.987763 1.83656 1.38902C1.54425 2.06818 1.55904 2.86155 1.87584 3.49694C2.20973 4.16664 2.80482 4.63684 3.49389 4.77544C3.69395 4.81569 4.12342 4.82218 4.31913 4.78791C4.95643 4.67635 5.52185 4.2891 5.8881 3.71334C6.33174 3.01593 6.37415 2.02684 5.99219 1.28635C5.64647 0.616144 5.02097 0.144475 4.32092 0.0261175C4.13564 -0.00522034 3.76297 -0.00910827 3.59616 0.018537ZM1.88135 4.83466C1.2163 4.93434 0.74695 5.29637 0.429514 5.95452C0.137246 6.56051 -0.0238521 7.45305 0.00287268 8.31836C0.0138924 8.67493 0.0530613 8.86245 0.167757 9.10768C0.384104 9.57027 0.845341 9.90402 1.372 9.97909C1.47 9.99306 2.3469 9.99999 4.01673 9.99999C6.75589 9.99999 6.67487 10.0032 6.99021 9.8832C7.38844 9.73169 7.71525 9.41121 7.87453 9.01601C7.96741 8.78555 7.99979 8.57054 8 8.18302C8.00058 7.09364 7.76658 6.16097 7.34427 5.56961C7.02617 5.12416 6.5715 4.86975 6.02313 4.83036C5.80604 4.81475 5.75459 4.83501 5.37561 5.08517C5.21637 5.19028 5.06919 5.28728 5.04854 5.30072C4.95183 5.36367 4.56071 5.50835 4.38971 5.54441C4.02186 5.62199 3.62952 5.5855 3.26266 5.43955C3.03329 5.34831 2.94045 5.29709 2.64091 5.0965C2.27351 4.85047 2.24395 4.83652 2.07813 4.83095C2.00082 4.82835 1.91227 4.83003 1.88135 4.83466Z"
							fill="white"
						/>
					</svg>
					{$serverOnline} / 2000
				</h6>
			</div>
			<!-- {#if false} -->
			<div class="exo-2x">X{$serverDonatMultiplier}</div>
			<!-- {/if} -->
			<img src="https://i.ibb.co/KpHdqfrf/hud-logo.png" alt="" />
		</div>
	</div>

	<!-- {#if quest && quest.Title && $isHelp}
		<div
			class="mission"
			style="position: absolute; top: 2vh; left: 42vh; background: rgba(0, 0, 0, 0.3); border-radius: 1.5vh; padding: 1.5vh 2vh; backdrop-filter: blur(5px); max-width: 30vh; z-index: 100;"
		>
			<div class="active-mission row-block">
				<div class="main-mission full-width">
					<header class="column-block">
						<div class="header-info column-block">
							<div class="header-info__title" style="font-weight: 700;">{@html quest.Title}</div>
							<div class="header-info__text" style="font-weight: 600;">{@html quest.Text}</div>
						</div>
						<div class="progress">
							<div class="progress__line" style="width: 0%;"></div>
						</div>
					</header>
					<main class="full-width">
						<div class="main-content full-width column-block">
							<div class="main-content__text" style="font-weight: 600;">Task info</div>
							<div class="quests column-block full-width">
								<div class="quest-block align-center row-block"></div>
							</div>
						</div>
					</main>
				</div>
			</div>
		</div>
	{/if} -->

	<div class="default kill-list column-block align-end">
		{#each kills as item, index}
			<div
				class="kill-block row-block list-complete-item"
				style="background: rgba(0, 0, 0, 0.3); border-radius: 1vh; padding: 0.8vh 1.2vh; backdrop-filter: blur(5px); margin-bottom: 0.5vh;"
			>
				<div class="killer-info empty" style="background: {item.killerColor}; font-weight: 700;">{item.killName}</div>
				<div class="weapon-info">
					<img src="https://cdn.majestic-files.com/public/master/static/img/main/hud/kill-list/target.svg" class="weapon-info__picture-target" alt="" />
				</div>
				<div class="killed-info empty" style="background: {item.victimColor}; font-weight: 700;">{item.Name}</div>
			</div>
		{/each}
	</div>

	<div class="exo-quick-btn">
		{#if ammo > 0}
			<div class="exo-weapon">
				<img src="https://cdn.majestic-files.com/public/master/static/img/main/hud/bullets.svg" alt="" />
				<h6><span>{ammo}</span> / {clipSize}</h6>
			</div>
		{/if}
		<div class="exo-rb">
			<h1>30.000 <span>RB</span></h1>
			{#if timeData.TodayTime < 200}
				<h4>{$Loc('HUDJAILL-2')}- {moment.duration(200 - timeData.TodayTime, 'minutes').format('h[ч.] m[м.]')}</h4>
			{:else}
				<h1>{$Loc('HUD-2')}</h1>
			{/if}
			<img class="shadow-exo" src="https://i.ibb.co/mVsTy6mq/Ellipse-19.png" alt="" />
			<img class="gift-exo" src="https://i.ibb.co/FkR308w3/Group-546471636-1.png" alt="" />
		</div>
		<div class="exo-coin">
			<img src="https://cdn.gta5aqua.eu/cdn/cloud/cloud/img/acoin.svg" alt="" />
			<h6>200 for <span>{$Loc('HUD-1')}</span></h6>
			{#if timeData.TodayTime < 300}
				<h4>{$Loc('HUDJAILL-2')}- {moment.duration(300 - timeData.TodayTime, 'minutes').format('h[ч.] m[м.]')}</h4>
			{:else}
				<h3>{$Loc('HUD-2')}</h3>
			{/if}
		</div>
		{#if !$charIsPet && $isHelp}
			<div class="exo-btn-set">
				<div class="exo-btn-1">
					<img src="https://i.ibb.co/Rk3FdhLB/pointer.png" alt="" />
					<h6>{keysName[$keys[45]]}</h6>
				</div>
				<div class="exo-btn-1">
					<img src="https://i.ibb.co/XfZtBc5M/backpack.png" alt="" />
					<h6>{keysName[$keys[12]]}</h6>
				</div>
				<div class="exo-btn-1">
					<img src="https://i.ibb.co/V0WtD0rC/mobile-phone.png" alt="" />
					<h6>{keysName[$keys[30]]}</h6>
				</div>
				<div class="exo-btn-1">
					<img src="https://i.ibb.co/RGwtN68s/hide.png" alt="" />
					<h6>{keysName[$keys[27]]}</h6>
				</div>
				<div class="exo-btn-1">
					<img src="https://i.ibb.co/GQFNcW0P/keyboard.png" alt="" />
					<h6>{keysName[$keys[43]]}</h6>
				</div>
			</div>
		{/if}
	</div>

	<!-- {#if !$charIsPet && $isHelp}
		<div
			class="keys-block-main"
			style="
    position: absolute;
    bottom: 5vh;
    right: 5vh;
    background: rgba(0, 0, 0, 0.3);
    border-radius: 1.5vh;
    padding: 1.5vh 2vh;
    backdrop-filter: blur(5px);
    z-index: 200;"
		>
			<div class="key-block">
				<div class="key-block-value" style="font-weight: 700;">X</div>
				<div class="key-block__text-meaning" style="font-weight: 600;">{$Loc('HUD-3')}</div>
			</div>
			<div class="key-block">
				<div class="key-block-value" style="font-weight: 700;">M</div>
				<div class="key-block__text-meaning" style="font-weight: 600;">{$Loc('HUD-4')}</div>
			</div>
			<div class="key-block">
				<div class="key-block-value" style="font-weight: 700;">{keysName[$keys[30]]}</div>
				<div class="key-block__text-meaning" style="font-weight: 600;">{$Loc('HUD-5')}</div>
			</div>
			<div class="key-block">
				<div class="key-block-value" style="font-weight: 700;">{keysName[$keys[62]]}</div>
				<div class="key-block__text-meaning" style="font-weight: 600;">{$Loc('HUD-6')}</div>
			</div>
			<div class="key-block">
				<div class="key-block-value" style="font-weight: 700;">{keysName[$keys[71]]}</div>
				<div class="key-block__text-meaning" style="font-weight: 600;">{$Loc('HUD-7')}</div>
			</div>
		</div>
	{/if} -->
</div>
