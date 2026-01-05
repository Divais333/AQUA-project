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
                        title: "Верхняя одежда",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/705_0.png",
                        price: 2000,
                        line: "line5",
                        list: [
                            {
                                id: 9551,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/705_0.png",
                                price: 2000,
                                line: "line5",
                            },
 {
                                id: 9552,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/705_1.png",
                                price: 2000,
                                line: "line5",
                            },
                                                        {
                                id: 9553,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/705_2.png",
                                price: 2000,
                                line: "line5",
                            },
 {
                                id: 9554,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/705_3.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9555,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/705_4.png",
                                price: 2000,
                                line: "line5",
                            },
                        ]
                    },
                                        {
                        title: "Верхняя одежда",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/710_0.png",
                        price: 2500,
                        line: "line5",
                        list: [
                            {
                                id: 9561,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/710_0.png",
                                price: 2500,
                                line: "line5",
                            },
                            {
                                id: 9562,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/710_1.png",
                                price: 2500,
                                line: "line5",
                            },
                        ]
                    },
                    {
                        title: "Верхняя одежда",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/711_0.png",
                        price: 2500,
                        line: "line5",
                        list: [
                            {
                                id: 9571,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/711_0.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9572,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/711_1.png",
                                price: 1500,
                                line: "line5",
                            },
                        ]
                    },
                    {
                        title: "Верхняя одежда",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/712_0.png",
                        price: 2000,
                        line: "line5",
                        list: [
                            {
                                id: 9581,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/712_0.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9582,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/712_1.png",
                                price: 2000,
                                line: "line5",
                            },  
                             {
                                id: 9583,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/712_2.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9584,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/712_3.png",
                                price: 2000,
                                line: "line5",
                            },                                                                                                        
                        ]
                    },
                    {
                        title: "Верхняя одежда",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/714_0.png",
                        price: 2000,
                        line: "line5",
                        list: [
                            {
                                id: 9591,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/714_0.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9592,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/714_1.png",
                                price: 2000,
                                line: "line5",
                            },  
                             {
                                id: 9593,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/714_2.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9594,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/714_3.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9595,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/714_4.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9596,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/714_5.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9597,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/714_6.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9598,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/714_7.png",
                                price: 2000,
                                line: "line5",
                            },
                                                                                     {
                                id: 9599,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/714_8.png",
                                price: 2000,
                                line: "line5",
                            },
                                                                                                                                    
                        ]
                    },
                    {
                        title: "Верхняя одежда",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_0.png",
                        price: 2000,
                        line: "line5",
                        list: [
                            {
                                id: 9601,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_0.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9602,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_1.png",
                                price: 2000,
                                line: "line5",
                            },  
                             {
                                id: 9603,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_2.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9604,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_3.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9605,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_4.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9606,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_5.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9607,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_6.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9608,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_7.png",
                                price: 2000,
                                line: "line5",
                            },
                                                                                     {
                                id: 9609,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_8.png",
                                price: 2000,
                                line: "line5",
                            },
                                                                                                                 {
                                id: 9610,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/715_9.png",
                                price: 2000,
                                line: "line5",
                            },
                                                                                                                                                                
                        ]
                    }, 
                    {
                        title: "Верхняя одежда",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_0.png",
                        price: 2000,
                        line: "line5",
                        list: [
                            {
                                id: 9621,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_0.png",
                                price: 2000,
                                line: "line5",
                            },
                        {
                                id: 9622,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_1.png",
                                price: 2000,
                                line: "line5",
                            },  
                             {
                                id: 9623,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_2.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9624,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_3.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9625,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_4.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id: 9626,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_5.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id:9627,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_6.png",
                                price: 2000,
                                line: "line5",
                            },
                                                         {
                                id:9628,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_7.png",
                                price: 2000,
                                line: "line5",
                            },
                                                                                     {
                                id:9629,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_8.png",
                                price: 2000,
                                line: "line5",
                            },
                                                                                                                 {
                                id:9630,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/716_9.png",
                                price: 2000,
                                line: "line5",
                            },
                                                                                                                                                                
                        ]
                    }, 
                                        {
                        title: "Верхняя одежда",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/832_0.png",
                        price: 1000,
                        line: "line5",
                        list: [
                            {
                                id: 9641,
                                name: "Верхняя одежда",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/tops/832_0.png",
                                price: 1000,
                                line: "line5",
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
        window.pageloadf2 (4);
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
    SetPopup();



    // Передаем объект и id в клиентский метод
    executeClient("client.donate.buy.clothes2", item.img, item.price);
    
    //window.notificationAdd(3, 9, `Поздравляем с покупкой`, 3000);
};

    const onSendPoint = () => {
    executeClient ("client.waypoint.rb.clothes");    
    window.notificationAdd(3, 9, `Построен маршут к магазину одежды за RB валюту`, 6000);
    }

</script>
{#if selectIndex > -1}
    <div class="selectblockcl">
        {#each shopList[selectIndex].list as item, index}
        <div class="blgf" class:act={index === 0}>
            <div class="headsbcl">
                <h1>{item.name}</h1>
                <span>{item.price}
                    <svg class="custom-icon" width="20" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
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
                <div class="btnbuy" style="margin-right: 40px;" on:keypress on:click={() => onBuy (item)}>Купить предмет</div> 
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
                                <svg class="custom-icon" width="20" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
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
                        </div>
                        <img src="{item.img}" alt=""/>
                        <p>{item.title}</p>
                    </div>
                {/each}
            </div>
        </div>
    </div>
    {:else}
    <h1 class="shop">Верх</h1>
    <div class="list1">
        {#each sortedShopList as item, index}
            {#if (!searchText || !searchText.length) || (searchText && item.title.toLowerCase().trim().includes(searchText.toLowerCase().trim()))}     
                <div class="blockrewrad" on:keypress on:click={() => selected (index, item.title)}>
                    <div class="headrewrad">
                        <div class="line {item.line}"></div>
                        <span>{item.price}
                            <div style="width: 5px; opacity: 0;">•</div>      
                            <svg class="custom-icon" width="20" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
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
                        <div style="display: flex; align-items: center;">                               
                    </span>
                    </div>
                    <img class="n" src="{item.img}" alt=""/>
                    <p>{item.title}</p>
                </div>
            {/if}
        {/each}
    </div>
{/if}