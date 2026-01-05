<script>
    import { accountRedbucks, accountAquacoins  } from '@store/account'
    import { executeClient } from '@api/rage'

    export let SetPopup;
    export let searchText;
    export let pagefilter;

    let selectIndex = -1;

    let maxindex;

    let currentIndex = 0;

    const shopList = [
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/blackb%2B.supreme.armor.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 1,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/blackb%2B.supreme.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 2,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/whiteb%2B%2B.supreme.armor.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/leto18.png",
                price: 7000,
                line: "line4",
                list: [
                    {
                        id: 3,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/leto18.png",
                        price: 7000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/black.balensiaga.armor.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 4,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/black.balensiaga.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 5,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/white.balensiaga.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/one.burberry.armor.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 6,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/one.burberry.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.policewarmorgen.armor.png",
                price: 10000,
                line: "line4",
                list: [
                    {
                        id: 7,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.policewarmorgen.armor.png",
                        price: 10000,
                        line: "line4",
                    },
                    {
                        id: 8,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.armywarmorgen.armor.png",
                        price: 10000,
                        line: "line4",
                    },
                    {
                        id: 9,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.sheriffwarmorgen.armor.png",
                        price: 10000,
                        line: "line4",
                    },
                    {
                        id: 10,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.fibwarmorgen.armor.png",
                        price: 10000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.policeiotv.armor.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 11,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.policeiotv.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 12,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.armyiotv.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 13,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.sheriffiotv.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 14,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.fibiotv.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.policemtac.armor.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 15,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.policemtac.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 16,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.armymtac.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 17,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.sherifftac.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 18,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.fibtac.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/redw%2B.supreme.armor.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 19,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/redw%2B.supreme.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/brown.gucci.armor.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 20,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/brown.gucci.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 21,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/black.gucci.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 22,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/white.gucci.armor.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.police.armor8.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 23,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.police.armor8.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 24,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.sheriff.armor8.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 25,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.fib.armor9.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/samyrai3.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 26,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/samyrai3.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/samyrai4.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 27,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/samyrai4.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/guchib%2B.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 28,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/guchib%2B.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Бронежилет",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.civ.1.png",
                price: 7000,
                line: "line4",
                list: [
                    {
                        id: 29,
                        name: "Бронежилет",
                        desc: "",
                        text: `Бронежилет`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/gos.civ.1.png",
                        price: 7000,
                        line: "line4",
                    },
                ]
            },
    ];

    function shuffle(array) {
    for (let i = array.length - 1; i > 0; i--) {
      let j = Math.floor(Math.random() * (i + 1));
      [array[i], array[j]] = [array[j], array[i]];
    }
    return array;
    }

    let shuffledList = shuffle(shopList);
    let randomItems = shuffledList.slice(0, 4);

    const sortFunctions = {
        10: (a, b) => a.price - b.price,
        11: (a, b) => b.price - a.price,
        13: (a, b) => a.line.localeCompare(b.line),
        12: (a, b) => b.line.localeCompare(a.line),
    };

    $: sortedShopList = [...shopList].sort(sortFunctions[pagefilter]);

    const selected = (index, title) => {
        selectIndex = index;
        currentIndex = 0;
        maxindex = shopList[index].list.length - 1;
        switchBlock();
        window.pageloadf2 (6);
        window.pagenameitemf2 (title);
    }

    function switchBlock() {
    const blocks = document.querySelectorAll('.blgf');
    blocks.forEach((block, index) => {
        if (index === currentIndex) {
        block.style.display = 'flex';
        } else {
        block.style.display = 'none';
        }
    });
    }

    const nextBlock = () => {
        currentIndex = (currentIndex + 1);
        switchBlock();
    }

    const prevBlock = () => {
        currentIndex = (currentIndex - 1);
        switchBlock();
    }

    const onBuy = (item) => {
        if ($accountAquacoins < item.price)
            return window.notificationAdd(4, 9, `Недостаточно Aquacoins!`, 3000);
        SetPopup ()
        executeClient ("client.donate.buy.armor", item.id);
        window.notificationAdd(3, 9, `Поздравляем с покупкой`, 3000);
    }

</script>
{#if selectIndex > -1}
    <div class="selectblockcl">
        {#each shopList[selectIndex].list as item, index}
        <div class="blgf" class:act={index === 0}>
            <div class="headsbcl">
                <h1>{item.name}</h1>
                <span>{item.price}
                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                        <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                    </svg>                            
                </span>
                <div class="btnbuy" on:keypress on:click={() => onBuy (item)}>Купить предмет</div>
            </div>
            <div class="bgblocksbcl">
                <div class="linesbcl {item.line}"></div>
                <div class="centersbcl">
                    {#if currentIndex <= 0}
                        <span class="rligh" class:none={currentIndex <= 0}>
                            <svg width="30" height="30" viewBox="0 0 30 30" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <rect x="30" y="30" width="30" height="30" rx="15" transform="rotate(-180 30 30)" fill="#262626"/>
                                <path d="M18 10L11.4 15.5L18 21" stroke="white" stroke-opacity="0.5" stroke-linecap="round"/>
                            </svg> 
                        </span>
                        {:else}
                        <span class="rligh" class:none={currentIndex <= 0} on:keypress on:click={() => prevBlock ()}>
                            <svg width="30" height="30" viewBox="0 0 30 30" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <rect x="30" y="30" width="30" height="30" rx="15" transform="rotate(-180 30 30)" fill="#262626"/>
                                <path d="M18 10L11.4 15.5L18 21" stroke="white" stroke-opacity="0.5" stroke-linecap="round"/>
                            </svg> 
                        </span>
                    {/if}
                    <img src="{item.img}" alt=""/>
                    {#if currentIndex === maxindex}
                        <span class="rligh" class:none={currentIndex === maxindex}>
                            <svg width="30" height="30" viewBox="0 0 30 30" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <rect width="30" height="30" rx="15" fill="#262626"/>
                                <path d="M12 20L18.6 14.5L12 9" stroke="white" stroke-opacity="0.5" stroke-linecap="round"/>
                            </svg>                                                                              
                        </span>
                        {:else}
                        <span class="rligh" class:none={currentIndex === maxindex} on:keypress on:click={() => nextBlock ()}>
                            <svg width="30" height="30" viewBox="0 0 30 30" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <rect width="30" height="30" rx="15" fill="#262626"/>
                                <path d="M12 20L18.6 14.5L12 9" stroke="white" stroke-opacity="0.5" stroke-linecap="round"/>
                            </svg>                                                                              
                        </span>
                    {/if}
                </div>
            </div>
        </div>
        {/each}
        <div class="catalogitems">
            <h1>Другие модели</h1>
            <div class="clilist">
                {#each randomItems as item, index} 
                    <div class="clotblock" on:keypress on:click={() => selected (index, item.title)}>
                        <div class="headcbl">
                            <div class="linesbcl {item.line}"></div>
                            <span>{item.price}
                                <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                                    <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                                </svg>                                   
                            </span>
                        </div>
                        <img src="{item.img}" alt=""/>
                        <p>{item.title}</p>
                    </div>
                {/each}
            </div>
        </div>
    </div>
    {:else}
    <h1 class="shop">Бронежилеты</h1>
    <div class="list1">
        {#each sortedShopList as item, index}
            {#if (!searchText || !searchText.length) || (searchText && item.title.toLowerCase().trim().includes(searchText.toLowerCase().trim()))}     
                <div class="blockrewrad" on:keypress on:click={() => selected (index, item.title)}>
                    <div class="headrewrad">
                        <div class="line {item.line}"></div>
                        <span>{item.price}
                            <div style="display: flex; align-items: center;">
                                <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                                <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                            </svg>                            
                        </span>
                    </div>
                    <img class="n" src="{item.img}" alt=""/>
                    <p>{item.title}</p>
                </div>
            {/if}
        {/each}
    </div>
{/if}