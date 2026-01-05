<script>
    //import { translateText } from 'lang'
    import { daysName, getPngUrl, getTypeToTitle, statusType, getTimeFromMins } from './data'
    import { itemsInfo } from '@json/itemsInfo.js'
    export let item;


    function getNewUrl(item) {
    let url = getPngUrl(item);
    console.log(url); // Это выведет URL в консоль браузера
    return url;
}


</script>


<div class="blockrewrad">
    <div class="headrewrad">
        <div class="line"></div>
        <span>{daysName [item.day]}</span>
    </div>
    <img src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/items/{item.itemId}.png" alt=""/>
    <p>{itemsInfo[item.itemId].Name} {item.desc}</p>
    {#if item.status === statusType.received}
        <div class="btnuse">{('Получено')}</div>
        {:else if item.status === statusType.skip}
            <div class="btnerror">{('Пропущено')}</div>
        {:else if item.status === statusType.receive}
            <div class="btnuse" on:keypress={() => {}} on:click>{('Забрать награду')}</div>
        {:else if item.status === statusType.time}
            <div class="btntime">{getTimeFromMins (item.time)}</div>
    {/if}
</div>