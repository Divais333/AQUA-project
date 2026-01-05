<script>
	import './main.sass'
	import { executeClient } from '@api/rage'
	import { fly } from 'svelte/transition'
	//	import { translateText } from 'lang'
	export let popupData
	import './style.css'
	import exologo from './assets/logotype1.svg'

	let title = popupData.title,
		text = popupData.text

	const HandleKeyDown = (event) => {
		const { keyCode } = event
		if (keyCode == 27) executeClient('client:OnDialogCallback', false)
		else if (keyCode == 13) executeClient('client:OnDialogCallback', true)
	}
</script>

<svelte:window on:keyup={HandleKeyDown} />
<div class="exo-confirm-aqua">
	<div class="exo-confirm-aqua-container">
		<img src={exologo} alt="" />
		{#if title.length > 0}
			<h1>{title}</h1>
		{/if}
		{#if text.length > 0}
			<h2>{@html text}</h2>
		{/if}
		<div class="exo-confirm-btn-set">
			<div class="exo-confirm-btn" in:fly={{ y: 50, duration: 350 }} on:keypress={() => {}} on:click={() => executeClient('client:OnDialogCallback', true)}>
				{'Подтвердить'}
			</div>
			<div class="exo-confirm-c-btn" in:fly={{ y: 50, duration: 750 }} on:keypress={() => {}} on:click={() => executeClient('client:OnDialogCallback', false)}>
				{'Отмена'}
			</div>
		</div>
	</div>
</div>
