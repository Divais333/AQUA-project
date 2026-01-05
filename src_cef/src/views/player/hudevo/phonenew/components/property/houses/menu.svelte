<script>
	import { executeClientToGroup, executeClient, executeClientAsyncToGroup } from '@api/rage'
	import { format } from '@api/formatter'
	import { hasJsonStructure } from '@api/functions'
	import { Loc } from '@api/localization_cef'

	let menuAccess = []
	executeClientAsyncToGroup('house.getStats').then((result) => {
		if (hasJsonStructure(result)) menuAccess = JSON.parse(result)
	})

	let houseData = {}
	executeClientAsyncToGroup('house.houseData').then((result) => {
		if (hasJsonStructure(result)) houseData = JSON.parse(result)
	})

	let residentsCount = 0
	executeClientAsyncToGroup('house.residentsData').then((result) => {
		if (hasJsonStructure(result)) {
			result = JSON.parse(result)
			residentsCount = Object.keys(result).length
		}
	})

	const onAction = (text) => {
		if (!window.loaderData.delay('house.action', 1.5)) return

		executeClientToGroup('house.action', text)
	}

	const onOpenPark = () => {
		executeClientToGroup('house.openPark')
	}

	export let onSelectedViewHouse
	export let onSelectedView
	export let selectedId
</script>

<div class="newphone__rent_list">
	<div class="newphone__rent_none hover">
		<div class="box-column">
			<div class="box-flex">
				<div class="violet">{$Loc('PHONE-PROPERTY-HOUSE')} №{selectedId}</div>
				{#if houseData.isOwner}
					<div class="newphone__rent_status">
						{houseData.isOwner ? 'Личный' : 'Подселенный'}
					</div>
				{/if}
			</div>
			<div class="gray">{$Loc('PHONE-PROPERTY-GOV-PRICE')}:</div>
			<div class="date">
				${format('money', houseData.price)}
			</div>
		</div>
		<div class="newphone__rent_noneimage house"></div>
	</div>
	{#if menuAccess.includes('lock')}
		<div class="newphone__project_button property auction" on:click={() => onAction('leavehouse')}>
			{$Loc('PHONE-PROPERTY-OPEN-CLOSE')}
		</div>
	{/if}
	{#if menuAccess.includes('leavehouse')}
		<div class="newphone__project_button property" on:click={() => onAction('leavehouse')}>
			{$Loc('PHONE-PROPERTY-EVICT-SELF')}
		</div>
	{/if}
	{#if menuAccess.includes('removeall')}
		<div class="newphone__project_button property" on:click={() => onAction('removeall')}>
			{$Loc('PHONE-PROPERTY-KICK-VISITORS')}
		</div>
	{/if}
	{#if menuAccess.includes('roommates') && residentsCount > 0}
		<div class="newphone__project_button property" on:click={() => onSelectedViewHouse('Residents')}>
			{$Loc('PHONE-PROPERTY-RESIDENTS')}
		</div>
	{/if}
	{#if menuAccess.includes('upgrades')}
		<div class="newphone__project_button property" on:click={() => onSelectedViewHouse('Upgrade')}>
			{$Loc('PHONE-PROPERTY-UPGRADES')}
		</div>
	{/if}
	{#if menuAccess.includes('furniture')}
		<div class="newphone__project_button property" on:click={() => onSelectedViewHouse('Furniture')}>
			{$Loc('PHONE-PROPERTY-FURNITURE')}
		</div>
	{/if}
	<div class="newphone__project_button property" on:click={() => executeClient('gps.pointDefault', 'house')}>
		{$Loc('PHONE-PROPERTY-SHOW-MAP')}
	</div>
	{#if menuAccess.includes('inPark')}
		<div class="newphone__project_button property" on:click={onOpenPark}>
			{$Loc('PHONE-PROPERTY-PARKING-SELECT')}
		</div>
	{/if}
	{#if menuAccess.includes('sell') && houseData && Object.values(houseData) && Object.values(houseData).length}
		<div class="newphone__project_button" on:click={() => onAction('sell')}>
			{$Loc('PHONE-PROPERTY-SELL-FOR')} ${format('money', houseData.sellPrice)}
		</div>
	{/if}
	<div class="violet box-center m-top10" on:click={() => onSelectedView()}>
		{$Loc('PHONE-BTN-BACK')}
	</div>
</div>
