<script>
    import { fly } from 'svelte/transition';

    import { addListernEvent } from "@api/functions";

    import { typeBattle, composition, weaponsCategory } from '@popups/war/data'

    let visible = false;

    let isAttack = false;
    let mapName = "";
    let selectTypeBattle = 0;
    let time = "";
    let selectComposition = 0;
    let selectWeaponsCategory = 0;
    addListernEvent ("hud.war.info", (_visible, _isAttack, _mapName, _selectTypeBattle, _time, _selectComposition, _selectWeaponsCategory) => {
        if (_visible) {
            isAttack = _isAttack;
            mapName = _mapName;
            selectTypeBattle = _selectTypeBattle;
            time = _time;
            selectComposition = _selectComposition;
            selectWeaponsCategory = _selectWeaponsCategory;
        }
        visible = _visible;
    });
</script>

{#if visible}
<div class="hudevo__event" in:fly={{ x: 50, duration: 500 }} out:fly={{ x: 50, duration: 250 }}>
    <div class="hudevo__notification_subtitle">Krieg um Einfluss</div>
    <div class="hudevo__notification_title">
        {isAttack ? 'Ihr habt einen Krieg begonnen' : 'Euch wurde ein Krieg erklärt'}
    </div>
    <div class="hudevo__notification_text medium">
        {#if mapName && mapName.length > 1}
            <div>Zone: <b>{mapName}</b></div>
        {/if}
        <div>Art der Schlacht: <b>{typeBattle[selectTypeBattle]}</b></div>
        <div>Zeit: <b>{time}</b></div>
        <div>Anzahl: <b>{selectComposition == -1 ? composition [0] : composition [selectComposition] }</b></div>
        <div>Waffen: <b>{weaponsCategory [selectWeaponsCategory] }</b></div>
    </div>
</div>
{/if}