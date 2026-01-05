<script>
    import "./style.scss";
    import AmmunationLogo from "./pictures/logo.svg";

    import { charMoney, charBankMoney } from "@store/chars";
    
    import { CATEGORIES, MODIFICATION_CATEGORIES } from "./configs/categories";
    import { MODIFICATION_TYPES } from "./configs/modifications";
    import { ITEMS_CONFIG } from "./configs/itemsConfigs";
    import { formatThousands } from "./modules/money";
    import { executeClient } from "@api/rage";
    import { fade } from "svelte/transition";

    export let viewData;

    let 
        modal = null,
        currentCategories = modal && modal.type == "modifications" ? MODIFICATION_CATEGORIES : CATEGORIES,
        currentCategory = CATEGORIES[0].type,
        currentCategoryData = CATEGORIES[0],

        products = [
            {"ItemId":108,"Count":1,"Name":"APPistol","Price":5000,"Lefts":10},{"ItemId":128,"Count":1,"Name":"AdvancedRifle","Price":6000,"Lefts":10},{"ItemId":126,"Count":1,"Name":"AssaultRifle","Price":5500,"Lefts":10},{"ItemId":-9,"Count":1,"Name":"BodyArmor","Price":2000,"Lefts":10},{"ItemId":130,"Count":1,"Name":"BullpupRifle","Price":8000,"Lefts":10},{"ItemId":143,"Count":1,"Name":"BullpupShotgun","Price":2500,"Lefts":10},{"ItemId":127,"Count":1,"Name":"CarbineRifle","Price":4500,"Lefts":10},{"ItemId":119,"Count":1,"Name":"CombatPDW","Price":3500,"Lefts":10},{"ItemId":101,"Count":1,"Name":"CombatPistol","Price":750,"Lefts":10},{"ItemId":131,"Count":1,"Name":"CompactRifle","Price":5000,"Lefts":10},{"ItemId":147,"Count":1,"Name":"DoubleBarrelShotgun","Price":1500,"Lefts":10},{"ItemId":104,"Count":1,"Name":"HeavyPistol","Price":750,"Lefts":10},{"ItemId":116,"Count":1,"Name":"MachinePistol","Price":2000,"Lefts":10},{"ItemId":115,"Count":1,"Name":"MicroSMG","Price":2000,"Lefts":10},{"ItemId":123,"Count":1,"Name":"MiniSMG","Price":2250,"Lefts":10},{"ItemId":100,"Count":1,"Name":"Pistol","Price":500,"Lefts":10},{"ItemId":102,"Count":1,"Name":"Pistol50","Price":750,"Lefts":10},{"ItemId":200,"Count":16,"Name":"PistolAmmo","Price":2,"Lefts":10},{"ItemId":141,"Count":1,"Name":"PumpShotgun","Price":2000,"Lefts":10},{"ItemId":149,"Count":1,"Name":"PumpShotgunMk2","Price":2500,"Lefts":10},{"ItemId":107,"Count":1,"Name":"Revolver","Price":5000,"Lefts":10},{"ItemId":202,"Count":30,"Name":"RiflesAmmo","Price":3,"Lefts":10},{"ItemId":117,"Count":1,"Name":"SMG","Price":3000,"Lefts":10},{"ItemId":201,"Count":30,"Name":"SMGAmmo","Price":2,"Lefts":10},{"ItemId":124,"Count":1,"Name":"SMGMk2","Price":4000,"Lefts":10},{"ItemId":142,"Count":1,"Name":"SawnOffShotgun","Price":1750,"Lefts":10},{"ItemId":204,"Count":12,"Name":"ShotgunsAmmo","Price":4,"Lefts":10},{"ItemId":203,"Count":8,"Name":"SniperAmmo","Price":200,"Lefts":10}
        ],

        filteredProducts = [],
        selectedProduct = null,
        modificationItems = [],

        currentAmmoItem = null;

    $: if (viewData != null && typeof viewData == "string") {
        viewData = JSON.parse(viewData);

        products = viewData.Products;
        selectCategory(CATEGORIES[0].type);
    }

    $: currentCategories = modal && modal.type == "modifications" ? MODIFICATION_CATEGORIES.filter(x => modificationItems.find(m => m.type == x.type)) : CATEGORIES
    $: currentCategoryData = currentCategories.find(x => x.type == currentCategory);
    $: filteredProducts = currentCategoryData && currentCategoryData.items ? 
        modal && modal.type == "modifications" ? modificationItems.filter(x => x.type == currentCategory)
        : products.map(prod => convertProductData(prod)).filter(x => x != null && currentCategoryData.items.includes(x.itemId)) : [];
    $: currentAmmoItem = selectedProduct == null || !selectedProduct.ammoType ? null : convertProductData(products.find(x => x.ItemId == selectedProduct.ammoType));

    function convertProductData(productData) {
        if (!productData) return null;

        const itemConfig = ITEMS_CONFIG[productData.ItemId];
        if (!itemConfig) return null;

        const itemStats = itemConfig.stats;

        const stats = itemStats == null ? null : [
            { type: "damage", name: "Урон", text: `${itemStats.damage}%`, value: itemStats.damage },
            { type: "fireRate", name: "Скорострельность", text: `${itemStats.damage}%`, value: itemStats.fireRate },
            { type: "range", name: "Дальность", text: `${itemStats.range}%`, value: itemStats.range },
            { type: "clipSize", name: "Патронов в обойме", text: `${itemStats.clipSize} шт.`, value:  1.2276 * itemStats.clipSize },
            { type: "caliber", name: "Калибр", text: `${itemStats.caliber}`, value: 110 },
            { type: "weight", name: "Вес", text: `${itemStats.weight} кг.`, value: 10 * itemStats.weight },
        ]

        return {
            ...itemConfig,
            prodName: productData.Name,
            itemId: productData.ItemId,
            price: productData.Price,
            materials: productData.Lefts,
            weight: itemStats ? itemStats.weight : 0,
            count: productData.Count,
            stats
        }
    }

    function close() {
        executeClient("e-dev.gun-shop.exit");
    }

    function selectCategory(categoryType) {
        currentCategory = categoryType;

        setTimeout(() => selectProduct(filteredProducts[0] || null, true), 10);
    }

    function selectProduct(productData, cameraToggled = false) {
        if (selectedProduct && productData && (productData.isComponent ? selectedProduct.hash == productData.hash : selectedProduct.itemId == productData.itemId))
            return;

        selectedProduct = productData;

        if (productData != null) {
            if (productData.isComponent)
                executeClient("e-dev.gun-shop.set-weapon_component", productData.hash);
            else
                executeClient("e-dev.gun-shop.select-weapon", JSON.stringify(productData), cameraToggled);
        }
    }

    function openModal(modalType, options = {}) {
        modal = modalType == null ? null : {
            type: modalType,
            ...options
        };

        if (modalType == "modifications") {
            selectedProduct = null;
            currentCategory = "";

            executeClient("e-dev.gun-shop.get-modifications", options.selected.prodName);
        }
    }

    function buy(productData, paymentType, count = 1) {
        if (productData.isComponent)
            executeClient("e-dev.gun-shop.buy-modification", modal.selected.prodName, productData.typeId, productData.hash, paymentType);
        else
            executeClient("e-dev.gun-shop.buy", productData.prodName, paymentType, count);
    }

    function cameraObjectToggle(toggle) {
        executeClient("e-dev.object-rotator.toggle", toggle);
    }

    window.weaponShop = {
        setModifications(jsonList) {
            var list = JSON.parse(jsonList);

            modificationItems = list.map((item) => {
                return {
                    name: item.Name,
                    count: 1,
                    price: item.Price,
                    hash: item.Hash,
                    type: MODIFICATION_TYPES[item.Type].type,
                    itemId: MODIFICATION_TYPES[item.Type].itemId,
                    typeId: item.Type,
                    weight: 0,
                    materials: 1,
                    isComponent: true
                }
            });
        }
    }
</script>

<div class="ammoShop" transition:fade={{ duration: 200 }}>
    <div class="ammoShop__menu">
        <div class="logo">
            <img src={AmmunationLogo} alt="">
        </div>

        <div class="row__block">
            <div class="pages">
                {#if modal && modal.type == "modifications"}
                    <button on:click={() => {
                        openModal(null);
                        selectCategory(CATEGORIES[0].type);
                    }} class="back-btn">
                        <div class="back-btn__icon">
                            <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="1.2962962962962963vh" height="1.2962962962962963vh" viewBox="0 0 14 14"> <defs> <clipPath id="clip-path"> <rect id="Прямоугольник_4874" data-name="Прямоугольник 4874" width="14" height="14" transform="translate(43.58 12.58)" fill="#101010"></rect> </clipPath> </defs> <g id="Группа_масок_22" data-name="Группа масок 22" transform="translate(-43.58 -12.58)" opacity="0.5"> <path id="Контур_12569" data-name="Контур 12569" d="M55.613,21.044h-12" transform="translate(1.966 -1.465)" fill="none" stroke="#101010" stroke-width="2"></path> <path id="Контур_12570" data-name="Контур 12570" d="M48.814,12.58l-5,5,5,5" transform="translate(1.766 2)" fill="none" stroke="#101010" stroke-width="2"></path> </g> </svg>
                        </div>
                        <div class="back-btn__text">
                            Вернуться назад
                        </div>
                    </button>
                {/if}

                {#each currentCategories as item, index}
                    <button on:click={() => selectCategory(item.type)} class="button" class:selected={currentCategory == item.type}>
                        {@html item.icon}
                        { item.label }
                    </button>
                {/each}
            </div>
        </div>

        <div class="money">
            <div class="money-block cash_hud">
                <span class="money-block__value">${formatThousands($charMoney)}</span>
                <span class="money-block__value cent">,00</span>
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 14 12.981" > <g id="wallet-money-cash-svgrepo-com" transform="translate(-1 -1.019)" > <path id="Контур_3" data-name="Контур 3" d="M13.5,5H3A1,1,0,0,1,3,3H5a.472.472,0,0,0,.5-.5A.472.472,0,0,0,5,2H3A2.006,2.006,0,0,0,1,4v8a2.006,2.006,0,0,0,2,2H13.5A1.473,1.473,0,0,0,15,12.5v-6A1.473,1.473,0,0,0,13.5,5ZM14,7.9v3.2a1.479,1.479,0,0,0-.5-.1h-2a1.5,1.5,0,0,1,0-3h2A1.479,1.479,0,0,0,14,7.9Z" fill="#3d82d5" ></path> <path id="Контур_4" data-name="Контур 4" d="M3.5,3.5A.472.472,0,0,0,3,4a.472.472,0,0,0,.5.5H13a.617.617,0,0,0,.4-.2.486.486,0,0,0,.05-.45l-1-2.5a.52.52,0,0,0-.65-.3L5.4,3.5Z" fill="#3d82d5" ></path> <path id="Контур_5" data-name="Контур 5" d="M12.5,9h-1a.5.5,0,0,0,0,1h1a.5.5,0,0,0,0-1Z" fill="#3d82d5" ></path> </g> </svg>
            </div>
            <div class="money-block bank_hud">
                <span class="money-block__value">${formatThousands($charBankMoney)}</span>
                <span class="money-block__value cent">,00</span>

                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 14 12.6" > <path id="Контур_2" data-name="Контур 2" d="M15.417,7.025v7a.7.7,0,0,1-.7.7H2.117a.7.7,0,0,1-.7-.7v-7Zm0-1.4h-14v-2.8a.7.7,0,0,1,.7-.7h12.6a.7.7,0,0,1,.7.7Zm-4.9,5.6v1.4h2.8v-1.4Z" transform="translate(-1.417 -2.125)" fill="#101010" ></path> </svg>
            </div>
        </div>

        <button on:click={() => close()} class="exit">
            <span>Выход</span>
            <div>ESC</div>
        </button>
    </div>

    <div class="ammoShop__itemsWrapper">
        <div class="list-wrapper" 
            role="button"
            tabindex="0" 
            on:mouseenter={() => cameraObjectToggle(false)} 
            on:mouseleave={() => cameraObjectToggle(true)}>
            <div class="background"></div>

            <div class="column__block">
                <div class="list">
                    {#each filteredProducts as item, index}
                        <button class="list__item" 
                            on:click={() => selectProduct(item)}
                            class:selected={selectedProduct && (item.isComponent ? selectedProduct.hash == item.hash : selectedProduct.itemId == item.itemId)}>
                            <div class="list__item-title">{ item.name }</div>
                            <div class="list__item-imgBlock">
                                <div class="picture" style="background-image: url({document.cloud + "inventoryItems/items" + `/${item.itemId}.png`});"></div>
                            </div>
                            <div class="list__item-additionalInfo">
                                <div class="price">
                                    <div class="new-value">${ formatThousands(item.price * item.count) }</div>
                                </div>
                                <div class="weight">
                                    { item.weight }
                                    <div class="kg">KG</div>
                                </div>
                            </div>
                        </button>
                    {/each}
                </div>
            </div>
        </div>

        {#if selectedProduct && selectedProduct.materials > 0}
            <div transition:fade={{ duration: 200 }} class="activeItem">
                <div class="activeItem-title">
                    { selectedProduct.name }
                </div>

                <div class="activeItem-imgBlock"></div>

                <div class="activeItem-panel">
                    {#if selectedProduct.stats}
                        <div class="gun-info">
                            {#each selectedProduct.stats as statData }
                                <div class="gun-info-container">
                                    <div class="gun-info-container__info">
                                        <div class="gun-info-container__text">{ statData.name }</div>
                                        <div class="row__block">
                                            <div class="gun-info-container__text">{ statData.text }</div>
                                        </div>
                                    </div>
                                    <div class="gun-info-container__progress ">
                                        <div class="value" style="width: {statData.value}%;"></div>
                                        <div class="addValue" style="width: 0%;"></div>
                                    </div>
                                </div>
                            {/each}
                        </div>
                    {/if}

                    <div class="gun-actions">
                        <div class="cost">
                            <div class="cost__title">Стоимость:</div>
                            <div class="cost__total">${ formatThousands(selectedProduct.price * selectedProduct.count) }</div>
                        </div>

                        {#if modal && modal.type == "buyAmmo" && currentAmmoItem}
                            <div transition:fade={{ duration: 200 }}>
                                <div class="buyAmmoModal__back"></div>

                                <div class="buyAmmoModal">
                                    <div class="buyAmmoModal__title">
                                        Покупка боеприпасов
                                    </div>

                                    <button on:click={() => openModal(null)} class="close-block">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="1.5853703703703703vh" height="1.5852777777777776vh" viewBox="0 0 17.122 17.121"> <g transform="translate(1.061 1.061)" stroke="#fff"> <path d="M0,0,15,15" fill="none" stroke-linecap="square" stroke-miterlimit="10" stroke-width="2"></path> <path d="M6.929,0l-15,15" transform="translate(8.071)" stroke-linecap="square" stroke-miterlimit="10" stroke-width="2"></path> </g> </svg>
                                    </button>

                                    <div class="buyAmmoModal__description">
                                        <div class="picture" style="background-image: url({document.cloud + "inventoryItems/items" + `/${currentAmmoItem.itemId}.png`})"></div>
                                        <div class="text">
                                            { selectedProduct.description }
                                        </div>
                                    </div>

                                    <div class="buyAmmoModal__parameters">
                                        <div class="amount-to-paid">
                                            <div class="title">Сумма к оплате</div>
                                            <div class="value">{ currentAmmoItem.price * currentAmmoItem.count * modal.value } $</div>
                                        </div>

                                        <div class="amount-packs">
                                            <div class="title">Кол-во пачек</div>
                                            <div class="selectPacksCount">
                                                <button on:click={() => {
                                                    modal.value = Math.max(modal.value - 1, 1);
                                                }} class="arrow">
                                                    <svg xmlns="http://www.w3.org/2000/svg" width="0.7463888888888889vh" height="1.3617592592592593vh" viewBox="0 0 8.061 14.707">
                                                        <path d="M1832.991,413.234l-7,7,7,7" transform="translate(-1825.284 -412.88)" fill="none" stroke-width="1"></path>
                                                    </svg>
                                                </button>

                                                <div class="value">
                                                    { modal.value }
                                                </div>

                                                <button
                                                    on:click={() => {
                                                        modal.value = Math.min(modal.value + 1, 12);
                                                    }} class="arrow reverse">
                                                    <svg xmlns="http://www.w3.org/2000/svg" width="0.7463888888888889vh" height="1.3617592592592593vh" viewBox="0 0 8.061 14.707">
                                                        <path d="M1832.991,413.234l-7,7,7,7" transform="translate(-1825.284 -412.88)" fill="none" stroke-width="1"></path>
                                                    </svg>
                                                </button>
                                            </div>
                                        </div>

                                        <div class="amount-ammo">
                                            <div class="title">Кол-во патрон</div>
                                            <div class="value">{ currentAmmoItem.count * modal.value }</div>
                                        </div>
                                    </div>

                                    <div class="buyAmmoModal__controlButtons">
                                        <button on:click={() => buy(currentAmmoItem, "Wallet", modal.value)} class="button">
                                            <div class="text">Наличными</div>
                                        </button>
                                        <button on:click={() => buy(currentAmmoItem, "Card", modal.value)} class="button">
                                            <div class="text">Картой</div>
                                        </button>
                                    </div>
                                </div>
                            </div>
                        {/if}

                        <div class="actions">
                            <div class="actions__left">
                                {#if currentAmmoItem}
                                    <button on:click={() => openModal("buyAmmo", {
                                        value: 1
                                    })} class="action">
                                        <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" viewBox="0 0 14 14"> <g id="Группа_масок_26" data-name="Группа масок 26" transform="translate(-67 -19.5)"> <g id="Layer_x0020_1" transform="translate(66.974 19.473)"> <path id="Контур_12550" data-name="Контур 12550" d="M2.148,13.072a.329.329,0,0,1-.329-.321l-.041-1.934V6.19a7.141,7.141,0,0,1,.4-.938c.016-.049-.016-1.49.008-1.6L3,.28a.33.33,0,0,1,.642,0c.082.362.749,3.359.749,3.449V5.235a7.4,7.4,0,0,1,.4.955v4.626l-.033,1.934a.329.329,0,0,1-.329.321Zm9.755.955H9.623a.329.329,0,0,1,0-.659H11.9A.329.329,0,0,1,11.9,14.027Zm-2.28-.955a.321.321,0,0,1-.321-.321l-.049-1.934V6.19a6.187,6.187,0,0,1,.412-.938c.008-.058-.025-1.49.008-1.6L10.479.28a.325.325,0,0,1,.634,0c.082.362.757,3.359.757,3.449V5.235a7.4,7.4,0,0,1,.4.955v4.626l-.041,1.934a.323.323,0,0,1-.329.321Zm-1.457.955H5.886a.329.329,0,0,1,0-.659h2.28A.329.329,0,0,1,8.166,14.027Zm-2.28-.955a.334.334,0,0,1-.329-.321l-.041-1.934V6.19a7.141,7.141,0,0,1,.4-.938c.016-.049-.016-1.49.008-1.6L6.733.28a.33.33,0,0,1,.642,0c.082.362.749,3.359.749,3.449V5.235a7.393,7.393,0,0,1,.412.955v4.626L8.5,12.751a.329.329,0,0,1-.329.321Zm-1.457.955H2.148a.329.329,0,0,1,0-.659h2.28A.329.329,0,0,1,4.429,14.027Z" fill-rule="evenodd"></path> </g> </g> </svg>
                                        <span>Боеприпасы</span>
                                    </button>

                                    {#if !selectedProduct.noModifications}
                                        <button on:click={() => openModal("modifications", {
                                            selected: selectedProduct
                                        })} class="action">
                                            <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" viewBox="0 0 16 16"> <g id="Модификации" clip-path="url(#clip-path)"> <g id="settings_1_" data-name="settings (1)"> <g id="Сгруппировать_4315" data-name="Сгруппировать 4315"> <g id="Сгруппировать_4314" data-name="Сгруппировать 4314"> <path id="Контур_12583" data-name="Контур 12583" d="M1.76,6.64a6.789,6.789,0,0,1,.88-2.08l-.8-1.68L2.96,1.76l1.68.8a6.171,6.171,0,0,1,2-.8L7.2,0H8.8l.64,1.76a6.365,6.365,0,0,1,2,.88l1.68-.8,1.12,1.04-.8,1.68a6.172,6.172,0,0,1,.8,2L16,7.2V8.8l-1.76.64a7.469,7.469,0,0,1-.8,2l.8,1.68-1.12,1.12-1.68-.8a6.365,6.365,0,0,1-2,.88L8.8,16H7.2l-.64-1.76c-.24-.08-.56-.16-.8-.24l1.28-1.28A4.808,4.808,0,1,0,8,3.2,4.731,4.731,0,0,0,3.28,8.64L1.92,10a1.883,1.883,0,0,1-.16-.64L0,8.8V7.2Z"/> </g> </g> <g id="Сгруппировать_4317" data-name="Сгруппировать 4317" transform="translate(0.029 4.68)"> <g id="Сгруппировать_4316" data-name="Сгруппировать 4316"> <path id="Контур_12584" data-name="Контур 12584" d="M5.118,13.92,9.838,9.2A3.2,3.2,0,0,1,13.6,4.8l-1.44,1.44A1.584,1.584,0,0,0,14.4,8.48l1.44-1.36a3.162,3.162,0,0,1-4.24,3.76L6.878,15.6a1.16,1.16,0,0,1-1.68,0A1.233,1.233,0,0,1,5.118,13.92Z" transform="translate(-4.827 -4.68)"/> </g> </g> </g> </g> </svg>
                                            <span>Модификации</span>
                                        </button>
                                    {/if}
                                {/if}
                            </div>
                            <div class="actions__right">
                                <button on:click={() => buy(selectedProduct, "Wallet")} class="action">
                                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 14 12.981"> <g transform="translate(-1 -1.019)"> <path d="M13.5,5H3A1,1,0,0,1,3,3H5a.472.472,0,0,0,.5-.5A.472.472,0,0,0,5,2H3A2.006,2.006,0,0,0,1,4v8a2.006,2.006,0,0,0,2,2H13.5A1.473,1.473,0,0,0,15,12.5v-6A1.473,1.473,0,0,0,13.5,5ZM14,7.9v3.2a1.479,1.479,0,0,0-.5-.1h-2a1.5,1.5,0,0,1,0-3h2A1.479,1.479,0,0,0,14,7.9Z" fill="#429b6e"></path> <path d="M3.5,3.5A.472.472,0,0,0,3,4a.472.472,0,0,0,.5.5H13a.617.617,0,0,0,.4-.2.486.486,0,0,0,.05-.45l-1-2.5a.52.52,0,0,0-.65-.3L5.4,3.5Z" fill="#429b6e"></path> <path d="M12.5,9h-1a.5.5,0,0,0,0,1h1a.5.5,0,0,0,0-1Z" fill="#429b6e"></path> </g> </svg>
                                    <span>Оплата наличными</span>
                                </button>
                                <button on:click={() => buy(selectedProduct, "Card")} class="action">
                                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 14 12.6"> <path d="M15.417,7.025v7a.7.7,0,0,1-.7.7H2.117a.7.7,0,0,1-.7-.7v-7Zm0-1.4h-14v-2.8a.7.7,0,0,1,.7-.7h12.6a.7.7,0,0,1,.7.7Zm-4.9,5.6v1.4h2.8v-1.4Z" transform="translate(-1.417 -2.125)" fill="#101010"></path> </svg>
                                    <span>Оплата по карте</span>
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        {/if}
    </div>
</div>