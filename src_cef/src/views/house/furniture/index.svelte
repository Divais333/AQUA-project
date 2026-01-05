<script>
	import { executeClient } from '@api/rage'
	import { format } from '@api/formatter'
	import './main.sass'
	import { ItemType, itemsInfo } from '@json/itemsInfo.js'

	export let viewData

	if (!viewData) viewData = []

	$: if (viewData && typeof viewData === 'string') {
		viewData = JSON.parse(viewData)
	}

	const onBuy = (furniture, type = 0) => {
		if (!window.loaderData.delay('furniture.buy', 1)) return

		executeClient('client.furniture.buy', furniture.name, type)
	}

	const onExit = () => {
		executeClient('client.furniture.close')
	}

	const onKeyUp = (event) => {
		switch (event.which) {
			case 27:
				onExit()
				break
		}
	}

	const getItem = (item) => {
		if (itemsInfo[item]) {
			return itemsInfo[item]
		}
		return {
			Name: '',
			icon: '',
			Type: '',
			Text: '',
			functionType: 0
		}
	}
</script>

<svelte:window on:keyup={onKeyUp} />
<!--
    <HousePopup/>
-->
<div id="furniture">
	<div class="furniture">
		<div class="house__header">Мебельный <b>магазин</b></div>
		<div class="house__furniture">
			{#each viewData as furniture}
				<div class="house__furniture_item">
					<div class="house__furniture_element">
						<div class="box-between">
							<div class="box-column">
								<div class="house__furniture_title">{furniture.name}</div>
								<div class="house__furniture_items">
									{#if furniture.items}
										{#each furniture.items as itemData}
											<div class="box-flex">
												<div
													class="house__furniture_smallimage"
													style="background-image: url({document.cloud + 'inventoryItems/items' + `/${itemData.itemId}.png`})"
												/>
												<div class="house__furniture_text">
													{itemData.price}
													{getItem(itemData.itemId).Name}
												</div>
											</div>
										{/each}
									{/if}
								</div>
								<div class="house__furniture_text money">
									${format('money', furniture.price)}
								</div>
							</div>
							<div class="house__furniture_image" style="background-image: url({document.cloud + 'inventoryItems/furniture' + `/${furniture.model}.png`});" />
						</div>
					</div>
					<div class="box-between">
						<div class="house__element_button" on:keypress={() => {}} on:click={() => onBuy(furniture)}>Купить</div>
						<div class="house__element_button_craft" on:keypress={() => {}} on:click={() => onBuy(furniture, 1)}>Скрафтить самому</div>
					</div>
				</div>
			{/each}
		</div>
		<div class="furniture__exit" on:keypress={() => {}} on:click={onExit}>
			<div class="furniture__exit_button">ESC</div>
			<div class="furniture__exit_text">Закрыть</div>
		</div>
	</div>
</div>
