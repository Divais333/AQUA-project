<script>
	import { executeClient } from '@api/rage'
	import { format } from '@api/formatter'
	import { charMoney } from '@store/chars.js'
	import './assets/styles/main.sass'
	import './assets/styles/input.sass'
	import InputCustom from '@components/input/index.svelte'
	import { validate } from '@api/validation'
	export let viewData

	const price = viewData.price

	let weddingType = viewData.type // 0 - женить / 1 - развод

	let typeSurname = 0

	let nameInput = ''

	const onBuy = () => {
		if (weddingType == 0) {
			if (nameInput.length === 0) {
				window.notificationAdd(4, 9, `Вы не указали ID или имя человека`, 3000)
				return
			}
			let check
			check = validate('name', nameInput)
			if (/\D/.test(nameInput) && !check.valid) {
				window.notificationAdd(4, 9, check.text, 3000)
				return
			}
		}
		if (price > Number($charMoney)) {
			window.notificationAdd(4, 9, `У Вас не хватает денег`, 3000)
			return
		}
		executeClient('client.wedding.married', nameInput, typeSurname)
	}
</script>

<div class="wedding__blackout" />
<div id="wedding" class:divorce={weddingType == 1}>
	<div class="wedding__header">Агенство <span class="wedding__subtitle">браков</span></div>
	<div class="wedding__subheader">Поженитесь с любимым человеком или разорвите брак</div>

	<div class="wedding__text">Причина посещения</div>
	<div class="wedding__type_buttons">
		<div class="wedding__button_wedding" class:active={weddingType === 0}>
			<span class="wedding__wedding_icon" class:active={weddingType === 0} />Свадьба
		</div>
		<div class="wedding__button_divorce" class:active={weddingType === 1}>
			<span class="wedding__divorce_icon" class:active={weddingType === 1} />Развод
		</div>
	</div>

	{#if weddingType === 0}
		<div class="wedding__text">Выберите фамилию</div>
		<div class="wedding__type_buttons">
			<div class="wedding__button_male" class:active={typeSurname == 0} on:keypress={() => {}} on:click={() => (typeSurname = 0)}>Жениха</div>
			<div class="wedding__button_female" class:active={typeSurname == 1} on:keypress={() => {}} on:click={() => (typeSurname = 1)}>Невесты</div>
			<div class="wedding__button_unselect" class:active={typeSurname == 2} on:keypress={() => {}} on:click={() => (typeSurname = 2)}>Не менять</div>
		</div>

		<div class="wedding__text">Введите имя или ID</div>
		<InputCustom className="wedding" setValue={(value) => (nameInput = value)} value={nameInput} placeholder="Имя или ID" type="text" />
	{/if}

	<div class="wedding__type_buttons_buy">
		<div class="wedding__button" on:keypress={() => {}} on:click={onBuy}>Оплатить</div>
		<div class="wedding__price">
			<div class="wedding__price_title">Стоимость услуги</div>
			<div class="wedding__price_subtitle">${format('money', price)}</div>
		</div>
	</div>
	<div class="wedding__exit">
		<div class="wedding__exit_button">ESC</div>
		<div class="wedding__exit_text">Выйти</div>
	</div>
</div>
