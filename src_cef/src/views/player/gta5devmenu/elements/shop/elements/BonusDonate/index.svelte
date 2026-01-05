<script>
    //import { translateText } from 'lang'
    import { format } from '@api/formatter'
    import { serverDonatMultiplier } from '@store/server'
    import { validate } from '@api/validation';
    import SniperGun from './gun/sniper.svelte';
    import MachineGun from './gun/machine.svelte';
    import Equipment from './gun/equipment.svelte';
    import Status from './status/status.svelte';
    export let pageload;
    export let pagenameitem;
    export let SetPopup;
    export let searchText;

</script>
{#if pageload === 0 || pageload === 1 }
    <Status {searchText} {pagenameitem} {pageload} {SetPopup}/>
{/if}
{#if pageload === 0 || pageload === 2 }
    <SniperGun {searchText} {pagenameitem} {pageload} {SetPopup}/>
{/if}
{#if pageload === 0 || pageload === 3 }
    <MachineGun {searchText} {pagenameitem} {pageload} {SetPopup}/>
{/if}
{#if pageload === 0 || pageload === 4 }
    <Equipment {searchText} {pagenameitem} {pageload} {SetPopup}/>
{/if}