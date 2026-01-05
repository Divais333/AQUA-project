<script>
	import Male from './../assets/images/male.png'
	import Female from './../assets/images/female.png'

	import './assets/sass/main.sass'

	export let gender
	export let name
	export let surname
	export let rank
	export let cardNO

	const pad = (str, max = 6) => {
		str = str.toString()
		return str.length < max ? pad('0' + str, max) : str
	}
</script>

<div class="army">
	<div class="army-header">San Andreas Nation Guard</div>
	<div class="army-subheader">Sang</div>

	<div class="army-photocard">
		<div class="army-photocard-image" style="background-image: url({gender === 'Мужской' ? Male : Female})" />

		<div class="army-photocard-name">
			<div class="army-text">
				<div class="army-text-title">{'Имя'}</div>
				<div class="army-text-subtitle">{name}</div>
			</div>

			<div class="army-text">
				<div class="army-text-title">Фамилия</div>
				<div class="army-text-subtitle">{surname}</div>
			</div>
		</div>

		<div class="army-photocard-jobtitle">
			<div class="army-text">
				<div class="army-text-title">{'Должность'}</div>
				<div class="army-text-subtitle">{rank}</div>
			</div>

			<div class="army-text">
				<div class="army-text-title">{'Жетон'}</div>
				<div class="army-text-subtitle">#{pad(cardNO)}</div>
			</div>
		</div>
	</div>
</div>
