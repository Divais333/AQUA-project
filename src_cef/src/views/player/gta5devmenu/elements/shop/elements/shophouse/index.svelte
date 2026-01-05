<script>
    //import { translateText } from 'lang'
    import { format } from '@api/formatter'
    import { serverDonatMultiplier } from '@store/server'
    import { validate } from '@api/validation';
    import House from './property/house.svelte';
    import Biz from './property/biz.svelte';
    export let pageload;
    export let pagenameitem;
    export let SetPopup;
    export let searchText;

</script>
{#if pageload === 0 || pageload === 1 }
    <House {searchText} {pagenameitem} {pageload} {SetPopup}/>
{/if}
{#if pageload === 0 || pageload === 2 }
    <Biz {searchText} {pagenameitem} {pageload} {SetPopup}/>
{/if}