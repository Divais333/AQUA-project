<script>
	export let isSendCreator = false
	import { executeClient } from '@api/rage'
	import { gender, FirstName, LastName } from '@store/customization'
	import { selectIndex } from './../store.js'
	import Appearance from './elements/appearance/index.svelte'
	import Characteristics from './elements/characteristics/index.svelte'
	import Info from './elements/info/index.svelte'
	import Clothes from './elements/clothes/index.svelte'
	import CreateNewCustomization from '@store/random/index.js'
	import { validate } from '@api/validation'
	import PopupConfirm from '../../confirm/index.svelte'

	let elemetsId = 0

	const elemetsSettings = [
		{
			elemets: Info,
			title: 'Наследственность',
			icon: 'auth-hzcheeto',
			desc: 'Выберите родителей своего персонажа, схожесть с одним из них и желаемый тон кожи.'
		},
		{
			elemets: Characteristics,
			title: 'Лицо',
			icon: 'auth-smile',
			desc: 'Настройте лицо своему персонажу максимально подробно: от лба и до формы подбородка!'
		},
		{
			elemets: Appearance,
			title: 'Особенности',
			icon: 'auth-brush',
			desc: 'Украсьте своего персонажа уникальными особенностями, подобрав цвет глаз, наличие веснушек, брови и не только!'
		},
		{
			elemets: Clothes,
			title: 'Комплекты одежды',
			icon: 'auth-shirt',
			desc: 'Тут вы можете выбрать Пол,Цвет кожи своему персонажу'
		}
		//{elemets: <ExportChar />, "title": "Эскпорт персонажа","icon": "character-file-chart", desc: "Тут вы можете выбрать Пол,Цвет кожи своему персонажу"}
	]

	const onSelectCategory = (index) => {
		elemetsId = index
		executeClient('client.characters.customization.updateCam', 'hat')
	}

	const MouseUse = (toggled) => {
		executeClient('client.camera.toggled', toggled)
	}

	let isCreate = false

	const resolveSlotIndex = () => {
		const storeSlot = $selectIndex
		if (typeof storeSlot === 'number' && storeSlot >= 0) return storeSlot
		const fallbackSlot = typeof window !== 'undefined' && window.customization && typeof window.customization.selectedSlot === 'number' ? window.customization.selectedSlot : 0
		return fallbackSlot >= 0 ? fallbackSlot : 0
	}

	const onCreate = () => {
		if (isCreate) return
		if (!isSendCreator) {
			let check

			check = validate('name', $FirstName)
			if (!check.valid) {
				window.notificationAdd(4, 9, check.text, 3000)
				return
			}

			check = validate('surname', $LastName)
			if (!check.valid) {
				window.notificationAdd(4, 9, check.text, 3000)
				return
			}
		}
		const targetSlot = resolveSlotIndex()
		if ($selectIndex !== targetSlot) selectIndex.set(targetSlot)
		isCreate = true
		executeClient('client.characters.customization.create', targetSlot, $FirstName, $LastName, $gender)
	}

	const onKeyUp = (event) => {
		const { keyCode } = event

		if (keyCode == 13) {
			onCreate()
		}
	}

	const onError = (text) => {
		isCreate = false
		window.notificationAdd(4, 9, text, 3000)
	}

	window.events.addEvent('cef.customization.error', onError)

	import { onDestroy } from 'svelte'
	onDestroy(() => {
		window.events.removeEvent('cef.customization.error', onError)
	})

	let isPopupConfirmed = false

	const onClickRandom = () => {
		CreateNewCustomization($gender)
		onPopupToogle()
	}

	const onPopupToogle = () => {
		isPopupConfirmed = !isPopupConfirmed
	}
</script>

<svelte:window on:keyup={onKeyUp} />
{#if isPopupConfirmed}
	<PopupConfirm {onClickRandom} {onPopupToogle} />
{/if}
<div class="auth__center">
	<div class="auth__buttons" style="justify-content: center;" on:mouseenter={() => MouseUse(false)} on:mouseleave={() => MouseUse(true)}>
		<div class="main__button main_button_size_large" style="margin-right: 0" on:click={onCreate}>
			<div class="main__button_left box-center">{'Создать'}</div>
			<div class="main__button_right box-center">
				<div class="main__button_square box-center">
					<span class="auth-arrow" />
				</div>
			</div>
		</div>
	</div>
</div>
<div class="auth__customisation_center">
	<div class="auth__customization">
		<div class="auth__customization_characteristics" on:mouseenter={() => MouseUse(false)} on:mouseleave={() => MouseUse(true)}>
			<div class="auth__customization_header">{elemetsSettings[elemetsId].title}</div>

			<svelte:component this={elemetsSettings[elemetsId].elemets} />
		</div>

		<div class="auth__customization_categories" on:mouseenter={() => MouseUse(false)} on:mouseleave={() => MouseUse(true)}>
			{#each elemetsSettings as item, index}
				<div class="auth__customization_categorie" on:click={() => onSelectCategory(index)} class:active={elemetsId == index}>
					<span class={item.icon}></span>
				</div>
			{/each}
			<div class="auth__customization_categorie" on:click={() => (isPopupConfirmed = true)}>
				<span class="auth-random"></span>
			</div>
			{#if false}
				<div class="auth__customization_categorie" title="Перенос внешности с Classic">
					<span class="auth-person"></span>
				</div>
			{/if}
		</div>
	</div>
</div>
