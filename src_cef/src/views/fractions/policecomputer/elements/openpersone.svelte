<script>
	import { executeClient } from '@api/rage'
	export let fname
	export let lname
	export let pass
	export let fraction_name
	export let phonenumber
	export let gender
	export let lvl
	export let lic
	export let houseInfo

	let value = ''
</script>

<h1>{'База данных'}</h1>
<div class="elements">
	<input bind:value type="text" maxLength="30" placeholder={'Паспорт/Имя_Фамилия'} />
	<div class="button" on:click={() => executeClient('client:pcMenuInput', 'checkPerson', value)}>
		{'Пробить'}
	</div>

	<p>{'Имя'}: <span>{fname}</span></p>
	<p>{'Фамилия'}: <span>{lname}</span></p>
	<p>{'Паспорт'}: <span>{pass}</span></p>
	<p>
		{'Фракция'}:
		<span>{fraction_name !== undefined ? fraction_name : ''}</span>
	</p>
	<p>{'Номер телефона'}: <span>{phonenumber}</span></p>
	<p>{'Пол'}: <span>{gender}</span></p>
	<p>{'Ур. Розыска'}: <span>{lvl}</span></p>
	<p>{'Список лицензий'}: <span>{lic}</span></p>
	<p>{'Дом'}: <span>{houseInfo}</span></p>
</div>
