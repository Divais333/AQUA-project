<script>
	export let wantedData
</script>

<h1>{'Сейчас в розыске'}</h1>
<div class="elements">
	<ol>
		{#each wantedData as value, index}
			<li>{value}</li>
		{/each}
	</ol>
</div>
