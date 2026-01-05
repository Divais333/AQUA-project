<script>
    import { Loc } from '@api/localization_cef'
    import { executeClient } from '@api/rage'
    import './main.sass'
    import './main.css'
    import './fonts/style.css'
    import { format } from '@api/formatter'
    import { houseType } from '@json/realEstate.js'
    import keys from '@store/keys'
    import keysName from '@json/keys.js'


    export let viewData;

    $: if (viewData && typeof viewData === "string") {
        viewData = JSON.parse (viewData)
    }

    const handleKeyUp = (event) => {
        const { keyCode } = event;
        
        if (keyCode === 27) 
            onEsc ();
    }

    const handleKeyDown = (event) => {
        const { keyCode } = event;
        
        if (keyCode === 13)
            onBuy ();
        else if (keyCode === 69)
            onInt ();
    }

    const onEsc = () => {        
        executeClient ("client.houseinfo.close");
    }

    const onBuy = () => {
        executeClient ("client.houseinfo.action", "buy");
    }

    const onInt = () => {
        executeClient ("client.houseinfo.action", "int");
    }
</script>

<svelte:window on:keyup={handleKeyUp} on:keydown={handleKeyDown} />

<div class="gta5devhouse">
    <div class="housin">
        <div class="head">
            <img src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/house/house {viewData.id}.png" alt=""/>
            <p class="closed">X</p>                   
        </div>
        <div class="infohousepic">
            <div class="leftinho">
                <div class="blockinho">
                    <p>{$Loc('BUYHOUSEMENU-0')}</p>
                    <b>{$Loc('BUYHOUSEMENU-1')} {viewData.id}</b>
                </div>
                {#if viewData.cars != undefined}
                    <div class="blockinho">
                        <p>{$Loc('BUYHOUSEMENU-2')}: <b>{viewData.cars}{$Loc('BUYHOUSEMENU-3')}</b></p>
                    </div>
                {/if}
                {#if viewData.price}
                    <div class="blockinho">
                        <p>{$Loc('BUYHOUSEMENU-4')}</p>
                        <b>${format("money", viewData.price)}</b>
                    </div>
                {/if}
            </div>
            <div class="rightinho">
                {#if viewData.owner != undefined}
                    <div class="blockinho">
                        <p>{$Loc('BUYHOUSEMENU-5')}</p>
                        <b>{viewData.owner.replace(/_/g, ' ')}</b>
                    </div>
                    {:else}
                    <div class="blockinho">
                        <p>{$Loc('BUYHOUSEMENU-5')}</p>
                        <b>{$Loc('BUYHOUSEMENU-6')}</b>
                    </div>
                {/if}
                <div class="blockinho">
                    <p>{$Loc('BUYHOUSEMENU-7')}: <b>{houseType[viewData.type]}</b></p>
                </div>
                {#if viewData.tax != undefined}
                    <div class="blockinho">
                        <p>{$Loc('BUYHOUSEMENU-8')}</p>
                        <b>${format("money", viewData.tax)}</b>
                    </div>
                {/if}
            </div>
        </div>
        {#if viewData.owner == undefined}
            <div class="buthousin">
                <div class="btnh" on:keypress={() => {}} on:click={onBuy}>{$Loc('BUYHOUSEMENU-9')}</div>
                <div class="btnh" on:keypress={() => {}} on:click={onInt}>{$Loc('BUYHOUSEMENU-10')}</div>
            </div>
        {/if}
    </div>
</div>