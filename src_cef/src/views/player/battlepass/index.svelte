<script>
//    // import { translateText } from 'lang'
    import BattlePass from './components/battlepass/index.svelte'
    import Missions from './components/missions.svelte'
    import { isPopupInfoOpened, isPopupLvlOpened, isPopupBuyOpened } from './stores.js'

    import BattlePassPopupBuyPremium from './components/battlepass/popupBuyPremium.svelte'
    import BattlePassPopupBuyLvl from './components/battlepass/popupBuyLvl.svelte'
    import BattlePassPopupInfo from './components/battlepass/popupInfo.svelte'

    import './main.sass'
    import './main.css'  
    import './assets/fonts/style.css';
    import './assets/fonts/Gilroy/stylesheet.css';
    import './assets/fonts/SFPro/stylesheet.css';

    import { setGroup, executeClientToGroup } from '@api/rage'


    setGroup (".battlepass.");

    let SelectViews = 'BattlePass';
    const Views = {
        BattlePass,
        Missions
    }

    const handleKeyUp = (event) => {
        const { keyCode } = event;

        if (keyCode === 27)
            onClose ();
    }

    const onClose = () => {
        if ($isPopupBuyOpened || $isPopupLvlOpened || $isPopupInfoOpened) {
            isPopupBuyOpened.set (false);
            isPopupLvlOpened.set (false);
            isPopupInfoOpened.set (false);
            return;
        }

        executeClientToGroup ("close")
    }
</script>

<svelte:window on:keyup={handleKeyUp} />

<div class="gta5devbp" id="battlepass1">
    {#if $isPopupBuyOpened}
        <BattlePassPopupBuyPremium />
    {:else if $isPopupLvlOpened}
        <BattlePassPopupBuyLvl />
    {:else if $isPopupInfoOpened}
        <BattlePassPopupInfo />
    {/if}
    <div class="headbp">
        <img src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/battlepass/logo.png" alt=""/>
        <span>Встречайте летний боевой пропуск! Выполняйте задания и получайте награды. Вы можете приобрести премиум пропуск, а также бонус к уровням, чтобы получать ещё больше наград!</span>
        <div class="butnsbp">
            <div class="butnbp" on:keypress={() => {}} on:click={() => isPopupInfoOpened.set(true)}>Информация</div>
            {#if SelectViews !== 'Missions'}
                <div class="butnbp" on:keypress={() => {}} on:click={() => SelectViews = 'Missions'}>Сеть заданий</div>
                {:else}
                <div class="butnbp" on:keypress={() => {}} on:click={() => SelectViews = 'BattlePass'}>Назад</div>
            {/if}
        </div>
    </div>
    <svelte:component this={Views[SelectViews]} />
</div>