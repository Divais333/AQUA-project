<script>
//    import { translateText } from 'lang'
    export let popupData;
    import { onDestroy } from 'svelte';
    import {executeClient, executeClientAsync} from '@api/rage'
    import { accountRedbucks, accountAquacoins, accountUnique } from '@store/account'
    import { format } from '@api/formatter'
    import './main.css';
    import './main.sass';

    let caseData = {}
    const getData = () => {
        executeClientAsync("donate.roulette.getCaseOne").then((result) => {
            if (result && typeof result === "string") {
                caseData = JSON.parse(result);
                selectCaseToItems = caseData.items;
                casesData = GetRouletteData ()
                isLoad = true;
            }
        });
    }
    
    executeClient ("client.donate.roulette.loadCase", popupData);

    let isLoad = false;

    import { addListernEvent } from '@api/functions';
    addListernEvent ("donate.roulette.initCase", getData)
    
    import PoputWin from './popupprise.svelte'
    import { each } from 'svelte/internal';
    let dataPopup;
    let isPopup;

    const maxCount = 8;

    const SetPopup = (toggled = false, data = null) => {
        dataPopup = data;
        isPopup = toggled;
    } 

    let antiFlud = 0;

    const getRndInteger = (min, max) => {
        return Math.floor(Math.random() * (max - min + 1) ) + min;
    }

    const GetRouletteData = () => {
        let _casesData = [];
        for(let i = 0; i < maxCount; i++) {
            let newItems = [];
            const sCase = caseData.items;
            let randToIndex;

            for (let i = 0; i < 50; i++) {
                randToIndex = getRndInteger (0, sCase.length - 1);
                newItems = [
                    ...newItems,
                    sCase[randToIndex]
                ]
            }

            _casesData.push({
                randomBlocks: newItems,
                startRandomBlocks: newItems.slice(0, 9),
                winBlock: {},
                carousel: 0,
                carouselStart: 0,
                fixСarousel: true,
                IntervalId: null,
            });
        }
        return _casesData;
    }

    let currentCount = 1;
    let
        casesData = {},
        toggledFast = false,
        selectCaseToItems = [];

    let isConfirm = false;
    const Confirm = (data) => {
        if (isConfirm)
            return;

        isConfirm = true;
        data.forEach((caseItem, caseindex) => {
            const elemWidth = document.querySelector(`#popuponate__roulette .newdonate__roulette-main:nth-child(${caseindex + 1}) .newdonate__roulette-element:first-child`);
            let newItems = casesData [caseindex].startRandomBlocks;
            let randToIndex;
            for (let index = newItems.length; index < 50; index++) {
                
                if (index === caseItem.Index) {
                    newItems = [
                        ...newItems,
                        selectCaseToItems[caseItem.ItemIndex]
                    ];
                } else {
                    randToIndex = getRndInteger (0, selectCaseToItems.length - 1);

                    newItems = [
                        ...newItems,
                        selectCaseToItems[randToIndex]
                    ];
                }                    
            }

            const randomCarousel = Math.round(getRndInteger (0 - (elemWidth.clientWidth / 2) + 10, elemWidth.clientWidth / 2) - 10);

            casesData [caseindex] = {
                fixСarousel: false,
                //carousel: (elemWidth.clientWidth * (caseItem.Index - 1) + randomCarousel),
                winBlock: caseItem,
                randomBlocks: newItems,
                startRandomBlocks: newItems.slice(caseItem.Index - 3, caseItem.Index + 6),
                carouselStart: randomCarousel
            }
            setTimeout(() => {
                const first = document.querySelector(`#popuponate__roulette .newdonate__roulette-main:nth-child(${caseindex + 1}) .newdonate__roulette-element:nth-child(4)`);
                const realCarousel = document.querySelector(`#popuponate__roulette .newdonate__roulette-main:nth-child(${caseindex + 1}) .newdonate__roulette-element:nth-child(${caseItem.Index + 1})`);
                
                casesData [caseindex].carousel = (realCarousel.getBoundingClientRect().x - first.getBoundingClientRect().x + randomCarousel);

                if (!toggledFast) {
                    let stopToCord = -1;
                    casesData [caseindex].IntervalId = setInterval(() => {
                        if (stopToCord === elemWidth.getBoundingClientRect().left) {
                            clearInterval (casesData [caseindex].IntervalId);
                            casesData [caseindex].IntervalId = null;
                            casesData [caseindex].fixСarousel = true;
                            openPopup ();
                        } else
                            stopToCord = elemWidth.getBoundingClientRect().left;
                    }, 500);
                } else {
                    casesData [caseindex].fixСarousel = true;
                    openPopup ();
                }
            }, 0)
        });
        return;
    }

    const openPopup = () => {
        let toggled = false;
        
        casesData.forEach((caseItem) => {
            if (!caseItem.fixСarousel && caseItem.winBlock && caseItem.winBlock.Item) {
                toggled = true;
            }
        })
        
        if (!toggled)
            SetPopup (true, casesData);
    }
    
    window.events.addEvent("cef.roullete.confirm", Confirm);

    onDestroy(() => {
        for(let i = 0; i < maxCount; i++) {
            if (casesData [i].IntervalId !== null) {
                clearInterval (casesData [i].IntervalId);
                casesData [i].IntervalId = null;
            }
        }
        window.events.removeEvent("cef.roullete.confirm", Confirm);
        executeClient ("client.roullete.confirm", false, -1);      
    });

    const onOpen = (_toggledFast = false) => {
        if (isConfirm)
            return;
        else if (antiFlud > new Date().getTime())
            return;
        //else if ($accountRedbucks < getPrice (caseData.price * currentCount, caseData.index, $accountUnique))
        //    return window.notificationAdd(4, 9, `Недостаточно Redbucks!`, 3000);
        antiFlud = new Date().getTime() + 2500;
        toggledFast = _toggledFast;
        executeClient ("client.roullete.open", caseData.index, currentCount);
    }

    const onCurrentCount = (count) => {
        if (isConfirm)
            return;
        else if (antiFlud > new Date().getTime())
            return;
            
        currentCount  = count;
    }

    let isEndPopup = isPopup;
    $: {
        if (isPopup !== isEndPopup) {
            isEndPopup = isPopup;
            if (!isPopup && isConfirm) {                
                for(let i = 0; i < maxCount; i++) {
                    casesData [i].winBlock = {};
                }
                isConfirm = false;
            }
        }
    }

    const onDonate = () => {
		executeClient('client.donate.open.site')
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
</script>

<link href="https://cdn.jsdelivr.net/npm/font-proxima-nova@1.0.1/style.min.css" rel="stylesheet">

{#if isLoad}
<div id="app" style="overflow: scroll;">
    <div class="cases_wallpaper">
        <div class="cases_header">
            <div class="cases_header_left">
                <div class="cases_header_left-back"  on:keypress on:click={() => window.router.setPopUp ("")}>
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
            {#if isPopup}
                <PoputWin {SetPopup} popupData={dataPopup} />
                {:else}
                <div id="popuponate__roulette">
                    <div class="newdonate__roulette-container">
                        {#each casesData as caseData, indexCase}
                            {#if currentCount > indexCase}
                            <div class="newdonate__roulette-main">
                                <div class="linecenter"></div>
                                <div class="newdonate__roulette-elements" style={`transition: ${caseData.fixСarousel ? "none" : "all 10000ms cubic-bezier(0.32, 0.64, 0.45, 1) 0s"};transform: translate3d(${caseData.fixСarousel ? (0 - caseData.carouselStart) : (0 - caseData.carousel)}px, 0px, 0px)`}>
                                    {#each (!caseData.fixСarousel ? caseData.randomBlocks : caseData.startRandomBlocks) as item, index}
                                    <div class="newdonate__roulette-element margin-22">
                                        <div class="cases_content_prizes_list-item-line {item.color}"></div>
                                        <img src="{document.cloud + `img/roulette/${item.image}.png`}" alt="">
                                        <span>{item.title}</span>
                                    </div>
                                    {/each}
                                </div>
                            </div>
                            {/if}
                        {/each}
                    </div>
                </div> 
            {/if}
            <div class="cases_content_btns">
                <div class="cases_content_btns-amount">
                    <span>ОТКРЫТЬ КЕЙСОВ</span>
                    <div class="cases_content_btns-amount-amounts">
                        <div class="cases_content_btns-amount-amounts_item" class:active={currentCount === 1} on:keypress={() => {}} on:click={() => onCurrentCount (1)}>1</div>
                        <div class="cases_content_btns-amount-amounts_item" class:active={currentCount === 2} on:keypress={() => {}} on:click={() => onCurrentCount (2)}>2</div>
                    </div>
                </div>
                <div class="cases_content_btns-open" on:keypress on:click={() => onOpen()}>
                    ОТКРЫТЬ КЕЙС
                </div>
                <div class="cases_content_btns-open1" on:keypress={() => {}} on:click={() => onOpen(true)}>
                    БЫСТРОЕ ОТКРЫТИЕ
                </div>
            </div>
            <div class="cases_content_prizes">
                <span>Содержимое кейса</span>
                <div class="cases_content_prizes_list one" style="height: 43vh !important;">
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