<script>
	import './css/main.css'
	import { executeClient } from '@api/rage'
	export let viewData
	let name = '',
		weapons = [],
		items = []

	$: {
		if (viewData) {
			if (name !== viewData.Name) name = viewData.Name

			if (weapons !== viewData.Weapons) weapons = viewData.Weapons

			if (items !== viewData.Items) items = viewData.Items
		}
	}

	const onBtn = (id) => {
		executeClient('bsearch', id)
	}
</script>

<div class="bsearch">
	<div on:click={() => onBtn(0)} class="icon-exit btn-close"></div>
	<div class="list">
		<p>{'Имя и фамилия'}: {name}</p>
		<p>{'Оружие'}:</p>
		<ul>
			{#each weapons as value, index}
				<li>{value}</li>
			{/each}
		</ul>
		<p>{'Предметы инвентаря'}:</p>
		<ul>
			{#each items as value, index}
				<li>{value}</li>
			{/each}
		</ul>
	</div>
	<div class="btns">
		<div on:click={() => onBtn(1)} class="btn">{'Лицензии'}</div>
		<div on:click={() => onBtn(2)} class="btn">{'Паспорт'}</div>
	</div>
</div>
