<script>
	import { categorieName } from './../data'

	export let isTypeFilter
	export let updateFilter
	export let closeFilter

	let filter = isTypeFilter
	import { Loc } from '@api/localization_cef'

	const onUpdateFilter = (id) => {
		const index = filter.findIndex((e) => e === id)

		if (typeof filter[index] !== 'undefined') filter.splice(index, 1)
		else filter.push(id)

		filter = filter
	}
	import { fade } from 'svelte/transition'
</script>

<div in:fade class="box-100">
	<div class="newphone__maps_header m-top newphone__project_padding20 mb-10">
		{$Loc('PHONE-NEWS-FILTERS')}:
	</div>
	<div class="newphone__ads_list filter">
		{#each Object.values(categorieName) as item, id}
			<div class="box-between w-100" on:click={() => onUpdateFilter(id)}>
				<div>{item}</div>

				<div class="newphone__checkbox">
					<input class="styled-checkbox" id="styled-checkbox-1" type="checkbox" disabled checked={filter.includes(id)} />
					<label class="styled-checkbox1" for="styled-checkbox-1"></label>
				</div>
			</div>
		{/each}
	</div>
	<div class="newphone__project_button" on:click={() => updateFilter(filter)}>
		{$Loc('PHONE-NEWS-APPLY-FILTER')}
	</div>
	<div class="red box-center" on:click={closeFilter}>{$Loc('PHONE-BTN-BACK')}</div>
</div>
