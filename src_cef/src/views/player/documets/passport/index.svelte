<script>
	import Male from './../assets/images/male.png'
	import Female from './../assets/images/female.png'

	import './assets/sass/main.sass'

	export let gender
	export let name
	export let surname
	export let dateReg
	export let cardNO
	export let lic

	const pad = (str, max = 6) => {
		str = str.toString()
		return str.length < max ? pad('0' + str, max) : str
	}
</script>

<div class="passport">
	<div class="passport-header">
		Id card <span class="passport-header-no">#{pad(cardNO)}</span>
	</div>

	<div class="passport-photocard">
		<div class="passport-photocard-image" style="background-image: url({gender === 'Мужской' ? Male : Female})" />

		<div class="passport-photocard-name">
			<div class="passport-text">
				<div class="passport-text-title">{'Имя'}</div>
				<div class="passport-text-subtitle">{name}</div>
			</div>

			<div class="passport-text">
				<div class="passport-text-title">{'Пол'}</div>
				<div class="passport-text-subtitle">{gender}</div>
			</div>
		</div>

		<div class="passport-photocard-name-two">
			<div class="passport-text">
				<div class="passport-text-title">Фамилия</div>
				<div class="passport-text-subtitle">{surname}</div>
			</div>

			<div class="passport-text">
				<div class="passport-text-title">{'Дата прибытия'}</div>
				<div class="passport-text-subtitle">{dateReg}</div>
			</div>
		</div>
	</div>

	<div class="passport-licenses">
		<div class="passport-licenses-box" class:active={Boolean(lic[0]) == true}>
			<span class="documents__icons-moto" />
		</div>
		<div class="passport-licenses-box" class:active={Boolean(lic[1]) == true}>
			<span class="documents__icons-car" />
		</div>
		<div class="passport-licenses-box" class:active={Boolean(lic[2]) == true}>
			<span class="documents__icons-truck" />
		</div>
		<div class="passport-licenses-box" class:active={Boolean(lic[3]) == true}>
			<span class="documents__icons-boat" />
		</div>
		<div class="passport-licenses-box" class:active={Boolean(lic[4]) == true}>
			<span class="documents__icons-helipad" />
		</div>
		<div class="passport-licenses-box" class:active={Boolean(lic[5]) == true}>
			<span class="documents__icons-plane" />
		</div>
		<div class="passport-licenses-box" class:active={Boolean(lic[6]) == true}>
			<span class="documents__icons-gun" />
		</div>
		<div class="passport-licenses-box" class:active={Boolean(lic[7]) == true}>
			<span class="documents__icons-medical" />
		</div>
		<div class="passport-licenses-box" class:active={Boolean(lic[8]) == true}>
			<span class="documents__icons-health" />
		</div>
	</div>
</div>
