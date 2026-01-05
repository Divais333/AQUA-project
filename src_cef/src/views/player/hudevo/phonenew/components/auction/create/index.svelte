<script>
	import { categorieName } from '@views/player/hudevo/phonenew/components/auction/data'

	export let onSelectedView

	import { executeClientToGroup } from '@api/rage'
	import { Loc } from '@api/localization_cef'
	
	const onSelect = (index) => {
		executeClientToGroup('auction.selectCategory', index)
		executeClientToGroup('auction.getItem', index)
		onSelectedView('CreateList', false)
	}
</script>

<div class="newphone__maps_header m-top newphone__project_padding20">
	{$Loc('PHONE-AUCTION-CREATE-LOT')}:
</div>
<div class="newphone__ads_list">
	{#each categorieName as name, index}
		<div class="newphone__project_categorie" on:click={() => onSelect(index)}>
			<div>{name}</div>
			<div class="phoneicons-Button newphone__chevron-back green"></div>
		</div>
	{/each}
</div>
<div class="green box-center mt-5" on:click={() => onSelectedView('Main')}>
	{$Loc('PHONE-BTN-BACK')}
</div>
