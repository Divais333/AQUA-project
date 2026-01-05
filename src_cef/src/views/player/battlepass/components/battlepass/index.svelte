<script>
    // import { translateText } from 'lang'
    import { onMount } from 'svelte';

    import { executeClientToGroup, executeClientAsyncToGroup } from '@api/rage'
    import { addListernEvent } from '@api/functions'
    import { GetTime } from '@api/moment'

    import Awards from './awards.svelte'
    import Tasks from './tasks.svelte'


    import { isPopupInfoOpened, isPopupLvlOpened, isPopupBuyOpened } from '../../stores.js'
    onMount(async () => {
        let bg = document.querySelector('.battlepass__person');
        window.addEventListener('mousemove', function(e) {
            let x = e.clientX / window.innerWidth;
            let y = e.clientY / window.innerHeight;  
            bg.style.transform = 'translate(-' + x * 50 + 'px, -' + y * 50 + 'px)';
        });
    });

    let awardsCount = 0;
    let maxPage = 0;
    executeClientAsyncToGroup("getAwardsCount").then((result) => {
        awardsCount = result;
        maxPage = Math.floor ((awardsCount - 1) / maxCountAwards);
    });

    //

    const maxCountAwards = 6;
    let selectPage = 0;
    let currentLvl = 0;

    const getLvl = (isInit = false) => {
        executeClientAsyncToGroup("getLvl").then((result) => {
            currentLvl = result;

            if (isInit) {
                selectPage = Math.floor((currentLvl - 1) / maxCountAwards);
                if (selectPage < 0)
                    selectPage = 0;
            }
        });
    }

    getLvl (true);

    //

    const maxExp = 50;
    let currentExp = 0;
    const getExp = () => {
        executeClientAsyncToGroup("getExp").then((result) => {
            currentExp = result;
        });
    }

    getExp ();

    //

    addListernEvent ("battlePassUpdateLvlAndExp", () => {
        getLvl ();
        getExp ();
    })

    //

    const onTakeEverything = () => {
        if (!window.loaderData.delay ("battlePass.onTakeEverything", 2))
            return;

        executeClientToGroup ("takeAll")
    }

    const onPage = (number) => {

        number += selectPage;

        if (number >= 0 && number <= maxPage)
            selectPage = number;
    }

    //
    const maxMinutesAddExp = 60 * 3;

    let minutesAddExp = 0;

    import { serverDateTime } from '@store/server'

    let minutes = -1;

    serverDateTime.subscribe((dateTime) => {
        const moment = GetTime (dateTime);

        if (moment.minutes() !== minutes) {
            if (minutes !== -1)
                minutesAddExp++;

            minutes = moment.minutes();
        }
    });

    executeClientAsyncToGroup("getMinutesAddExp").then((result) => {
        minutesAddExp = result;
    });

    const getTimeFromMins = (mins) => {
        let hours = Math.trunc(mins / 60);
        let minutes = mins % 60;
        return hours + (' ч. ') + minutes + (' м.');
    }



    //

    let isAllAwardsTaked = false;

    const getIsAllAwardsTaked = () => {

        executeClientAsyncToGroup("isAllAwardsTaked").then((result) => {
            isAllAwardsTaked = result;
        });
    }

    getIsAllAwardsTaked ();

    addListernEvent ("isAllAwardsTaked", () => {
        getIsAllAwardsTaked ();
    })

    const pricePremium = 19999;

    let isPremium = 0;
    executeClientAsyncToGroup("getPremium").then((result) => {
        isPremium = result;
    });

    const onBuyPremium = () => {
        if (isPremium)
            return;
        else if (!window.loaderData.delay ("battlePass.onBuyPremium", 1))
            return;

        executeClientToGroup ("buyPremium");
    }

</script>

<Tasks />
<div class="menubp">
    <div class="navmenubp">
        {#if !isPremium}
        <div class="butnbp"  on:keypress={() => {}} on:click={onBuyPremium}>Улучшить Летний пропуск</div>
        {/if}
        <div class="butnbp" on:keypress={() => {}} on:click={() => isPopupLvlOpened.set(true)}>Купить уровни</div>
        {#if isAllAwardsTaked}
        <div class="butnbpact" on:keypress={() => {}} on:click={onTakeEverything}>Забрать награды</div>
        {/if}
        <div class="leftbutnbp" on:keypress={() => {}} on:click={() => onPage (-1)}>
            <svg width="9" height="17" viewBox="0 0 9 17" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M7.92308 1L1.6261 7.82172C1.27251 8.20478 1.27251 8.79522 1.6261 9.17828L7.92308 16" stroke="white" stroke-opacity="0.2" stroke-width="1.3" stroke-linecap="round"/>
            </svg>                            
        </div>
        <div class="rightbutnbp" on:keypress={() => {}} on:click={() => onPage (1)}>
            <svg width="9" height="17" viewBox="0 0 9 17" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M0.999983 1L7.29431 7.82188C7.6477 8.2049 7.6477 8.7951 7.29431 9.17812L0.999983 16" stroke="white" stroke-opacity="0.2" stroke-width="1.3" stroke-linecap="round"/>
            </svg>                                                    
        </div>
        <div class="lvlbp">
            <p>{currentLvl} Уровень</p>
            <span>({currentExp}/{maxExp} <svg class="exp" width="12" height="13" viewBox="0 0 12 13" fill="none" xmlns="http://www.w3.org/2000/svg"><g clip-path="url(#clip0_1_3772)"><path d="M3.70247 9.74564L1.84778 6.36L3.70247 2.97437H7.40932L9.26401 6.36L7.40932 9.74564H3.70247Z" fill="#73E7FF"></path><path d="M5.55591 2.97437V9.74564H7.40934L9.26403 6.36L7.40934 2.97437H5.55591Z" fill="#66CCFF"></path><path d="M8.34901 1.25757L8.3425 3.14604L7.03385 3.66108H4.07792L2.76925 3.14604L2.76276 1.25757H8.34901Z" fill="#66CCFF"></path><path d="M11.1118 6.35981L8.34903 11.4621L7.00092 10.875L7.03387 9.05862L8.5118 6.35981L9.69123 5.6731L11.1118 6.35981ZM4.07794 9.05862L4.07143 10.2604L2.76278 11.4621L0 6.35981L1.37545 5.6731L2.60001 6.35981L4.07794 9.05862Z" fill="#59ABFF"></path><path d="M4.07794 3.66108L2.60001 6.35989H0L2.76278 1.25757L4.07794 3.66108Z" fill="#4D87FF"></path><path d="M8.34901 11.4621H2.76276L4.07792 9.05859H7.03385L8.34901 11.4621Z" fill="#66CCFF"></path><path d="M5.55591 11.4621H8.34905L7.03388 9.05859H5.55591V11.4621Z" fill="#4D87FF"></path><path d="M5.55591 3.66108H7.03388L8.34256 3.14604L8.34905 1.25757H5.55591V3.66108Z" fill="#59ABFF"></path><path d="M11.1118 6.35989H8.51181L7.03387 3.66108L8.34904 1.25757L11.1118 6.35989Z" fill="#4D87FF"></path></g><defs><clipPath id="clip0_1_3772"><rect width="11.1118" height="11.72" fill="white" transform="translate(0 0.5)"></rect></clipPath></defs></svg>)</span>
        </div>
    </div>
    <Awards {selectPage} {currentLvl} />
</div>