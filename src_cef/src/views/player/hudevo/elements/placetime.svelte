<script>
	import { charIsPet } from '@store/chars'
	import { isHelp } from '@store/hud'
	import { TimeFormat } from '@api/moment'
	import { charWanted, charMoney, charBankMoney } from '@store/chars'
	import { format } from '@api/formatter'
	import { CountUp } from 'countup.js'
	import { serverDateTime, serverPlayerId, serverOnline } from '@store/server'
	import './exo-style.css'

	import Improvements from './improvements/index.svelte'

	import micro_on from '../ExtazyImg/micro_on.svg'
	import micro_off from '../ExtazyImg/micro_off.svg'

	import { weatherName, formatTime, getWeatherIdToName } from './data.js'
	import { executeClientAsyncToGroup } from '@api/rage'

	let weatherInfo = []
	let currentWeather = {}

	setInterval(() => {
		executeClientAsyncToGroup('getWeather').then((result) => {
			if (result && typeof result === 'string') {
				weatherInfo = JSON.parse(result)

				currentWeather = weatherInfo[0]
			}
		})
	}, 5000)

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

	import { onMount } from 'svelte'

	let improvementTime = -1
	window.hudStore.setImprovementTime = (value) => (improvementTime = value)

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
	})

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
			!userData['target' + args] ? 0 : 5000
		)
	}

	let isWorld = true
	window.hudStore.isWorld = (value) => (isWorld = value)

	let direction = 'NE'
	window.hudStore.direction = (value) => (direction = value)

	let greenZone = false
	window.hudStore.greenZone = (value) => (greenZone = value)

	let street = 'Hello'
	window.hudStore.street = (value) => (street = value)

	let area = 'vinewood'
	window.hudStore.area = (value) => (area = value)

	let micIcon = 'hud__icon-micoff'
	let microphone = 0

	window.hudStore.microphone = (value) => {
		microphone = value
		UpdateMicrophoneIcon()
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

	let polygon = 0
	window.hudStore.polygon = (value) => (polygon = value)

	let radio = 0
	window.hudStore.radio = (value) => (radio = value)

	// Remove local variable declarations - use imported stores instead
	// serverPlayerId and serverOnline are now imported from @store/server

	const currentDate = new Date()
	const daysOfWeek = ['Воскресенье', 'Понедельник', 'Вторник', 'Среда', 'Четверг', 'Пятница', 'Суббота']
	const currentDayOfWeek = currentDate.getDay()
	const currentWeekday = daysOfWeek[currentDayOfWeek]
</script>

<div class="exo__placetime">
	<div class="exo-lef-sec">
		<div class="exo-place-money">
			<div class="exo-icon-money">
				<img src="https://i.ibb.co/WNZbnc0w/cash-banknote.png" alt="" />
			</div>
			<div class="exo-text-money">
				<h4>${format('money', userData['Money'])}</h4>
				<h6>${format('money', userData['Bank'])}</h6>
			</div>
		</div>
		<div class="exo-place-money">
			<div class="exo-icon-money">
				<img src="https://i.ibb.co/CpPSf1NS/calendar-time.png" alt="" />
			</div>
			<div class="exo-text-money">
				<h4>{TimeFormat($serverDateTime, 'H:mm')}</h4>
				<h6>{TimeFormat($serverDateTime, 'DD.MM.YYYY')}</h6>
			</div>
		</div>
	</div>
	<div class="exo-mic-sec">
		<svg width="40" height="40" viewBox="0 0 51 51" fill="none" xmlns="http://www.w3.org/2000/svg">
			<path
				d="M51 25.5C51 39.5833 39.5833 51 25.5 51C11.4167 51 0 39.5833 0 25.5C0 11.4167 11.4167 0 25.5 0C39.5833 0 51 11.4167 51 25.5Z"
				fill="#40FF81"
				fill-opacity="0.15"
			/>
			<path
				d="M51 25.5C51 39.5833 39.5833 51 25.5 51C11.4167 51 0 39.5833 0 25.5C0 11.4167 11.4167 0 25.5 0C39.5833 0 51 11.4167 51 25.5ZM2.5245 25.5C2.5245 38.189 12.811 48.4755 25.5 48.4755C38.189 48.4755 48.4755 38.189 48.4755 25.5C48.4755 12.811 38.189 2.5245 25.5 2.5245C12.811 2.5245 2.5245 12.811 2.5245 25.5Z"
				fill="#40FF81"
				fill-opacity="0.24"
			/>
			<path
				fill-rule="evenodd"
				clip-rule="evenodd"
				d="M24.9858 16.0197C24.4351 16.0963 23.7534 16.349 23.312 16.6402C22.1565 17.4023 21.3721 18.6956 21.1997 20.1227C21.1717 20.3545 21.1622 21.4165 21.1708 23.3476L21.1836 26.227L21.2832 26.6265C21.7331 28.4327 22.8954 29.686 24.5404 30.1388C24.8187 30.2154 24.9751 30.2296 25.5184 30.2277C26.0878 30.2257 26.2088 30.2127 26.5295 30.1188C28.1438 29.6458 29.2715 28.4098 29.7156 26.6265L29.8151 26.227L29.8289 23.3685C29.8436 20.3127 29.8331 20.068 29.6586 19.4042C29.2222 17.7435 27.888 16.409 26.3364 16.081C25.9901 16.0078 25.2974 15.9764 24.9858 16.0197ZM19.1825 25.071C19.0873 25.1755 19.0282 25.2859 19.0094 25.3944C18.9724 25.6078 19.0505 26.542 19.1442 27.0061C19.3222 27.888 19.7276 28.8925 20.2023 29.6279C20.5178 30.1167 21.2639 30.9422 21.6884 31.2724C22.5615 31.9515 23.5948 32.4082 24.5924 32.556L24.9219 32.6047L24.9477 34.5861L25.0661 34.7464C25.2871 35.0459 25.6062 35.0838 25.8588 34.8405C26.0388 34.6671 26.07 34.4622 26.0703 33.4546L26.0704 32.6116L26.5744 32.5209C27.2244 32.4039 27.7928 32.1992 28.4099 31.8595C29.0736 31.4942 29.5357 31.1258 30.0836 30.5248C30.632 29.9233 30.968 29.4162 31.3 28.689C31.6964 27.8208 31.8959 27.0511 31.975 26.0846C32.0286 25.4303 32.0047 25.2777 31.8163 25.071C31.6837 24.9256 31.6543 24.9125 31.4609 24.9125C31.289 24.9125 31.2283 24.9327 31.1317 25.0218C30.9528 25.1869 30.9147 25.3092 30.8884 25.802C30.7429 28.5257 29.0101 30.725 26.5528 31.3045C25.9979 31.4354 25.0009 31.4354 24.446 31.3045C21.9904 30.7253 20.2558 28.5238 20.1104 25.802C20.0841 25.3092 20.046 25.1869 19.8671 25.0218C19.7705 24.9327 19.7098 24.9125 19.5379 24.9125C19.3445 24.9125 19.3151 24.9256 19.1825 25.071Z"
				fill="white"
			/>
		</svg>
	</div>
	<!-- Ort/Straße Info - FEST POSITIONIERT auf Höhe der Minimap (UNTEN) -->
	<!-- <div
		class="place-info"
		style="position: fixed; bottom: 3vh; left: 32vh; background: rgba(0, 0, 0, 0.3); border-radius: 1.5vh; padding: 1.2vh 1.8vh; backdrop-filter: blur(5px); z-index: 1000;"
	>
		<span class="region" style="font-weight: 700;">{street}</span>
		<span class="street" style="font-weight: 700;">{area}</span>
	</div> -->

	<!-- Microphone Symbol - Positioned above the money -->
	<!-- <div style="position: fixed; bottom: 14vh; left: 32vh; z-index: 1001;">
		<div
			style="position: relative; display: flex; align-items: center; justify-content: center; background: rgba(0, 0, 0, 0.3); border-radius: 1.2vh; padding: 0.8vh 1.2vh; backdrop-filter: blur(5px);"
		>
			<svg width="2.5vh" height="2.5vh" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg" style="transition: all 0.3s ease;">
				<path
					d="M12 1C10.3431 1 9 2.34315 9 4V12C9 13.6569 10.3431 15 12 15C13.6569 15 15 13.6569 15 12V4C15 2.34315 13.6569 1 12 1Z"
					fill={microphone ? '#4CAF50' : '#ffffff'}
					fill-opacity={microphone ? '1' : '0.5'}
				/>
				<path
					d="M5 10C5 9.44772 4.55228 9 4 9C3.44772 9 3 9.44772 3 10V12C3 16.4183 6.58172 20 11 20V22H8C7.44772 22 7 22.4477 7 23C7 23.5523 7.44772 24 8 24H16C16.5523 24 17 23.5523 17 23C17 22.4477 16.5523 22 16 22H13V20C17.4183 20 21 16.4183 21 12V10C21 9.44772 20.5523 9 20 9C19.4477 9 19 9.44772 19 10V12C19 15.3137 16.3137 18 13 18H11C7.68629 18 5 15.3137 5 12V10Z"
					fill={microphone ? '#4CAF50' : '#ffffff'}
					fill-opacity={microphone ? '1' : '0.5'}
				/>
			</svg>
		</div>
	</div> -->

	<!-- Money Display - FEST POSITIONIERT über Location (MITTE) - Abstand reduziert -->

	<!-- Uhrzeit & Datum - FEST unten rechts positioniert, Zeit LINKS vom Datum -->
	<!-- <div
		class="time-info"
		style="position: fixed; bottom: 2vh; right: 2vh; background: rgba(0, 0, 0, 0.3); border-radius: 1.5vh; padding: 1.2vh 1.8vh; backdrop-filter: blur(5px); z-index: 1000;"
	>
		<div class="time-container">
			<div class="main-time" style="display: flex; flex-direction: row; align-items: center; gap: 1vh;">
				<div class="main-time__text-hours" style="font-weight: 700; font-size: 1.8vh; color: #fff; font-family: 'ProximaNova', sans-serif;">
					{TimeFormat($serverDateTime, 'H:mm')}
				</div>
				<div class="main-time__text-date" style="font-weight: 700; font-size: 1.3vh; color: rgba(255, 255, 255, 0.8); font-family: 'ProximaNova', sans-serif;">
					{TimeFormat($serverDateTime, 'DD.MM.YYYY')}
				</div>
			</div>
		</div>
	</div> -->
</div>
