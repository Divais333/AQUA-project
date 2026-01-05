<script>
	import { executeClientToGroup } from '@api/rage'
	import { Loc } from '@api/localization_cef'

	export let selectedName
	export let closePopup

	const handleKeyUp = (event) => {
		const { keyCode } = event
		switch (keyCode) {
			case 13: // up
				onEnter()
				break
		}
	}

	const onEnter = () => {
		if (!window.loaderData.delay('onResidentDell', 5)) return

		executeClientToGroup('client.house.rDell', selectedName)

		closePopup(true)
	}
</script>

<svelte:window on:keyup={handleKeyUp} />
<div id="house__popup">
	<div class="house__popup_block">
		<div class="houseicon-garage house__popup_image"></div>
		<div class="house__popup_header">{$Loc('PHONE-PROPERTY-EVICTION')}</div>
		<div class="house__popup_header">
			{$Loc('PHONE-PROPERTY-EVICTION')}
			<span class="orange">{selectedName.replace(/_/g, ' ')}</span>
		</div>
		<div class="house__gray">
			{$Loc('PHONE-PROPERTY-EVICT-CONFIRM')}
			{selectedName.replace(/_/g, ' ')}?
		</div>
	</div>
	<div class="box-flex">
		<div class="house_bottom_buttons back" on:click={onEnter}>
			<div>{$Loc('PHONE-PROPERTY-EVICT')}</div>
			<div class="house_bottom_button">Enter</div>
		</div>
		<div class="house_bottom_buttons back ml-20" on:click={closePopup}>
			<div>{$Loc('PHONE-BTN-EXIT')}</div>
			<div class="house_bottom_button">ESC</div>
		</div>
	</div>
</div>
