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
				<div class="violet">{$Loc('PHONE-BUSINESS-TITLE')} #{selectedId}</div>
			</div>
			<div class="gray">
				{$Loc('PHONE-BUSINESS-TODAY-PROFIT')}:
				<div class="green">
					${format('money', Math.round(stats.pribil - stats.zatratq))}
				</div>
			</div>
			<div class="gray mt-5">
				{$Loc('PHONE-BUSINESS-BALANCE')}:
				<div class="green">${format('money', stats.cash)}</div>
			</div>
		</div>
		<div class="newphone__rent_noneimage business"></div>
	</div>

	<div class="newphone__project_button property" on:click={() => onSelectedViewBusiness('Stocks')}>
		{$Loc('PHONE-BUSINESS-WAREHOUSE')}
	</div>
	{#if isOrder}
		<div class="newphone__project_button property" on:click={() => onSelectedViewBusiness('Orders')}>
			{$Loc('PHONE-BUSINESS-ACTIVE-ORDERS')}
		</div>
	{/if}
	<div class="newphone__project_button property" on:click={() => onSelectedViewBusiness('Stats')}>
		{$Loc('PHONE-BUSINESS-MONTH-STATS')}
	</div>
	{#if isProductList}
		<div class="newphone__project_button property" on:click={() => onSelectedViewBusiness('TopOrders')}>
			{$Loc('PHONE-BUSINESS-TOP-PRODUCTS')}
		</div>
	{/if}
	<div class="newphone__project_button property" on:click={() => onSelectedViewBusiness('TopClients')}>
		{$Loc('PHONE-BUSINESS-TOP-CLIENTS')}
	</div>
	<div class="newphone__project_button property" on:click={() => executeClient('gps.pointDefault', 'biz')}>
		{$Loc('PHONE-PROPERTY-SHOW-MAP')}
	</div>
	<div class="newphone__project_button" on:click={onSell}>
		{$Loc('PHONE-PROPERTY-SELL-FOR')} ${format('money', stats.sellPrice)}
	</div>
	<div class="violet box-center m-top10" on:click={() => onSelectedView()}>
		{$Loc('PHONE-BTN-BACK')}
	</div>
</div>
