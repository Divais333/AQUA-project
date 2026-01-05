<script>
	export let onSelected
	export let onBack
	import { fade } from 'svelte/transition'
	import { Loc } from '@api/localization_cef'
</script>

<div in:fade class="box-100">
	<div class="newphone__maps_header m-top newphone__project_padding20">
		{$Loc('PHONE-NEWS-POST-AD')}:
	</div>
	<div class="newphone__ads_list">
		<div class="newphone__project_categorie" on:click={() => onSelected(false)}>
			<div>{$Loc('PHONE-NEWS-REGULAR-AD')}</div>
			<div class="phoneicons-Button newphone__chevron-back"></div>
		</div>
		<div class="newphone__project_categorie" on:click={() => onSelected(true)}>
			<div>{$Loc('PHONE-NEWS-VIP-AD')}</div>
			<div class="phoneicons-Button newphone__chevron-back"></div>
		</div>
	</div>
	<div class="red box-center mt-20" on:click={onBack}>{$Loc('PHONE-BTN-BACK')}</div>
</div>
