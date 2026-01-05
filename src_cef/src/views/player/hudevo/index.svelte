<script>
    import {format} from "@api/formatter";
    import { executeClient, executeClientAsyncToGroup } from "@api/rage";

    export let visible;
    import { isPlayer, isPhone } from '@store/hud'

    import './main.sass';
    import './main.css';
    import './gta5dev.css';

    //import './fonts/style.css';
    //import './fonts/DINPro/stylesheet.css';
    //import './fonts/hudfonts/style.css';
    import { fly } from 'svelte/transition';

    import Chat from './elements/chat.svelte'
    import ButtonsInfo from './elements/buttonsinfo.svelte'
    import PetControl from './elements/petcontrol.svelte';
    import Check from './elements/check.svelte';
    import PlaceTime from './elements/placetime.svelte';
    import BattlepassNotification from './elements/battlepassnotification.svelte';
    import Notification from './elements/notification/index.svelte';
    import UseButton from './elements/usebutton.svelte';
    import KeyClamp from './elements/keyClamp.svelte';
    import DropItem from './elements/dropitem.svelte';
    import TaxiCount from './elements/taxicount.svelte';
    import ActiveCapt from './elements/activecapt.svelte';
    import EventAnounce from './elements/eventanounce.svelte';
    import WarInfo from './elements/warinfo.svelte'
    import Level from './elements/level.svelte'
    import Winner from './elements/Winner.svelte'
    import Quest from './elements/quest.svelte'
    import Bonus from './elements/bonus.svelte'
    import Streamer from './elements/streamer.svelte'
    import PlayerInfo from './elements/playerinfo.svelte'
    import Lobby from './elements/lobby.svelte'
    import BizWar from './elements/bizwar.svelte'
    import Killist from './elements/killlist.svelte'
    import Radio from './elements/radio.svelte'
    import Speedometr from './elements/speedometr.svelte'
    import Gift from './elements/gift.svelte'
    import Enter from './elements/enter.svelte'
    import Restart from './elements/restart.svelte'
    import QuestComplite from './elements/questcomplite.svelte'
    import AdminInfo from './elements/admininfo.svelte'

    import Walkietalkie from './walkietalkie/index.svelte'
    import Phone from './phonenew/index.svelte';
    import Jailmenu from './elements/jailmenu.svelte';
    import Ipad from './ipad/index.svelte';
    import PhoneNotify from './phonenew/indexNotify.svelte';

    let SelectPopup = "";

    let screenX = 0;
    let screenY = 0;
    let aspectRatio = 0;

    let SafeSone = {
        x: 0,
        y: 0
    }
    let lastStatus = 0;

    window.hud = {
        updateSafeZone: (screenWidht, screenHeight, safeZoneSize, ratio) => {
            aspectRatio = ratio;
            safeZoneSize = (((1.0 - safeZoneSize) * 0.5) * 100.0);

            screenX = screenWidht / 100;
            screenY = screenHeight / 100;

            SafeSone.x = screenX * safeZoneSize;
            SafeSone.y = screenY * safeZoneSize;

            let savezoneDiv = document.querySelectorAll('#hudevo');
            savezoneDiv.forEach(function(div) {
                div.style.paddingRight = div.style.paddingLeft = SafeSone.x + "px";
                div.style.paddingTop = div.style.paddingBottom = SafeSone.y + "px";
            });

            window.hud.updateMapSize (lastStatus)
        },
        updateMapSize: (status) => {
            lastStatus = status;
            const map = document.querySelector('.hudevo__map');
            if (status == 2) {
                map.style.width = (screenX * 12.545 * aspectRatio) + "px";
                map.style.height = (screenY * 23.96 * aspectRatio) + "px";
            } else if (status == 3) {
                map.style.width = map.style.height = 0 + "px";
            } else {
                map.style.width = (screenX * 7.91 * aspectRatio) + "px";
                map.style.height = (screenY * 10.6875 * aspectRatio) + "px";
            }
        },
        updateMapWidth: (width) => {
            const map = document.querySelector('.hudevo__map');
            map.style.width = width + "px";
        }
    }

    const WeaponsAmmoTypes = {"100":200,"101":200,"102":200,"103":200,"104":200,"105":200,"106":200,"107":200,"108":200,"110":200,"111":200,"112":200,"113":200,"114":200,"151":200,"152":200,"115":201,"116":201,"117":201,"118":201,"119":201,"120":201,"121":201,"122":201,"123":201,"124":201,"125":201,"153":201,"126":202,"127":202,"128":202,"129":202,"130":202,"131":202,"132":202,"133":202,"134":202,"135":202,"136":203,"137":203,"138":203,"139":203,"140":203,"154":200,"155":200,"156":200,"157":200,"158":200,"159":200,"160":200,"161":200,"162":200,"141":204,"142":204,"143":204,"144":204,"145":204,"146":204,"147":204,"148":204,"149":204};

    const GetAmmoIcon = (item) => {
        if (item > 0) {
            if (WeaponsAmmoTypes [item] && window.getItem (WeaponsAmmoTypes [item])) return window.getItem (WeaponsAmmoTypes [item]).Icon;
            else if (window.getItem (item)) return window.getItem (item).Icon;
        }
        return '';
    }

    let timerused = 0;
    window.hudStore.timerused = (value) => timerused = value;

    let timerusedtype = 0;
    window.hudStore.timerusedtype = (value) => timerusedtype = value;

    let weaponItemId = 0;
    window.hudStore.weaponItemId = (value) => weaponItemId = value;

    let clipSize = 0;
    window.hudStore.clipSize = (value) => clipSize = value;

    let ammo = 0;
    window.hudStore.ammo = (value) => ammo = value;

    let isWalkietalkie = false;
    window.hudStore.isWalkietalkie = (value) => isWalkietalkie = value;

    let isHudVisible = true;
    window.hudStore.isHudVisible = (value) => isHudVisible = value;

    let isHudNewPhone = false;
    window.hudStore.isHudNewPhone = (value) => isHudNewPhone = value;

    let isHudNewipad = false;
    window.hudStore.isHudNewipad = (value) => isHudNewipad = value;

    let isTaxiCounter = false;
    window.hudStore.isTaxiCounter = (value) => isTaxiCounter = value;

    let jailnamede;
    let jailtimede = 0;
    let jailreasonde;
    let jailadminde;
    window.jaildemmenu = function (name, demorganTime, reason, adminName) {
        jailnamede = name;
        jailtimede = demorganTime;
        jailreasonde = reason;
        jailadminde = adminName;
    };

    let phoneNotification = false;
    const onPhoneNotification = (json) => {
        if (json)
            json = JSON.parse(json);

        phoneNotification = json;
    }
    import { addListernEvent } from '@api/functions';
	import { stringify } from "querystring"
    addListernEvent ("phone.notify", onPhoneNotification);

    let hour = 0
    window.hudStore.setHour = (value) => hour = value;
    const isDay = (_hour) => {
        if (_hour == 0 || _hour == 1 || _hour == 2 || _hour == 3 || _hour == 4 || _hour == 5 || _hour == 21 || _hour == 22 || _hour == 23) return false;
        else return true;
    }

    const HandleKeyDown = (event) => {
        const { keyCode } = event;
        if (keyCode !== 27) return;

        setTimeout(() => {
            executeClient ('client.ipad.close');
        }, 50);

    }
</script>

<style>
    @import url('https://fonts.cdnfonts.com/css/chalet?styles=68537');
</style>

<svelte:window on:keyup={HandleKeyDown} />

{#if isHudNewipad}
    <Ipad/> 
{/if}

<Notification night={isDay(hour)} />
<div id="hudevo" class:hudevo__hide={!(visible && isHudVisible)} class:night={isDay(hour)}>
    <ButtonsInfo />
    <Check />
    <Chat {SafeSone} />
    <div class="hudevo__left">
        <div class="hudevo__chat_obman"></div>
        <div class="box-column hudevo__leftcenter_absolute">
            <PetControl />
            {#if isTaxiCounter}
                <TaxiCount />
            {/if}
        </div>
        <div class="hudevo__left_bottom">
            <div class="hudevo__map"></div>
        </div>
    </div>
    <div class="hudevo__center">
        <BattlepassNotification {SafeSone} />
        <Level />
        <!-- <ActiveCapt /> -->
        <WarInfo />
        <Winner />
        <QuestComplite />
        <EventAnounce />
        <div class="hudevo__center_bottom">
            <Enter />
            <UseButton />
            <KeyClamp />
            <DropItem />
        </div>
    </div>
    <div class="hudevo__right">
        <div class="box-flex flex-start justify-start" style="position: absolute; top: 0; right: 0;">
            <Quest />
            <PlayerInfo {SafeSone}/>
        </div>
        <AdminInfo />
        <BizWar />
        <!-- <Killist /> -->
        <Radio />
        <Restart/>
        <Speedometr />
        <!-- PlaceTime hier rechts unten unter Speedometr -->
        <PlaceTime {SafeSone} />
        {#if jailtimede > 0}
        <Jailmenu {jailnamede} {jailtimede} {jailreasonde} {jailadminde} />
        {/if}
    </div>
</div>

{#if visible && isHudVisible}
    {#if isHudNewPhone}
        <div id="hudevo">
            <Phone {phoneNotification} />
        </div>
    {:else if phoneNotification}
        <div id="hudevo">
            <PhoneNotify {isHudNewPhone} {phoneNotification} />
        </div>
    {/if}
{/if}

<div id="hudevo" class:hudevo__hide={!(visible && isHudVisible) || !isWalkietalkie}>
    <Walkietalkie />
</div>


{#if timerused > 0}
    <div class="hudaquatimeruse">
        <div class="blockused">
            <div class="bground">                                    
                <svg width="100" height="100">
                    <circle cx="50" cy="50" r="48" stroke="white" stroke-width="4" fill="none" stroke-opacity="0.25"></circle>
                    <circle cx="50" cy="50" r="48" stroke="white" stroke-width="4" fill="none" stroke-dasharray="302" stroke-dashoffset="0" style="animation: fill {timerused}s linear;"></circle>
                </svg>
            </div>
            <div class="icontimeruse">
                {#if timerusedtype == 0}
                    <svg width="32" height="32" viewBox="0 0 32 32" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <g clip-path="url(#clip0_123_9)">
                        <path d="M17.0543 12.5814H14.9459V14.9458H12.5815V17.0542H14.9459V19.4185H17.0543V17.0542H19.4187V14.9458H17.0543V12.5814Z" fill="white"></path>
                        <path d="M31.9964 10.173C31.9964 5.3105 28.1081 1.48831 23.3117 1.48831C20.2421 1.48831 17.5446 3.08087 16 5.48475C14.4554 3.08087 11.7579 1.48831 8.68832 1.48831C3.89189 1.48837 0.00363693 5.31056 0.00363693 10.173C0.00363693 11.5682 -0.661551 19.7759 16 30.5116C32.6616 19.7759 31.9964 11.5682 31.9964 10.173ZM21.2936 18.9292H18.9292V21.2936H13.0708V18.9292H10.7064V13.0708H13.0708V10.7064H18.9292V13.0708H21.2936V18.9292Z" fill="white"></path>
                        </g>
                        <defs>
                        <clipPath id="clip0_123_9">
                        <rect width="32" height="32" fill="white"></rect>
                        </clipPath>
                        </defs>
                    </svg>
                    {:else if timerusedtype == 1}
                        <svg width="32" height="32" viewBox="0 0 32 32" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <path d="M24 15.5H27V13.5C27 13.5 24.5 11.5 24 8.5C23.66 6.465 24 2.5 24 2.5C23.9992 2.23503 23.8936 1.98113 23.7062 1.79377C23.5189 1.6064 23.265 1.50079 23 1.5H21.505L21.06 6.845C21.0228 7.27917 20.8449 7.68935 20.5535 8.01329C20.262 8.33724 19.8728 8.55727 19.445 8.64C18.3102 8.86581 17.157 8.98632 16 9C14.843 8.98632 13.6898 8.86581 12.555 8.64C12.1272 8.55727 11.738 8.33724 11.4465 8.01329C11.1551 7.68935 10.9772 7.27917 10.94 6.845L10.495 1.5H9C8.73503 1.50079 8.48113 1.6064 8.29377 1.79377C8.1064 1.98113 8.00079 2.23503 8 2.5C8 2.5 8.705 6.38 8 8.5C7.28016 10.4386 6.07509 12.1601 4.5 13.5V15.5H7.5V28H4.5V29.5C8.29089 30.2124 12.143 30.5474 16 30.5C19.6907 30.5305 23.3753 30.1956 27 29.5V28H24V15.5ZM11 12H21V15H11V12ZM21.98 27H10.02C9.88739 27 9.76021 26.9473 9.66645 26.8536C9.57268 26.7598 9.52 26.6326 9.52 26.5C9.52 26.3674 9.57268 26.2402 9.66645 26.1464C9.76021 26.0527 9.88739 26 10.02 26H21.98C22.1126 26 22.2398 26.0527 22.3336 26.1464C22.4273 26.2402 22.48 26.3674 22.48 26.5C22.48 26.6326 22.4273 26.7598 22.3336 26.8536C22.2398 26.9473 22.1126 27 21.98 27ZM21.98 24.5H10.02C9.88739 24.5 9.76021 24.4473 9.66645 24.3536C9.57268 24.2598 9.52 24.1326 9.52 24C9.52 23.8674 9.57268 23.7402 9.66645 23.6464C9.76021 23.5527 9.88739 23.5 10.02 23.5H21.98C22.1126 23.5 22.2398 23.5527 22.3336 23.6464C22.4273 23.7402 22.48 23.8674 22.48 24C22.48 24.1326 22.4273 24.2598 22.3336 24.3536C22.2398 24.4473 22.1126 24.5 21.98 24.5ZM21.98 22H10.02C9.88739 22 9.76021 21.9473 9.66645 21.8536C9.57268 21.7598 9.52 21.6326 9.52 21.5C9.52 21.3674 9.57268 21.2402 9.66645 21.1464C9.76021 21.0527 9.88739 21 10.02 21H21.98C22.1126 21 22.2398 21.0527 22.3336 21.1464C22.4273 21.2402 22.48 21.3674 22.48 21.5C22.48 21.6326 22.4273 21.7598 22.3336 21.8536C22.2398 21.9473 22.1126 22 21.98 22ZM21.98 19.5H10.02C9.88739 19.5 9.76021 19.4473 9.66645 19.3536C9.57268 19.2598 9.52 19.1326 9.52 19C9.52 18.8674 9.57268 18.7402 9.66645 18.6464C9.76021 18.5527 9.88739 18.5 10.02 18.5H21.98C22.1126 18.5 22.2398 18.5527 22.3336 18.6464C22.4273 18.7402 22.48 18.8674 22.48 19C22.48 19.1326 22.4273 19.2598 22.3336 19.3536C22.2398 19.4473 22.1126 19.5 21.98 19.5ZM11.94 6.76L11.5 1.5C12.9385 2.06666 14.4569 2.4041 16 2.5C17.5431 2.4041 19.0615 2.06666 20.5 1.5L20.06 6.76C20.0436 6.97691 19.9564 7.18243 19.8119 7.34501C19.6674 7.5076 19.4735 7.61825 19.26 7.66C18.1857 7.87096 17.0947 7.98475 16 8C14.9053 7.98475 13.8143 7.87096 12.74 7.66C12.5265 7.61825 12.3326 7.5076 12.1881 7.34501C12.0436 7.18243 11.9564 6.97691 11.94 6.76ZM29 16.5V21H25V16.5H29ZM25 22.5H29V27H25V22.5ZM6.5 21H2.5V16.5H6.5V21ZM6.5 27H2.5V22.5H6.5V27Z" fill="white"/>
                        </svg>
                    {:else}
                        <svg width="32" height="32" viewBox="0 0 32 32" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <g clip-path="url(#clip0_123_31)">
                            <path d="M21.0421 21.4217C21.1163 20.6418 21.0939 19.8647 20.9811 19.106L22.7349 18.3243C22.5677 17.4644 22.3036 16.6261 21.9474 15.8257C21.5904 15.026 21.1443 14.269 20.6176 13.5693L18.8627 14.3504C18.369 13.7533 17.8048 13.2181 17.1826 12.7565L17.8705 10.9642C16.4127 9.98257 14.7514 9.34421 13.0113 9.09718L12.3228 10.8912C11.5513 10.8178 10.7737 10.8382 10.0071 10.9522L9.23004 9.20704C7.50562 9.54757 5.88118 10.2757 4.47956 11.3364L5.25147 13.07C4.65389 13.5636 4.11832 14.1277 3.65647 14.7501L1.86879 14.0645C1.37572 14.7892 0.967895 15.5684 0.653413 16.3865C0.341731 17.2045 0.122563 18.0547 0 18.9214L1.79229 19.6093C1.71885 20.3808 1.73932 21.1584 1.85326 21.925L0.0995075 22.7061C0.26658 23.5661 0.530749 24.4044 0.88694 25.2047C1.24405 26.0046 1.69035 26.7615 2.21735 27.4612L3.9711 26.6801C4.46473 27.2776 5.0291 27.813 5.6518 28.2745L4.96387 30.068C6.42115 31.0506 8.08275 31.689 9.82306 31.935L10.5116 30.141C11.2915 30.2146 12.0686 30.1922 12.8273 30.0795L13.6043 31.824C15.329 31.4836 16.9536 30.7555 18.3554 29.6947L17.5829 27.961C18.1805 27.4675 18.7161 26.9033 19.1779 26.2809L20.9644 26.9665C21.4574 26.242 21.8652 25.463 22.1798 24.6451C22.4979 23.8168 22.7136 22.9661 22.835 22.1091L21.0421 21.4217ZM16.2778 22.3806C15.7694 23.6504 14.7818 24.6692 13.5283 25.2167C12.2749 25.7642 10.8563 25.7965 9.57925 25.3065C8.30219 24.8166 7.26922 23.8438 6.70361 22.5984C6.138 21.353 6.08518 19.9351 6.55657 18.6511C7.05113 17.3619 8.03754 16.3221 9.29879 15.7602C10.56 15.1984 11.9928 15.1606 13.2819 15.6552C14.5711 16.1498 15.6109 17.1362 16.1728 18.3974C16.7346 19.6587 16.7724 21.0915 16.2778 22.3806ZM30.7524 7.12946C30.7524 6.78205 30.7168 6.44211 30.6558 6.11196L32 5.33545C31.6805 4.11493 31.0395 3.00242 30.1439 2.11383L28.7962 2.89206C28.2767 2.44762 27.6793 2.10322 27.0344 1.87627V0.321541C26.429 0.153343 25.8037 0.0672535 25.1754 0.0655823C24.5318 0.0655823 23.9106 0.159913 23.3164 0.321541V1.87685C22.6716 2.10416 22.0744 2.44852 21.5546 2.89263L20.2064 2.1144C19.3113 3.00347 18.6705 4.1158 18.3502 5.33603L19.695 6.11253C19.634 6.44326 19.5978 6.78205 19.5978 7.13004C19.5978 7.47803 19.634 7.81739 19.695 8.14755L18.3502 8.92405C18.6703 10.1443 19.3112 11.2567 20.2064 12.1457L21.554 11.3674C22.0736 11.8118 22.6709 12.1561 23.3158 12.3832V13.9385C23.91 14.1007 24.5312 14.1945 25.1748 14.1945C25.8185 14.1945 26.4408 14.1002 27.0338 13.9385V12.3832C27.6787 12.1561 28.2759 11.8117 28.7956 11.3674L30.1433 12.1457C31.0389 11.2571 31.6799 10.1446 31.9994 8.92405L30.6552 8.14755C30.7188 7.81189 30.7514 7.47109 30.7524 7.12946ZM25.176 9.73276C24.4855 9.73292 23.8233 9.45879 23.335 8.97068C22.8467 8.48258 22.5723 7.82048 22.5721 7.13004C22.5719 6.4396 22.8461 5.77738 23.3342 5.28906C23.8223 4.80074 24.4844 4.52632 25.1748 4.52616C25.5167 4.52609 25.8552 4.59335 26.1711 4.72411C26.487 4.85487 26.774 5.04656 27.0158 5.28825C27.2576 5.52993 27.4494 5.81687 27.5803 6.13269C27.7112 6.44851 27.7786 6.78702 27.7787 7.12889C27.7788 7.47076 27.7115 7.8093 27.5808 8.12517C27.45 8.44105 27.2583 8.72808 27.0166 8.96987C26.7749 9.21166 26.488 9.40348 26.1722 9.53438C25.8564 9.66528 25.5178 9.73269 25.176 9.73276Z" fill="white"/>
                            </g>
                            <defs>
                            <clipPath id="clip0_123_31">
                            <rect width="32" height="32" fill="white"/>
                            </clipPath>
                            </defs>
                        </svg>
                {/if}                                 
            </div>
        </div>
    </div>
{/if}