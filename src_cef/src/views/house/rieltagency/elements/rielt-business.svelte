<script>
    import { Loc } from '@api/localization_cef'
    import { businessType } from '@json/realEstate.js'
    import { format } from '@api/formatter'
    export let businessData;
    export let onSelectData;
</script>
    {#each businessData as business, Index}
    <div class="itemblock">
        <div class="headblock">
            <h1>{$Loc('REALTORAGENCY-7')} №{business[0]}</h1>
            <img class="item" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/business/{business[0]}.png" alt="">
            <div class="smbtnbuy" on:keypress={() => {}} on:click={() => onSelectData (business, "house")}>{$Loc('REALTORAGENCY-5')}</div>
        </div>
        <div class="infoblock">
            <p>{businessType [business[1]]}</p>
            <span>{$Loc('REALTORAGENCY-8')}</span>
            <b>${format("money", business[2])}</b>
        </div>
    </div>
    {/each}