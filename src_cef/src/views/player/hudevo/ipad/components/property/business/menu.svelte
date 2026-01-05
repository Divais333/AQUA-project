<script>
	import { format } from '@api/formatter'
	export let selectedId

	import { executeClient, executeClientAsyncToGroup, executeClientToGroup } from '@api/rage'
	import { addListernEvent, hasJsonStructure } from '@api/functions'
	import { Loc } from '@api/localization_cef'

	let stats = {}
	let isOrder = false
	let isProductList = false

	const updateData = () => {
		executeClientAsyncToGroup('business.getStats').then((result) => {
			if (hasJsonStructure(result)) stats = JSON.parse(result)
		})
		executeClientAsyncToGroup('business.getOrders').then((result) => {
			if (hasJsonStructure(result)) {
				result = JSON.parse(result)
				isOrder = result.length > 0
			}
		})

		executeClientAsyncToGroup('business.getProducts').then((result) => {
			if (hasJsonStructure(result)) {
				result = JSON.parse(result)
				isProductList = result.length > 1
			}
		})
	}
	updateData()
	addListernEvent('phoneBusinessUpdate', updateData)

	export let onSelectedViewBusiness
	export let onSelectedView

	const onSell = () => {
		if (!window.loaderData.delay('business.sell', 1.5)) return

		executeClientToGroup('business.sell')
	}
	import { fade } from 'svelte/transition'
</script>

<div class="newphone__rent_list" in:fade>
	<div class="newphone__rent_none hover">
		<div class="box-column">
			<div class="box-flex">
				<div class="violet">{$Loc('IPAD-BIZ-TITLE')} #{selectedId}</div>
			</div>
			<div class="gray">
				{$Loc('IPAD-BIZ-PROFIT-TODAY')}:
				<div class="green">
					${format('money', Math.round(stats.pribil - stats.zatratq))}
				</div>
			</div>
			<div class="gray mt-5">
				{$Loc('IPAD-BIZ-ON-ACCOUNT')}:
				<div class="green">${format('money', stats.cash)}</div>
			</div>
		</div>
		<div class="newphone__rent_noneimage business"></div>
	</div>

	<div class="newphone__project_button property" on:click={() => onSelectedViewBusiness('Stocks')}>
		{$Loc('IPAD-BIZ-STOCK')}
	</div>
	{#if isOrder}
		<div class="newphone__project_button property" on:click={() => onSelectedViewBusiness('Orders')}>
			{$Loc('IPAD-BIZ-ACTIVE-ORDERS')}
		</div>
	{/if}
	<div class="newphone__project_button property" on:click={() => onSelectedViewBusiness('Stats')}>
		{$Loc('IPAD-BIZ-STATS-MONTH')}
	</div>
	{#if isProductList}
		<div class="newphone__project_button property" on:click={() => onSelectedViewBusiness('TopOrders')}>
			{$Loc('IPAD-BIZ-PURCHASE-RATING')}
		</div>
	{/if}
	<div class="newphone__project_button property" on:click={() => onSelectedViewBusiness('TopClients')}>
		{$Loc('IPAD-BIZ-BUYERS-RATING')}
	</div>
	<div class="newphone__project_button property" on:click={() => executeClient('gps.pointDefault', 'biz')}>
		{$Loc('IPAD-BIZ-SHOW-ON-MAP')}
	</div>
	<div class="newphone__project_button" on:click={onSell}>
		{$Loc('IPAD-BIZ-SELL-FOR')} ${format('money', stats.sellPrice)}
	</div>
	<div class="violet box-center m-top10" on:click={() => onSelectedView()}>
		{$Loc('IPAD-BIZ-BACK')}
	</div>
</div>
