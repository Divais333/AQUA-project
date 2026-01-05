<script>
    import { executeClient } from '@api/rage'
    import { onMount } from 'svelte';
    import './assets/css/style.css';

    import { armors, weaponSkins, armorStorage, weaponStorage } from '../../../store/equipments';

    let currentPage = "armors";
    let selectedFraction = 0;

    const armorCategories = [
        { Id: 0, Name: "NONE"},
        { Id: 9, Name: "FIB", Picture: document.cloud + 'img/armorManager/FIB.png' },
        { Id: 14, Name: "ARMY", Picture: document.cloud + 'img/armorManager/army.png' },
        { Id: 7, Name: "LSPD", Picture: document.cloud + 'img/armorManager/army.png' },
        { Id: 6, Name: "GOV", Picture: document.cloud + 'img/armorManager/army.png' },
        { Id: 18, Name: "LSSD", Picture: document.cloud + 'img/armorManager/army.png' },
    ];

    // Ponos svelte ---
    var armorsData = [];
    armors.subscribe((value) => {
        armorsData = value;
    });

    var weaponSkinsData = {};
    weaponSkins.subscribe((value) => {
        weaponSkinsData = value;
    });

    var armorStorageData = {};
    armorStorage.subscribe((value) => {
        armorStorageData = value;
    });

    var weaponStorageData = {};
    weaponStorage.subscribe((value) => {
        weaponStorageData = value;
    });

    // Utils ***********************
    function keyUp(event) {
        switch(event.keyCode) {
            case 27: 
                return close();
        }
    };

    function callServer(eventName, ...args) {
        try {
            executeClient("client.armorManager.callServer", eventName, ...args);
        }
        catch(e) { console.log(`callServer: ${eventName} | ${args}`); }
    };
    // *****************************

    // Menu actions ****************
    function setPage(page) {
        currentPage = page;
    };

    function selectFraction(fractionId) {
        selectedFraction = fractionId;
    };

    function close() {
        executeClient("client.armorManager.close");
    };
    // *****************************

    // actions *********************
    function itemDoAction(type) {
        const actionName = currentPage === "weapons" ? "server.weaponSkins.action" : "server.armorManager.action";
        callServer(actionName, type);
    };

    function itemDoGift(type) {
        const actionName = currentPage === "weapons" ? "server.weaponSkins.createGift" : "server.armorManager.createGift";
        callServer(actionName, type);
    };
    // *****************************
</script>

<svelte:window on:keyup={keyUp} />

<div id="armorManager">
    <div class="armors_conteiner">
        <div class="armors_conteiner_head">
            <div class="armors_conteiner_head-pages">
                <button class="armors_conteiner_head-pages_button" class:selected={currentPage === 'armors'} on:click={() => setPage('armors')}>Бронижелеты</button>
                <button class="armors_conteiner_head-pages_button" class:selected={currentPage === 'weapons'} on:click={() => setPage('weapons')}>Оружие</button>
            </div>
            <button on:click={() => close()} class="armors_conteiner_head-exit">Закрыть</button>
        </div>
        {#if currentPage === 'armors'}
            <div class="armors_conteiner_content">
                <div class="armors_conteiner_content-list">
                    <div class="armors_conteiner_content-list_conteiner">
                        <div class="armors_conteiner_content-list_conteiner_block">
                            <div class="armors_conteiner_content_text">
                                <span>Тяжелые бронижелеты</span>
                                <div class="armors_conteiner_content-line"></div>
                            </div>
                            <div class="armors_conteiner_content_typing">
                                {#each armorCategories as item, index}
                                    <button class="armors_conteiner_content_typing-type" class:selected={ selectedFraction === item.Id } on:click={() => selectFraction(item.Id) }>
                                        <img src={item.Picture} alt="">
                                        <span>{ item.Name }</span>
                                    </button>
                                {/each}
                            </div>
                            <div class="armors_conteiner_content_flex">
                                {#each armorsData.filter(x => x.IsHeavy == true && (selectedFraction == -1 || x.FractionId == selectedFraction) && armorStorageData.hasOwnProperty(x.Id)) as item, type}
                                    <div class="armors_conteiner_content-list_conteiner_block-box">
                                        <div class="armors_conteiner_content-list_conteiner_block-box_content">
                                            <a>{ item.FractionName }</a>
                                            <img src={document.cloud + 'img/roulette/' + item.Id + '.png'} alt="">
                                            <p>{ item.Name }</p>
                                        </div>
                                        <div class="armors_conteiner_content-list_conteiner_block-box_btns">
                                            <button on:click={() => itemDoAction(item.Id)} class="armors_conteiner_content-list_conteiner_block-box_btns-btn">{ armorStorageData[item.Id] ? 'Деактивировать' : 'Активировать' }</button>
                                            <button on:click={() => itemDoGift(item.Id)} class="armors_conteiner_content-list_conteiner_block-box_btns-btn" style="background: #161b22;">Упаковать</button>
                                        </div>
                                    </div>
                                {/each}
                            </div>
                        </div>
                        <div class="armors_conteiner_content-list_conteiner_block">
                            <div class="armors_conteiner_content_text">
                                <span>Легкие бронижелеты</span>
                                <div class="armors_conteiner_content-line"></div>
                            </div>
                            <div class="armors_conteiner_content_flex">
                                {#each armorsData.filter(x => x.IsHeavy == false && (selectedFraction == -1 || x.FractionId == selectedFraction) && armorStorageData.hasOwnProperty(x.Id)) as item, type}
                                    <div class="armors_conteiner_content-list_conteiner_block-box">
                                        <div class="armors_conteiner_content-list_conteiner_block-box_content">
                                            <a>{ item.FractionName }</a>
                                            <img src={document.cloud + 'img/roulette/' + item.Id + '.png'} alt="">
                                            <p>{ item.Name }</p>
                                        </div>
                                        <div class="armors_conteiner_content-list_conteiner_block-box_btns">
                                            <button on:click={() => itemDoAction(item.Id)} class="armors_conteiner_content-list_conteiner_block-box_btns-btn">{ armorStorageData[item.Id] ? 'Деактивировать' : 'Активировать' }</button>
                                            <button on:click={() => itemDoGift(item.Id)} class="armors_conteiner_content-list_conteiner_block-box_btns-btn" style="background: #161b22;">Упаковать</button>
                                        </div>
                                    </div>
                                {/each}
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        {/if}
        {#if currentPage === 'weapons'}
            <div class="armors_conteiner_content">
                <div class="armors_conteiner_content_text">
                    <span>Оружие</span>
                    <div class="armors_conteiner_content-line"></div>
                </div>
                <div class="armors_conteiner_content_list">
                    {#each weaponSkinsData.filter(x => weaponStorageData.hasOwnProperty(x.Id)) as item, index}
                        <div class="armors_conteiner_content_list-block">
                            <div class="armors_conteiner_content_list-block_head">
                                <a>{item.Name}</a>
                                <img src={document.cloud + 'img/roulette/' + item.Id + '.png'} alt="">
                            </div>
                            <div class="armors_conteiner_content_list-block_btns">
                                <button on:click={() => itemDoAction(item.Id)} class="armors_conteiner_content_list-block_btns-btn">{ weaponStorageData[item.Id] ? 'Деактивировать' : 'Активировать' }</button>
                                <button on:click={() => itemDoGift(item.Id)} class="armors_conteiner_content_list-block_btns-btn" style="background: #161b22;">Упаковать</button>
                            </div>
                        </div>
                    {/each}
                </div>
            </div>
        {/if}
    </div>
</div>

<style>
.armors_conteiner_head-pages_button.selected {
    background: #23bfe6;
}
</style>