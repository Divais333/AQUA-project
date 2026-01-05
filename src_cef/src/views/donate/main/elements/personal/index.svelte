<script>
	import { format } from '@api/formatter'
	import { accountUnique } from '@store/account'

	export let SetPopup

	const onToServer = (item) => {
		SetPopup('PopupDpPopup', item)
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

	let isLoad = false

	import { executeClientAsync } from '@api/rage'

	let shopList = [
		{
			id: 0,
			name: 'На ход ноги',
			desc: '',
			price: 3999,
			list: []
		},
		{
			id: 1,
			name: 'Стартовый набор #1',
			desc: '',
			price: 99,
			list: []
		},
		{
			id: 2,
			name: 'Стартовый набор #2',
			desc: '',
			price: 199,
			list: []
		},
		{
			id: 3,
			name: 'Стартовый набор #3',
			desc: '',
			price: 299,
			list: []
		},
		{
			id: 4,
			name: 'Стартовый набор #4',
			desc: '',
			price: 399,
			list: []
		},
		{
			id: 5,
			name: 'Стартовый набор #5',
			desc: '',
			price: 499,
			list: []
		}
	]
	executeClientAsync('donate.getPack').then((result) => {
		if (result && typeof result === 'string') {
			shopList = JSON.parse(result)

			isLoad = true
		}
	})
</script>

{#if isLoad}
	<div id="newdonate__shop">
		<div class="shop-elements">
			{#each shopList as item, index}
				<div class="shop-element">
					<div class="shop-element-img blur" style="background-image: url({document.cloud + `donate/personal/${item.id + 1}.png`})" />
					<div class="shop-element-img" style="background-image: url({document.cloud + `donate/personal/${item.id + 1}.png`})" />

					<div class="shop-element-title">{item.name}</div>

					<div class="shop-element-text">{item.desc}</div>

					<div class="shop-element-button" on:keypress={() => {}} on:click={() => onToServer(item)}>
						{'Купить за'}
						{format('money', getPrice(item.price, index, $accountUnique))} RB
					</div>
				</div>
			{/each}
		</div>
	</div>
{/if}
