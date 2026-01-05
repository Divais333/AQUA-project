<script>
	import Male from './../assets/images/male.png'
	import Female from './../assets/images/female.png'

	import './assets/sass/main.sass'

	export let gender
	export let name
	export let surname
	export let cardNO
	export let rank

	const pad = (str, max = 6) => {
		str = str.toString()
		return str.length < max ? pad('0' + str, max) : str
	}
</script>

<div class="goverment">
	<div class="goverment-header">Los-Santos Gov</div>
	<div class="goverment-subheader">Identification card</div>

	<div class="goverment-photocard">
		<div class="goverment-photocard-image" style="background-image: url({gender === 'Мужской' ? Male : Female})" />

		<div class="goverment-photocard-name">
			<div class="goverment-text">
				<div class="goverment-text-title">Card NO.</div>
				<div class="goverment-text-subtitle">#{pad(cardNO)}</div>
			</div>
			<div class="goverment-text">
				<div class="goverment-text-title">Ранг</div>
				<div class="goverment-text-subtitle">{rank}</div>
			</div>
		</div>
	</div>

	<div class="goverment-photocard-stats">
		<div class="goverment-text">
			<div class="goverment-text-title">{'Имя'}</div>
			<div class="goverment-text-subtitle">{name}</div>
		</div>

		<div class="goverment-text">
			<div class="goverment-text-title">Фамилия</div>
			<div class="goverment-text-subtitle">{surname}</div>
		</div>

		<div class="goverment-text">
			<div class="goverment-text-title">{'Место жительства'}</div>
			<div class="goverment-text-subtitle">Los Santos</div>
		</div>
	</div>
</div>
