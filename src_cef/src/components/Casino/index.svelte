<script>
	import './style.sass'

	import Menu from './components/Menu/Menu.svelte'
	import Crush from './components/Crush/Crush.svelte'

	let currentComponent = 'menu'
</script>

<div class="Casino">
	{#if currentComponent === 'menu'}
		<Menu on:openCrush={() => currentComponent = 'crush'} />
	{:else if currentComponent === 'crush'}
		<Crush on:openMenu={() => currentComponent = 'menu'} />
	{/if}
</div>
