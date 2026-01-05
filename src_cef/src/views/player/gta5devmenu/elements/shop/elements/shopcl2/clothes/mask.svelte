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
                title: "Маска",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/361_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 361,
                        name: "Маски",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/361_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 36101,
                        name: "Маска",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/361_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 36102,
                        name: "Маска",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/361_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 36103,
                        name: "Маска",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/361_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 36104,
                        name: "Маска",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/361_4.png",
                        price: 3000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Маска",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/360_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 360,
                        name: "Маска",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/360_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 360,
                        name: "Маска",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/360_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 360,
                        name: "Маска",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/360_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 360,
                        name: "Маска",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/360_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 360,
                        name: "Маска",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/360_4.png",
                        price: 3000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Маска",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/359_0.png",
                price: 3000,
                line: "line5",
                list: [
                            {
                                id: 359,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/359_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 35901,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/359_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 35902,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/359_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 35903,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/359_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 35904,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/359_4.png",
                                price: 3000,
                                line: "line5",
                            }
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/358_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 358,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/358_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 35801,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/358_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 35802,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/358_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 35803,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/358_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 35804,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/358_4.png",
                                price: 3000,
                                line: "line5",
                            }
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/355_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 355,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/355_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 35501,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/355_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 35502,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/355_2.png",
                                price: 3000,
                                line: "line5",
                            }
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/352_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 355,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/352_0.png",
                                price: 3000,
                                line: "line5",
                            }
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/344_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 344,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/344_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34401,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/344_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34402,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/344_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34403,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/344_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34404,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/344_4.png",
                                price: 3000,
                                line: "line5",
                            },
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/340_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 340,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/340_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34001,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/340_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34002,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/340_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34003,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/340_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34004,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/340_4.png",
                                price: 3000,
                                line: "line5",
                            },
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/337_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 337,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/337_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33701,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/337_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33702,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/337_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33703,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/337_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33704,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/337_4.png",
                                price: 3000,
                                line: "line5",
                            },
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/330_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 330,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/330_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33001,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/330_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33002,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/330_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33003,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/330_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33004,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/330_4.png",
                                price: 3000,
                                line: "line5",
                            },
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/323_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 323,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/323_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 32301,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/323_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 32302,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/323_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 32303,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/323_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 32304,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/323_4.png",
                                price: 3000,
                                line: "line5",
                            },
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/322_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 322,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/322_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 32201,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/322_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 32202,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/322_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 32203,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/322_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 32204,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/322_4.png",
                                price: 3000,
                                line: "line5",
                            },
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/339_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 33900,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/339_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33910,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/339_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33920,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/339_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33930,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/339_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33940,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/339_4.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 33950,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/339_5.png",
                                price: 3000,
                                line: "line5",
                            },
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/298_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 29800,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/298_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 29810,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/298_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 29820,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/298_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 29830,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/298_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 29840,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/298_4.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 29850,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/298_5.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 29860,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/298_6.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 29870,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/298_7.png",
                                price: 3000,
                                line: "line5",
                            },
                            
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/303_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 30300,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/303_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 30310,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/303_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 30320,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/303_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 30330,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/303_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 30340,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/303_4.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 30350,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/303_5.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 30360,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/303_6.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 30370,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/303_7.png",
                                price: 3000,
                                line: "line5",
                            },
                            
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/317_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 31700,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/317_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 31710,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/317_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 31720,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/317_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 31730,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/317_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 31740,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/317_4.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 31750,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/317_5.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 31760,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/317_6.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 31770,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/317_7.png",
                                price: 3000,
                                line: "line5",
                            },  
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/276_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 27600,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/276_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 27610,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/276_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 27620,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/276_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 27630,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/276_3.png",
                                price: 3000,
                                line: "line5",
                            }
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/221_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 22100,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/221_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 22110,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/221_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 22120,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/221_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 22130,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/221_3.png",
                                price: 3000,
                                line: "line5",
                            }
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/287_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 28700,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/287_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 28710,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/287_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 28720,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/287_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 28730,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/287_3.png",
                                price: 3000,
                                line: "line5",
                            }
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/281_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 28100,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/281_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 28110,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/281_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 28120,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/281_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 28130,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/281_3.png",
                                price: 3000,
                                line: "line5",
                            }
                        ]
                    },
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/313_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 31300,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/313_0.png",
                                price: 3000,
                                line: "line5",
                            },
                        ]
                    },
                    /*
                    {
                    title: "Маска",
                    desc: "",
                    function: "onSelectC",
                    img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/341_0.png",
                    price: 3000,
                    line: "line5",
                    list: [
                            {
                                id: 341,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/341_0.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34101,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/344_1.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34102,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/344_2.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34103,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/344_3.png",
                                price: 3000,
                                line: "line5",
                            },
                            {
                                id: 34104,
                                name: "Маска",
                                desc: "",
                                text: `Одежда`,
                                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/masks/344_4.png",
                                price: 3000,
                                line: "line5",
                            },
                        ]
                    }
                    */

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
    <h1 class="shop">Маски</h1>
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