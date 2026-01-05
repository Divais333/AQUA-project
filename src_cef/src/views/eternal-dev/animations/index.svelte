<script>
    import "./style.scss";

    import animationsConfig from "./json/animations.json";
    import AnimationBlock from "./components/AnimationBlock.svelte";

    import { fly } from "svelte/transition";
    import { getName } from "./modules/animationsName";
    import { purchasedAnimations, favouriteAnimations } from "@store/animationsMenu";
    import { accountAquacoins } from "@store/account";
    import { format } from "@api/formatter";

    let search = "",
        currentCategory = 0,
        categories = generateCategories(),
        animationsList = filterAnimations(currentCategory, search);

    function filterAnimations(category, searchValue) {
        if (category == -1)
            return [];

        let list = [];

        if (category == "shop" || category == "favourites") {
            list = animationsConfig.animations.reduce((acc, item) => {
                return { ...acc, ...item.Animations };
            }, {});

            if (category == "shop") {
                list = Object.entries(list).filter(x => x[1].Price > 0 && !$purchasedAnimations.includes(x[0]));
            }

            if (category == "favourites") {
                list = Object.entries(list).filter(x => $favouriteAnimations.includes(x[0]));
            }
        }
        else {
            list = Object.entries(animationsConfig.animations[category].Animations)
        }

        list = list.filter(x => getName(x[0]).toLowerCase().includes(searchValue.toLowerCase()));

        if (category != "shop" && category != "favourites")
            list = list.filter(x => x[1].Price > 0 ? $purchasedAnimations.includes(x[0]) : true)
        
        return list;
    }

    function generateCategories() {
        var items = animationsConfig.animations.map((item, index) => {
            return {
                Name: item.Name,
                Id: index
            }
        })

        items.push(
            { Name: "Магазин", Id: "shop", SubType: "bottom" }, 
            { Name: "Избранное", Id: "favourites" }
        );

        return items;
    }
    
    $: animationsList = filterAnimations(currentCategory, search, $purchasedAnimations);
</script>

<div transition:fly={{ duration: 200 }} class="animations-menu">
    <div class="control">
        <div class="header">
            Меню анимаций
        </div>

        <div class="search">
            <input bind:value={search} type="text" placeholder="Поиск...">
            <svg class:active={search.length} xmlns="http://www.w3.org/2000/svg" width="1.2514814814814814vh" height="1.2962962962962963vh" viewBox="0 0 13.516 14" > <path id="search" d="M13.553,12.752,10.221,9.286A5.65,5.65,0,1,0,5.894,11.3a5.592,5.592,0,0,0,3.238-1.023l3.357,3.492a.737.737,0,1,0,1.063-1.022ZM5.894,1.475A4.178,4.178,0,1,1,1.716,5.652,4.183,4.183,0,0,1,5.894,1.475Z" transform="translate(-0.242)" fill="#101010" ></path> </svg>
        </div>

        <div class="balance">
            <div class="name">Баланс:</div>
            <div class="value">
                { format("money", $accountAquacoins) }
                <img src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/acoin.svg" alt="">
            </div>
        </div>
    </div>

    <div class="content">
        <div class="nav-panel">
            {#each categories as item, index}
                <button on:click={() => currentCategory = item.Id} class:active={currentCategory == item.Id} class={ `nav-block ${item.SubType}` }>
                    { item.Name }
                </button>
            {/each}
        </div>

        <div class="animations-list">
            {#each animationsList as [key, item], index}
                <AnimationBlock animationData={item} animationKey={key} currentCategory={currentCategory} />
            {/each}
        </div>
    </div>
</div>