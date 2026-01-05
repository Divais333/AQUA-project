<script>
    import { Loc } from '@api/localization_cef'
    import { businessType } from '@json/realEstate.js'
    import { format } from '@api/formatter'
    export let selectData;
    export let buyPrice;
</script>


<div class="headblock">
    <h1>{$Loc('REALTORAGENCY-14')} №{selectData[0]}</h1>
    <img class="item" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/business/{selectData[0]}.png" alt="">
</div>
<div class="infoblock">
    <div class="dop">
        <p>{$Loc('REALTORAGENCY-9')}</p>
        <b>{selectData[3]}</b>
    </div>
    <div class="dop">
        <p>{$Loc('REALTORAGENCY-13')}</p>
        <b>{businessType [selectData[1]]}</b>
    </div>
    <div class="dop">
        <p>{$Loc('REALTORAGENCY-12')}</p>
        <b>${format("money", selectData[2])}</b>
    </div>
    <b>${format("money", buyPrice)}</b>
</div>