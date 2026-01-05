<script>
    import { accountRedbucks, accountAquacoins  } from '@store/account'
    import { executeClient } from '@api/rage'

    export let SetPopup;
    export let searchText;

    let selectIndex = -1;

    let maxindex;

    let currentIndex = 0;

    const shopList = [
            {
                title: "Статус",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/admin.png",
                price: 7000,
                line: "line5",
                list: [
                    {
                        id: 4,
                        name: "Донат от 7.000р",
                        desc: "",
                        text: `Донат от 7.000р`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/admin.png",
                        price: 7000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Статус",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/admin_helper.png",
                price: 0,
                line: "line4",
                list: [
                    {
                        id: 1637,
                        name: "Младшая Администрация",
                        desc: "",
                        text: `Heavy Sniper Mk2`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/admin_helper.png",
                        price: 0,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Статус",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/dance.png",
                price: 0,
                line: "line3",
                list: [
                    {
                        id: 1637,
                        name: "Уметь танцевать Эксклюзивную Анимацию",
                        desc: "",
                        text: `Heavy Sniper Mk2`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/dance.png",
                        price: 0,
                        line: "line3",
                    },
                ]
            },
            {
                title: "Статус",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/verify_1.png",
                price: 1000,
                line: "line2",
                list: [
                    {
                        id: 2,
                        name: "Донат от 1000р",
                        desc: "",
                        text: `Heavy Sniper Mk2`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/verify_1.png",
                        price: 1000,
                        line: "line2",
                    },
                ]
            },
            {
                title: "Статус",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/verify_2.png",
                price: 5000,
                line: "line4",
                list: [
                    {
                        id: 1,
                        name: "Донат от 5000р",
                        desc: "",
                        text: `Heavy Sniper Mk2`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/verify_2.png",
                        price: 5000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Статус",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/verify_3.png",
                price: 3000,
                line: "line3",
                list: [
                    {
                        id: 3,
                        name: "Донат от 3000р",
                        desc: "",
                        text: `Heavy Sniper Mk2`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/verify_3.png",
                        price: 3000,
                        line: "line3",
                    },
                ]
            },
            {
                title: "Статус",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/admin_7.png",
                price: 10000,
                line: "line6",
                list: [
                    {
                        id: 5,
                        name: "Донат от 10.000р",
                        desc: "",
                        text: `Донат от 10.000р`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/admin_7.png",
                        price: 10000,
                        line: "line6",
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
        SetPopup ()
        executeClient ("client.buy.status", item.id);
    }


    const onSendPoint = (item) => {
    executeClient ("client.waypoint.donate.house", item.id);    
    }

</script>
{#if selectIndex > -1}
    <div class="selectblockcl">
        {#each shopList[selectIndex].list as item, index}
            <div class="blgf" class:act={index === 0}>
                <div class="headsbcl">
                    <h1>{item.name}</h1>
                    {#if item.price > 0}
                        <span>{item.price}
                            <svg width="21" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <g clip-path="url(#clip0_498_3111)">
                                    <rect x="0.203125" width="20.9091" height="20" rx="2" fill="#6ACA00"></rect>
                                    <path d="M6.72412 4.43115H10.6865C11.7119 4.43115 12.5469 4.75342 13.1914 5.39795C13.8408 6.04248 14.1655 6.87744 14.1655 7.90283C14.1655 8.93311 13.8359 9.77295 13.1768 10.4224C12.5225 11.0669 11.6753 11.3892 10.6353 11.3892H8.36475V15H6.72412V4.43115ZM8.36475 5.81543V10.0122H10.2471C10.96 10.0122 11.5117 9.8291 11.9023 9.46289C12.293 9.09668 12.4883 8.5791 12.4883 7.91016C12.4883 7.24609 12.293 6.73096 11.9023 6.36475C11.5166 5.99854 10.9673 5.81543 10.2544 5.81543H8.36475Z" fill="white"></path>
                                </g>
                                <defs>
                                    <clipPath id="clip0_498_3111">
                                        <rect width="20.9091" height="20" fill="white"></rect>
                                    </clipPath>
                                </defs>
                            </svg>                              
                        </span>
                    {/if}
                    {#if item.price > 0}
                        <div class="btnbuy" on:keypress on:click={() => onBuy(item)}>Купить статус</div>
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
                    <img class="n" src="{item.img}" alt="" style="max-width: 25%; height: auto; display: block; margin: 50px auto 0;">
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
            <h1>Другие статусы</h1>
            <div class="clilist">
                {#each randomItems as item, index} 
                    <div class="clotblock" on:keypress on:click={() => selected(index, item.title)}>
                        <div class="headcbl">
                            <div class="linesbcl {item.line}"></div>
                            {#if item.price > 0}
                                <span>{item.price}
                                    <svg width="21" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
                                        <g clip-path="url(#clip0_498_3111)">
                                        <rect x="0.203125" width="20.9091" height="20" rx="2" fill="#6ACA00"></rect>
                                        <path d="M6.72412 4.43115H10.6865C11.7119 4.43115 12.5469 4.75342 13.1914 5.39795C13.8408 6.04248 14.1655 6.87744 14.1655 7.90283C14.1655 8.93311 13.8359 9.77295 13.1768 10.4224C12.5225 11.0669 11.6753 11.3892 10.6353 11.3892H8.36475V15H6.72412V4.43115ZM8.36475 5.81543V10.0122H10.2471C10.96 10.0122 11.5117 9.8291 11.9023 9.46289C12.293 9.09668 12.4883 8.5791 12.4883 7.91016C12.4883 7.24609 12.293 6.73096 11.9023 6.36475C11.5166 5.99854 10.9673 5.81543 10.2544 5.81543H8.36475Z" fill="white"></path>
                                        </g>
                                        <defs>
                                        <clipPath id="clip0_498_3111">
                                        <rect width="20.9091" height="20" fill="white"></rect>
                                        </clipPath>
                                        </defs>
                                    </svg>                                       
                                </span>
                            {/if}
                        </div>
                        <img class="n" src="{item.img}" alt="" style="width: 20%; height: 20%; margin-top: 20px;"/> <!-- Reduced size and added margin-top -->
                        <p>{item.title}</p>
                    </div>
                {/each}
            </div>
        </div>
    </div>
    {:else}
    <h1 class="shop">Статусы</h1>
    <div class="list1">
        {#each shopList as item, index}
            {#if (!searchText || !searchText.length) || (searchText && item.title.toLowerCase().trim().includes(searchText.toLowerCase().trim()))}     
                <div class="blockrewrad" on:keypress on:click={() => selected(index, item.title)}>
                    <div class="headrewrad">
                        <div class="line {item.line}"></div>
                        {#if item.price > 0}
                            <span>{item.price}
                                <div style="display: flex; align-items: center; margin-left: 10px;"> <!-- Added margin-left -->
                                    <svg width="21" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
                                        <g clip-path="url(#clip0_498_3111)">
                                            <rect x="0.203125" width="20.9091" height="20" rx="2" fill="#6ACA00"></rect>
                                            <path d="M6.72412 4.43115H10.6865C11.7119 4.43115 12.5469 4.75342 13.1914 5.39795C13.8408 6.04248 14.1655 6.87744 14.1655 7.90283C14.1655 8.93311 13.8359 9.77295 13.1768 10.4224C12.5225 11.0669 11.6753 11.3892 10.6353 11.3892H8.36475V15H6.72412V4.43115ZM8.36475 5.81543V10.0122H10.2471C10.96 10.0122 11.5117 9.8291 11.9023 9.46289C12.293 9.09668 12.4883 8.5791 12.4883 7.91016C12.4883 7.24609 12.293 6.73096 11.9023 6.36475C11.5166 5.99854 10.9673 5.81543 10.2544 5.81543H8.36475Z" fill="white"></path>
                                        </g>
                                        <defs>
                                            <clipPath id="clip0_498_3111">
                                                <rect width="20.9091" height="20" fill="white"></rect>
                                            </clipPath>
                                        </defs>
                                    </svg>
                                </div>
                            </span>
                        {/if}
                    </div>
                    <img class="n" src="{item.img}" alt="" style="width: 20%; height: 20%; margin-top: 20px;"/> <!-- Reduced size and added margin-top -->
                    <p>{item.title}</p>
                </div>
            {/if}
        {/each}
    </div>
{/if}
    
    
    