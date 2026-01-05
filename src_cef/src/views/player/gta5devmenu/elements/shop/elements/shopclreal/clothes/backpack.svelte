<script>
    import { accountRedbucks, accountAquacoins } from '@store/account'
    import { executeClient } from '@api/rage'

    export let SetPopup;
    export let searchText;
    export let pagefilter;

    let selectIndex = -1;

    let maxindex;

    let currentIndex = 0;

    const shopList = [
                    {
                        title: "Рюкзак",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/319_0.png",
                        price: 2000,
                        line: "line5",
                        list: [
                            {
                                id: 9000,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/319_0.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9001,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/319_1.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9002,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/319_2.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9003,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/319_3.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9004,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/319_4.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9005,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/319_5.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9006,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/319_6.png",
                                price: 2000,
                                line: "line5",
                            },
                        ]
                    },
                    {
                        title: "Рюкзак",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/320_0.png",
                        price: 1500,
                        line: "line5",
                        list: [
                            {
                                id: 9010,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/320_0.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9011,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/320_1.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9012,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/320_2.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9013,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/320_3.png",
                                price: 1500,
                                line: "line5",
                            },
                        ]
                    },
                    {
                        title: "Рюкзак",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_0.png",
                        price: 2000,
                        line: "line5",
                        list: [
                            {
                                id: 9020,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_0.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9021,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_1.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9022,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_2.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9023,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_3.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9024,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_4.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9025,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_5.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9026,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_6.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9027,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_7.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9028,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_8.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9029,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/321_9.png",
                                price: 2000,
                                line: "line5",
                            },
                        ]
                    },
                    {
                        title: "Рюкзак",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/324_0.png",
                        price: 2000,
                        line: "line5",
                        list: [
                            {
                                id: 9030,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/324_0.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9031,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/324_1.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9032,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/324_2.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9033,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/324_3.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9034,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/324_4.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9035,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/324_5.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9036,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/324_6.png",
                                price: 2000,
                                line: "line5",
                            },
                            ]
                            },
                            {
                        title: "Рюкзак",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/326_0.png",
                        price: 2500,
                        line: "line5",
                        list: [
                            {
                                id: 9040,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/326_0.png",
                                price: 2500,
                                line: "line5",
                            },
                            {
                                id: 9041,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/326_1.png",
                                price: 2500,
                                line: "line5",
                            },
                            {
                                id: 9042,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/326_2.png",
                                price: 2500,
                                line: "line5",
                            },
                            {
                                id: 9043,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/326_3.png",
                                price: 2500,
                                line: "line5",
                            },
                             {
                                id: 9044,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/326_4.png",
                                price: 2500,
                                line: "line5",
                            },
                             {
                                id: 9045,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/326_5.png",
                                price: 2500,
                                line: "line5",
                            },
                            ]
                            },
                            {
                        title: "Рюкзак",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/327_0.png",
                        price: 2000,
                        line: "line5",
                        list: [
                            {
                                id: 9050,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/327_0.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9051,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/327_1.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9052,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/327_2.png",
                                price: 2000,
                                line: "line5",
                            },
                            {
                                id: 9053,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/327_3.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9054,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/327_4.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9055,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/327_5.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9056,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/327_6.png",
                                price: 2000,
                                line: "line5",
                            },
                             {
                                id: 9057,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/327_7.png",
                                price: 2000,
                                line: "line5",
                            },
                            ]
                            },
                            {
                        title: "Рюкзак",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/328_0.png",
                        price: 1500,
                        line: "line5",
                        list: [
                            {
                                id: 9060,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/328_0.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9061,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/328_1.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9062,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/328_2.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9063,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/328_3.png",
                                price: 1500,
                                line: "line5",
                            },
                             {
                                id: 9064,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/328_4.png",
                                price: 1500,
                                line: "line5",
                            },
                             {
                                id: 9065,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/328_5.png",
                                price: 1500,
                                line: "line5",
                            },
                             {
                                id: 9066,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/328_6.png",
                                price: 1500,
                                line: "line5",
                            },
                             {
                                id: 9067,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/328_7.png",
                                price: 1500,
                                line: "line5",
                            },
                            ]
                            },
                            {
                        title: "Рюкзак",
                        desc: "",
                        function: "onSelectC",
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_0.png",
                        price: 1500,
                        line: "line5",
                        list: [
                            {
                                id: 9060,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_0.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9071,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_1.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9072,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_2.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9073,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_3.png",
                                price: 1500,
                                line: "line5",
                            },
                             {
                                id: 9074,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_4.png",
                                price: 1500,
                                line: "line5",
                            },
                             {
                                id: 9075,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_5.png",
                                price: 1500,
                                line: "line5",
                            },
                             {
                                id: 9076,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_6.png",
                                price: 1500,
                                line: "line5",
                            },
                             {
                                id: 9077,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_7.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9077,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_8.png",
                                price: 1500,
                                line: "line5",
                            },
                            {
                                id: 9077,
                                name: "Рюкзак",
                                desc: "",
                                text: "Одежда",
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/329_9.png",
                                price: 1500,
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
    SetPopup();



    // Передаем объект и id в клиентский метод
    executeClient("client.donate.buy.clothes2", item.img, item.price);
    
    //window.notificationAdd(3, 9, `Поздравляем с покупкой`, 3000);
};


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
    <h1 class="shop">Рюкзаки</h1>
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