<script>
    //import { translateText } from 'lang'
    import { format } from '@api/formatter'
    import { serverDonatMultiplier } from '@store/server'
    import { validate } from '@api/validation';
    import Status from './status/status.svelte';
    export let pageload;
    export let pagenameitem;
    export let SetPopup;
    export let searchText;

</script>
{#if pageload === 0 || pageload === 1 }
    <Status {searchText} {pagenameitem} {pageload} {SetPopup}/>
{/if}