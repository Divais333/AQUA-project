<script>
	import './assets/main.sass'
	import { fade } from 'svelte/transition'
	import { executeClient } from '@api/rage'
	import MainMenu from './mainmenu.svelte'
	import Header from './header.svelte'
	import Shop from './elements/shop/index.svelte'
	import Personal from './elements/personal/index.svelte'

	import Roulette from './elements/roulette/index.svelte'
	import Cases from './elements/roulette/list.svelte'

	import Premium from './elements/premium/index.svelte'

	let Views = {
		MainMenu,
		Shop,
		Personal,
		Roulette,
		Cases,
		Premium
	}
	let SelectView = 'MainMenu'

	const SetView = (view) => {
		SelectView = view
	}

	import PopupPremium from './elements/premium/popup.svelte'
	import PopupPayment from './popup/popuppayment.svelte'
	import PopupDpPopup from './elements/personal/dpPopup.svelte'
	import PopupPPopup from './elements/shop/pPopup.svelte'
	import PopupCPopup from './elements/shop/cPopup.svelte'
	import PopupNomer from './popup/popupnomer.svelte'
	import PopupSim from './popup/popupsim.svelte'

	let Popups = {
		PopupPremium,
		PopupDpPopup,
		PopupPPopup,
		PopupSim,
		PopupPayment,
		PopupCPopup,
		PopupNomer
	}

	let SelectPopup = ''
	let SelectPopupData = null
	let AreaPopup = false

	const SetPopup = (popup = null, data = null) => {
		if (popup === -1 && AreaPopup) return
		SelectPopupData = data
		SelectPopup = popup
	}

//	addListernEvent('client.donate.setCases', () => {
//		SetView ('Cases');
//	})

	const HandleKeyDown = (event) => {
		const { keyCode } = event
		if (keyCode !== 27) return
		if (Popups[SelectPopup]) {
			SelectPopup = ''
			SelectPopupData = null
		} else {
			if (SelectView === 'MainMenu') {
				executeClient('client.donate.close')
			} else SelectView = 'MainMenu'
		}
	}

	let isLoad = false
	const getData = () => {
		isLoad = true
	}

	executeClient('client.donate.load')
	import { addListernEvent } from '@api/functions'
	addListernEvent('donate.init', getData)
</script>

<svelte:window on:keyup={HandleKeyDown} />

{#if isLoad}
	{#if Popups[SelectPopup]}
		<div id="newdonate__popup" class:active={Popups[SelectPopup]} on:keypress={() => {}} on:click={() => SetPopup(-1)} in:fade={{ duration: 250 }} out:fade={{ duration: 200 }}>
			<svelte:component
				this={Popups[SelectPopup]}
				{SetPopup}
				popupData={SelectPopupData}
				on:mouseenter={(e) => (AreaPopup = true)}
				on:mouseleave={(e) => (AreaPopup = false)}
			/>
		</div>
	{/if}

	<div id="donate" class:popupOpened={Popups[SelectPopup]}>
		<div class="donate">
			<svelte:component this={Header} title="Донат-меню" />

			<svelte:component this={Views[SelectView]} {SetView} {SetPopup} isPopup={Popups[SelectPopup]} />
		</div>
	</div>
{/if}
