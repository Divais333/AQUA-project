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
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/126_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 126000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/126_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 126030,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/126_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 126040,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/126_4.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/128_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 126000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/128_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 126010,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/128_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 126020,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/128_2.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/176_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 176000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/176_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 176100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/176_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 176200,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/176_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 176300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/176_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 176400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/176_4.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 176500,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/176_5.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 176600,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/176_6.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/170_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 170000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/170_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 170100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/170_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 170200,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/170_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 170300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/170_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 170400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/170_4.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 170500,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/170_5.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 170600,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/170_6.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/184_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 184000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/184_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 184100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/184_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 184200,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/184_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 184300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/184_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 184400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/184_4.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 184500,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/184_5.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 184600,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/184_6.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/183_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 183000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/183_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 183100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/183_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 183200,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/183_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 183300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/183_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 183400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/183_4.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 183500,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/183_5.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 183600,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/183_6.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/182_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 182000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/182_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 182100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/182_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 182200,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/182_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 182300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/182_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 182400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/182_4.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 182500,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/182_5.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 182600,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/182_6.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/181_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 181000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/181_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 181100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/181_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 181200,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/181_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 181300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/181_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 181400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/181_4.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 181500,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/181_5.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 181600,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/181_6.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/180_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 180000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/180_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 180100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/180_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 180200,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/180_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 180300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/180_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 180400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/180_4.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 180500,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/180_5.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 180600,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/180_6.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/179_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 179000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/179_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 179100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/179_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 179200,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/179_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 179300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/179_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 179400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/179_4.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 179500,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/179_5.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 179600,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/179_6.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_1.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 186100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 1861100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_11.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_12.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 1861200,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_12.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 1861300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_13.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 1861400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_14.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 1861500,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_15.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 1861600,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_16.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 1861700,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_17.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_18.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 1861800,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_18.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 1862100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_21.png",
                        price: 3000,
                        line: "line5",
                    }
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_20.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 1862000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/186_20.png",
                        price: 3000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/200_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 200000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/200_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 200100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/200_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 200200,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/200_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 200300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/200_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 200400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/200_4.png",
                        price: 3000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/203_0.png",
                price: 3000,
                line: "line5",
                list: [
                    {
                        id: 203000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/203_0.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 203100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/203_1.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 203203,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/203_2.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 203300,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/203_3.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 203400,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/203_4.png",
                        price: 3000,
                        line: "line5",
                    },
                    {
                        id: 203500,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/203_5.png",
                        price: 3000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/204_1.png",
                price: 5000,
                line: "line5",
                list: [
                    {
                        id: 204010,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/204_1.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 204020,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/204_2.png",
                        price: 5000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/204_7.png",
                price: 5000,
                line: "line5",
                list: [
                    {
                        id: 204070,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/204_7.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 204080,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/204_8.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 204090,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/204_9.png",
                        price: 5000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/205_6.png",
                price: 5000,
                line: "line5",
                list: [
                    {
                        id: 205060,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/205_6.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 205070,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/205_7.png",
                        price: 5000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/205_8.png",
                price: 5000,
                line: "line5",
                list: [
                    {
                        id: 205080,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/205_8.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 205090,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/205_9.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 2050100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/205_10.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 2050110,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/205_11.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 2050120,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/205_12.png",
                        price: 5000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/202_0.png",
                price: 5000,
                line: "line5",
                list: [
                    {
                        id: 202000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/202_0.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 202010,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/202_1.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 202020,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/201_2.png",
                        price: 5000,
                        line: "line5",
                    },
                    {
                        id: 202030,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/201_3.png",
                        price: 5000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_0.png",
                price: 2000,
                line: "line5",
                list: [
                    {
                        id: 195000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_0.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 195010,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_1.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 195020,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_2.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 195030,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_3.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 195040,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_4.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 195050,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_5.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 195060,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_6.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 195070,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_7.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 195080,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_8.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 195090,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_9.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 1950100,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_10.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 1950110,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/195_11.png",
                        price: 2000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/169_0.png",
                price: 2000,
                line: "line5",
                list: [
                    {
                        id: 169000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/169_0.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 169010,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/169_1.png",
                        price: 2000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/185_16.png",
                price: 2000,
                line: "line5",
                list: [
                    {
                        id: 1850160,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/185_16.png",
                        price: 2000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/185_8.png",
                price: 2000,
                line: "line5",
                list: [
                    {
                        id: 185080,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/185_8.png",
                        price: 2000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/185_22.png",
                price: 2000,
                line: "line5",
                list: [
                    {
                        id: 1850220,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/185_22.png",
                        price: 2000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/209_0.png",
                price: 2000,
                line: "line5",
                list: [
                    {
                        id: 209000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/209_0.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 209010,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/209_1.png",
                        price: 2000,
                        line: "line5",
                    },
                ]
            },
            {
                title: "Рюкзак",
                desc: "",
                function: "onSelectC",
                img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/201_0.png",
                price: 2000,
                line: "line5",
                list: [
                    {
                        id: 201000,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/201_0.png",
                        price: 2000,
                        line: "line5",
                    },
                    {
                        id: 201070,
                        name: "Рюкзак",
                        desc: "",
                        text: `Одежда`,
                        img: "https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/201_7.png",
                        price: 2000,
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
        window.pageloadf2 (7);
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
    <h1 class="shop">Рюкзаки</h1>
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