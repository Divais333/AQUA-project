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
                title: "Акссесуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_0.png",
                price: 4000,
                line: "line5",
                list: [
                    {
                        id: 243,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_0.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24301,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_1.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24302,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_2.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24303,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_3.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24304,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_4.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24305,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_5.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24306,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_6.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24307,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_7.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24308,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_8.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24309,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_9.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24310,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_10.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24311,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_11.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24312,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_12.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24313,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_13.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24314,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_14.png",
                        price: 4000,
                        line: "line5",
                    },
                    {
                        id: 24315,
                        name: "Акссесуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/243_15.png",
                        price: 4000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/290_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 290,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/290_0.png",
                        price: 3000,
                        line: "line4",
                    },
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/291_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 291,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/291_0.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 29101,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/291_1.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/292_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 292,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/292_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/293_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 293,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/293_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/295_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 295,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/295_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/296_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 296,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/296_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/297_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 297,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/297_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/298_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 298,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/298_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/299_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 299,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/299_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/300_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 300,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/300_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/301_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 301,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/301_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/302_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 302,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/302_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/303_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 303,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/303_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/304_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 304,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/304_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/305_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 305,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/305_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/306_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 306,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/306_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/307_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 307,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/307_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/308_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 308,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/308_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/309_0.png",
                price: 3000,
                line: "line4",
                list: [
                    {
                        id: 309,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/309_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/240_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 240000,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/240_0.png",
                        price: 3000,
                        line: "line4",
                    },
                    {
                        id: 240100,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/240_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 240200,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/240_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 240300,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/240_3.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/242_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 242000,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/242_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/245_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 245000,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/245_0.png",
                        price: 3000,
                        line: "line4",
                    }
                ]
            },
            {
                title: "Аксессуар",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_0.png",
                price: 10000,
                line: "line5",
                list: [
                    {
                        id: 319000,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_0.png",
                        price: 10000,
                        line: "line5",
                    },
                    {
                        id: 319010,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_1.png",
                        price: 10000,
                        line: "line5",
                    },
                    {
                        id: 319020,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_2.png",
                        price: 10000,
                        line: "line5",
                    },
                    {
                        id: 319030,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_3.png",
                        price: 10000,
                        line: "line5",
                    },
                    {
                        id: 319040,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_4.png",
                        price: 10000,
                        line: "line5",
                    },
                    {
                        id: 319050,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_5.png",
                        price: 10000,
                        line: "line5",
                    },
                    {
                        id: 319060,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_6.png",
                        price: 10000,
                        line: "line5",
                    },
                    {
                        id: 319070,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_7.png",
                        price: 10000,
                        line: "line5",
                    },
                    {
                        id: 319080,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_8.png",
                        price: 10000,
                        line: "line5",
                    },
                    {
                        id: 319090,
                        name: "Аксессуар",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/319_9.png",
                        price: 10000,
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
        window.pageloadf2 (3);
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
        executeClient ("client.donate.buy.clothes", item.id);
        window.notificationAdd(3, 9, `Поздравляем с покупкой`, 3000);
    }
    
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
                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                        <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                    </svg>                              
                </span>
                <div class="btnbuy" style="margin-right: 40px;" on:keypress on:click={() => onBuy (item)}>Купить предмет</div>
                <div class="btnbuy" on:keypress on:click={() => onSendPoint ()}>Построить маршрут до магазина за RB</div>       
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
    <h1 class="shop">Аксессуары</h1>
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