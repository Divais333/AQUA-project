<script>
	import Male from './../assets/images/male.png'
	import Female from './../assets/images/female.png'

	import './assets/sass/main.sass'

	export let gender
	export let name
	export let surname
	export let rank
</script>

<div class="fib">
	<div class="fib-photocard">
		<div class="fib-photocard-image" style="background-image: url({gender === 'Мужской' ? Male : Female})" />

		<div class="fib-photocard-name">
			<div class="fib-text">
				<div class="fib-text-title">{'Имя'}</div>
				<div class="fib-text-subtitle">{name}</div>
			</div>

			<div class="fib-text">
				<div class="fib-text-title">Фамилия</div>
				<div class="fib-text-subtitle">{surname}</div>
			</div>
		</div>
	</div>

	<div class="fib-text">
		<div class="fib-text-title">{'Должность'}</div>
		<div class="fib-text-subtitle">{rank}</div>
	</div>
</div>
