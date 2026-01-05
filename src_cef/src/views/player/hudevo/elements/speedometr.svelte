<script>
	import { inVehicle } from '@store/hud'
	import './speedmeter.css'

	let speed = 10
	let maxSpeed = 100
	let fuel = 80
	$: fuelPercent = Math.max(0, Math.min((fuel / maxFuel) * 100, 100))

	$: fuelColor = fuelPercent >= 75 ? '#00ff73' : fuelPercent >= 40 ? '#ffbf00' : '#ff4040'

	import petrol from '../img/petrol-0.228c9ad11.svg'
	import petrol_icon from '../img/petrol-icon.68ae308b.svg'
	import petrol_228c9ad14 from '../img/petrol-0.228c9ad14.svg'
	import petrol_228c9ad110 from '../img/petrol-0.228c9ad110.svg'
	import petrol_228c9ad120 from '../img/petrol-0.228c9ad120.svg'
	import petrol_228c9ad12 from '../img/petrol-0.228c9ad12.svg'
	import petrol_228c9ad130 from '../img/petrol-0.228c9ad130.svg'
	import petrol_228c9ad13 from '../img/petrol-0.228c9ad13.svg'
	import petrol_228c9ad140 from '../img/petrol-0.228c9ad140.svg'

	import strapped from '../img/strapped.7de3ef6a0.svg'
	import strapped_7de3ef6a from '../img/strapped.7de3ef6a.svg'
	import lock from '../img/lock.78d295cf.svg'
	import lock_78d295cf0 from '../img/lock.78d295cf0.svg'
	import carburetor from '../img/carburetor.eeefd8880.svg'
	import carburetor_eeefd888 from '../img/carburetor.eeefd888.svg'

	let FuelProcent = 0
	let maxFuel = 100
	let Greats = 1

	window.vehicleState = {}

	window.vehicleState.speed = (value, gear) => {
		speed = value
		const hudVehGear = document.getElementById('hudvehgear')
		if (hudVehGear) hudVehGear.style.transform = `translateY(${-(13 * 100 - gear * 100)}%)`
	}

	window.vehicleState.maxSpeed = (value) => {
		maxSpeed = value * 1.15
	}

	window.vehicleState.fuel = (value) => {
		fuel = value
		FuelProcent = value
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

	let stopTormoz = false
</script>

<!-- svelte-ignore empty-block -->
{#if $inVehicle && isToggledVehicleHud}
	<div class="hudspeed">
		<div class="speedright">
			<div class="speedometer">
				<div class="speed-text">
					<p class="unit">KMH</p>
					<h1 class="speed-value" style="color: {speed <= 100 ? '#ffffff' : '#ff3541'}">
						{speed < 10 ? `0${speed}` : speed}
					</h1>
				</div>

				<div class="speed-bar" style="--bar-color: {speed <= 100 ? '#6e2192' : '#ff3541'}">
					{#each Array(20) as _, i}
						<div class="segment {(speed / maxSpeed) * 20 > i ? 'active' : ''}"></div>
					{/each}
				</div>
			</div>

			<style>
				.speedometer {
					display: flex;
					flex-direction: column;
					align-items: flex-end;
					color: white;
					font-family: 'Poppins', sans-serif;
				}

				.speed-text {
					display: flex;
					align-items: baseline;
					gap: 6px;
				}

				.speed-value {
					font-size: 3rem;
					font-weight: 700;
					color: #ffffff;
				}

				.unit {
					font-size: 1rem;
					color: #fff;
					font-weight: 500;
					letter-spacing: 1px;
				}

				.speed-bar {
					display: flex;
					gap: 4px;
					margin-top: 10px;
					--bar-color: #00eaff;
				}

				.segment {
					width: 10px;
					height: 18px;
					background: rgba(255, 255, 255, 0.1);
					border-radius: 2px;
					transition:
						background 0.2s,
						box-shadow 0.2s;
				}

				.segment.active {
					background: #00dfeb;
					box-shadow: 0 0 8px #00dfeb;
				}
			</style>

			<div class="caricon">
				<div class="light">
					<img src="https://imgur.com/JaF4Nz8.png" alt="" />
				</div>
				<div class="motor" class:active={engine}>
					<img src="https://imgur.com/pM7HQPZ.png" alt="" />
				</div>
				<div class="doors" class:active={!doors}>
					<img src="https://imgur.com/Q8tkbIr.png" alt="" />
				</div>
			</div>
		</div>

		<div class="fuel">
			<div class="fuel-line-container">
				<div
					class="fuel-line-fill"
					style="
        width: {fuelPercent}%;
        background: {fuelColor};
        box-shadow: 0 0 8px {fuelColor};
      "
				></div>
			</div>
			<p>{Math.floor(fuel)}%</p>
		</div>

		<style>
			.fuel-line-container {
				width: 110px;
				height: 6px;
				background: rgba(255, 255, 255, 0.1);
				border-radius: 4px;
				overflow: hidden;
				margin-top: 6px;
			}

			.fuel-line-fill {
				height: 100%;
				border-radius: 4px;
				transition:
					width 0.3s ease,
					background 0.3s ease;
			}
			.fuel p {
				margin-top: 4px;
				font-size: 0.9rem;
				color: #fff;
				font-weight: 500;
			}
		</style>
	</div>
{/if}
<!-- {#if $inVehicle && isToggledVehicleHud}
    <div>
        
    </div>
{/if} -->
