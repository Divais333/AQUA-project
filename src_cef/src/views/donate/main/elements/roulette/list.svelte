<script>
//    import { translateText } from 'lang'
    import {executeClient, executeClientAsync} from '@api/rage'
    import { selectCase } from './state.js'
    import { format } from '@api/formatter'
    import { accountUnique } from '@store/account'
    import { accountRedbucks } from '@store/account'
    import { accountAquacoins } from '@store/account'

    export let SetView;



    let caseData = [];
    
    const onOpenCase = (index) => {
        selectCase.set(index);
        SetView("Roulette");
    }

    const onDonate = () => {
        executeClient('client.donate.open.site')
	}

    const getPrice = (price, index, unique) => {
        if (unique && unique.split("_")) {
            let getData = unique.split("_");
            if (getData[0] === "cases" && Number(getData[1]) === index && Number(getData[2]) === 0) {
                price = Math.round(price * 0.7);
            }
        }
        return price;
    }

    let shopList = [];
    let casesData = [];

    let isLoad = false;

    executeClientAsync("donate.roulette.getList").then((result) => {
        if (result && typeof result === "string") {
            result = JSON.parse(result);

            shopList = result.shopList;
            casesData = result.caseData;
            caseData = casesData.filter(caseItem => shopList.some(shopItem => shopItem.cases.includes(caseItem.index)));
            isLoad = true;
        }
    });

</script>


<div id="app">
    <div class="cases_wallpaper">
        <div class="cases_header">
            <div class="cases_header_left">
                <div class="cases_header_left-back">
                    <svg xmlns="http://www.w3.org/2000/svg" width="1.2093518518518518vh" height="0.7028703703703704vh" viewBox="0 0 13.061 7.591"> <path d="M297.128,108l6,6,6-6" transform="translate(-296.598 -107.47)"></path> </svg>
                </div>
                КЕЙСЫ
            </div>
            <div class="cases_header_right">
                <div class="cases_header_right-coins">
                    <img class="cases_header_right-coins_pic" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/rbcoin.svg" alt="">
                    <span class="cases_header_right-coins_text">{$accountRedbucks}</span>
                </div>
                <div class="cases_header_right">
                    <img class="cases_header_right-coins_pic" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/acoin.svg" alt="">
                    <span class="cases_header_right-coins_text">{$accountAquacoins}</span>
                </div>
                <!--
                <div class="cases_header_right-entercode">
                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="1.6666666666666665vh" height="1.6666666666666665vh" viewBox="0 0 18 18" class="cases_header_right-entercode_pic"> <path d="M9,0a9,9,0,1,0,9,9A9.01,9.01,0,0,0,9,0Zm3.938,9.75H9.75v3.188a.75.75,0,0,1-1.5,0V9.75H5.063a.75.75,0,0,1,0-1.5H8.25V5.063a.75.75,0,0,1,1.5,0V8.25h3.188a.75.75,0,1,1,0,1.5Zm0,0"></path> </svg>
                    <span class="cases_header_right-entercode-text">Ввести код</span>
                </div>
                -->
                <div class="cases_header_right-replenish">
                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="1.6666666666666665vh" height="1.6666666666666665vh" viewBox="0 0 18 18" class="cases_header_right-replenish_pic"> <path d="M9,0a9,9,0,1,0,9,9A9.01,9.01,0,0,0,9,0Zm3.938,9.75H9.75v3.188a.75.75,0,0,1-1.5,0V9.75H5.063a.75.75,0,0,1,0-1.5H8.25V5.063a.75.75,0,0,1,1.5,0V8.25h3.188a.75.75,0,1,1,0,1.5Zm0,0"></path> </svg>
                    <span class="cases_header_right-replenish_text" on:keypress={() => {}} on:click={onDonate}>Пополнить</span>
                </div>
                <div class="cases_header_right-exit">
                    <span class="cases_header_right-exit_tilte">Выход</span>
                    <div class="cases_header_right-exit_key">Esc</div>
                </div>
            </div>
        </div>
        <div class="cases_content">
            <div class="cases_list">
                {#each caseData as item}
                    {#if item.index < 5 || item.index > 14}
                        <div class="case_list-item" on:click={() => onOpenCase (item.index)}>
                            <img src="{document.cloud + `img/roulette/${item.image}.png`}" alt="">
                            <span class="case_list-item_tilte">{item.name}</span>
                            <div class="case_list-item_price" style="margin-top: .65vh;">
                                <p>{format("money", getPrice (item.price, item.index, $accountUnique))}</p>
                                <svg id="Group_1326" data-name="Group 1326" xmlns="http://www.w3.org/2000/svg" width="2.0370370370370368vh" height="2.0370370370370368vh" viewBox="0 0 22 22" class="icon-price"><image href="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/acoin.svg" x="0" y="0" height="22" width="22"/></svg>
                            </div>
                        </div>
                    {/if}
                {/each}
            </div>
        </div>
    </div>        
</div>          
<style>
    body {
    overflow: hidden;
    user-select: none;
    font-family: 'ProximaNova', sans-serif;
}

.cases_wallpaper {
    width: 100%;
    height: 100%;
    position: absolute;
    top: 0;
    left: 0;
    display: flex;
    flex-direction: column;
    color: #fff;
}

.cases_header {
    min-height: 7.5901250000000005vh;
    padding: 0 2.776875vh;
    background-color: hsl(0, 0%, 7%);
    position: relative;
    
    display: flex;
    align-items: center;
    justify-content: space-between;
}

.cases_header_left-back {
    width: 2.776875vh;
    height: 2.776875vh;
    border-radius: 50%;
    background-color: hsla(0, 0%, 100%, .05);
    transition: background-color .2s ease;
    margin-right: 1.3884375vh;
    cursor: pointer;
    display: flex;
    justify-content: center;
    align-items: center;
}

.cases_header_left-back svg {
    width: 1.1107500000000001vh;
    height: 0.5553750000000001vh;
    transform: rotate(90deg);
    stroke: #ffffff69;
    fill: none;
    transition: .2s ease;
}

.cases_header_left-back:hover {
    background-color: hsla(0, 0%, 100%, .2);
}

.cases_header_left-back:hover svg {
    stroke: #ffffff96;
}

.cases_header_left {
    font-weight: 700;
    font-style: normal;
    font-size: 2.3140625000000004vh;
    color: #fff;
    display: flex;
    align-items: center;
    gap: .65vh;
    text-transform: uppercase;
    white-space: nowrap;
}

.cases_header_right {
    display: flex;
    align-items: center;
}

.cases_header_right-coins {
    margin-right: 1.85125vh;
    display: flex;
    align-items: center;
}

.cases_header_right-coins_pic {
    width: 1.85125vh;
    height: 1.85125vh;
}

.cases_header_right-coins_text {
    font-weight: 700;
    font-style: normal;
    font-size: 2.036375vh;
    color: #fff;
    margin-left: .5553750000000001vh;
}

.cases_header_right-replenish,
.cases_header_right-entercode {
    background-color: hsla(0, 0%, 100%, .04);
    padding: 1.1107500000000001vh 1.85125vh 1.1107500000000001vh 1.295875vh;
    border-radius: .5553750000000001vh;
    transition: background-color .2s ease;
    cursor: pointer;
    display: flex;
    align-items: center;
}

.cases_header_right-entercode span,
.cases_header_right-replenish span {
    font-weight: 500;
    font-style: normal;
    font-size: 1.481vh;
    color: hsla(0, 0%, 100%, .5);
    margin-left: .7405vh;
    transition: color .2s ease;
}

.cases_header_right-entercode svg,
.cases_header_right-replenish svg {
    width: 1.295875vh;
    height: 1.295875vh;
    fill: hsla(0, 0%, 100%, .25);
    transition: fill .2s ease;
}

.cases_header_right-entercode:hover,
.cases_header_right-replenish:hover {
    background-color: #424242;
}

.cases_header_right-entercode:hover span,
.cases_header_right-replenish:hover span {
    color: hsla(0, 0%, 100%, .9);
}

.cases_header_right-entercode:hover svg,
.cases_header_right-replenish:hover svg {
    fill: hsla(0, 0%, 100%, .5);
}

.cases_header_right-replenish {
    margin-left: .37025vh;
}

.cases_header_right-exit {
    margin-left: 1.85125vh;
    display: flex;
    align-items: center;
}

.cases_header_right-exit_tilte {
    font-weight: 500;
    font-style: normal;
    font-size: 1.295875vh;
    color: hsla(0, 0%, 98%, .5);
}

.cases_header_right-exit_key {
    font-weight: 500;
    font-style: normal;
    font-size: 1.295875vh;
    color: #111;
    margin-left: .7405vh;
    background-color: #fbfbfb;
    padding: .41653125vh .7405vh;
    border-radius: .27768750000000003vh;
}

.cases_content {
    background-color: rgba(28, 28, 28, .9);
    width: 100%;
    height: 100%;
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 1.65vh;
}

.cases_content_data {
    position: relative;
    top: 1.86vh;
    width: 97%;
    height: 32.582vh;
    border-radius: 1vh;
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 1vh;
    border: .3vh solid #1e1e1e;
    background-color: hsla(0, 0%, 5%, .7);
}

.cases_content_data-descr {
    width: 31.396875vh;
    background-color: #1e1e1e;
    border-radius: 1.481vh;
    padding: 2.3140625000000004vh 2.776875vh 2.776875vh 2.776875vh;
    display: flex;
    flex-direction: column;
}

.cases_content_data-descr p {
    font-weight: 800;
    font-style: normal;
    font-size: 1.666125vh;
    color: #fff;
    text-transform: uppercase;
}

.cases_content_data-descr span {
    font-weight: 500;
    font-style: normal;
    font-size: 1.295875vh;
    color: hsla(0, 0%, 100%, .5);
    margin-top: 1.295875vh;
}

.cases_content_data-case {
    display: flex;
    justify-content: center;
    position: relative;
    min-width: 27.028250000000003vh;
    height: 27.028250000000003vh;
    margin: 0 3.7025vh;
}

.cases_content_data-case img {
    width: inherit;
    height: inherit;
}

.cases_content_data-case-count {
    position: absolute;
    background: #1b1b1b;
    border-radius: 0.7405vh;
    padding: 0.925625vh 0.7405vh;
    bottom: 0;
    display: flex;
    align-items: center;
}

.cases_content_data-case-count_icon {
    width: 1.3884375vh;
    height: 1.3884375vh;
    border-radius: 0.37025vh;
    background-color: #e81c5a;
    display: flex;
    justify-content: center;
    align-items: center;
}

.cases_content_data-case-count_icon svg {
    width: 0.925625vh;
    height: 0.6479375vh;
}

.cases_content_data-case-count span {
    font-weight: 500;
    font-style: normal;
    font-size: 1.1107500000000001vh;
    margin-left: 0.5553750000000001vh;
    color: hsla(0, 0%, 100%, .5);
}

.cases_content_data-case-count b {
    font-weight: 500;
    font-style: normal;
    color: #fff;
}

.cases_content_data-buy {
    display: flex;
    flex-direction: column;
    gap: 1vh;
}

.cases_content_data-buy span {
    font-weight: 700;
    font-style: normal;
    font-size: 1.9vh;
    color: #fff;
    text-transform: uppercase;
}

.cases_content_data-buy-pay {
    min-width: 30vh;
    background-color: hsla(0, 0%, 100%, .05);
    border-radius: 0.7405vh;
    padding: 0 1.85125vh;
    height: 5.81325vh;
    display: flex;
    justify-content: center;
    font-size: 1.65vh;
    font-weight: 600;
    align-items: center;
    transition: background-color .2s ease;
    width: inherit;
}

.cases_content_data-buy-pay:hover {
    background-color: #e81c5a;
}

.cases_content_btns {
    display: flex;
    align-items: center;
    margin-top: 2.45vh;
    gap: 1.65vh;
}

.cases_content_btns-amount {
    display: flex;
    align-items: center;
    gap: 1.45vh;
}

.cases_content_btns-amount span {
    font-weight: 700;
    font-style: normal;
    font-size: 1.45vh;
    color: #fff;
    text-transform: uppercase;
}

.cases_content_btns-amount-amounts {
    display: flex;
    align-items: center;
    gap: .45vh;
}

.cases_content_btns-amount-amounts_item {
    font-weight: 700;
    font-style: normal;
    font-size: 1.481vh;
    width: 3.7025vh;
    border-radius: 12px;
    min-height: 3.7025vh;
    border-radius: 0.7405vh;
    border: .1vh solid #292929;
    background-color: #111;
    transition: .2s ease;
    transition-property: background-color, border-color;
    display: flex;
    justify-content: center;
    align-items: center;
}

.cases_content_btns-amount-amounts_item:hover {
    background-color: #e81c5a;
    border-color: #e81c5a;
}

.cases_content_btns-open {
    font-weight: 700;
    font-style: normal;
    font-size: 1.481vh;
    height: 6vh;
    width: 27.028250000000003vh;
    display: flex;
    align-items: center;
    justify-content: center;

    color: #fff;
    text-transform: uppercase;
    border-radius: 1.1107500000000001vh;
    background-image: linear-gradient(180deg, #e81c5a, #ce154d);
}

.cases_content_btns-fustopen {
    font-weight: 700;
    font-style: normal;
    font-size: 1.481vh;
    height: 6vh;
    width: 27.028250000000003vh;
    display: flex;
    align-items: center;
    justify-content: center;
    color: #fff;
    text-transform: uppercase;
    border-radius: 1.1107500000000001vh;
    background: #ffffff2c;
}

.cases_content_prizes {
    display: flex;
    flex-direction: column;
    gap: 1vh;
    align-items: center;
    margin-top: .3vh;
}

.cases_content_prizes span {
    font-weight: 700;
    font-style: normal;
    font-size: 1.75vh;
    color: #fff;
    text-transform: uppercase;
}

.cases_content_prizes_list {
    display: flex;
    flex-wrap: wrap;
    gap: 1vh;
    overflow-y: auto;
    overflow-x: hidden;
    width: 97%;
    height: 43vh;
}

.cases_content_prizes_list::-webkit-scrollbar {
    display: none;
}

.cases_content_prizes_list-item {
    display: flex;
    flex-direction: column;
    align-items: center;
    min-width: 23.65vh;
    zoom: .856;
    max-height: 20vh;
    border-radius: .65vh;
    padding: 2vh;
    justify-content: center;
    overflow: hidden;
    background: hsla(0, 0%, 5%, .7);
}

.cases_content_prizes_list-item-line {
    width: 3vh;
    height: .35vh;
    border-radius: 999vh;
    background-color: #feb336;
    box-shadow: 0 0 8rem 4rem rgba(254,179,54,.25);
    margin-right: auto;
}

.cases_content_prizes_list-item img {
    width: 20vh;
    height: 18vh;
    object-fit: contain;
}

.cases_content_prizes_list-item span {
    width: 100%;
    font-weight: 600;
    font-style: normal;
    font-size: 1.65vh;
}


.cases_content_prizes_list-list {
    overflow: hidden;
    width: 96%;
    display: flex;
    align-items: center;
    gap: 1vh;
}

.cases_list {
    flex-wrap: wrap;
    gap: 1.3884375vh .641%;
    padding: 2.776875vh;
    max-height: 92.377375vh;
    overflow-y: auto !important;
    align-content: flex-start;
    width: 97.4%;
    height: 94%;
    display: flex;
    flex-direction: row;
}

.cases_list::-webkit-scrollbar {
    display: none;
}

.case_list-item {
    padding-bottom: 2.962vh;
    width: 19.35%;
    min-width: 22.3vh;
    height: 34.025000000000006vh;
    background-color: #111;
    border-radius: 1.1107500000000001vh;
    border: .16vh solid #292929;
    position: relative;
    cursor: pointer;
    transition: background-color .2s ease;
    display: flex;
    align-items: center;
    flex-direction: column;
}

.case_list-item:hover {
    background-color: #000000;
}

.case_list-item img {
    width: 22.585250000000002vh;
    height: 22.585250000000002vh;
    margin-top: 3.2396875vh;
    -o-object-fit: contain;
    object-fit: contain;
    -o-object-position: center;
    object-position: center;
}

.case_list-item .case_list-item_tilte {
    font-weight: 700;
    font-style: normal;
    font-size: 1.495875vh;
    color: #fff;
    margin-top: 1.3884375vh;
    width: 22.585250000000002vh;
    text-align: center;
    height: 3.6099375vh;
    display: flex;
    align-items: center;
    justify-content: center;
}

.case_list-item_price {
    display: flex;
    align-items: center;
    gap: .65vh;
}

.case_list-item_price p {
    font-size: 1.766125vh;
    font-style: normal;
    font-weight: 700;
    line-height: 100%;
}

.case_list-item_price svg {
    width: 1.666125vh;
    height: 1.666125vh;
}
</style>