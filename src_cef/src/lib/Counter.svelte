<script>
	// In Svelte 4, we use let instead of $state
	let count = 0;
	
	const increment = () => {
	  count += 1;
	}
  </script>
  
  <button on:click={increment}>
	count is {count}
  </button>