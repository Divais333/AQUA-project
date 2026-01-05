<script>
	import { format } from '@api/formatter'
	import { executeClient } from '@api/rage'
	import { accountRedbucks, accountUnique } from '@store/account'
	import { accountAquacoins} from '@store/account'
	export let popupData
	export let SetPopup

	const onBuy = () => {
		if ($accountRedbucks < getPrice(popupData.price, popupData.id, $accountUnique)) return window.notificationAdd(4, 9, `Недостаточно Redbucks Coins!`, 3000)

		SetPopup()
		executeClient('client.donate.buy.set', popupData.id)
	}

	const onBuyAC = () => {
		if ($accountAquacoins < getPrice(popupData.price, popupData.id, $accountUnique)) return window.notificationAdd(4, 9, `Недостаточно Aqua Coins!`, 3000)

		SetPopup()
		executeClient('client.donate.buy.set.ac', popupData.id)
	}

	const getPrice = (price, index, unique) => {
		if (unique && unique.split('_')) {
			let getData = unique.split('_')
			if (getData[0] === 'packages' && Number(getData[1]) === index && Number(getData[2]) === 0) {
				price = Math.round(price * 0.7)
			}
		}
		return price
	}
</script>

<div class="newdonate__info">
	<div class="newdonate__info-block" on:mouseenter on:mouseleave>
		<div class="newdonate__info-left">
			<div class="newdonate__info-mainimg" />
			<div class="newdonate__info-sunduk" style="background-image: url({document.cloud + `donate/personal/${popupData.id + 1}.png`})" />
		</div>
		<div class="newdonate__info-info">
			<div class="newdonate__info-title">{popupData.name}</div>
			<div class="newdonate__info-gray">{'Что входит в набор'}?</div>
			<div class="newdonate__info-nabor">
				{#each popupData.list as text, index}
					<div class="newdonate__info-text"><b>- </b>{text}</div>
				{/each}
			</div>
			<div class="newdonate__button" on:keypress={() => {}} on:click={onBuy}>
				{'Купить за'}
				{format('money', getPrice(popupData.price, popupData.id, $accountUnique))} RB
			</div>
		</div>
	</div>
	<div class="popup__exit">
		<div class="popup__exit_button">ESC</div>
		<div class="popup__exit_text">Закрыть</div>
	</div>
</div>
