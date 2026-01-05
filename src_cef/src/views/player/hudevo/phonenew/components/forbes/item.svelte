<script>
	import { executeClientAsyncToGroup } from '@api/rage'
	import { format } from '@api/formatter'
	import { Loc } from '@api/localization_cef'

	export let selectIndex
	export let onSelectIndex

	let selectItem = {}

	executeClientAsyncToGroup('forbes.getId', selectIndex).then((result) => {
		if (result && typeof result === 'string') selectItem = JSON.parse(result)
	})
</script>

<div class="box-column newphone__project_padding20">
	<div class="newphone__project_title">{selectItem.Name}</div>
	<div class="newphone__forbes_title">${format('money', selectItem.Money)}</div>
	<div class="box-between">
		<div class="box-flex">
			<span class="gray">{$Loc('PHONE-FORBES-PLACE')}:</span>
			{selectIndex + 1}
		</div>
		<div class="box-flex">
			<span class="gray">{$Loc('PHONE-FORBES-LEVEL')}:</span>
			{selectItem.Lvl}
		</div>
	</div>
</div>
{#if selectItem.IsShowForbes}
	<div class="newphone__forbes_list small">
		{#if (selectItem.houses && selectItem.houses.length > 0) || (selectItem.biz && selectItem.biz.length > 0)}
			<div class="newphone__forbes_subtitle">{$Loc('PHONE-FORBES-REAL-ESTATE')}:</div>
			{#if selectItem.houses && selectItem.houses.length > 0}
				{#each selectItem.houses as item}
					<div class="newphone__forbes_element">
						<div class="box-column">
							{item.Name}
							<div class="box-between w-1">
								<div class="gray">{$Loc('PHONE-FORBES-PRICE')}:</div>
								<div>${format('money', item.Money)}</div>
							</div>
						</div>
					</div>
				{/each}
			{/if}
			{#if selectItem.biz && selectItem.biz.length > 0}
				{#each selectItem.biz as item}
					<div class="newphone__forbes_element">
						<div class="box-column">
							{item.Name}
							<div class="box-between w-1">
								<div class="gray">{$Loc('PHONE-FORBES-PRICE')}:</div>
								<div>${format('money', item.Money)}</div>
							</div>
						</div>
					</div>
				{/each}
			{/if}
		{/if}
		{#if selectItem.vehicles && selectItem.vehicles.length > 0}
			<div class="newphone__forbes_subtitle">{$Loc('PHONE-FORBES-TRANSPORT')}:</div>
			{#each selectItem.vehicles as item}
				<div class="newphone__forbes_element">
					<div class="box-column">
						{item.Name}
						<div class="box-between w-1">
							<div class="gray">{$Loc('PHONE-FORBES-PRICE')}:</div>
							<div>${format('money', item.Money)}</div>
						</div>
					</div>
				</div>
			{/each}
		{/if}
	</div>
{:else}
	<div class="newphone__forbes_anon newphone__project_padding20">
		<div class="newphone__forbes_hidden"></div>
		<div class="gray">
			{$Loc('PHONE-FORBES-PRIVACY')}
		</div>
	</div>
{/if}
<div class="newphone__project_button forbes" on:click={() => onSelectIndex(null)}>{$Loc('PHONE-BTN-BACK')}</div>
