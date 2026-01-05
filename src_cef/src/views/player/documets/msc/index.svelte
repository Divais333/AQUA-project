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

<div class="msc">
	<div class="msc-header">Identification card</div>
	<div class="msc-subheader">Merryweather</div>

	<div class="msc-photocard">
		<div class="msc-photocard-image" style="background-image: url({gender === 'Мужской' ? Male : Female})" />

		<div class="msc-photocard-name">
			<div class="msc-text">
				<div class="msc-text-title">{'Имя'}</div>
				<div class="msc-text-subtitle">{name}</div>
			</div>

			<div class="msc-text">
				<div class="msc-text-title">Фамилия</div>
				<div class="msc-text-subtitle">{surname}</div>
			</div>
		</div>

		<div class="msc-photocard-jobtitle">
			<div class="msc-text">
				<div class="msc-text-title">{'Должность'}</div>
				<div class="msc-text-subtitle">{rank}</div>
			</div>

			<div class="msc-text">
				<div class="msc-text-title">Жетон</div>
				<div class="msc-text-subtitle">#{pad(cardNO)}</div>
			</div>
		</div>
	</div>
</div>
