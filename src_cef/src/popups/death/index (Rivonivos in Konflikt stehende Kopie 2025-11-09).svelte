<script>
    import './main.css'
    import './fonts/Gilroy/stylesheet.css';
    import './fonts/SFPro/stylesheet.css';
    import { executeClient } from '@api/rage'
    import { fly } from 'svelte/transition';
//  import { translateText } from 'lang'
    export let popupData;

    let title = popupData.title,
        text = popupData.text,
        killer = popupData.killer,
        uuid = popupData.uuid,
        weapon = popupData.weapon,
        dis = popupData.dis;

    const HandleKeyDown = (event) => {
        const { keyCode } = event;
        if (keyCode == 27)
            executeClient ('client:OnHospitalDialogCallback', 1)
    }
</script>

<div class="gta5devdead">
    <div class="bgdead"></div>
    <div class="menudead">
        <h1>ВЫ ПОГИБЛИ</h1>
        <svg width="315" height="9" viewBox="0 0 315 9" fill="none" xmlns="http://www.w3.org/2000/svg">
            <path d="M2 6.50042C59.7227 3.47644 92.4512 2.39578 152 2.50042C219.975 1.19634 252.791 2.62695 313 4.50042" stroke="#D24037" stroke-width="4" stroke-linecap="round"/>
        </svg>
        <span>Sie haben schwere Verletzungen erlitten. Ihr Körper kämpft um sein Leben.</span>
        <div class="deadbutn">
            <div class="butn" on:keypress={() => {}} on:click={() => executeClient ('client:OnHospitalDialogCallback', 4)}>Rettungswagen rufen</div>
            <div class="butn" on:keypress={() => {}} on:click={() => executeClient ('client:OnHospitalDialogCallback', 5)}>Ausbluten</div>
        </div>
    </div>
    {#if killer}
        <div class="killline"></div>
        <div class="killinfo">
            <h1>Täter:</h1>
            <p>{killer}</p>
            <span>#{uuid}</span>
            <span>Waffe:<p>{weapon}</p></span>
            <span>Entfernung:<p>{dis}m</p></span>
        </div>
    {/if}
</div>