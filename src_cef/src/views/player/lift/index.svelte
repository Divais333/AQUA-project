<script>
	import { executeClient } from '@api/rage'

	import './styles/main.sass'
	export let viewData

	let floors = viewData,
		floor = 0

	const start = () => {
		executeClient('lift', 'start', floor)
	}

	const stop = () => {
		executeClient('lift', 'stop')
	}

	const up = () => {
		floor++
		if (floor == floors.length) {
			floor = floors.length - 1
		}
	}

	const down = () => {
		floor--
		if (floor < 0) {
			floor = 0
		}
	}
</script>

<div id="lift">
	<div class="lift">
		<div class="lift__wrapper">
			<div class="lift__header">
				<div class="lift__header_button" on:keypress={() => {}} on:click={down}>
					<div id="up" class="lift__header_button_up" />
				</div>
				<div class="lift__header_title">{floors[floor]}</div>
				<div class="lift__header_button" on:keypress={() => {}} on:click={up}>
					<div id="button_down" class="lift__header_button_down" />
				</div>
			</div>
			<div class="lift__buttons">
				<div class="lift__buttons_start" on:keypress={() => {}} on:click={start}>Start</div>
				<div class="lift__buttons_stop" on:keypress={() => {}} on:click={stop}>Stop</div>
			</div>
		</div>
	</div>
</div>
