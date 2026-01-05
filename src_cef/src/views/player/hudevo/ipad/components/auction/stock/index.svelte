<script>
    export let itemliststock;
    import { executeClient } from "../../../../../../../api/rage";
    import { itemsInfo } from '../../../../../../../json/itemsInfo.js'
    import { fade } from 'svelte/transition'
    import { getPng } from './getPng.js'
    import Cloths from "../category/Cloths.svelte";
</script>

{#if itemliststock}
    {#each itemliststock as item}
        <div class="blockads animate">
            <div class="headblock" style="background-image: url({getPng(item, itemsInfo[item.ItemId])});">
                <div class="infoh">
                    <svg width="7" height="7" viewBox="0 0 7 7" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <g clip-path="url(#clip0_125_2)">
                        <path d="M3.50121 3.31927L6.37579 1.65963L3.50121 0L0.626643 1.65963L3.50121 3.31927ZM3.70981 3.68058V7L6.58445 5.34033V2.02091L3.70981 3.68058ZM3.2926 3.68058L0.417969 2.02091V5.34033L3.2926 7V3.68058Z"/>
                        </g>
                        <defs>
                        <clipPath id="clip0_125_2">
                        <rect width="7" height="7" fill="white"/>
                        </clipPath>
                        </defs>
                    </svg>                                                       
                    <p>{item.Count}шт.</p>
                </div>
            </div>
            <div class="bottomblock">
                <h2>{itemsInfo [item.ItemId].Name}</h2>
                <p>{itemsInfo [item.ItemId].Type}</p>
                <h2 style="color: #1772D9;">На складе</h2>
            </div>
        </div>
    {/each}
{/if}