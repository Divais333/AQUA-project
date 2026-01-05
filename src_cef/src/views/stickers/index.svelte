<script>
    import './main.sass'

    import { onMount } from 'svelte';
    import { executeClient } from '@api/rage';
    import {flip} from "svelte/animate";
    import {dndzone} from "svelte-dnd-action";

    let categorys = [
        {
            name: "Stickers", 
            items: [
                {name: "RAGE", url: 'http://94.228.122.150/cloud/images/stickers/1.png'},
                {name: "Sticker #1", url: 'http://94.228.122.150/cloud/images/stickers/3.png'},
                {name: "Sticker #2", url: 'http://94.228.122.150/cloud/images/stickers/4.png'},
                {name: "Sticker #3", url: 'http://94.228.122.150/cloud/images/stickers/5.png'},
                {name: "Sticker #4", url: 'http://94.228.122.150/cloud/images/stickers/6.png'},
                {name: "Sticker #5", url: 'http://94.228.122.150/cloud/images/stickers/7.png'},
                {name: "Sticker #6", url: 'http://94.228.122.150/cloud/images/stickers/8.png'},
                {name: "Sticker #7", url: 'http://94.228.122.150/cloud/images/stickers/9.png'},
                {name: "Sticker #8", url: 'http://94.228.122.150/cloud/images/stickers/10.png'},
                {name: "Sticker #9", url: 'http://94.228.122.150/cloud/images/stickers/11.png'},
                {name: "Sticker #10", url: 'http://94.228.122.150/cloud/images/stickers/12.png'},
                {name: "Sticker #11", url: 'http://94.228.122.150/cloud/images/stickers/13.png'},
                {name: "Sticker #12", url: 'http://cdnx.aquapro.fun/cloud/www/images/stickers/14.png'},
                {name: "Sticker #13", url: 'http://cdnx.aquapro.fun/cloud/www/images/stickers/15.png'},
            ]
        },       
        {
            name: "Flags", 
            items: [
                {name: "UAE", url: 'http://94.228.122.150/cloud/images/flags/uae.svg'},
                {name: "Andorra", url: 'http://94.228.122.150/cloud/images/flags/andorra.svg'},
                {name: "Belarus", url: 'http://94.228.122.150/cloud/images/flags/by.svg'},
                {name: "Germany", url: 'http://94.228.122.150/cloud/images/flags/de.svg'},
                {name: "England", url: 'http://94.228.122.150/cloud/images/flags/eng.svg'},
                {name: "France", url: 'http://94.228.122.150/cloud/images/flags/fr.svg'},
                {name: "Italy", url: 'http://94.228.122.150/cloud/images/flags/it.svg'},
                {name: "KZ", url: 'http://cdnx.aquapro.fun/cloud/www/images/flags/kz.svg'},
                {name: "UK", url: 'http://cdnx.aquapro.fun/cloud/www/images/flags/uk.svg'},
            ]
        },    
        {
            name: "Textures", 
            items: [
                {name: "TXD1", url: 'http://94.228.122.150/cloud/images/textures/2.jpg'},
                {name: "TXD2", url: 'http://94.228.122.150/cloud/images/textures/3.jpg'},
                {name: "Azimov", url: 'http://94.228.122.150/cloud/images/textures/4.jpg'},
                {name: "TXD3", url: 'http://94.228.122.150/cloud/images/textures/5.jpg'},
            ]
        },        
    ]

    let images = [];

    let activeImage = 0;
    let idx = 0;
 
    function addImage(url, name){
       
        let data = {
            name: name,
            id: idx,
        }

        images.push(data);

        activeImage = idx;
        cdx++;
        selectAdd = false;

        executeClient('client:sticker:add', url, name, idx);

        idx++;
    }

    let selectAdd = false;

    let selectCategory = 0;

    const clickSticker = (index) => {
        addImage(categorys[selectCategory].items[index].url, categorys[selectCategory].items[index].name)  
    }

    const selectLayer = (index) => {
        activeImage = index
        executeClient('client:sticker:current', index);
    }

    const saveLayers = () => {
        executeClient('client:sticker:save');
    }

    const addLayer = () => {
        selectAdd = true;
    }

    const removeLayer = (index) => {
        images.splice(index, 1);
        cdx--;

        executeClient('client:sticker:remove', index);
    }

    let cdx = 0;

    function handleDndConsider(e) {
        images = e.detail.items;
    }

    function handleDndFinalize(e) {
        images = e.detail.items;

        let ids = [];

        for(let i = 0; i < images.length; i++)
        {
            ids.push(images[i].id)
        }

        moveImageIndex(ids);
    }

    function moveImageIndex(ids){
        executeClient('client:sticker:move', JSON.stringify(ids));
    }

    const flipDurationMs = 200;

</script>

<div class="stickers">
    <div class="main">
        <div class="menu">
            <div class="header">
                Layers
                <svg on:click={addLayer} width="18" height="18" viewBox="0 0 18 18" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <path d="M9 18C13.9706 18 18 13.9706 18 9C18 4.02944 13.9706 0 9 0C4.02944 0 0 4.02944 0 9C0 13.9706 4.02944 18 9 18Z" fill="white" fill-opacity="1"/>
                    <path d="M9 5V13M13 9H5" stroke="black" stroke-width="1.2" stroke-linecap="square" stroke-linejoin="round"/>
                </svg>
                    
            </div>
            {#key cdx}
            <div class="list" use:dndzone="{{items: images, flipDurationMs}}" on:consider="{handleDndConsider}" on:finalize="{handleDndFinalize}">
                {#each images as image, index(image.id)}
                <div animate:flip="{{duration: flipDurationMs}}" class="li" class:active={activeImage == index} on:click={() => {selectLayer(index)}}>{image.name}
                    <svg on:click={() => {removeLayer(index)}} width="10" height="14" viewBox="0 0 14 18" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M14 1H10.5L9.5 0H4.5L3.5 1H0V3H14M1 16C1 16.5304 1.21071 17.0391 1.58579 17.4142C1.96086 17.7893 2.46957 18 3 18H11C11.5304 18 12.0391 17.7893 12.4142 17.4142C12.7893 17.0391 13 16.5304 13 16V4H1V16Z" fill="gray"/>
                    </svg>    
                </div>
                {/each}
            </div>
            {/key}
            <div class="button" on:click={saveLayers}>SAVE</div>
        </div>
        <div class="content">
            <div class="control">
                <div class="key-line">
                    <span class="key">→</span>
                    <span class="key">←</span>
                    <span class="key">↑</span>
                    <span class="key">↓</span>
                    <span class="text">- Placing</span>
                </div>
                <div class="key-line">
                    <span class="key">E</span>
                    <span class="text">- Scale</span>
                </div>
                <div class="key-line">
                    <span class="key">Q</span>
                    <span class="text">- Rotation</span>
                </div>
            </div>
            <div class="control">
                <div class="key-line">
                    <span class="key">X</span>
                    <span class="text">- Flip horizontally</span>
                </div>
                <div class="key-line">
                    <span class="key">Y</span>
                    <span class="text">- Flip vertically</span>
                </div>
                <div class="key-line">
                    <span class="key">~</span>
                    <span class="text">- Cursor</span>
                </div>
            </div>
            {#if selectAdd}
            <div class="container">
                <div class="header">
                    {#each categorys as category, index}
                        <div class="tip" class:active={selectCategory == index} on:click={() => {selectCategory = index}}>{category.name}</div>
                    {/each}
                </div>
                <div class="cards">
                    {#each categorys[selectCategory].items as sticker, index }
                    <div class="card" style="background-image: url({sticker.url})" on:click={() => {clickSticker(index)}}></div>
                    {/each}
                </div>
            </div>
            {/if}
        </div>
    </div>
</div>

