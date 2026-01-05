<script>
	import { fly } from 'svelte/transition'

	let isCase = false,
		caseId = -1

	const caseData = [
		{ color: 'red', image: '276', hour: '5 часов' },
	]

	window.updateCase = (_caseId) => {
		if (caseId === _caseId) return
		isCase = true
		caseId = _caseId

		setTimeout(() => {
			isCase = false
		}, 1000 * 60)
	}
</script>

{#if isCase && caseData[caseId]}
	<div class="gift" transition:fly="{{ y: -20, duration: 300 }}">
		
	</div>
{/if}

<style>
	.gift {
		z-index: 30;
	}
</style>
