<script>
    //import { translateText } from 'lang'
    export let popupData;
    import { ItemId } from '@json/itemsInfo.js'
    import { onDestroy } from 'svelte';
    import { selectCase } from '../shop/elements/roulette/state.js'
    import { executeClient, executeClientAsync } from '@api/rage'
    import { accountAquacoins, accountUnique } from '@store/account'
    import { format } from '@api/formatter'
    
    import './main.sass';

    let width;

    window.addEventListener('resize', () => {
        width = window.innerWidth;
    });

    width = window.innerWidth;

    let caseData = {}
    const getData = () => {
        executeClientAsync("donate.roulette.getCaseOne", $selectCase).then((result) => {
            if (result && typeof result === "string") {
                caseData = JSON.parse(result);
                selectCaseToItems = caseData.items;
                casesData = GetRouletteData ()
                isLoad = true;
                checkitem()
            }
        });
    }

    function updateCaseuses() {
        setTimeout(() => {
        caseuses = window.getItemToCount(ItemId["Case" + caseData.index]);
        }, 1000);
    }

    updateCaseuses();

    let value = 1;

    let roulletcase = false;

    let faststart = false
    
    executeClient ("client.donate.roulette.loadCase", $selectCase);

    let isLoad = false;

    import { addListernEvent } from '@api/functions';
    addListernEvent ("donate.roulette.initCase", getData)
    
    import PoputWin from './popupprise.svelte'
    let dataPopup;
    let isPopup;

    const maxCount = 8;

    const SetPopup = (toggled = false, data = null) => {
        dataPopup = data;
        isPopup = toggled;
        roulletcase = false;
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
            const elemWidth = document.querySelector(`#popuponate__roulette1 .newdonate__roulette-main:nth-child(${caseindex + 1}) .newdonate__roulette-element:first-child`);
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

            const randomCarousel = Math.round(getRndInteger (0 - (elemWidth.clientWidth / 2) + 180, elemWidth.clientWidth / 2) - 180);

            casesData [caseindex] = {
                fixСarousel: false,
                //carousel: (elemWidth.clientWidth * (caseItem.Index - 1) + randomCarousel),
                winBlock: caseItem,
                randomBlocks: newItems,
                startRandomBlocks: newItems.slice(caseItem.Index - 3, caseItem.Index + 6),
                carouselStart: randomCarousel
            }
            setTimeout(() => {
                const first = document.querySelector(`#popuponate__roulette1 .newdonate__roulette-main:nth-child(${caseindex + 1}) .newdonate__roulette-element:nth-child(4)`);
                const realCarousel = document.querySelector(`#popuponate__roulette1 .newdonate__roulette-main:nth-child(${caseindex + 1}) .newdonate__roulette-element:nth-child(${caseItem.Index + 1})`);
                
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

    let caseuses = window.getItemToCount(ItemId["Case" + caseData.index])

    const onOpen = (_toggledFast = false) => {
        if (isConfirm)
            return;
        else if (antiFlud > new Date().getTime())
            return;
        else if (window.getItemToCount(ItemId["Case" + caseData.index]) < currentCount)
            return window.notificationAdd(4, 9, `Недостаточно Кейсов!`, 3000);
        antiFlud = new Date().getTime() + 2500;
        toggledFast = _toggledFast;
        roulletcase = true;
        executeClient ("client.roullete.open", caseData.index, currentCount);
        updateCaseuses();
    }

    const onOpen1 = (_toggledFast = false) => {
        let value1 = value
        if (antiFlud > new Date().getTime())
            return;
        else if ($accountAquacoins < getPrice (caseData.price * value1, caseData.index, $accountUnique))
            return window.notificationAdd(4, 9, `Недостаточно Aquacoins!`, 3000);
        antiFlud = new Date().getTime() + 2500;
        toggledFast = _toggledFast;
        executeClient ("client.roullete.buy.ac", caseData.index, value1);
        updateCaseuses();
    }

    function checkitem() {
        caseuses = window.getItemToCount(ItemId["Case" + caseData.index]);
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

    const getPrice = (price, index, unique) => {
        if (unique && unique.split("_")) {
            let getData = unique.split("_");
            if (getData[0] === "cases" && Number (getData[1]) === index && Number (getData[2]) === 0) {
                price = Math.round (price * 0.7);
            }
        }
        return price;
    }

    const onfast = () => {
        faststart = true;
    }

    const offfast = () => {
        faststart = false;
    }
</script>

{#if isLoad}
<div id="app" class="caseopenmenu">
        {#if isPopup}
                <PoputWin {SetPopup} popupData={dataPopup} {roulletcase} /> 
        {:else if roulletcase}
        <div class="headcasemenu">
            <div id="popuponate__roulette1">
                <div class="newdonate__roulette-container">
                    {#each casesData as caseData, indexCase}
                        {#if currentCount > indexCase}
                        <div class="newdonate__roulette-main">
                            <div class="linecenter"></div>
                            <div class="newdonate__roulette-elements" style={`transition: ${caseData.fixСarousel ? "none" : "all 10000ms cubic-bezier(0.32, 0.64, 0.45, 1) 0s"};transform: translate3d(${caseData.fixСarousel ? (0 - (caseData.carouselStart + 350 ) / width * 100) : (0 - (caseData.carousel + 350 ) / width * 100)}vw, 0px, 0px)`}>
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
        </div>
        {:else}
        <div class="headcasemenu">
            <div class="infocasename">
                <h1>{caseData.name}</h1>
                <p>{caseData.desc}</p>
            </div>
            <div class="caseblockuse">
                <img src="{document.cloud + `img/roulette/${caseData.image}.png`}" alt=""/>
                <div class="caseuseb">
                    <svg width="35" height="35" viewBox="0 0 35 35" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <g filter="url(#filter0_d_712_2779)">
                        <rect x="10" y="10" width="15" height="15" rx="2" fill="#E41958"/>
                        </g>
                        <path d="M16.3175 21C16.1118 20.9999 15.9145 20.9182 15.7691 20.7727L14.2177 19.2214C14.0764 19.0751 13.9983 18.8792 14 18.6758C14.0018 18.4724 14.0834 18.2779 14.2272 18.134C14.371 17.9902 14.5655 17.9086 14.7689 17.9069C14.9723 17.9051 15.1682 17.9833 15.3145 18.1246L16.2736 19.0837L20.3823 14.2905C20.4474 14.2094 20.528 14.1421 20.6196 14.0928C20.7111 14.0435 20.8116 14.0131 20.9151 14.0034C21.0186 13.9937 21.123 14.0049 21.2221 14.0363C21.3212 14.0678 21.413 14.1188 21.492 14.1864C21.5709 14.254 21.6355 14.3368 21.6819 14.4299C21.7282 14.523 21.7554 14.6244 21.7617 14.7282C21.7681 14.832 21.7535 14.936 21.7189 15.034C21.6843 15.132 21.6303 15.2221 21.5602 15.2988L16.9062 20.7285C16.834 20.8142 16.7439 20.883 16.6421 20.9299C16.5404 20.9769 16.4295 21.0008 16.3175 21Z" fill="white"/>
                        <defs>
                        <filter id="filter0_d_712_2779" x="0" y="0" width="35" height="35" filterUnits="userSpaceOnUse" color-interpolation-filters="sRGB">
                        <feFlood flood-opacity="0" result="BackgroundImageFix"/>
                        <feColorMatrix in="SourceAlpha" type="matrix" values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 127 0" result="hardAlpha"/>
                        <feOffset/>
                        <feGaussianBlur stdDeviation="5"/>
                        <feComposite in2="hardAlpha" operator="out"/>
                        <feColorMatrix type="matrix" values="0 0 0 0 0.894118 0 0 0 0 0.0980392 0 0 0 0 0.345098 0 0 0 0.5 0"/>
                        <feBlend mode="normal" in2="BackgroundImageFix" result="effect1_dropShadow_712_2779"/>
                        <feBlend mode="normal" in="SourceGraphic" in2="effect1_dropShadow_712_2779" result="shape"/>
                        </filter>
                        </defs>
                    </svg>
                    <p>У вас <b>{caseuses}</b> кейсов</p>                                        
                </div>
            </div>
            <div class="casebuyblock" class:none={caseData.price <= 0}>
                <h1>ПРИОБРЕСТИ КЕЙСЫ</h1>
                <span>Количество кейсов к покупке</span>
                <div class="bginput">
                    <input placeholder="1" maxlength="3" bind:value={value}>
                    <div class="pricinput">
                        <p>{format("money", getPrice (caseData.price * value, caseData.index, $accountUnique))}</p>
                        <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                            <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                        </svg>                                            
                    </div>
                </div>
                <div class="btnbuycase" on:keypress on:click={() => onOpen1()}>
                    <p>Купить за</p>
                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                        <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                    </svg>                                        
                    <p>{format("money", getPrice (caseData.price * value, caseData.index, $accountUnique))}</p>
                </div>
            </div>
        </div>
        {/if}
    <div class="opencasebtns" class:none={isPopup}>
        <div class="numberopencase none">
            <p>ОТКРЫТЬ КЕЙСОВ</p>
            <div class="listbtnnum">
                <div class="btnnum">1</div>
                <div class="btnnum">2</div>
                <div class="btnnum">3</div>
                <div class="btnnum">4</div>
                <div class="btnnum">5</div>
            </div>
        </div>
        {#if roulletcase}
            <div class="openbtncaseon">ОТКРЫВАЕМ...</div>
            {:else}
            {#if faststart}
                <div class="openbtncase" on:keypress on:click={() => onOpen(true)}>ОТКРЫТЬ КЕЙС</div>
                {:else}
                <div class="openbtncase" on:keypress on:click={() => onOpen()}>ОТКРЫТЬ КЕЙС</div>
            {/if}
        {/if}
        <div class="openbtncasefast" class:none={roulletcase}>
            <p>БЫСТРОЕ ОТКРЫТИЕ</p>
            {#if faststart}
            <svg width="48" height="26" viewBox="0 0 48 26" fill="none" xmlns="http://www.w3.org/2000/svg" on:keypress on:click={() => offfast()}>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M14.9242 0.0772886C16.5619 -0.00658199 18.1976 0.000127651 19.8353 0.000127651C19.8466 0.000127651 28.1336 0.000127651 28.1336 0.000127651C29.8033 0.000127651 31.4391 -0.00658199 33.0758 0.0772886C34.5638 0.152772 36.0132 0.313804 37.456 0.673608C40.4932 1.43012 43.1454 3.01024 45.0626 5.25042C46.9685 7.47635 48 10.2013 48 12.9992C48 15.8005 46.9685 18.5238 45.0626 20.7497C43.1454 22.989 40.4932 24.57 37.456 25.3265C36.0132 25.6863 34.5638 25.8465 33.0758 25.9228C31.4391 26.0067 29.8033 25.9992 28.1656 25.9992C28.1544 25.9992 19.8654 26 19.8654 26C18.1976 25.9992 16.5619 26.0067 14.9242 25.9228C13.4372 25.8465 11.9878 25.6863 10.5449 25.3265C7.50777 24.57 4.85553 22.989 2.93835 20.7497C1.03247 18.5238 0 15.8005 0 13.0001C0 10.2013 1.03247 7.47635 2.93835 5.25042C4.85553 3.01024 7.50777 1.43012 10.5449 0.673608C11.9878 0.313804 13.4372 0.152772 14.9242 0.0772886Z" fill="#1560BD"/>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M34 24C40.0751 24 45 19.0751 45 13C45 6.92487 40.0751 2 34 2C27.9249 2 23 6.92487 23 13C23 19.0751 27.9249 24 34 24Z" fill="white"/>
            </svg>                                 
                {:else}
                <svg width="48" height="26" viewBox="0 0 48 26" fill="none" xmlns="http://www.w3.org/2000/svg" on:keypress on:click={() => onfast()}>
                    <path fill-rule="evenodd" clip-rule="evenodd" d="M14.9242 0.0772886C16.5619 -0.00658199 18.1976 0.000127651 19.8353 0.000127651C19.8466 0.000127651 28.1336 0.000127651 28.1336 0.000127651C29.8033 0.000127651 31.4391 -0.00658199 33.0758 0.0772886C34.5638 0.152772 36.0132 0.313804 37.456 0.673608C40.4932 1.43012 43.1454 3.01024 45.0626 5.25042C46.9685 7.47635 48 10.2013 48 12.9992C48 15.8005 46.9685 18.5238 45.0626 20.7497C43.1454 22.989 40.4932 24.57 37.456 25.3265C36.0132 25.6863 34.5638 25.8465 33.0758 25.9228C31.4391 26.0067 29.8033 25.9992 28.1656 25.9992C28.1544 25.9992 19.8654 26 19.8654 26C18.1976 25.9992 16.5619 26.0067 14.9242 25.9228C13.4372 25.8465 11.9878 25.6863 10.5449 25.3265C7.50777 24.57 4.85553 22.989 2.93835 20.7497C1.03247 18.5238 0 15.8005 0 13.0001C0 10.2013 1.03247 7.47635 2.93835 5.25042C4.85553 3.01024 7.50777 1.43012 10.5449 0.673608C11.9878 0.313804 13.4372 0.152772 14.9242 0.0772886Z" fill="#272727"/>
                    <path fill-rule="evenodd" clip-rule="evenodd" d="M14 24C20.0751 24 25 19.0751 25 13C25 6.92487 20.0751 2 14 2C7.92487 2 3 6.92487 3 13C3 19.0751 7.92487 24 14 24Z" fill="white"/>
                </svg> 
            {/if}                                  
        </div>
    </div>
    <div class="infocl">СОДЕРЖИМОЕ КЕЙСА</div>
    <div class="listblockitems">
        {#each caseData.items as value, index}
            <div class="blockitemcase">
                <div class="linebic {value.color}"></div>
                <img src="{document.cloud + `img/roulette/${value.image}.png`}" alt="">
                <p>{value.title}</p>
            </div>
        {/each}
    </div>
</div>
{/if}