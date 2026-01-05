<script>
	import Male from './../assets/images/male.png'
	import Female from './../assets/images/female.png'

	import './assets/sass/main.sass'

	export let gender
	export let name
	export let surname
	export let cardNO

	const pad = (str, max = 6) => {
		str = str.toString()
		return str.length < max ? pad('0' + str, max) : str
	}
</script>

<div class="ems">
	<div class="ems-header">Emergency Medical Services</div>
	<div class="ems-subheader">Ems</div>

	<div class="ems-photocard">
		<div class="ems-photocard-image" style="background-image: url({gender === 'Мужской' ? Male : Female})" />

		<div class="ems-photocard-name">
			<div class="ems-text">
				<div class="ems-text-title">{'Имя'}</div>
				<div class="ems-text-subtitle">{name}</div>
			</div>

			<div class="ems-text">
				<div class="ems-text-title">Фамилия</div>
				<div class="ems-text-subtitle">{surname}</div>
			</div>
		</div>

		<div class="ems-photocard-jobtitle">
			<div class="ems-text">
				<div class="ems-badge-text-title">
					{'Место жительства'}
				</div>
				<div class="ems-badge-text-subtitle">Los Santos</div>
			</div>

			<div class="ems-text">
				<div class="ems-text-title">Card NO.</div>
				<div class="ems-text-subtitle">{pad(cardNO)}</div>
			</div>
		</div>
	</div>
</div>
