<script>
	import { executeClient } from '@api/rage'
	let value = ''
</script>

<h1>{'Снять с розыска'}</h1>
<div class="elements">
	<input bind:value maxLength="30" placeholder={'Паспорт/Имя_Фамилия'} />
	<div class="button" on:click={() => executeClient('client:pcMenuInput', 'clearWantedLvl', value)}>
		{'Очистить розыск'}
	</div>
</div>
