<script>
	import { executeClient } from '@api/rage'
	import { onMount } from 'svelte'
	import { onDestroy } from 'svelte'

	import army from './army/index.svelte'
	import ems from './ems/index.svelte'
	import fib from './fib/index.svelte'
	import fibbadge from './fibbadge/index.svelte'
	import lspdbadge from './lspdbadge/index.svelte'
	import goverment from './goverment/index.svelte'
	import lsnews from './lsnews/index.svelte'
	import lspd from './lspd/index.svelte'
	import msc from './msc/index.svelte'
	import passport from './passport/index.svelte'

	import './assets/sass/main.sass'
	import './assets/icons/documents.sass'

	export let viewData

	const Views = {
		army,
		ems,
		fib,
		goverment,
		lsnews,
		lspd,
		msc,
		passport,
		fibbadge,
		lspdbadge
	}

	let closeTimer = null

	const HideDocs = () => {
		if (closeTimer !== null) {
			clearTimeout(closeTimer)
			closeTimer = null
			executeClient('dochide')
		}
	}

	onMount(() => {
		closeTimer = setTimeout(HideDocs, 10000)
	})

	onDestroy(() => {
		if (closeTimer !== null) clearTimeout(closeTimer)
	})

	function handleKeyUp(event) {
		const { keyCode } = event
		switch (keyCode) {
			case 27:
				HideDocs()
				break
		}
	}
</script>

<svelte:window on:keyup={handleKeyUp} />

<div id="documents">
	<svelte:component this={Views[viewData.page]} {...viewData.data} />
	<div class="documents__exit" on:keypress={() => {}} on:click={HideDocs}>
		<div class="documents__exit_button">ESC</div>
		<div class="documents__exit_text">Закрыть</div>
	</div>
</div>
