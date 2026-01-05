<script>
	import './main.sass'
	import './fonts/inv/style.css'
	import './fonts/items/style.css'
	import './fonts/gamemenu/style.css'

	export let visible = false
	import Inventory from './elements/inventory/inventory.svelte'
	import { executeClient } from '@api/rage'

	let isFocusInput = false

	window.onFocusInput = (value) => (isFocusInput = value)

	const onKeyUp = (event) => {
		if (isFocusInput) return

		if (!visible) return

		const { keyCode } = event
		
		// Handle ESC key to close inventory
		if (keyCode === 27) {
			executeClient('client.inventory.forceClose')
		}
	}
</script>

<svelte:window on:keyup={onKeyUp} />
<div id="inventory" style="display: {visible ? 'flex' : 'none'}">
	<Inventory visible={true} />
</div>
