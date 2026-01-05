<script>
	export let SetView
	import { executeClient } from '@api/rage'
	import { accountRedbucks } from '@store/account'
	import { serverDonateDoubleConvert } from '@store/server'

	import ImageShop from './assets/images/menus/shop.png'
	import ImagePackages from './assets/images/menus/packages.png'
	import ImageCases from './assets/images/menus/cases.png'
	import ImagePremium from './assets/images/menus/vips.png'
	import ImageBattlepas from './assets/images/menus/battlepas.png'

	let changeRbBtn = 1000,
		changeCashBtn = Math.round(changeRbBtn * Math.round(1000 * $serverDonateDoubleConvert))

	const onHandleInputTransfer = (value, isRb = false) => {
		value = Math.round(value.replace(/\D+/g, ''))
		if (value < 0) value = 0
		else if (!isRb && value > Math.round(999999 * Math.round(1000 * $serverDonateDoubleConvert))) value = Math.round(999999 * Math.round(1000 * $serverDonateDoubleConvert))
		else if (isRb && value > 999999) value = 999999

		if (!isRb) {
			changeCashBtn = value
			changeRbBtn = Math.round(value / Math.round(1000 * $serverDonateDoubleConvert))
			if (changeRbBtn < 0) changeRbBtn = 0
		} else {
			changeCashBtn = Math.round(value * Math.round(1000 * $serverDonateDoubleConvert))
			changeRbBtn = value
		}
	}

	const onDonate = () => {
		executeClient('client.opendonatesite', 'https://donate.gta5aqua.eu/')
		donatesite = true
	}

	const onExit = () => {
		executeClient('client.closedonatesite')
		donatesite = false
	}

	const HandleKeyDown = (event) => {
		const { keyCode } = event
		if (keyCode !== 27) return
		executeClient('client.closedonatesite')
		if (Popups[SelectPopup]) {
			SelectPopup = ''
			SelectPopupData = null
		} else {
			if (SelectView === 'MainMenu') {
				executeClient('client.donate.close')
			} else SelectView = 'MainMenu'
		}
	}

	const onOpenArmore = () => {
		executeClient('client.armorManager.open')
	}

	const onOpenBattlePass = () => {
		executeClient('client.battlepass.open')
	}

	const onChange = () => {
		if ($accountRedbucks < changeRbBtn) return window.notificationAdd(4, 9, `Недостаточно Redbucks Coins!`, 3000)
		executeClient('client.donate.change', changeRbBtn)
	}
</script>

<div id="newdonate__main-menu">
	<div class="main-menu__main-elements">
		<div class="main-menu__main-element shop" on:keypress={() => {}} on:click={() => SetView('Shop')}>
			<div class="main-menu__main-element-img shop-img blur" style="background-image: url({ImageShop})" />
			<div class="main-menu__main-element-img shop-img" style="background-image: url({ImageShop})" />
			<div class="main-menu__main-element-title">Магазин</div>
			<div class="main-menu__main-element-subtitle">Услуги</div>
			<div class="main-menu__main-element-text">В донат услугах вы можете снять варн, изменить имя и многое другое.</div>
			<div class="main-menu__main-element-button shop-btn" on:keypress={() => {}} on:click={() => SetView('Shop')}>Перейти</div>
		</div>
		<div class="main-menu__main-element cases">
			<div class="main-menu__main-element-img cases-img blur" style="background-image: url({ImageCases})" />
			<div class="main-menu__main-element-img cases-img" style="background-image: url({ImageCases})" />
			<div class="main-menu__main-element-title">Открытие</div>
			<div class="main-menu__main-element-subtitle">Кейсов</div>
			<div class="main-menu__main-element-text">Кейсы с ценными призами внутри, попробуй и тебе обязательно повезёт!</div>
			<div class="main-menu__main-element-button cases-btn" on:keypress={() => {}} on:click={() => SetView('Cases')}>Перейти</div>
		</div>
		<div class="main-menu__main-element premium">
			<div class="main-menu__main-element-img premium-img blur" style="background-image: url({ImagePremium})" />
			<div class="main-menu__main-element-img premium-img" style="background-image: url({ImagePremium})" />
			<div class="main-menu__main-element-title">VIP статус</div>
			<div class="main-menu__main-element-subtitle">Аккаунта</div>
			<div class="main-menu__main-element-text">Вип-статусы имеют неккоторые приемущество перед обычными аккаунтами.</div>
			<div class="main-menu__main-element-button premium-btn" on:keypress={() => {}} on:click={() => SetView('Premium')}>Список VIP - статусов</div>
		</div>
		<div class="main-menu__main-element battlepas">
			<div class="main-menu__main-element-img personal-img" style="background-image: url({ImagePackages})" />
			<div class="main-menu__main-element-title">BATTLEPASS</div>
			<div class="main-menu__main-element-subtitle">Зимний пропуск</div>
			<div class="main-menu__main-element-text">В зимнем пропуске присутствует зимняя одежда и уникальный транспорт!</div>
			<div class="main-menu__main-element-button bp-btn" on:keypress={() => {}} on:click={onOpenBattlePass}>Перейти!</div>
		</div>
		<div class="main-menu__main-element personal">
			<div class="main-menu__main-element-img battlepas-img" style="background-image: url({ImageBattlepas})" />
			<div class="main-menu__main-element-title">DONATE</div>
			<div class="main-menu__main-element-subtitle">Поддержка проекта</div>
			<div class="main-menu__main-element-text">Вы попадаете в личный кабинет где можно поддержать проект!</div>
			<div class="main-menu__main-element-button personal-btn" on:keypress={() => {}} on:click={onDonate}>Перейти!</div>
		</div>
		<div class="main-menu__main-element convert">
			<div class="main-menu__main-element-title">Конвертация</div>
			<div class="main-menu__main-element-subtitle">Валют</div>
			<div class="main-menu__main-element-text">Всегда можно обменять RB на доллары, ведь это так удобно.</div>

			<div class="main-menu__main-element-сhange">
				<div class="main-menu__main-element-сhange-ec">
					1 RB = ${Math.round(1000 * $serverDonateDoubleConvert)}
				</div>

				<div class="main-menu__main-element-сhange-ec-sub">Текущий курс обмена</div>
				<div class="main-menu__main-element-сhange-ec-text">Внимание, после обмена вернуть назад их невозможно.</div>

				<div class="main-menu__main-element-text">RB</div>
				<input
					class="main-menu__main-element-сhange-input"
					bind:value={changeRbBtn}
					on:input={(event) => onHandleInputTransfer(event.target.value, true)}
					placeholder="10"
				/>
				<div class="main-menu__main-element-text">$</div>
				<input class="main-menu__main-element-сhange-input" bind:value={changeCashBtn} on:input={(event) => onHandleInputTransfer(event.target.value)} placeholder="10" />

				<div class="main-menu__main-element-button change-btn" on:keypress={() => {}} on:click={onChange}>Конвертировать</div>
			</div>
		</div>
	</div>
</div>
