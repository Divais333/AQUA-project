<script>
	import { executeClient } from '@api/rage'
	export let model
	export let owner

	let value = ''
</script>

<h1>{'База номеров'}</h1>
<div class="elements">
	<input bind:value maxLength="8" placeholder={'Номер'} />
	<div class="button" on:click={() => executeClient('client:pcMenuInput', 'checkNumber', value)}>
		{'Пробить'}
	</div>

	<p>{'МАРКА'}: <span>{model}</span></p>
	<p>{'ВЛАДЕЛЕЦ'}: <span>{owner}</span></p>
</div>
