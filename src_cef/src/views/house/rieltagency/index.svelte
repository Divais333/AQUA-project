<script>
    import { Loc } from '@api/localization_cef'
    import { executeClient } from '@api/rage'
    import './main.sass'
    import './main.css'
    import './fonts/style.css'

    import RieltHouses from './elements/rielt-house.svelte'
    import RieltBusiness from './elements/rielt-business.svelte'
    import RieltInfoHouses from './elements/hrielt-info.svelte'
    import RieltInfoBusiness from './elements/brielt-info.svelte'
    import { houseType } from '@json/realEstate.js'
    import { format } from '@api/formatter'

    
    export let viewData;

    if (!viewData) viewData = {
        buyPrice: 5000,
        allHouse: 0,
        houseData: [],
        allBusiness: 0,
        businessData: [],
    }

    let sortType = [
        0
    ]

    const addSort = (index) => {        
        const i = sortType.findIndex(a => a == index);

        if (i != -1)        
            sortType.splice(i, 1); 
        else 
            sortType.push (index);
        
        sortType = sortType;
    }


    let selectData = null;
    let houseData = [];
    let businessData = [];


    $: if (viewData.houseData && typeof viewData.houseData === "string") {
        houseData = JSON.parse (viewData.houseData)
    }

    $: if (viewData.businessData && typeof viewData.businessData === "string") {
        businessData = JSON.parse (viewData.businessData)
    }
    const Views = {
        RieltHouses,
        RieltBusiness
    }

    let SelectViews = "RieltHouses";

    const OnUpdatePage = (page) => {
        selectData = null;
        SelectViews = page;
    }

    
    const onAddHouse = (data) => {
        data = JSON.parse (data)

        if (!data || !data.length)
            return;

        houseData = [
            ...data,
            ...houseData
        ]
    }

    const onAddBusiness = (data) => {
        data = JSON.parse (data)

        if (!data || !data.length)
            return;

        businessData = [
            ...data,
            ...businessData
        ]
    }

    window.events.addEvent("cef.rieltagency.addHouse", onAddHouse);
    window.events.addEvent("cef.rieltagency.addBusiness", onAddBusiness);

    import { onDestroy } from 'svelte'
    onDestroy(() => {
        window.events.removeEvent("cef.rieltagency.addHouse", onAddHouse);
        window.events.removeEvent("cef.rieltagency.addBusiness", onAddBusiness);
    });

    const onSelectData = (data, type) => {
        selectData = data;
        selectData.typeData = type;
    }

    const handleKeyUp = (event) => {
        const { keyCode } = event;
        
        if (keyCode === 27) 
            onEsc ();
        else if (keyCode === 13)
            onBuy ();
    }

    const onEsc = () => {
        
        if (selectData)
            selectData = null;
        else
            executeClient ("client.rieltagency.close");
    }

    const onBuy = () => {
        if (selectData) {
            executeClient ("client.rieltagency.buy", selectData[0], selectData.typeData == "house" ? 0 : 1);
        }
    }

    const filterCheck = (type, data) => {
        return data.includes (type);
    }

    let sortData = [];
    $: if (sortType || houseData)
        sortData = houseData.filter(el => filterCheck(el[1], sortType))
</script>

<svelte:window on:keyup={handleKeyUp} />


<div class="gta5devrielt">
    {#if selectData && selectData.typeData == "house"}
        <div class="houseinfo">
            <RieltInfoHouses {selectData} buyPrice={viewData.buyPrice} />
            {#if selectData}
                <div class="houseinfo smbtnbuy" on:keypress={() => {}} on:click={onBuy}>{$Loc('REALTORAGENCY-5')}</div>
            {/if}
        </div>
        {:else if selectData && selectData.typeData == "business"} 
        <div class="houseinfo">
            <RieltInfoBusiness {selectData} buyPrice={viewData.buyPrice} />
            {#if selectData}
                <div class="houseinfo smbtnbuy" on:keypress={() => {}} on:click={onBuy}>{$Loc('REALTORAGENCY-5')}</div>
            {/if}
        </div>
    {/if}
    <div class="shopmenu">
        <div class="smenuhead">
            <img class="logorielt" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/business/reltorka/logo.png" alt="">    
            <div class="cate">
                <div class="category" class:active={SelectViews == "RieltHouses"} on:keypress={() => {}} on:click={() => OnUpdatePage ("RieltHouses")}>
                    <p>{$Loc('REALTORAGENCY-1')}</p>
                 </div>
                 <div class="category" class:active={SelectViews == "RieltBusiness"} on:keypress={() => {}} on:click={() => OnUpdatePage ("RieltBusiness")}>
                    <p>{$Loc('REALTORAGENCY-2')}</p>
                 </div>
                 {#if SelectViews !== "RieltBusiness"}  
                    {#each houseType as name, index}
                        {#if name !== "Парковка"}
                        <div class="category" class:active={sortType.includes (index)} on:keypress={() => {}} on:click={() => addSort(index)}>
                            <p>{name}</p>
                         </div>
                        {/if}
                    {/each}
                {/if}
            </div>
            <div class="closed">
                <p>{$Loc('REALTORAGENCY-3')}</p>
                <b>ESC</b>
            </div>
        </div>
        <div class="smitemlist">
            <svelte:component this={Views[SelectViews]} {houseData} {businessData} {onSelectData} />
            {#if SelectViews !== "RieltBusiness"} 
                {#each sortData as house, Index}
                <div class="itemblock">
                    <div class="headblock">
                        <h1>{$Loc('REALTORAGENCY-4')} №{house[0]}</h1>
                        <img class="item" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/house/house {house[0]}.png" alt="">
                        <div class="smbtnbuy" on:keypress={() => {}} on:click={() => onSelectData (house, "house")}>{$Loc('REALTORAGENCY-5')}</div>
                    </div>
                    <div class="infoblock">
                        <p>{houseType [house[1]]}</p>
                        <span>{$Loc('REALTORAGENCY-6')}</span>
                        <b>${format("money", house[2])}</b>
                    </div>
                </div>
                {/each}
            {/if}
        </div>
    </div>
</div>
