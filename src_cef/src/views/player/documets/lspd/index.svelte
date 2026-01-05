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

<div class="lspd">
	<div class="lspd-photocard">
		<div class="lspd-photocard-image" style="background-image: url({gender === 'Мужской' ? Male : Female})" />

		<div class="lspd-photocard-name">
			<div class="lspd-text">
				<div class="lspd-text-title">{'Имя'}</div>
				<div class="lspd-text-subtitle">{name}</div>
			</div>

			<div class="lspd-text">
				<div class="lspd-text-title">Фамилия</div>
				<div class="lspd-text-subtitle">{surname}</div>
			</div>
		</div>
	</div>

	<div class="lspd-text">
		<div class="lspd-text-title">{'Должность'}</div>
		<div class="lspd-text-subtitle">{rank}</div>
	</div>

	<div class="lspd-text">
		<div class="lspd-text-title">{'Жетон'}</div>
		<div class="lspd-text-subtitle">#{pad(cardNO)}</div>
	</div>
</div>
