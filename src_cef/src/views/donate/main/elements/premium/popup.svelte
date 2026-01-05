<script>
	import { executeClient } from '@api/rage'
	export let popupData
	export let SetPopup
	import { accountSubscribe } from '@store/account'

	const onBuy = () => {
		SetPopup()
		executeClient('client.donate.buy.premium', popupData.id)
	}

	const getPrice = (price, index, unique) => {
		if (!unique) {
			if (0 === index) {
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
			<div class="newdonate__info-sunduk h-premium" style="background-image: url({document.cloud + `donate/status/${popupData.img}.svg`})" />
		</div>
		<div class="newdonate__info-info">
			<div class="newdonate__info-title">{popupData.name}</div>
			<div class="newdonate__info-paragraph">{'Что входит в набор'}?</div>
			<div class="newdonate__info-paragraph">
				{#each popupData.list as text, index}
					<div class="newdonate__info-text"><b>- </b>{text}</div>
				{/each}
			</div>
			<div class="newdonate__button" on:keypress={() => {}} on:click={onBuy}>
				{'Купить за'}
				{getPrice(popupData.price, popupData.id, $accountSubscribe)} RB
			</div>
		</div>
	</div>
	<div class="popup__exit">
		<div class="popup__exit_button">ESC</div>
		<div class="popup__exit_text">Закрыть</div>
	</div>
</div>
