<script>
	import Male from './../assets/images/male.png'
	import Female from './../assets/images/female.png'

	import './assets/sass/main.sass'

	export let gender
	export let name
	export let surname
	export let rank
</script>

<div class="fib-badge">
	<div class="fib-badge-header">F.I.B.</div>

	<div class="fib-badge-photocard">
		<div class="fib-badge-photocard-image" style="background-image: url({gender === 'Мужской' ? Male : Female})" />

		<div class="fib-badge-photocard-name">
			<div class="fib-badge-text">
				<div class="fib-badge-text-title">{'Имя'}</div>
				<div class="fib-badge-text-subtitle">{name}</div>
			</div>

			<div class="fib-badge-text">
				<div class="fib-badge-text-title">Фамилия</div>
				<div class="fib-badge-text-subtitle">{surname}</div>
			</div>
		</div>
	</div>

	<div class="fib-badge-text">
		<div class="fib-badge-text-title">{'Должность'}</div>
		<div class="fib-badge-text-subtitle">{rank}</div>
	</div>
</div>
