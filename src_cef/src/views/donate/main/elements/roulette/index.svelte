<script>
//    import { translateText } from 'lang'
    import { onDestroy } from 'svelte';
    import {executeClient, executeClientAsync} from '@api/rage'
    import { selectCase } from './state.js'
    import { format } from '@api/formatter'
    import { accountRedbucks, accountAquacoins, accountUnique } from '@store/account'
    import './main.css';
    
    let isLoad = false;
    let caseData = {}
    executeClientAsync("donate.roulette.getCase", $selectCase).then((result) => {
        if (result && typeof result === "string") {
            caseData = JSON.parse(result);
            isLoad = true;
        }
    });
    const SetView = (view) => {
        SelectView = view;
    }

    let SelectPopup = "";
    let SelectPopupData = null;
    let AreaPopup = false;

    const SetPopup = (popup = null, data = null) => {
        if (popup === -1 && AreaPopup)
            return;
        SelectPopupData = data;
        SelectPopup = popup;
    }
    
    let antiFlud = 0;

    let currentCount = 1;
    let toggledFast = false;

    const onOpen = (_toggledFast = false) => {
        if (antiFlud > new Date().getTime())
            return;
        else if ($accountAquacoins < getPrice (caseData.price * currentCount, caseData.index, $accountUnique))
            return window.notificationAdd(4, 9, `Недостаточно AquaCoins!`, 3000);
        antiFlud = new Date().getTime() + 2500;
        toggledFast = _toggledFast;
        executeClient ("client.roullete.buy.ac", caseData.index, currentCount);
    }

    const getPrice = (price, index, unique) => {
        if (unique && unique.split("_")) {
            let getData = unique.split("_");
            if (getData[0] === "cases" && Number (getData[1]) === index && Number (getData[2]) === 0) {
                price = Math.round (price * 0.7);
            }
        }
        return price;
    }
    
    const onDonate = () => {
    executeClient('client.donate.open.site')
	}

    const onCurrentCount = (count) => {
        if (antiFlud > new Date().getTime())
            return;
            
        currentCount  = count;
    }


</script>

<link href="https://cdn.jsdelivr.net/npm/font-proxima-nova@1.0.1/style.min.css" rel="stylesheet">

{#if isLoad}
<div id="app">
    <div class="cases_wallpaper">
        <div class="cases_header">
            <div class="cases_header_left">
                <div class="cases_header_left-back" on:keypress={() => {}} on:click={() => SetView ("Cases")}>
                    <svg xmlns="http://www.w3.org/2000/svg" width="1.2093518518518518vh" height="0.7028703703703704vh" viewBox="0 0 13.061 7.591"> <path d="M297.128,108l6,6,6-6" transform="translate(-296.598 -107.47)"></path> </svg>
                </div>
                {caseData.name}
            </div>
            <div class="cases_header_right">
                <div class="cases_header_right-coins">
                    <img class="cases_header_right-coins_pic" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/rbcoin.svg" alt="">
                    <span class="cases_header_right-coins_text">{format("money", $accountRedbucks)}</span>
                </div>
                    <div class="cases_header_right-coins">
                        <img class="cases_header_right-coins_pic" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/acoin.svg" alt="">
                        <span class="cases_header_right-coins_text">{format("money", $accountAquacoins)}</span>
                </div>
                <div class="cases_header_right-replenish" on:keypress on:click={() => SelectPopup = "PopupInfo" }>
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
            <div class="cases_content_data">
                <div class="cases_content_data-descr">
                    <p>{caseData.name}</p>
                    <span>{caseData.desc}</span>
                </div>
                <div class="cases_content_data-case">
                    <img src="{document.cloud + `img/roulette/${caseData.image}.png`}" alt="">
                </div>
                <div class="cases_content_data-buy">
                    <span>ПРИОБРЕСТИ КЕЙСЫ</span>
                    <div class="cases_content_data-buy-amount"> 
                        <div class="cases_content_btns-amount-amounts">
                            <div class="cases_content_btns-amount-amounts_item" class:active={currentCount === 1} on:keypress={() => {}} on:click={() => onCurrentCount (1)}>1</div>
                            <div class="cases_content_btns-amount-amounts_item" class:active={currentCount === 2} on:keypress={() => {}} on:click={() => onCurrentCount (2)}>2</div>
                            <div class="cases_content_btns-amount-amounts_item" class:active={currentCount === 3} on:keypress={() => {}} on:click={() => onCurrentCount (3)}>3</div>
                            <div class="cases_content_btns-amount-amounts_item" class:active={currentCount === 4} on:keypress={() => {}} on:click={() => onCurrentCount (4)}>4</div>
                            <div class="cases_content_btns-amount-amounts_item" class:active={currentCount === 5} on:keypress={() => {}} on:click={() => onCurrentCount (5)}>5</div>
                        </div>
                    </div>
                    <div class="cases_content_data-buy-pay" on:keypress={() => {}} on:click={() => onOpen()}>{('Купить за')} {format("money", getPrice (caseData.price * currentCount, caseData.index, $accountUnique))} AC</div>
                </div>
            </div>
            <div class="cases_content_prizes">
                <span>Содержимое кейса</span>
                <div class="cases_content_prizes_list">
                    {#each caseData.items as value, index}
                        <div class="cases_content_prizes_list-item">
                            <div class="cases_content_prizes_list-item-line {value.color}"></div>
                            <img src="{document.cloud + `img/roulette/${value.image}.png`}" alt="">
                            <span>{value.title}</span>
                        </div>
                    {/each}
                </div>
            </div>
        </div>
    </div>
</div>
{/if}

<style>
    body {
        overflow: hidden;
        user-select: none;
        font-family: 'ProximaNova', sans-serif;
    }
</style>