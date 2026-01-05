<script>
    import { accountRedbucks } from '@store/account'
    import { accountAquacoins } from '@store/account'
    import { executeClient } from '@api/rage'

    export let SetPopup;
    export let searchText;

    let selectIndex = -1;

    let maxindex;

    let currentIndex = 0;

    const shopList = [
            {
                title: "Koenigsegg Gemera",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/gemera.png",
                priceAC: 5000,
                line: "line5",
                list: [
                    {
                        model: "gemera",
                        name: "Koenigsegg Gemera",
                        desc: "",
                        text: `Авто`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/gemera.png",
                        priceAC: 5000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Bugatti Divo",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/bdivo.png",
                priceAC: 8300,
                line: "line5",
                list: [
                    {
                        model: "bdivo",
                        name: "Bugatti Divo",
                        desc: "",
                        text: `Авто`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/bdivo.png",
                        priceAC: 8300,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Phantom Limited Aqua",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/phantomlimited.png",
                priceAC: 5000,
                line: "line5",
                list: [
                    {
                        model: "phantomlimited",
                        name: "Phantom Limited",
                        desc: "",
                        text: `Авто`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/phantomlimited.png",
                        priceAC: 5000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "GT Black",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/gtblack.png",
                priceAC: 5000,
                line: "line5",
                list: [
                    {
                        model: "gtblack",
                        name: "GT Black",
                        desc: "",
                        text: `Авто`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/gtblack.png",
                        priceAC: 5000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "BMZ M5 CS",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/m5cs.png",
                priceAC: 5000,
                line: "line5",
                list: [
                    {
                        model: "m5cs",
                        name: "BMZ M5 CS",
                        desc: "",
                        text: `Авто`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/m5cs.png",
                        priceAC: 5000,
                        line: "line5",
                    },
                ]
            }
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

    const selected = (index, title) => {
        selectIndex = index;
        currentIndex = 0;
        maxindex = shopList[index].list.length - 1;
        switchBlock();
        window.pageloadf2 (1);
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
        if ($accountRedbucks < item.price)
            return window.notificationAdd(4, 9, `Недостаточно RB!`, 3000);
        SetPopup ()
        executeClient ("client::donate:buyCar", item.model);
        window.notificationAdd(3, 9, `Поздравляем с покупкой ${item.name} за ${item.price} RB`, 5000);
    }


    const onBuyAC = (item) => {
        if ($accountAquacoins < item.priceAC)
            return window.notificationAdd(4, 9, `Недостаточно AC!`, 3000);
        SetPopup ()
        executeClient ("client::donate:buyCar:AC", item.model);
        window.notificationAdd(3, 9, `Поздравляем с покупкой ${item.name} за ${item.priceAC} AC`, 5000);
    }

</script>
{#if selectIndex > -1}
    <div class="selectblockcl">
        {#each shopList[selectIndex].list as item, index}
            <div class="blgf" class:act={index === 0}>
                <div class="headsbcl">
                    {#if item.price}
                    <h1>{item.name}</h1>
                    <span style="margin-right: 10px;">{item.price}
                        <img class="cases_header_right-coins_pic" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/rbcoin.svg" alt="" width="17" height="17" style="margin-left: 10px;">                                
                    </span>
                    <div class="btnbuy" on:keypress on:click={() => onBuy (item)}>Купить Автомобиль за RB</div>
                    {/if}
                    {#if item.priceAC}
                        <span style="margin-left: 20px; margin-right: 10px;">{item.priceAC}
                            <img class="" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/acoin.svg" alt="" width="17" height="17" style="margin-left: 10px;">                                  
                        </span>
                        <div class="btnbuy" on:keypress on:click={() => onBuyAC (item)}>Купить Автомобиль за AC</div>
                    {/if}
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
                    </div>
                    <img src="{item.img}" alt=""/>
                    <p>{item.title}</p>
                </div>
            {/each}
            </div>
        </div>
    </div>  
    {:else}
    <h1 class="shop">Автомобили</h1>
    <div class="list1">
        {#each shopList as item, index}
            {#if (!searchText || !searchText.length) || (searchText && item.title.toLowerCase().trim().includes(searchText.toLowerCase().trim()))}     
                <div class="blockrewrad" on:keypress on:click={() => selected (index, item.title)}>
                    <div class="headrewrad">
                        <div class="line {item.line}"></div>
                        <div style="display: flex; flex-direction: column; align-items: flex-end;">
                            <div style="display: flex; align-items: center;">
                                {#if item.price}
                                <span>{item.price}</span>
                                <svg version="1.1" id="Layer_1" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" x="0px" y="0px" width="20px" height="20px" viewBox="0 0 20 20" enable-background="new 0 0 20 20" xml:space="preserve">  <image id="image0" width="20" height="20" x="0" y="0"
                                    href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABQAAAAUCAMAAAC6V+0/AAAABGdBTUEAALGPC/xhBQAAACBjSFJN
                                AAB6JgAAgIQAAPoAAACA6AAAdTAAAOpgAAA6mAAAF3CculE8AAABpFBMVEX/////DhD/EQ7/Dg3/
                                DRH/EBD/DhL/EhT/IRT/GBP/ERP/Eg7/EBD/Dg7/DhD/Dg7/EBD/EBH/EA7/EBD/DhD/DRD/Dg7/
                                DRH/EA7/DhD/DRH/DhH/DhD/EQ7/EBD/DhD/EA7/DhD/EBD/EBH/DhD/EA7/DhD/Dg7/DhD/DhD/
                                DhD/EBD/DQ//EA7/DhD/DhD/EBH/DhD/DhD/EBL/EBH/DhD/DhD/Dg7/ExT/DhD/EBH/EBH/Dg7/
                                DRD/FxL/EhL/EBH/DhD/DhD/Dg7/DhP/DhD/EBD/Cgv/BAX/Bgj/AwX/BQb/DA3/MTL/dHX/c3P/
                                LC3/Bgf/VVX/enr/Y2P/EhP/ERL/DQ//tbX/////7/H/6ur/g4X/7Oz/+Pn/8/T/wMD/ISH/vLz/
                                7+//dXb/+/v/ycn/7u7/q6v/yMj/Kiv/Bgn/t7r/8PD/5ub/Zmj/7e7/9/f/t7f/Dg7/Cwz/urv/
                                6Oj/mZn/8/P/fn//rq7/nZ3/Q0P/xMX/R0n/2Nn/4uL/KSr/Bwn/RUb/X2D/FBb/YWH/V1n/cHH/
                                oKD/amv/DRDJvqEAAAAARXRSTlMAAAAAAAAAAAAAACp7t82/izpS0v3jcQd2/KIJAleKAy/Y9jiF
                                jLy+zsPCmpNP7v49D4ahBROqxRUBCoPy/p8YK7a+iznTm5x9AAAAAWJLR0QAiAUdSAAAAAlwSFlz
                                AAALEwAACxMBAJqcGAAAAAd0SU1FB+gFHxcFNcT0fmUAAADxSURBVBjTY2AgATAyMjJx8/Dy8QsI
                                MrMwMsIEWYWERVyBQFRMHCEoIekKBVLSUEEZWTd3Dw93V08vbx9XOXmIoIKiu6+ff0BgUHBIaJiS
                                MkRQJdwnIjIqOiY2Lj4h0V0VIqgW7pqUnJKalp6RGZuVrQ4R1AgPz4nMzcsvKEwtKi7RgAhqhoeX
                                lpVXVFZUVUfWeGhBBLXDw2tj6yLrk3NzGxqbdCCCuno+zS2tbe0dnV2NJfoGEEFDI1dPbx/vQE9P
                                D09XYxOoj0zNYB7qNrdggwhaMlpZ24DFbO3s2dngocTowOPI5+TswsHJxUZKAGMHAGQMOgT9u/lO
                                AAAAJXRFWHRkYXRlOmNyZWF0ZQAyMDI0LTA1LTMxVDIxOjA1OjUzKzAyOjAwmpW4QwAAACV0RVh0
                                ZGF0ZTptb2RpZnkAMjAyNC0wNS0zMVQyMTowNTo1MyswMjowMOvIAP8AAAAASUVORK5CYII=" />
                                </svg>    
                                {/if}                                                                                                                          
                            </div>
                            {#if item.priceAC}
                            <div style="display: flex; align-items: center;">
                                <span>{item.priceAC}</span>
                                <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                                <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                            </svg>                                                                                              
                            </div>
                        {/if}
                        </div>  
                    </div>
                    <img class="n" src="{item.img}" alt=""/>
                    <p>{item.title}</p>
                </div>
            {/if}
        {/each}
    </div>
{/if}