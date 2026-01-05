<script>
	import { format } from '@api/formatter'
	import { getPng } from './data'

	export let onSelectedViewBusiness

	import { executeClientToGroup } from '@api/rage'
	executeClientToGroup('business.loadStats')

	import LoaderSmall from './../../loadersmall.svelte'
	import { Loc } from '@api/localization_cef'
	let isLoad = false

	let data = []

	const initTime = (jsonStats, jsonProducts, jsonUsers) => {
		data = JSON.parse(jsonProducts)

		isLoad = true
	}

	import { addListernEvent } from '@api/functions'
	addListernEvent('phoneBusinessStatsInit', initTime)
	import { fade } from 'svelte/transition'
</script>

{#if !isLoad}
	<LoaderSmall />
{:else}
	<div class="newphone__rent_list" in:fade>
		<div class="newphone__project_title w-100 fs-18">
			{$Loc('IPAD-BIZ-TOP-PRODUCTS')}:
		</div>
		{#each data as item, index}
			<div class="newphone__rent_none hover">
				<div class="box-column">
					<div class="box-flex">
						<div class="violet">{item.name}</div>
					</div>
					<div class="gray">
						{$Loc('IPAD-BIZ-PLACE')}: <span class="violet">{index + 1}</span>
					</div>
					<div class="gray mt-5">
						{$Loc('IPAD-BIZ-PROFIT')}:
						<span class="green">${format('money', item.price)}</span>
					</div>
				</div>
				<div class="newphone__rent_noneimage person" style="background-image: url({getPng(item.productType, item.name, item.itemId)})"></div>
			</div>
		{/each}
		<div class="violet box-center m-top10" on:click={() => onSelectedViewBusiness('Menu')}>
			{$Loc('IPAD-BIZ-BACK')}
		</div>
	</div>
{/if}
