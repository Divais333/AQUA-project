<script>
    //import { translateText } from 'lang'
    import { format } from '@api/formatter'
    import { serverDonatMultiplier } from '@store/server'
    import { validate } from '@api/validation';
    import NoProp from './anim/noprop.svelte';
    import Prop from './anim/prop.svelte';
    export let pageload;
    export let pagenameitem;
    export let SetPopup;
    export let searchText;

</script>
{#if pageload === 0 || pageload === 1 }
    <NoProp {searchText} {pagenameitem} {pageload} {SetPopup}/>
{/if}
{#if pageload === 0 || pageload === 2 }
    <Prop {searchText} {pagenameitem} {pageload} {SetPopup}/>
{/if}