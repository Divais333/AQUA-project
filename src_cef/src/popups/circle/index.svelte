<script>
    import { Loc } from '@api/localization_cef'
    import  './assets/css/iconscircle.css';
    import  './assets/css/circle.sass';
    import  './assets/css/main.css';
    import { executeClient } from '@api/rage'
    import keys from '@store/keys'
    export let popupData;

    import { onMount } from 'svelte';

    onMount(() => {
        document.querySelector('.magicgmenu').classList.add('opened');
    });


    $: if (popupData && typeof popupData === "string") 
        popupData = JSON.parse (popupData)
    

    const updateCategory = (json) => {
        popupData = JSON.parse (json)
    }
    window.events.addEvent("cef.circle.updateCategory", updateCategory);

    import { onDestroy } from 'svelte'

    onDestroy(() => {
        window.events.removeEvent("cef.circle.updateCategory", updateCategory);
    });


    const    
        prefix = "circle-";


    let drawname = "Назад"
    const OnHovered = (name, isBack = false) => {
        drawname = name;
        executeClient ("client.circle.isBack", isBack);
      //  executeClient('sounds.playInterface', 'inventory/popout', 0.05)
    }

    const onCircleClick = (func, index = 0) => {
        executeClient ("client.circle.select", func, index);
        executeClient('sounds.playInterface', 'inventory/popclick', 0.04)
    } 

    const ontest = (index, max) => {
        switch (max) {
            case 1:
                return 1;
            case 2:
                switch (index) {
                    case 0:
                        return 1;
                    case 1:
                        return 5;
                }
                return;
            case 3:
                switch (index) {
                    case 0:
                        return 1;
                    case 1:
                        return 3;
                    case 2:
                        return 5;
                }
                return;
            case 4:
                switch (index) {
                    case 0:
                        return 1;
                    case 1:
                        return 3;
                    case 2:
                        return 5;
                    case 3:
                        return 7;
                }
                return;
            case 5:
                switch (index) {
                    case 0:
                        return 1;
                    case 1:
                        return 2;
                    case 2:
                        return 4;
                    case 3:
                        return 6;
                    case 4:
                        return 8;
                }
                return;
            case 6:
                switch (index) {
                    case 0:
                        return 1;
                    case 1:
                        return 2;
                    case 2:
                        return 4;
                    case 3:
                        return 5;
                    case 4:
                        return 6;
                    case 5:
                        return 8;
                }
                return;
        
        }
        return index + 1;
    }

    const defaultCircle__closeWidth = 280;
    const defaultCircle__closeHeight = 280;



    const handleKeyUp = (event) => {
        const { keyCode } = event;

        for(let i = 0; i < 8; i++) {
            if (49 + i == keyCode) {
                onCircleClick (popupData [i].index)
                return;
            }
        }
    }


    const handleKeyDown = (event) => {
        console.log('handleKeyDown', event);
        const { keyCode } = event;

        if (keyCode === $keys[31])
            return onCircleClick ("back");
            executeClient('sounds.playInterface', 'inventory/popclick', 0.04)
    }

    const handleMouseUp = (event) => {
        console.log('handleMouseUp', event);
        const { which } = event;

        if (which === 3)
            onCircleClick ("back");
            executeClient('sounds.playInterface', 'inventory/popout', 0.04)
    }
</script>

<svelte:window on:keydown={handleKeyDown} on:keyup={handleKeyUp} on:mouseup={handleMouseUp} />

<div class="magicgmenu">
    <div class="gmenuclosed" on:keypress={() => {}} on:click={() => onCircleClick("back")}>
        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
            <g clip-path="url(#clip0_51_22)">
            <path d="M13.7467 12.0168L23.6104 2.20702C23.7227 2.09653 23.8119 1.96479 23.8728 1.81947C23.9337 1.67415 23.9651 1.51817 23.9651 1.3606C23.9651 1.20304 23.9337 1.04706 23.8728 0.901741C23.8119 0.756423 23.7227 0.624678 23.6104 0.514184C23.1387 0.0460684 22.3725 0.0460684 21.9008 0.514184L12.0456 10.3156L2.09926 0.368097C1.62756 -0.104795 0.861397 -0.104795 0.389699 0.368097C-0.0819999 0.842184 -0.0819999 1.60954 0.389699 2.08243L10.3288 12.0227L0.353774 21.9426C-0.117925 22.4107 -0.117925 23.1685 0.353774 23.6355C0.825472 24.1036 1.59163 24.1036 2.06333 23.6355L12.0299 13.7239L21.9367 23.6319C22.4084 24.1048 23.1745 24.1048 23.6462 23.6319C24.1179 23.1578 24.1179 22.3904 23.6462 21.9176L13.7467 12.0168Z" fill="white"/>
            </g>
            <defs>
            <clipPath id="clip0_51_22">
            <rect width="24" height="24" fill="white"/>
            </clipPath>
            </defs>
        </svg>                
    </div>

    <div class="gmenuhead">
        {#each popupData as data, index}
            {#if index < 2}
                <div class="blockhead" 
                    on:keypress={() => {}} 
                    on:click={() => onCircleClick(data.func, data.index)}>
                    <div class="gmenublock">
                        <img src="http://gta5dev.online/magic/circle/{data.func}.png" alt="">
                        <p>{$Loc(data.name)}</p>
                    </div>
                </div>
            {/if}
        {/each}
    </div>

    <div class="gmenucenter">
        {#each popupData as data, index}
            {#if index >= 2 && index < 4}
                <div class="blockhead" 
                    on:keypress={() => {}} 
                    on:click={() => onCircleClick(data.func, data.index)}>
                    <div class="gmenublock">
                        <img src="http://gta5dev.online/magic/circle/{data.func}.png" alt="">
                        <p>{$Loc(data.name)}</p>
                    </div>
                </div>
            {/if}
        {/each}
    </div>

    <div class="gmenucenter">
        {#each popupData as data, index}
            {#if index >= 4 && index < 6}
                <div class="blockhead" 
                    on:keypress={() => {}} 
  
                    on:click={() => onCircleClick(data.func, data.index)}>
                    <div class="gmenublock">
                        <img src="http://gta5dev.online/magic/circle/{data.func}.png" alt="">
                        <p>{$Loc(data.name)}</p>
                    </div>
                </div>
            {/if}
        {/each}
    </div>

    <div class="gmenubottom">
        {#each popupData as data, index}
            {#if index >= 6 && index < 8}
                <div class="blockhead" 
                    on:keypress={() => {}} 

                    on:click={() => onCircleClick(data.func, data.index)}>
                    <div class="gmenublock">
                        <img src="http://gta5dev.online/magic/circle/{data.func}.png" alt="">
                        <p>{$Loc(data.name)}</p>
                    </div>
                </div>
            {/if}
        {/each}
    </div>
</div>
