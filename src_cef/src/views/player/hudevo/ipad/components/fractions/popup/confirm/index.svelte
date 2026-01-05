<script>
	import { fly } from 'svelte/transition'
	import { setPopup, getPopupData } from '../../data'
	import { Loc } from '@api/localization_cef'

	const popupData = getPopupData()

	const onSend = () => {
		if (typeof popupData.callback === 'function') popupData.callback()

		setPopup()
	}

	const HandleKeyDown = (event) => {
		const { keyCode } = event
		if (keyCode == 13) onSend()
	}
</script>

<svelte:window on:keyup={HandleKeyDown} />

<div id="popup__newhud_confirm">
	<div class="popup__newhud">
		<div class="popup__newhud_box">
			{#if popupData.headerTitle && popupData.headerTitle.length > 0}
				<div class="popup__newhud_title">
					<span class="popup__newhud_icon {popupData.headerIcon}" />
					{popupData.headerTitle}
				</div>
			{/if}

			{#if popupData.text && popupData.text.length > 0}
				<div class="popup__newhud_text">{@html popupData.text}</div>
			{/if}

			<div class="popup__newhud__buttons">
				<div class="popup__newhud_button" in:fly={{ y: 50, duration: 350 }} on:keypress={() => {}} on:click={onSend}>
					{popupData.button}
				</div>
				<div class="popup__newhud_button" in:fly={{ y: 50, duration: 750 }} on:keypress={() => {}} on:click={() => setPopup()}>
					{$Loc('FRACTION-CANCEL')}
				</div>
			</div>
		</div>
	</div>
</div>
