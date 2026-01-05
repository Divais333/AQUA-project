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

<div class="lsnews">
	<div class="lsnews-header">Press Services</div>
	<div class="lsnews-subheader">Weazle News</div>

	<div class="lsnews-photocard">
		<div class="lsnews-photocard-image" style="background-image: url({gender === 'Мужской' ? Male : Female})" />

		<div class="lsnews-photocard-name">
			<div class="lsnews-text">
				<div class="lsnews-text-title">{'Имя'}</div>
				<div class="lsnews-text-subtitle">{name}</div>
			</div>

			<div class="lsnews-text">
				<div class="lsnews-text-title">Фамилия</div>
				<div class="lsnews-text-subtitle">{surname}</div>
			</div>
		</div>

		<div class="lsnews-photocard-jobtitle">
			<div class="lsnews-text">
				<div class="lsnews-badge-text-title">
					{'Место жительства'}
				</div>
				<div class="lsnews-badge-text-subtitle">Los Santos</div>
			</div>

			<div class="lsnews-text">
				<div class="lsnews-text-title">Card NO.</div>
				<div class="lsnews-text-subtitle">{pad(cardNO)}</div>
			</div>
		</div>
	</div>
</div>
