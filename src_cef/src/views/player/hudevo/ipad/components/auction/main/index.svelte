<script>
    // import { translateText } from 'lang'
    import { categorieName } from "@views/player/hudevo/ipad/components/auction/data";
    import { fade } from 'svelte/transition'

    export let onSelectedView;

    import MyLots from './myLots.svelte'

    import { executeClientToGroup } from "@api/rage";
    const onSelect = (index) => {
        executeClientToGroup ("auction.selectCategory", index);
        onSelectedView("List");
    }
</script>
{#each categorieName as name, index}
    <div class="blockads animate" on:keypress={() => {}} on:click={()=> onSelect(index)} >
        <div class="headblock" style="background-image: url(https://cdn.gta5aqua.eu/cdn/cloud/cloud/img/marketplace/auction.png);">
        </div>
        <div class="bottomblock">
            <h2>Выбрать Аукцион</h2>
            <p>{name}</p>
        </div>
    </div>
{/each}