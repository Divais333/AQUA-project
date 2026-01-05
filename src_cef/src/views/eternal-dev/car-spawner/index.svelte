<script>
import { fly } from "svelte/transition";
import { executeClient } from "@api/rage";
import Image from "@/eternal-core/components/Image.svelte";
import "./style.scss";

export let viewData;

const CATEGORIES = {
    "personal": { label: "Личные" },
    "rent": { label: "Аренда" },
    "family": { label: "Семейные" },
    "fraction": { label: "Фракционные" }
}

let 
    vehicles = [
        { type: "personal", name: "Pfhister Comet II", model: "comet2", plate: "X000XX" },
        { type: "personal", name: "Pfhister Comet II", model: "comet2", plate: "X000XX" },
        { type: "personal", name: "Pfhister Comet II", model: "comet2", plate: "X000XX" },
        { type: "personal", name: "Pfhister Comet II", model: "comet2", plate: "X000XX" },
        { type: "personal", name: "Pfhister Comet II", model: "comet2", plate: "X000XX" },
        { type: "personal", name: "Pfhister Comet II", model: "comet2", plate: "X000XX" },
        { type: "fraction", name: "Pfhister Comet II", model: "comet22", plate: "X000XX" },
    ],
    
    selectedCateogry = "personal",
    sortedVehicles = [];

$: if (viewData && typeof viewData == "string") {
    viewData = JSON.parse(viewData);
    vehicles = viewData.vehicles;
}

$: sortedVehicles = vehicles.filter(x => x.type == selectedCateogry);

function getPicture(model) {
    return `${document.cloud}inventoryItems/vehicle/${model.toLowerCase()}.png`
}

function deliverVehicle(type, plate) {
    executeClient("e-dev.car-spawner.call-server", "deliver-vehicle", type, plate);
}
</script>

<!-- svelte-ignore a11y-click-events-have-key-events -->
<!-- svelte-ignore a11y-no-static-element-interactions -->
<div transition:fly={{ y: 500, duration: 200 }} class="car-spawner">
    <div class="car-spawner__header">
        <div class="title">
            <span>Парковка</span>
        </div>
        <div class="empty-line"></div>
        <div class="categories">
            {#each Object.entries(CATEGORIES) as [key, item], _}
                <div class:selected={key == selectedCateogry} on:click={() => selectedCateogry = key} class="category__button">
                    { item.label }
                </div>
            {/each}
        </div>
    </div>

    <div class="car-spawner__line"></div>

    {#if sortedVehicles.length != 0}
        {#key selectedCateogry}
            <div class="car-spawner__list">
                {#each sortedVehicles as item, index}
                    <div on:click={() => deliverVehicle(item.type, item.plate)} class="car-spawner__item">
                        <div class="car-spawner__item-title">
                            <span>{ item.name }</span>

                            <div class="license-plate">
                                { item.plate }
                            </div>
                        </div>
                        <div class="car-spawner__item-picture">
                            <Image path={getPicture(item.model)} type="circle-loader" />
                        </div>
                    </div>
                {/each}
            </div>
        {/key}
    {:else}
        <div class="car-spawner__empty">
            <span>Похоже в этой категории у вас нет авто 😥</span>
        </div>
    {/if}
</div>