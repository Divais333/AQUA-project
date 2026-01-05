<script>
	import { executeClientToGroup, executeClientAsyncToGroup } from '@api/rage'
	import { addListernEvent, hasJsonStructure } from '@api/functions'
	import { getPrefix } from './../data'
	import { Loc } from '@api/localization_cef'
	import { get } from 'svelte/store'

	export let selectedProductName
	export let onSelectedViewProduct

	let product = {}

	const updateData = () => {
		executeClientAsyncToGroup('business.getProduct', selectedProductName).then((result) => {
			if (hasJsonStructure(result)) product = JSON.parse(result)
		})
	}
	updateData()
	addListernEvent('phoneBusinessUpdate', updateData)

	let bizType = 0
	executeClientAsyncToGroup('business.getType').then((result) => {
		bizType = result
	})

	let price

	const onSelect = () => {
		if (!window.loaderData.delay('business.extraCharge', 1.5)) return

		const value = Number(price)

		if (product.minPrice > value || value > product.maxPrice) {
			window.notificationAdd(
				4,
				9,
				`${get(Loc)('IPAD-BIZ-MARKUP-ERROR')} ${product.minPrice}${getPrefix(selectedProductName, bizType)} ${get(Loc)('IPAD-BIZ-AND-MORE-THAN')} ${product.maxPrice}${getPrefix(selectedProductName, bizType)}`,
				3000
			)
			return
		}

		executeClientToGroup('business.extraCharge', selectedProductName, value)
	}

	const onSelectBack = () => {
		onSelectedViewProduct('Item')
	}
	import { fade } from 'svelte/transition'
	import { onInputFocus, onInputBlur } from '@views/player/hudevo/phonenew/data'

	import { onDestroy } from 'svelte'
	onDestroy(() => {
		onInputBlur()
	})
</script>

<div class="newphone__rent_list" in:fade>
	<div class="newphone__project_title w-100 fs-18">
		{$Loc('IPAD-BIZ-ENTER-MARKUP-FROM')}
		{product.minPrice}{getPrefix(selectedProductName, bizType)} {$Loc('IPAD-BIZ-TO')} {product.maxPrice}{getPrefix(selectedProductName, bizType)}:
	</div>
	<input type="text" class="newphone__ads_input mb-0" placeholder={$Loc('IPAD-BIZ-ENTER-MARKUP')} bind:value={price} on:focus={onInputFocus} on:blur={onInputBlur} />
	<div class="newphone__project_button auction" on:click={onSelect}>
		{$Loc('IPAD-BIZ-UPDATE')}
	</div>
	<div class="violet box-center m-top10" on:click={onSelectBack}>
		{$Loc('IPAD-BIZ-BACK')}
	</div>
</div>
