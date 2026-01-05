<script>
//    import { translateText } from 'lang'
    import Header from '../header.svelte'
    import HomeButton from '../homebutton.svelte'
    import { TimeFormat } from '@api/moment'
    import { serverDateTime } from '@store/server'
    import { format } from '@api/formatter'
    import { hasJsonStructure } from "@api/functions";
    import { ItemId, itemsInfo } from '../../../../../../json/itemsInfo.js'
    import { getPng } from './category/getPng.js'
    import { getPng1 } from './getPng1.js'
    import { charUUID, charWanted, charMoney, charBankMoney } from '@store/chars'
    // import { transition } from 'svelte/transition';
    import './main.css';
    import { otherStatsData } from '@store/account'
    import { charData } from '@store/chars';
    import { validate } from "@api/validation";
    export let visible = false;
    let itemstovar;

    let itemliststock;

    let carsList;
    
    let selectCharData = $charData;   

    let useVisible = -1;

    $: {
        if (useVisible != visible) {
            if (visible && $otherStatsData.Name/* && $otherStatsData.UUID !== selectCharData.UUID*/) {
                selectCharData = $otherStatsData;
            } else if (visible && !$otherStatsData.Name && selectCharData !== $charData) {
                selectCharData = $charData;
            } else if (!visible && $otherStatsData.Name) {
                selectCharData = $charData;
                window.accountStore.otherStatsData ('{}');
            }
            useVisible = visible;
        }
    }
    executeClient ("client.phone.cars.load");
    executeClient ("client.gta5devmenucars");
    addListernEvent("phoneCarsLoad", true);

    window.gta5devmenucars = function (vehiclesJson) {
        if (hasJsonStructure(vehiclesJson))
            carsList = JSON.parse(vehiclesJson);
    };

    let tovarselect;

    window.gta5devmenustockitemsmarket = function (itemstock) {
        itemliststock = itemstock;
    };

    window.gta5devmenutovar = function (items) {
        itemstovar = items;
    };


    let userData = {
        targetMoney: 0,
        changeMoney: 0,
        timerIdMoney: 0,
        Money: 0,
        targetBank: 0,
        changeBank: 0,
        timerIdBank: 0,
        Bank: 0,
    };

    import { onMount } from 'svelte';
    onMount(async () => {
        //bar.animate(1.0);

        charMoney.subscribe(value => {
            if (userData.Money !== value) {
                CounterUpdate ("Money", value);
            }
        });
        charBankMoney.subscribe(value => {
            if (userData.Bank !== value) {
                CounterUpdate ("Bank", value);
            }
        });
    });

    const CounterUpdate = (args, value) => {
        if (userData["timerId" + args])
            clearTimeout (userData["timerId" + args]);
        userData["change" + args] = userData[args] > value ? (0 - (userData[args] - value)) : (value - userData[args]);
        userData[args] = value;
        userData["timerId" + args] = setTimeout (() => {
            userData["timerId" + args] = 0;
            userData["change" + args] = 0;
            if (!userData["target" + args]) {
                userData["target" + args] = new CountUp("target" + args, value);
                //userData["target" + args].start();
                //userData["target" + args].update(value);
            }
            else
                userData["target" + args].update(value);
        }, !userData["target" + args] ? 0 : 5000)
    }

    import Loader from './../loader.svelte'
    let isLoad = false;
    const updateLoad = () => isLoad = true;

    import { executeClient, executeClientToGroup } from "@api/rage";
    executeClientToGroup ("auction.load");
    executeClient ('clien.gta5devmarketload');

    import { addListernEvent } from '@api/functions';
    addListernEvent ("auction.load", updateLoad)
    import { fade } from 'svelte/transition'

    import Main from './main/index.svelte'
    //
    import Create from './create/index.svelte'
    import CreateList from './create/list.svelte'
    import CreateItem from './create/item.svelte'
    //
    import List from './list/index.svelte'
    import Stock from './stock/index.svelte'
    import ListItem from './list/item.svelte'
    import Cloth from './category/Cloths.svelte'
    import Guns from './category/Guns.svelte'
    import MyAds from './category/MyAds.svelte'
    import HistoryBuyer from './category/HistoryBuyer.svelte'
    import LikedAds from './category/LikedAds.svelte'
    import Business from './category/Business.svelte'
    import Realty from './category/Realty.svelte'
    import Transport from './category/Transport.svelte'

    let selectedView = "Main";
    let selectedHouse = false;
    let selectedBiz = false;
    let selectedCars = false;
    let selectedItems = false;
    let selectedCarsView = false;
    let selectedItemsView = false;
    let carsinfo = false;

    const onSelectedView = (view, _isLoad = true) => {
        selectedView = view;
        isLoad = _isLoad;
        tovarselect = false;
        selectedHouse = false;
        selectedBiz = false;
        selectedCars = false;
        selectedItems = false;
        selectedCarsView = false;
        selectedItemsView = false;
        selecttypecat = false;
        catlist = false;
        selectgender = true;
        genderlist = false;
        valtime = 0;
    }

    const onSelectedHouse = () => {
        selectedHouse = true;
    }
    const onSelectedBiz = () => {
        selectedBiz = true;
    }
    const onSelectedCars = (index) => {
        selectedCars = [carsList.at(index)];
        selectedCarsView = true;
        carsinfo= selectedCars[index];
    }

    const onSelectedItem = (index) => {
        selectedItems = [itemliststock.at(index)];
        selectedItemsView = true;
    }

    const selectitem = (id) => {
        tovarselect = itemstovar.filter(item => item.ID === id);
        if (tovarselect.length > 0) {
        const selectedItem = tovarselect[0]; // Выбираем первый найденный элемент

        // Вызов клиентского ивента с передачей item.id
        executeClient('client.marketplace.add.view', selectedItem.ID);
    }
    }

    addListernEvent ("auction.view", onSelectedView)

    const views = {
        Main,
        //
        Create,
        CreateList,
        CreateItem,
        //
        List,
        Stock,
        ListItem,
        Cloth,
        Guns,
        MyAds,
        HistoryBuyer,
        LikedAds,
        Business,
        Transport,
        Realty
    }

    import { onDestroy } from 'svelte'

    onDestroy(() => {
        executeClientToGroup ("auction.close");
    });

    let payblock = false;
    const pay = () => {
        payblock = true;
    }

    const pay1 = () => {
        payblock = false;
    }

    let payblockHouse = false;
    const Housepay = () => {
        payblockHouse = true;
    }

    const Housepay1 = () => {
        payblockHouse = false;
    }

    let payblockBiz = false;
    const Bizpay = () => {
        payblockBiz = true;
    }

    const Bizpay1 = () => {
        payblockBiz = false;
    }

    let payblockCars = false;
    const Carspay = () => {
        payblockCars = true;
    }

    const Carspay1 = () => {
        payblockCars = false;
    }

    let payblockItems = false;
    const Itemspay = () => {
        payblockItems = true;
    }

    const Itemspay1 = () => {
        payblockItems = false;
    }

    let texthouse;
    let textbiz;
    let textcars;
    let textitems;
    let pricehouse;
    let pricebiz;
    let pricecars;
    let priceitems;
    let valtime = 0;
    let selecttypecat;
    let catlist;
    let selectgender;
    let genderlist;
    let pricefilter = true;

    const onSelectTypeCat = (type) => {
        selecttypecat = type;
        catlist = false;
    }

    const onSelectGender = (type) => {
        selectgender = type;
        genderlist = false;
    }
    
    const opencatlisttype = () => {
        catlist = true;
    }

    const opengenerlist = () => {
        genderlist = true;
    }

    function togglePriceFilter() {
        pricefilter = !pricefilter; // toggle the price filter state
    }

    const onSendHouse = (type) => {

        // let check;

        // check = validate("textAd", texthouse);
        // if(!check.valid) {
        //     window.notificationAdd(4, 9, check.texthouse, 3000);
        //     return;
        // }

        // const priceValHouse = Number (String(pricehouse).replace(/[^0-9,\s]/g,""));

        // if(!priceValHouse || typeof priceValHouse !== "number") {
        //     window.notificationAdd(4, 9, ('Неверная цена'), 3000);
        //     return;
        // }
        window.notificationAdd(4, 9, ('В данный момент выставлять дом на маркетплейс недоступно.'), 5000);
    //    executeClient ("auction.add", selectCharData.houseId, priceValHouse, texthouse, valtime, type)
    }

    const onSendBiz = (type) => {

        // let check;

        // check = validate("textAd", textbiz);
        // if(!check.valid) {
        //     window.notificationAdd(4, 9, check.textbiz, 3000);
        //     return;
        // }

        // const priceValBiz = Number (String(pricebiz).replace(/[^0-9,\s]/g,""));

        // if(!priceValBiz || typeof priceValBiz !== "number") {
        //     window.notificationAdd(4, 9, ('Неверная цена'), 3000);
        //     return;
        // }
        window.notificationAdd(4, 9, ('В данный момент выставлять бизнес на маркетплейс недоступно.'), 5000);
       // executeClient ("auction.add", selectCharData.BizId, priceValBiz, textbiz, valtime, type)
    }

    const onSendCars = (type,item) => {

        // let check;

        // check = validate("textAd", textcars);
        // if(!check.valid) {
        //     window.notificationAdd(4, 9, check.textcars, 3000);
        //     return;
        // }


        // if(!priceValCars || typeof priceValCars !== "n   umber") {
        //     window.notificationAdd(4, 9, ('Неверная цена'), 3000);
        //     return;
        // }
      //  window.notificationAdd(4, 9, ('В данный момент выставлять на авто маркетплейс недоступно.'), 5000);
       // executeClient ("client.marketplace.sell.car", carsinfo[2], priceValCars, textcars, valtime, type)

       const priceValCars = Number (String(pricecars).replace(/[^0-9,\s]/g,""));

        if (priceValCars < 1000 || priceValCars > 2000000000) {
            window.notificationAdd(4, 9, 'Неверная цена, минимальная цена 1000$', 3000);
            return;
        }
       executeClient("client.marketplace.sell.car", item[1], item[2], priceValCars, textcars, valtime, type)

       //executeClient("client.carmarket.back", 1, item[2]);
       executeClient('client.ipad.close');
    }

    const onSendItems = (type, itemindex) => {

        // let check;

        // check = validate("textAd", textitems);
        // if(!check.valid) {
        //     window.notificationAdd(4, 9, check.textcars, 3000);
        //     return;
        // }

        const priceValItems = Number (String(priceitems).replace(/[^0-9,\s]/g,""));

        // if(!priceValItems || typeof priceValItems !== "number") {
        //     window.notificationAdd(4, 9, ('Неверная цена'), 3000);
        //     return;
        // }
    //    window.notificationAdd(4, 9, ('client.marketplace.sell.car'), 3000);
    if (!priceValItems || priceValItems < 1 || priceValItems > 2000000000) {
        window.notificationAdd(4, 9, ('Цена должна быть не ниже 1 и не выше 2.000.000.000'), 3000);
    return;
    }

        executeClient('client.ipad.close');
        let totalprice = valtime * 500;
        executeClient("client.marketplace.sell.item", itemindex, 1, priceValItems, textitems, valtime, type, totalprice);
    }

    function handleClick(item) {
    executeClient('client.marketplace.buy.id', item.ID);
    executeClient('client.ipad.close');
  }

  function CallNomer(sim) {
    executeClient('client.ipad.close');
    setTimeout(() => {
        executeClient('client.phone.call', sim);
        executeClient('client.phone.open');
        }, 1000);
  }

  function handleClick2() {
    executeClient('client.marketplace.myads');
    selectedView = 'MyAds';
  }

</script>

<div class="bgapp1 market">
    <div class="headbar">
        <div class="leftbar">
            <p>{TimeFormat ($serverDateTime, "H:mm,   dddd,   DD MMMM")}</p>
        </div>
        <div class="rightbar">
            <svg width="17" height="10" viewBox="0 0 17 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M13.5761 0.617317C13.5 0.801088 13.5 1.03406 13.5 1.5V8.5C13.5 8.96594 13.5 9.19891 13.5761 9.38268C13.6776 9.62771 13.8723 9.82239 14.1173 9.92388C14.3011 10 14.5341 10 15 10C15.4659 10 15.6989 10 15.8827 9.92388C16.1277 9.82239 16.3224 9.62771 16.4239 9.38268C16.5 9.19891 16.5 8.96594 16.5 8.5V1.5C16.5 1.03406 16.5 0.801088 16.4239 0.617317C16.3224 0.372288 16.1277 0.177614 15.8827 0.0761205C15.6989 0 15.4659 0 15 0C14.5341 0 14.3011 0 14.1173 0.0761205C13.8723 0.177614 13.6776 0.372288 13.5761 0.617317Z" fill="#292929"/>
                <path d="M9 3.5C9 3.03406 9 2.80109 9.07612 2.61732C9.17761 2.37229 9.37229 2.17761 9.61732 2.07612C9.80109 2 10.0341 2 10.5 2C10.9659 2 11.1989 2 11.3827 2.07612C11.6277 2.17761 11.8224 2.37229 11.9239 2.61732C12 2.80109 12 3.03406 12 3.5V8.5C12 8.96594 12 9.19891 11.9239 9.38268C11.8224 9.62771 11.6277 9.82239 11.3827 9.92388C11.1989 10 10.9659 10 10.5 10C10.0341 10 9.80109 10 9.61732 9.92388C9.37229 9.82239 9.17761 9.62771 9.07612 9.38268C9 9.19891 9 8.96594 9 8.5V3.5Z" fill="#292929"/>
                <path d="M4.57612 4.61732C4.5 4.80109 4.5 5.03406 4.5 5.5V8.5C4.5 8.96594 4.5 9.19891 4.57612 9.38268C4.67761 9.62771 4.87229 9.82239 5.11732 9.92388C5.30109 10 5.53406 10 6 10C6.46594 10 6.69891 10 6.88268 9.92388C7.12771 9.82239 7.32239 9.62771 7.42388 9.38268C7.5 9.19891 7.5 8.96594 7.5 8.5V5.5C7.5 5.03406 7.5 4.80109 7.42388 4.61732C7.32239 4.37229 7.12771 4.17761 6.88268 4.07612C6.69891 4 6.46594 4 6 4C5.53406 4 5.30109 4 5.11732 4.07612C4.87229 4.17761 4.67761 4.37229 4.57612 4.61732Z" fill="#292929"/>
                <path d="M0.0761205 6.11732C0 6.30109 0 6.53406 0 7V8.5C0 8.96594 0 9.19891 0.0761205 9.38268C0.177614 9.62771 0.372288 9.82239 0.617317 9.92388C0.801088 10 1.03406 10 1.5 10C1.96594 10 2.19891 10 2.38268 9.92388C2.62771 9.82239 2.82239 9.62771 2.92388 9.38268C3 9.19891 3 8.96594 3 8.5V7C3 6.53406 3 6.30109 2.92388 6.11732C2.82239 5.87229 2.62771 5.67761 2.38268 5.57612C2.19891 5.5 1.96594 5.5 1.5 5.5C1.03406 5.5 0.801088 5.5 0.617317 5.57612C0.372288 5.67761 0.177614 5.87229 0.0761205 6.11732Z" fill="#292929"/>
            </svg>                        
            <svg width="15" height="10" viewBox="0 0 15 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M13.0047 4.246C13.1182 4.3525 13.2932 4.353 13.4037 4.243L14.4677 3.179C14.5822 3.064 14.5827 2.8745 14.4647 2.763C12.6557 1.0505 10.2142 0 7.52669 0C4.83919 0 2.39769 1.0505 0.58869 2.763C0.47069 2.8745 0.47119 3.064 0.58569 3.179L1.64969 4.243C1.76019 4.353 1.93519 4.3525 2.04869 4.246C3.48319 2.9015 5.41019 2.077 7.52669 2.077C9.64319 2.077 11.5702 2.9015 13.0047 4.246Z" fill="#292929"/>
                <path d="M10.5578 6.69645C10.6733 6.79945 10.8458 6.80045 10.9553 6.69095L12.0178 5.62845C12.1333 5.51295 12.1338 5.32045 12.0138 5.20995C10.8328 4.12445 9.25731 3.46145 7.52681 3.46145C5.79631 3.46145 4.22081 4.12445 3.03981 5.20995C2.91981 5.32045 2.92031 5.51295 3.03581 5.62845L4.09831 6.69095C4.20781 6.80045 4.38031 6.79945 4.49581 6.69645C5.30181 5.97695 6.36381 5.53845 7.52681 5.53845C8.68981 5.53845 9.75181 5.97695 10.5578 6.69645Z" fill="#292929"/>
                <path d="M9.56166 7.6611C9.68716 7.7661 9.68616 7.9616 9.57016 8.0776L7.73216 9.9156C7.61966 10.0281 7.43666 10.0281 7.32416 9.9156L5.48616 8.0776C5.37016 7.9616 5.36866 7.7661 5.49466 7.6611C6.04516 7.2006 6.75416 6.9231 7.52816 6.9231C8.30216 6.9231 9.01066 7.2006 9.56166 7.6611Z" fill="#292929"/>
            </svg>
            <p>100%</p>
            <svg width="28" height="12" viewBox="0 0 28 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                <g opacity="0.4">
                <mask id="path-1-inside-1_1_52" fill="#292929">
                <path fill-rule="evenodd" clip-rule="evenodd" d="M5.75335 1H19.3533C20.2799 1 20.9147 1.00078 21.4065 1.04096C21.8866 1.08018 22.1417 1.15192 22.3248 1.24524C22.7482 1.46095 23.0924 1.80516 23.3081 2.22852C23.4014 2.41166 23.4732 2.66673 23.5124 3.14684C23.5526 3.63862 23.5533 4.27341 23.5533 5.2V6.8C23.5533 7.72659 23.5526 8.36138 23.5124 8.85316C23.4732 9.33327 23.4014 9.58834 23.3081 9.77148C23.0924 10.1948 22.7482 10.539 22.3248 10.7548C22.1417 10.8481 21.8866 10.9198 21.4065 10.959C20.9147 10.9992 20.2799 11 19.3533 11H5.75335C4.82676 11 4.19196 10.9992 3.70018 10.959C3.22008 10.9198 2.965 10.8481 2.78187 10.7548C2.3585 10.539 2.0143 10.1948 1.79858 9.77148C1.70527 9.58834 1.63353 9.33327 1.5943 8.85316C1.55412 8.36138 1.55334 7.72659 1.55334 6.8V5.2C1.55334 4.27341 1.55412 3.63862 1.5943 3.14684C1.63353 2.66673 1.70527 2.41166 1.79858 2.22852C2.0143 1.80516 2.3585 1.46095 2.78187 1.24524C2.965 1.15192 3.22008 1.08018 3.70018 1.04096C4.19196 1.00078 4.82676 1 5.75335 1ZM0.553345 5.2C0.553345 3.37983 0.553345 2.46974 0.907574 1.77453C1.21916 1.163 1.71635 0.665817 2.32788 0.354229C3.02309 0 3.93317 0 5.75335 0H19.3533C21.1735 0 22.0836 0 22.7788 0.354229C23.3903 0.665817 23.8875 1.163 24.1991 1.77453C24.5533 2.46974 24.5533 3.37983 24.5533 5.2V6.8C24.5533 8.62017 24.5533 9.53026 24.1991 10.2255C23.8875 10.837 23.3903 11.3342 22.7788 11.6458C22.0836 12 21.1735 12 19.3533 12H5.75335C3.93317 12 3.02309 12 2.32788 11.6458C1.71635 11.3342 1.21916 10.837 0.907574 10.2255C0.553345 9.53026 0.553345 8.62017 0.553345 6.8V5.2ZM27.0533 6C27.0533 5.06808 26.416 4.28503 25.5533 4.06301V7.93699C26.416 7.71497 27.0533 6.93192 27.0533 6Z"/>
                </mask>
                <path d="M21.4065 1.04096L21.3251 2.03764L21.3251 2.03764L21.4065 1.04096ZM22.3248 1.24524L21.8708 2.13624L21.8708 2.13624L22.3248 1.24524ZM23.3081 2.22852L24.1991 1.77453L24.1991 1.77453L23.3081 2.22852ZM23.5124 3.14684L22.5157 3.22827L22.5157 3.22827L23.5124 3.14684ZM23.5124 8.85316L22.5157 8.77173L22.5157 8.77173L23.5124 8.85316ZM23.3081 9.77148L24.1991 10.2255L24.1991 10.2255L23.3081 9.77148ZM22.3248 10.7548L21.8708 9.86376L21.8708 9.86376L22.3248 10.7548ZM21.4065 10.959L21.4879 11.9557L21.4879 11.9557L21.4065 10.959ZM3.70018 10.959L3.61875 11.9557L3.61875 11.9557L3.70018 10.959ZM2.78187 10.7548L3.23586 9.86376L3.23586 9.86376L2.78187 10.7548ZM1.79858 9.77148L0.907573 10.2255L0.907574 10.2255L1.79858 9.77148ZM1.5943 8.85316L2.59098 8.77173L2.59098 8.77173L1.5943 8.85316ZM1.5943 3.14684L2.59098 3.22827L2.59098 3.22827L1.5943 3.14684ZM1.79858 2.22852L2.68959 2.68251L2.68959 2.68251L1.79858 2.22852ZM2.78187 1.24524L3.23586 2.13624L3.23586 2.13624L2.78187 1.24524ZM3.70018 1.04096L3.78161 2.03764L3.78162 2.03764L3.70018 1.04096ZM0.907574 1.77453L1.79858 2.22852L0.907574 1.77453ZM2.32788 0.354229L2.78187 1.24524L2.32788 0.354229ZM22.7788 0.354229L23.2328 -0.536778L23.2328 -0.536778L22.7788 0.354229ZM24.1991 1.77453L23.3081 2.22852L23.3081 2.22852L24.1991 1.77453ZM24.1991 10.2255L23.3081 9.77148L23.3081 9.77148L24.1991 10.2255ZM22.7788 11.6458L22.3248 10.7548L22.3248 10.7548L22.7788 11.6458ZM2.32788 11.6458L2.78187 10.7548L2.78187 10.7548L2.32788 11.6458ZM0.907574 10.2255L0.016567 10.6795L0.0165671 10.6795L0.907574 10.2255ZM25.5533 4.06301L25.8026 3.09457L24.5533 2.77303V4.06301H25.5533ZM25.5533 7.93699H24.5533V9.22697L25.8026 8.90543L25.5533 7.93699ZM19.3533 0H5.75335V2H19.3533V0ZM21.4879 0.0442787C20.9459 -7.92929e-06 20.263 0 19.3533 0V2C20.2968 2 20.8836 2.00156 21.3251 2.03764L21.4879 0.0442787ZM22.7788 0.35423C22.431 0.176994 22.0295 0.0885226 21.4879 0.0442786L21.3251 2.03764C21.7438 2.07184 21.8524 2.12685 21.8708 2.13624L22.7788 0.35423ZM24.1991 1.77453C23.8875 1.163 23.3903 0.665817 22.7788 0.354229L21.8708 2.13624C22.106 2.25608 22.2973 2.44731 22.4171 2.68251L24.1991 1.77453ZM24.5091 3.06541C24.4648 2.52388 24.3763 2.12237 24.1991 1.77453L22.4171 2.68251C22.4265 2.70095 22.4815 2.80959 22.5157 3.22827L24.5091 3.06541ZM24.5533 5.2C24.5533 4.29033 24.5534 3.60745 24.5091 3.06541L22.5157 3.22827C22.5518 3.66978 22.5533 4.2565 22.5533 5.2H24.5533ZM24.5533 6.8V5.2H22.5533V6.8H24.5533ZM24.5091 8.93459C24.5534 8.39255 24.5533 7.70967 24.5533 6.8H22.5533C22.5533 7.7435 22.5518 8.33022 22.5157 8.77173L24.5091 8.93459ZM24.1991 10.2255C24.3763 9.87763 24.4648 9.47612 24.5091 8.93459L22.5157 8.77173C22.4815 9.19041 22.4265 9.29905 22.4171 9.31749L24.1991 10.2255ZM22.7788 11.6458C23.3903 11.3342 23.8875 10.837 24.1991 10.2255L22.4171 9.31749C22.2973 9.55269 22.106 9.74392 21.8708 9.86376L22.7788 11.6458ZM21.4879 11.9557C22.0295 11.9115 22.431 11.823 22.7788 11.6458L21.8708 9.86376C21.8524 9.87315 21.7438 9.92816 21.3251 9.96236L21.4879 11.9557ZM19.3533 12C20.263 12 20.9459 12 21.4879 11.9557L21.3251 9.96236C20.8836 9.99844 20.2968 10 19.3533 10V12ZM5.75335 12H19.3533V10H5.75335V12ZM3.61875 11.9557C4.16079 12 4.84367 12 5.75335 12V10C4.80985 10 4.22313 9.99844 3.78162 9.96236L3.61875 11.9557ZM2.32787 11.6458C2.67572 11.823 3.07723 11.9115 3.61875 11.9557L3.78162 9.96236C3.36293 9.92816 3.25429 9.87315 3.23586 9.86376L2.32787 11.6458ZM0.907574 10.2255C1.21916 10.837 1.71635 11.3342 2.32787 11.6458L3.23586 9.86376C3.00065 9.74392 2.80943 9.55269 2.68959 9.31749L0.907574 10.2255ZM0.597623 8.93459C0.641867 9.47612 0.730339 9.87763 0.907573 10.2255L2.68959 9.31749C2.68019 9.29905 2.62519 9.19041 2.59098 8.77173L0.597623 8.93459ZM0.553345 6.8C0.553345 7.70967 0.553337 8.39255 0.597623 8.93459L2.59098 8.77173C2.55491 8.33022 2.55334 7.7435 2.55334 6.8H0.553345ZM0.553345 5.2V6.8H2.55334V5.2H0.553345ZM0.597623 3.06541C0.553337 3.60745 0.553345 4.29033 0.553345 5.2H2.55334C2.55334 4.2565 2.55491 3.66978 2.59098 3.22827L0.597623 3.06541ZM0.907574 1.77453C0.730339 2.12237 0.641867 2.52388 0.597623 3.06541L2.59098 3.22827C2.62519 2.80959 2.68019 2.70095 2.68959 2.68251L0.907574 1.77453ZM2.32788 0.354229C1.71635 0.665817 1.21916 1.163 0.907574 1.77453L2.68959 2.68251C2.80943 2.44731 3.00065 2.25608 3.23586 2.13624L2.32788 0.354229ZM3.61875 0.0442786C3.07723 0.0885227 2.67572 0.176994 2.32788 0.354229L3.23586 2.13624C3.25429 2.12685 3.36293 2.07184 3.78161 2.03764L3.61875 0.0442786ZM5.75335 0C4.84367 0 4.16079 -7.92941e-06 3.61875 0.0442787L3.78162 2.03764C4.22313 2.00156 4.80985 2 5.75335 2V0ZM0.016567 1.32054C-0.244348 1.83261 -0.349724 2.38019 -0.399056 2.98397C-0.447433 3.57609 -0.446655 4.30642 -0.446655 5.2H1.55334C1.55334 4.27341 1.55412 3.63862 1.5943 3.14684C1.63353 2.66673 1.70527 2.41166 1.79858 2.22852L0.016567 1.32054ZM1.87388 -0.536778C1.0742 -0.129316 0.424029 0.520851 0.016567 1.32054L1.79858 2.22852C2.0143 1.80516 2.3585 1.46095 2.78187 1.24524L1.87388 -0.536778ZM5.75335 -1C4.85976 -1 4.12943 -1.00078 3.53732 -0.9524C2.93353 -0.903069 2.38596 -0.797693 1.87388 -0.536778L2.78187 1.24524C2.965 1.15192 3.22008 1.08018 3.70018 1.04096C4.19196 1.00078 4.82676 1 5.75335 1V-1ZM19.3533 -1H5.75335V1H19.3533V-1ZM23.2328 -0.536778C22.7207 -0.797693 22.1732 -0.903069 21.5694 -0.9524C20.9773 -1.00078 20.2469 -1 19.3533 -1V1C20.2799 1 20.9147 1.00078 21.4065 1.04096C21.8866 1.08018 22.1417 1.15192 22.3248 1.24524L23.2328 -0.536778ZM25.0901 1.32054C24.6827 0.520852 24.0325 -0.129316 23.2328 -0.536778L22.3248 1.24524C22.7482 1.46095 23.0924 1.80516 23.3081 2.22852L25.0901 1.32054ZM25.5533 5.2C25.5533 4.30642 25.5541 3.57609 25.5057 2.98397C25.4564 2.38019 25.351 1.83261 25.0901 1.32054L23.3081 2.22852C23.4014 2.41166 23.4732 2.66673 23.5124 3.14684C23.5526 3.63862 23.5533 4.27341 23.5533 5.2H25.5533ZM25.5533 6.8V5.2H23.5533V6.8H25.5533ZM25.0901 10.6795C25.351 10.1674 25.4564 9.61981 25.5057 9.01603C25.5541 8.42391 25.5533 7.69358 25.5533 6.8H23.5533C23.5533 7.72659 23.5526 8.36138 23.5124 8.85316C23.4732 9.33327 23.4014 9.58834 23.3081 9.77148L25.0901 10.6795ZM23.2328 12.5368C24.0325 12.1293 24.6827 11.4791 25.0901 10.6795L23.3081 9.77148C23.0924 10.1948 22.7482 10.539 22.3248 10.7548L23.2328 12.5368ZM19.3533 13C20.2469 13 20.9773 13.0008 21.5694 12.9524C22.1732 12.9031 22.7207 12.7977 23.2328 12.5368L22.3248 10.7548C22.1417 10.8481 21.8866 10.9198 21.4065 10.959C20.9147 10.9992 20.2799 11 19.3533 11V13ZM5.75335 13H19.3533V11H5.75335V13ZM1.87388 12.5368C2.38596 12.7977 2.93353 12.9031 3.53732 12.9524C4.12943 13.0008 4.85976 13 5.75335 13V11C4.82676 11 4.19196 10.9992 3.70018 10.959C3.22008 10.9198 2.965 10.8481 2.78187 10.7548L1.87388 12.5368ZM0.0165671 10.6795C0.424029 11.4791 1.0742 12.1293 1.87389 12.5368L2.78187 10.7548C2.3585 10.539 2.0143 10.1948 1.79858 9.77148L0.0165671 10.6795ZM-0.446655 6.8C-0.446655 7.69358 -0.447433 8.42391 -0.399056 9.01603C-0.349724 9.61981 -0.244348 10.1674 0.016567 10.6795L1.79858 9.77148C1.70527 9.58834 1.63353 9.33327 1.5943 8.85316C1.55412 8.36138 1.55334 7.72659 1.55334 6.8H-0.446655ZM-0.446655 5.2V6.8H1.55334V5.2H-0.446655ZM25.3041 5.03145C25.7356 5.14251 26.0533 5.53541 26.0533 6H28.0533C28.0533 4.60075 27.0963 3.42755 25.8026 3.09457L25.3041 5.03145ZM26.5533 7.93699V4.06301H24.5533V7.93699H26.5533ZM26.0533 6C26.0533 6.46459 25.7356 6.85749 25.3041 6.96855L25.8026 8.90543C27.0963 8.57245 28.0533 7.39925 28.0533 6H26.0533Z" fill="#292929" mask="url(#path-1-inside-1_1_52)"/>
                </g>
                <rect x="2.55334" y="2" width="20" height="8" rx="1.5" fill="#292929"/>
            </svg>                                                
        </div>
    </div>
    <div class="marketmenu">
        {#if payblockHouse  || payblockBiz}
            <div class="bgpay animate">
                <div class="payblock">
                    <div class="headpay">
                        <h2>Разместить объявления</h2>
                            {#if payblockHouse}
                            <div class="closedpay" on:keypress on:click={Housepay1}>
                                <p>Закрыть</p>
                                <span>ESC</span>
                            </div>
                            {:else}
                            <div class="closedpay" on:keypress on:click={Bizpay1}>
                                <p>Закрыть</p>
                                <span>ESC</span>
                            </div>
                        {/if}
                    </div>
                    <div class="infopay">
                        <p>После покупки, имущество попадает на склад. Его необходимо забрать в течение 48 часов с момента совершения сделки. В противном случае имущество отправиться на аукцион.</p>
                    </div>
                    <div class="bginput">
                        <p>{valtime}ч</p>
                        <p>120ч</p>
                        <input class="range" type="range" bind:value={valtime} min="0" max="120">
                    </div>
                    <div class="blockpayinfo">
                        <p>К оплате:</p>
                        {#if payblockHouse}
                            <b>${valtime * 500}</b>
                            {:else}
                            <b>${valtime * 500}</b>
                        {/if}
                    </div>
                    {#if payblockHouse}
                        <div class="btnspay" style="margin-bottom: 2vh;"> 
                            <div class="paynal" on:keypress={() => {}} on:click={()=> onSendHouse(1)}>
                                <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                                    <path fill-rule="evenodd" clip-rule="evenodd" d="M14 5.6592C14 5.46714 13.9237 5.28296 13.7879 5.14715C13.6521 5.01135 13.4679 4.93506 13.2759 4.93506H0.724138C0.532085 4.93506 0.347897 5.01135 0.212095 5.14715C0.0762929 5.28296 0 5.46714 0 5.6592V11.9351C0 12.1271 0.0762929 12.3113 0.212095 12.4471C0.347897 12.5829 0.532085 12.6592 0.724138 12.6592H13.2759C13.4679 12.6592 13.6521 12.5829 13.7879 12.4471C13.9237 12.3113 14 12.1271 14 11.9351V5.6592ZM0.965517 10.4868C0.965517 10.5508 0.990948 10.6122 1.03622 10.6575C1.08148 10.7027 1.14288 10.7282 1.2069 10.7282C1.39895 10.7282 1.58314 10.8045 1.71894 10.9403C1.85474 11.0761 1.93103 11.2602 1.93103 11.4523C1.93103 11.5163 1.95647 11.5777 2.00173 11.623C2.047 11.6682 2.1084 11.6937 2.17241 11.6937H11.8276C11.8916 11.6937 11.953 11.6682 11.9983 11.623C12.0435 11.5777 12.069 11.5163 12.069 11.4523C12.069 11.2602 12.1453 11.0761 12.2811 10.9403C12.4169 10.8045 12.601 10.7282 12.7931 10.7282C12.8571 10.7282 12.9185 10.7027 12.9638 10.6575C13.0091 10.6122 13.0345 10.5508 13.0345 10.4868V7.10747C13.0345 7.04345 13.0091 6.98206 12.9638 6.93679C12.9185 6.89152 12.8571 6.86609 12.7931 6.86609C12.601 6.86609 12.4169 6.7898 12.2811 6.654C12.1453 6.5182 12.069 6.33401 12.069 6.14196C12.069 6.07794 12.0435 6.01654 11.9983 5.97127C11.953 5.92601 11.8916 5.90058 11.8276 5.90058H2.17241C2.1084 5.90058 2.047 5.92601 2.00173 5.97127C1.95647 6.01654 1.93103 6.07794 1.93103 6.14196C1.93103 6.33401 1.85474 6.5182 1.71894 6.654C1.58314 6.7898 1.39895 6.86609 1.2069 6.86609C1.14288 6.86609 1.08148 6.89152 1.03622 6.93679C0.990948 6.98206 0.965517 7.04345 0.965517 7.10747V10.4868Z"></path>
                                    <path fill-rule="evenodd" clip-rule="evenodd" d="M1.44824 10.2695V7.32468C1.68009 7.27717 1.89289 7.16264 2.06024 6.99529C2.22758 6.82795 2.34211 6.61515 2.38962 6.3833H11.6103C11.6578 6.61515 11.7723 6.82795 11.9397 6.99529C12.107 7.16264 12.3198 7.27717 12.5517 7.32468V10.2695C12.3198 10.317 12.107 10.4315 11.9397 10.5989C11.7723 10.7662 11.6578 10.979 11.6103 11.2109H2.38962C2.34211 10.979 2.22758 10.7662 2.06024 10.5989C1.89289 10.4315 1.68009 10.317 1.44824 10.2695ZM7.00045 6.86485C6.48823 6.86517 5.9971 7.06881 5.63493 7.43102C5.27276 7.79323 5.06919 8.2844 5.06893 8.79661C5.06919 9.3088 5.27277 9.79994 5.63494 10.1621C5.99712 10.5243 6.48826 10.7279 7.00045 10.7281C7.51266 10.7279 8.00383 10.5243 8.36604 10.1621C8.72825 9.79996 8.93189 9.30883 8.93221 8.79661C8.93195 8.28436 8.72835 7.79315 8.36613 7.43093C8.00391 7.06871 7.5127 6.86511 7.00045 6.86485Z"></path>
                                    <path d="M7.00052 10.2454C7.80064 10.2454 8.44928 9.59679 8.44928 8.79666C8.44928 7.99653 7.80064 7.3479 7.00052 7.3479C6.20039 7.3479 5.55176 7.99653 5.55176 8.79666C5.55176 9.59679 6.20039 10.2454 7.00052 10.2454Z"></path>
                                    <path fill-rule="evenodd" clip-rule="evenodd" d="M4.47122 4.45208L10.6102 2.80708C10.6408 2.79877 10.6728 2.79659 10.7043 2.80068C10.7357 2.80477 10.7661 2.81504 10.7936 2.8309C10.821 2.84676 10.8451 2.8679 10.8644 2.8931C10.8837 2.9183 10.8978 2.94706 10.9059 2.97773C10.9305 3.0696 10.973 3.15572 11.0308 3.23118C11.0887 3.30663 11.1609 3.36995 11.2432 3.41751C11.3256 3.46508 11.4165 3.49595 11.5108 3.50838C11.6051 3.52081 11.7009 3.51454 11.7927 3.48994C11.8546 3.47349 11.9204 3.48221 11.9758 3.51419C12.0313 3.54618 12.0717 3.59882 12.0884 3.6606L12.3006 4.45208H13.2318L12.5997 2.09236C12.575 2.00049 12.5326 1.91437 12.4747 1.83892C12.4168 1.76347 12.3446 1.70017 12.2622 1.65262C12.1798 1.60508 12.0889 1.57423 11.9946 1.56184C11.9003 1.54944 11.8045 1.55575 11.7126 1.58039L0.995117 4.45208H4.47122Z"></path>
                                    <path fill-rule="evenodd" clip-rule="evenodd" d="M6.33618 4.45249L10.5253 3.33008C10.6311 3.54176 10.7968 3.71768 11.0018 3.836C11.2067 3.95431 11.4419 4.0098 11.6781 3.99556L11.8005 4.45249H6.33618Z"></path>
                                </svg>
                                <p>Оплатить наличными</p>
                            </div>
                            <div class="paycard" on:keypress={() => {}} on:click={()=> onSendHouse(2)}>
                                <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                                    <g clip-path="url(#clip0_21_344)">
                                    <g clip-path="url(#clip1_21_344)">
                                    <path d="M0 3.1501C0 2.87162 0.110625 2.60455 0.307538 2.40764C0.504451 2.21072 0.771523 2.1001 1.05 2.1001H12.95C13.2285 2.1001 13.4955 2.21072 13.6925 2.40764C13.8894 2.60455 14 2.87162 14 3.1501V4.2001H0V3.1501Z"></path>
                                    <path fill-rule="evenodd" clip-rule="evenodd" d="M0 5.6001V10.8501C0 11.1286 0.110625 11.3956 0.307538 11.5926C0.504451 11.7895 0.771523 11.9001 1.05 11.9001H12.95C13.2285 11.9001 13.4955 11.7895 13.6925 11.5926C13.8894 11.3956 14 11.1286 14 10.8501V5.6001H0ZM4.9 8.4001H1.4V7.0001H4.9V8.4001Z"></path>
                                    </g>
                                    </g>
                                    <defs>
                                    <clipPath id="clip0_21_344">
                                    <rect width="14" height="14"></rect>
                                    </clipPath>
                                    <clipPath id="clip1_21_344">
                                    <rect width="14" height="14"></rect>
                                    </clipPath>
                                    </defs>
                                </svg>
                                <p>Оплатить картой</p>
                            </div>
                        </div>
                        {:else}
                        <div class="btnspay" style="margin-bottom: 2vh;"> 
                            <div class="paynal" on:keypress={() => {}} on:click={()=> onSendBiz(1)}>
                                <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                                    <path fill-rule="evenodd" clip-rule="evenodd" d="M14 5.6592C14 5.46714 13.9237 5.28296 13.7879 5.14715C13.6521 5.01135 13.4679 4.93506 13.2759 4.93506H0.724138C0.532085 4.93506 0.347897 5.01135 0.212095 5.14715C0.0762929 5.28296 0 5.46714 0 5.6592V11.9351C0 12.1271 0.0762929 12.3113 0.212095 12.4471C0.347897 12.5829 0.532085 12.6592 0.724138 12.6592H13.2759C13.4679 12.6592 13.6521 12.5829 13.7879 12.4471C13.9237 12.3113 14 12.1271 14 11.9351V5.6592ZM0.965517 10.4868C0.965517 10.5508 0.990948 10.6122 1.03622 10.6575C1.08148 10.7027 1.14288 10.7282 1.2069 10.7282C1.39895 10.7282 1.58314 10.8045 1.71894 10.9403C1.85474 11.0761 1.93103 11.2602 1.93103 11.4523C1.93103 11.5163 1.95647 11.5777 2.00173 11.623C2.047 11.6682 2.1084 11.6937 2.17241 11.6937H11.8276C11.8916 11.6937 11.953 11.6682 11.9983 11.623C12.0435 11.5777 12.069 11.5163 12.069 11.4523C12.069 11.2602 12.1453 11.0761 12.2811 10.9403C12.4169 10.8045 12.601 10.7282 12.7931 10.7282C12.8571 10.7282 12.9185 10.7027 12.9638 10.6575C13.0091 10.6122 13.0345 10.5508 13.0345 10.4868V7.10747C13.0345 7.04345 13.0091 6.98206 12.9638 6.93679C12.9185 6.89152 12.8571 6.86609 12.7931 6.86609C12.601 6.86609 12.4169 6.7898 12.2811 6.654C12.1453 6.5182 12.069 6.33401 12.069 6.14196C12.069 6.07794 12.0435 6.01654 11.9983 5.97127C11.953 5.92601 11.8916 5.90058 11.8276 5.90058H2.17241C2.1084 5.90058 2.047 5.92601 2.00173 5.97127C1.95647 6.01654 1.93103 6.07794 1.93103 6.14196C1.93103 6.33401 1.85474 6.5182 1.71894 6.654C1.58314 6.7898 1.39895 6.86609 1.2069 6.86609C1.14288 6.86609 1.08148 6.89152 1.03622 6.93679C0.990948 6.98206 0.965517 7.04345 0.965517 7.10747V10.4868Z"></path>
                                    <path fill-rule="evenodd" clip-rule="evenodd" d="M1.44824 10.2695V7.32468C1.68009 7.27717 1.89289 7.16264 2.06024 6.99529C2.22758 6.82795 2.34211 6.61515 2.38962 6.3833H11.6103C11.6578 6.61515 11.7723 6.82795 11.9397 6.99529C12.107 7.16264 12.3198 7.27717 12.5517 7.32468V10.2695C12.3198 10.317 12.107 10.4315 11.9397 10.5989C11.7723 10.7662 11.6578 10.979 11.6103 11.2109H2.38962C2.34211 10.979 2.22758 10.7662 2.06024 10.5989C1.89289 10.4315 1.68009 10.317 1.44824 10.2695ZM7.00045 6.86485C6.48823 6.86517 5.9971 7.06881 5.63493 7.43102C5.27276 7.79323 5.06919 8.2844 5.06893 8.79661C5.06919 9.3088 5.27277 9.79994 5.63494 10.1621C5.99712 10.5243 6.48826 10.7279 7.00045 10.7281C7.51266 10.7279 8.00383 10.5243 8.36604 10.1621C8.72825 9.79996 8.93189 9.30883 8.93221 8.79661C8.93195 8.28436 8.72835 7.79315 8.36613 7.43093C8.00391 7.06871 7.5127 6.86511 7.00045 6.86485Z"></path>
                                    <path d="M7.00052 10.2454C7.80064 10.2454 8.44928 9.59679 8.44928 8.79666C8.44928 7.99653 7.80064 7.3479 7.00052 7.3479C6.20039 7.3479 5.55176 7.99653 5.55176 8.79666C5.55176 9.59679 6.20039 10.2454 7.00052 10.2454Z"></path>
                                    <path fill-rule="evenodd" clip-rule="evenodd" d="M4.47122 4.45208L10.6102 2.80708C10.6408 2.79877 10.6728 2.79659 10.7043 2.80068C10.7357 2.80477 10.7661 2.81504 10.7936 2.8309C10.821 2.84676 10.8451 2.8679 10.8644 2.8931C10.8837 2.9183 10.8978 2.94706 10.9059 2.97773C10.9305 3.0696 10.973 3.15572 11.0308 3.23118C11.0887 3.30663 11.1609 3.36995 11.2432 3.41751C11.3256 3.46508 11.4165 3.49595 11.5108 3.50838C11.6051 3.52081 11.7009 3.51454 11.7927 3.48994C11.8546 3.47349 11.9204 3.48221 11.9758 3.51419C12.0313 3.54618 12.0717 3.59882 12.0884 3.6606L12.3006 4.45208H13.2318L12.5997 2.09236C12.575 2.00049 12.5326 1.91437 12.4747 1.83892C12.4168 1.76347 12.3446 1.70017 12.2622 1.65262C12.1798 1.60508 12.0889 1.57423 11.9946 1.56184C11.9003 1.54944 11.8045 1.55575 11.7126 1.58039L0.995117 4.45208H4.47122Z"></path>
                                    <path fill-rule="evenodd" clip-rule="evenodd" d="M6.33618 4.45249L10.5253 3.33008C10.6311 3.54176 10.7968 3.71768 11.0018 3.836C11.2067 3.95431 11.4419 4.0098 11.6781 3.99556L11.8005 4.45249H6.33618Z"></path>
                                </svg>
                                <p>Оплатить наличными</p>
                            </div>
                            <div class="paycard" on:keypress={() => {}} on:click={()=> onSendBiz(2)}>
                                <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                                    <g clip-path="url(#clip0_21_344)">
                                    <g clip-path="url(#clip1_21_344)">
                                    <path d="M0 3.1501C0 2.87162 0.110625 2.60455 0.307538 2.40764C0.504451 2.21072 0.771523 2.1001 1.05 2.1001H12.95C13.2285 2.1001 13.4955 2.21072 13.6925 2.40764C13.8894 2.60455 14 2.87162 14 3.1501V4.2001H0V3.1501Z"></path>
                                    <path fill-rule="evenodd" clip-rule="evenodd" d="M0 5.6001V10.8501C0 11.1286 0.110625 11.3956 0.307538 11.5926C0.504451 11.7895 0.771523 11.9001 1.05 11.9001H12.95C13.2285 11.9001 13.4955 11.7895 13.6925 11.5926C13.8894 11.3956 14 11.1286 14 10.8501V5.6001H0ZM4.9 8.4001H1.4V7.0001H4.9V8.4001Z"></path>
                                    </g>
                                    </g>
                                    <defs>
                                    <clipPath id="clip0_21_344">
                                    <rect width="14" height="14"></rect>
                                    </clipPath>
                                    <clipPath id="clip1_21_344">
                                    <rect width="14" height="14"></rect>
                                    </clipPath>
                                    </defs>
                                </svg>
                                <p>Оплатить картой</p>
                            </div>
                        </div>
                    {/if}
                </div>
            </div>
        {/if}
        {#if payblockItems}
            <div class="bgpay animate">
                <div class="payblock">
                    <div class="headpay">
                        <h2>Разместить объявления</h2>
                        <div class="closedpay" on:keypress on:click={Itemspay1}>
                            <p>Закрыть</p>
                            <span>ESC</span>
                        </div>
                    </div>
                    {#each selectedItems as item}
                    <div class="infopay">
                        <p>Размещение объявления являеться платной услугой. Прежде чем объявление станет доступно, необходимо указать время действия вашего объявление. Стоимость размещения зависит от количества указанных часов.</p>
                    </div>
                    <div class="bginput">
                        <p>{valtime}ч</p>
                        <p>120ч</p>
                        <input class="range" type="range" bind:value={valtime} min="0" max="120">
                    </div>
                    <div class="blockpayinfo">
                        <p>К оплате:</p>
                        <b>${valtime * 500}</b>
                    </div>
                    <div class="btnspay" style="margin-bottom: 2vh;"> 
                        <div class="paynal" on:keypress={() => {}} on:click={()=> onSendItems(1, item.Index)}>
                            <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <path fill-rule="evenodd" clip-rule="evenodd" d="M14 5.6592C14 5.46714 13.9237 5.28296 13.7879 5.14715C13.6521 5.01135 13.4679 4.93506 13.2759 4.93506H0.724138C0.532085 4.93506 0.347897 5.01135 0.212095 5.14715C0.0762929 5.28296 0 5.46714 0 5.6592V11.9351C0 12.1271 0.0762929 12.3113 0.212095 12.4471C0.347897 12.5829 0.532085 12.6592 0.724138 12.6592H13.2759C13.4679 12.6592 13.6521 12.5829 13.7879 12.4471C13.9237 12.3113 14 12.1271 14 11.9351V5.6592ZM0.965517 10.4868C0.965517 10.5508 0.990948 10.6122 1.03622 10.6575C1.08148 10.7027 1.14288 10.7282 1.2069 10.7282C1.39895 10.7282 1.58314 10.8045 1.71894 10.9403C1.85474 11.0761 1.93103 11.2602 1.93103 11.4523C1.93103 11.5163 1.95647 11.5777 2.00173 11.623C2.047 11.6682 2.1084 11.6937 2.17241 11.6937H11.8276C11.8916 11.6937 11.953 11.6682 11.9983 11.623C12.0435 11.5777 12.069 11.5163 12.069 11.4523C12.069 11.2602 12.1453 11.0761 12.2811 10.9403C12.4169 10.8045 12.601 10.7282 12.7931 10.7282C12.8571 10.7282 12.9185 10.7027 12.9638 10.6575C13.0091 10.6122 13.0345 10.5508 13.0345 10.4868V7.10747C13.0345 7.04345 13.0091 6.98206 12.9638 6.93679C12.9185 6.89152 12.8571 6.86609 12.7931 6.86609C12.601 6.86609 12.4169 6.7898 12.2811 6.654C12.1453 6.5182 12.069 6.33401 12.069 6.14196C12.069 6.07794 12.0435 6.01654 11.9983 5.97127C11.953 5.92601 11.8916 5.90058 11.8276 5.90058H2.17241C2.1084 5.90058 2.047 5.92601 2.00173 5.97127C1.95647 6.01654 1.93103 6.07794 1.93103 6.14196C1.93103 6.33401 1.85474 6.5182 1.71894 6.654C1.58314 6.7898 1.39895 6.86609 1.2069 6.86609C1.14288 6.86609 1.08148 6.89152 1.03622 6.93679C0.990948 6.98206 0.965517 7.04345 0.965517 7.10747V10.4868Z"></path>
                                <path fill-rule="evenodd" clip-rule="evenodd" d="M1.44824 10.2695V7.32468C1.68009 7.27717 1.89289 7.16264 2.06024 6.99529C2.22758 6.82795 2.34211 6.61515 2.38962 6.3833H11.6103C11.6578 6.61515 11.7723 6.82795 11.9397 6.99529C12.107 7.16264 12.3198 7.27717 12.5517 7.32468V10.2695C12.3198 10.317 12.107 10.4315 11.9397 10.5989C11.7723 10.7662 11.6578 10.979 11.6103 11.2109H2.38962C2.34211 10.979 2.22758 10.7662 2.06024 10.5989C1.89289 10.4315 1.68009 10.317 1.44824 10.2695ZM7.00045 6.86485C6.48823 6.86517 5.9971 7.06881 5.63493 7.43102C5.27276 7.79323 5.06919 8.2844 5.06893 8.79661C5.06919 9.3088 5.27277 9.79994 5.63494 10.1621C5.99712 10.5243 6.48826 10.7279 7.00045 10.7281C7.51266 10.7279 8.00383 10.5243 8.36604 10.1621C8.72825 9.79996 8.93189 9.30883 8.93221 8.79661C8.93195 8.28436 8.72835 7.79315 8.36613 7.43093C8.00391 7.06871 7.5127 6.86511 7.00045 6.86485Z"></path>
                                <path d="M7.00052 10.2454C7.80064 10.2454 8.44928 9.59679 8.44928 8.79666C8.44928 7.99653 7.80064 7.3479 7.00052 7.3479C6.20039 7.3479 5.55176 7.99653 5.55176 8.79666C5.55176 9.59679 6.20039 10.2454 7.00052 10.2454Z"></path>
                                <path fill-rule="evenodd" clip-rule="evenodd" d="M4.47122 4.45208L10.6102 2.80708C10.6408 2.79877 10.6728 2.79659 10.7043 2.80068C10.7357 2.80477 10.7661 2.81504 10.7936 2.8309C10.821 2.84676 10.8451 2.8679 10.8644 2.8931C10.8837 2.9183 10.8978 2.94706 10.9059 2.97773C10.9305 3.0696 10.973 3.15572 11.0308 3.23118C11.0887 3.30663 11.1609 3.36995 11.2432 3.41751C11.3256 3.46508 11.4165 3.49595 11.5108 3.50838C11.6051 3.52081 11.7009 3.51454 11.7927 3.48994C11.8546 3.47349 11.9204 3.48221 11.9758 3.51419C12.0313 3.54618 12.0717 3.59882 12.0884 3.6606L12.3006 4.45208H13.2318L12.5997 2.09236C12.575 2.00049 12.5326 1.91437 12.4747 1.83892C12.4168 1.76347 12.3446 1.70017 12.2622 1.65262C12.1798 1.60508 12.0889 1.57423 11.9946 1.56184C11.9003 1.54944 11.8045 1.55575 11.7126 1.58039L0.995117 4.45208H4.47122Z"></path>
                                <path fill-rule="evenodd" clip-rule="evenodd" d="M6.33618 4.45249L10.5253 3.33008C10.6311 3.54176 10.7968 3.71768 11.0018 3.836C11.2067 3.95431 11.4419 4.0098 11.6781 3.99556L11.8005 4.45249H6.33618Z"></path>
                            </svg>
                            <p>Оплатить наличными</p>
                        </div>
                        <div class="paycard" on:keypress={() => {}} on:click={()=> onSendItems(2, item.Index)}>
                            <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <g clip-path="url(#clip0_21_344)">
                                <g clip-path="url(#clip1_21_344)">
                                <path d="M0 3.1501C0 2.87162 0.110625 2.60455 0.307538 2.40764C0.504451 2.21072 0.771523 2.1001 1.05 2.1001H12.95C13.2285 2.1001 13.4955 2.21072 13.6925 2.40764C13.8894 2.60455 14 2.87162 14 3.1501V4.2001H0V3.1501Z"></path>
                                <path fill-rule="evenodd" clip-rule="evenodd" d="M0 5.6001V10.8501C0 11.1286 0.110625 11.3956 0.307538 11.5926C0.504451 11.7895 0.771523 11.9001 1.05 11.9001H12.95C13.2285 11.9001 13.4955 11.7895 13.6925 11.5926C13.8894 11.3956 14 11.1286 14 10.8501V5.6001H0ZM4.9 8.4001H1.4V7.0001H4.9V8.4001Z"></path>
                                </g>
                                </g>
                                <defs>
                                <clipPath id="clip0_21_344">
                                <rect width="14" height="14"></rect>
                                </clipPath>
                                <clipPath id="clip1_21_344">
                                <rect width="14" height="14"></rect>
                                </clipPath>
                                </defs>
                            </svg>
                            <p>Оплатить картой</p>
                        </div>
                    </div>
                    {/each}
                </div>
            </div>
        {/if}
        {#if payblockCars}
        <div class="bgpay animate">
            <div class="payblock">
                <div class="headpay">
                    <h2>Разместить объявления</h2>
                    <div class="closedpay" on:keypress on:click={Carspay1}>
                        <p>Закрыть</p>
                        <span>ESC</span>
                    </div>
                </div>
                {#each selectedCars as item}
                <div class="infopay">
                    <p>После покупки, имущество попадает на склад. Его необходимо забрать в течение 48 часов с момента совершения сделки. В противном случае имущество отправиться на аукцион.</p>
                </div>
                <div class="bginput">
                    <p>{valtime}ч</p>
                    <p>120ч</p>
                    <input class="range" type="range" bind:value={valtime} min="0" max="120">
                </div>
                <div class="blockpayinfo">
                    <p>К оплате:</p>
                    <b>${valtime * 500}</b>
                </div>
                <div class="btnspay" style="margin-bottom: 2vh;"> 
                    <div class="paynal" on:keypress={() => {}} on:click={()=> onSendCars(1,item)}>
                        <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M14 5.6592C14 5.46714 13.9237 5.28296 13.7879 5.14715C13.6521 5.01135 13.4679 4.93506 13.2759 4.93506H0.724138C0.532085 4.93506 0.347897 5.01135 0.212095 5.14715C0.0762929 5.28296 0 5.46714 0 5.6592V11.9351C0 12.1271 0.0762929 12.3113 0.212095 12.4471C0.347897 12.5829 0.532085 12.6592 0.724138 12.6592H13.2759C13.4679 12.6592 13.6521 12.5829 13.7879 12.4471C13.9237 12.3113 14 12.1271 14 11.9351V5.6592ZM0.965517 10.4868C0.965517 10.5508 0.990948 10.6122 1.03622 10.6575C1.08148 10.7027 1.14288 10.7282 1.2069 10.7282C1.39895 10.7282 1.58314 10.8045 1.71894 10.9403C1.85474 11.0761 1.93103 11.2602 1.93103 11.4523C1.93103 11.5163 1.95647 11.5777 2.00173 11.623C2.047 11.6682 2.1084 11.6937 2.17241 11.6937H11.8276C11.8916 11.6937 11.953 11.6682 11.9983 11.623C12.0435 11.5777 12.069 11.5163 12.069 11.4523C12.069 11.2602 12.1453 11.0761 12.2811 10.9403C12.4169 10.8045 12.601 10.7282 12.7931 10.7282C12.8571 10.7282 12.9185 10.7027 12.9638 10.6575C13.0091 10.6122 13.0345 10.5508 13.0345 10.4868V7.10747C13.0345 7.04345 13.0091 6.98206 12.9638 6.93679C12.9185 6.89152 12.8571 6.86609 12.7931 6.86609C12.601 6.86609 12.4169 6.7898 12.2811 6.654C12.1453 6.5182 12.069 6.33401 12.069 6.14196C12.069 6.07794 12.0435 6.01654 11.9983 5.97127C11.953 5.92601 11.8916 5.90058 11.8276 5.90058H2.17241C2.1084 5.90058 2.047 5.92601 2.00173 5.97127C1.95647 6.01654 1.93103 6.07794 1.93103 6.14196C1.93103 6.33401 1.85474 6.5182 1.71894 6.654C1.58314 6.7898 1.39895 6.86609 1.2069 6.86609C1.14288 6.86609 1.08148 6.89152 1.03622 6.93679C0.990948 6.98206 0.965517 7.04345 0.965517 7.10747V10.4868Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M1.44824 10.2695V7.32468C1.68009 7.27717 1.89289 7.16264 2.06024 6.99529C2.22758 6.82795 2.34211 6.61515 2.38962 6.3833H11.6103C11.6578 6.61515 11.7723 6.82795 11.9397 6.99529C12.107 7.16264 12.3198 7.27717 12.5517 7.32468V10.2695C12.3198 10.317 12.107 10.4315 11.9397 10.5989C11.7723 10.7662 11.6578 10.979 11.6103 11.2109H2.38962C2.34211 10.979 2.22758 10.7662 2.06024 10.5989C1.89289 10.4315 1.68009 10.317 1.44824 10.2695ZM7.00045 6.86485C6.48823 6.86517 5.9971 7.06881 5.63493 7.43102C5.27276 7.79323 5.06919 8.2844 5.06893 8.79661C5.06919 9.3088 5.27277 9.79994 5.63494 10.1621C5.99712 10.5243 6.48826 10.7279 7.00045 10.7281C7.51266 10.7279 8.00383 10.5243 8.36604 10.1621C8.72825 9.79996 8.93189 9.30883 8.93221 8.79661C8.93195 8.28436 8.72835 7.79315 8.36613 7.43093C8.00391 7.06871 7.5127 6.86511 7.00045 6.86485Z"></path>
                            <path d="M7.00052 10.2454C7.80064 10.2454 8.44928 9.59679 8.44928 8.79666C8.44928 7.99653 7.80064 7.3479 7.00052 7.3479C6.20039 7.3479 5.55176 7.99653 5.55176 8.79666C5.55176 9.59679 6.20039 10.2454 7.00052 10.2454Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M4.47122 4.45208L10.6102 2.80708C10.6408 2.79877 10.6728 2.79659 10.7043 2.80068C10.7357 2.80477 10.7661 2.81504 10.7936 2.8309C10.821 2.84676 10.8451 2.8679 10.8644 2.8931C10.8837 2.9183 10.8978 2.94706 10.9059 2.97773C10.9305 3.0696 10.973 3.15572 11.0308 3.23118C11.0887 3.30663 11.1609 3.36995 11.2432 3.41751C11.3256 3.46508 11.4165 3.49595 11.5108 3.50838C11.6051 3.52081 11.7009 3.51454 11.7927 3.48994C11.8546 3.47349 11.9204 3.48221 11.9758 3.51419C12.0313 3.54618 12.0717 3.59882 12.0884 3.6606L12.3006 4.45208H13.2318L12.5997 2.09236C12.575 2.00049 12.5326 1.91437 12.4747 1.83892C12.4168 1.76347 12.3446 1.70017 12.2622 1.65262C12.1798 1.60508 12.0889 1.57423 11.9946 1.56184C11.9003 1.54944 11.8045 1.55575 11.7126 1.58039L0.995117 4.45208H4.47122Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M6.33618 4.45249L10.5253 3.33008C10.6311 3.54176 10.7968 3.71768 11.0018 3.836C11.2067 3.95431 11.4419 4.0098 11.6781 3.99556L11.8005 4.45249H6.33618Z"></path>
                        </svg>
                        <p>Оплатить наличными</p>
                    </div>
                    <div class="paycard" on:keypress={() => {}} on:click={()=> onSendCars(2,item)}>
                        <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <g clip-path="url(#clip0_21_344)">
                            <g clip-path="url(#clip1_21_344)">
                            <path d="M0 3.1501C0 2.87162 0.110625 2.60455 0.307538 2.40764C0.504451 2.21072 0.771523 2.1001 1.05 2.1001H12.95C13.2285 2.1001 13.4955 2.21072 13.6925 2.40764C13.8894 2.60455 14 2.87162 14 3.1501V4.2001H0V3.1501Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M0 5.6001V10.8501C0 11.1286 0.110625 11.3956 0.307538 11.5926C0.504451 11.7895 0.771523 11.9001 1.05 11.9001H12.95C13.2285 11.9001 13.4955 11.7895 13.6925 11.5926C13.8894 11.3956 14 11.1286 14 10.8501V5.6001H0ZM4.9 8.4001H1.4V7.0001H4.9V8.4001Z"></path>
                            </g>
                            </g>
                            <defs>
                            <clipPath id="clip0_21_344">
                            <rect width="14" height="14"></rect>
                            </clipPath>
                            <clipPath id="clip1_21_344">
                            <rect width="14" height="14"></rect>
                            </clipPath>
                            </defs>
                        </svg>
                        <p>Оплатить картой</p>
                    </div>
                </div>
                {/each}
            </div>
        </div>
        {/if}
        {#if payblock}
        <div class="bgpay animate">
            <div class="payblock">
                <div class="headpay">
                    <h2>Сделка о покупке</h2>
                    <div class="closedpay" on:keypress on:click={pay1}>
                        <p>Закрыть</p>
                        <span>ESC</span>
                    </div>
                </div>
                {#each tovarselect as item}
                <div class="blockpayinfo">
                    <p>Название товара:</p>
                    <span>{itemsInfo [item.ItemID].Name}</span>
                </div>
                <div class="blockpayinfo">
                    <p>Тип имущества:</p>
                    <span>{itemsInfo [item.ItemID].Type}</span>
                </div>
                <div class="blockpayinfo">
                    <p>Продавец:</p>
                    <span>{item.Player} <b>#{item.UUID}</b></span>
                </div>
                <div class="blockpayinfo">
                    <p>К оплате:</p>
                    <b>${format("money", item.Price)}<b>
                </div>
                <div class="btnspay">
                    <div class="paynal" on:keypress={() => {}} on:click={() => handleClick(item)}>
                        <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M14 5.6592C14 5.46714 13.9237 5.28296 13.7879 5.14715C13.6521 5.01135 13.4679 4.93506 13.2759 4.93506H0.724138C0.532085 4.93506 0.347897 5.01135 0.212095 5.14715C0.0762929 5.28296 0 5.46714 0 5.6592V11.9351C0 12.1271 0.0762929 12.3113 0.212095 12.4471C0.347897 12.5829 0.532085 12.6592 0.724138 12.6592H13.2759C13.4679 12.6592 13.6521 12.5829 13.7879 12.4471C13.9237 12.3113 14 12.1271 14 11.9351V5.6592ZM0.965517 10.4868C0.965517 10.5508 0.990948 10.6122 1.03622 10.6575C1.08148 10.7027 1.14288 10.7282 1.2069 10.7282C1.39895 10.7282 1.58314 10.8045 1.71894 10.9403C1.85474 11.0761 1.93103 11.2602 1.93103 11.4523C1.93103 11.5163 1.95647 11.5777 2.00173 11.623C2.047 11.6682 2.1084 11.6937 2.17241 11.6937H11.8276C11.8916 11.6937 11.953 11.6682 11.9983 11.623C12.0435 11.5777 12.069 11.5163 12.069 11.4523C12.069 11.2602 12.1453 11.0761 12.2811 10.9403C12.4169 10.8045 12.601 10.7282 12.7931 10.7282C12.8571 10.7282 12.9185 10.7027 12.9638 10.6575C13.0091 10.6122 13.0345 10.5508 13.0345 10.4868V7.10747C13.0345 7.04345 13.0091 6.98206 12.9638 6.93679C12.9185 6.89152 12.8571 6.86609 12.7931 6.86609C12.601 6.86609 12.4169 6.7898 12.2811 6.654C12.1453 6.5182 12.069 6.33401 12.069 6.14196C12.069 6.07794 12.0435 6.01654 11.9983 5.97127C11.953 5.92601 11.8916 5.90058 11.8276 5.90058H2.17241C2.1084 5.90058 2.047 5.92601 2.00173 5.97127C1.95647 6.01654 1.93103 6.07794 1.93103 6.14196C1.93103 6.33401 1.85474 6.5182 1.71894 6.654C1.58314 6.7898 1.39895 6.86609 1.2069 6.86609C1.14288 6.86609 1.08148 6.89152 1.03622 6.93679C0.990948 6.98206 0.965517 7.04345 0.965517 7.10747V10.4868Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M1.44824 10.2695V7.32468C1.68009 7.27717 1.89289 7.16264 2.06024 6.99529C2.22758 6.82795 2.34211 6.61515 2.38962 6.3833H11.6103C11.6578 6.61515 11.7723 6.82795 11.9397 6.99529C12.107 7.16264 12.3198 7.27717 12.5517 7.32468V10.2695C12.3198 10.317 12.107 10.4315 11.9397 10.5989C11.7723 10.7662 11.6578 10.979 11.6103 11.2109H2.38962C2.34211 10.979 2.22758 10.7662 2.06024 10.5989C1.89289 10.4315 1.68009 10.317 1.44824 10.2695ZM7.00045 6.86485C6.48823 6.86517 5.9971 7.06881 5.63493 7.43102C5.27276 7.79323 5.06919 8.2844 5.06893 8.79661C5.06919 9.3088 5.27277 9.79994 5.63494 10.1621C5.99712 10.5243 6.48826 10.7279 7.00045 10.7281C7.51266 10.7279 8.00383 10.5243 8.36604 10.1621C8.72825 9.79996 8.93189 9.30883 8.93221 8.79661C8.93195 8.28436 8.72835 7.79315 8.36613 7.43093C8.00391 7.06871 7.5127 6.86511 7.00045 6.86485Z"></path>
                            <path d="M7.00052 10.2454C7.80064 10.2454 8.44928 9.59679 8.44928 8.79666C8.44928 7.99653 7.80064 7.3479 7.00052 7.3479C6.20039 7.3479 5.55176 7.99653 5.55176 8.79666C5.55176 9.59679 6.20039 10.2454 7.00052 10.2454Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M4.47122 4.45208L10.6102 2.80708C10.6408 2.79877 10.6728 2.79659 10.7043 2.80068C10.7357 2.80477 10.7661 2.81504 10.7936 2.8309C10.821 2.84676 10.8451 2.8679 10.8644 2.8931C10.8837 2.9183 10.8978 2.94706 10.9059 2.97773C10.9305 3.0696 10.973 3.15572 11.0308 3.23118C11.0887 3.30663 11.1609 3.36995 11.2432 3.41751C11.3256 3.46508 11.4165 3.49595 11.5108 3.50838C11.6051 3.52081 11.7009 3.51454 11.7927 3.48994C11.8546 3.47349 11.9204 3.48221 11.9758 3.51419C12.0313 3.54618 12.0717 3.59882 12.0884 3.6606L12.3006 4.45208H13.2318L12.5997 2.09236C12.575 2.00049 12.5326 1.91437 12.4747 1.83892C12.4168 1.76347 12.3446 1.70017 12.2622 1.65262C12.1798 1.60508 12.0889 1.57423 11.9946 1.56184C11.9003 1.54944 11.8045 1.55575 11.7126 1.58039L0.995117 4.45208H4.47122Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M6.33618 4.45249L10.5253 3.33008C10.6311 3.54176 10.7968 3.71768 11.0018 3.836C11.2067 3.95431 11.4419 4.0098 11.6781 3.99556L11.8005 4.45249H6.33618Z"></path>
                        </svg>
                        <p>Оплатить наличными</p>
                    </div>
                    <div class="paycard" on:keypress={() => {}} on:click={() => executeClient ('client.paytovarcard', item.ID)}>
                        <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <g clip-path="url(#clip0_21_344)">
                            <g clip-path="url(#clip1_21_344)">
                            <path d="M0 3.1501C0 2.87162 0.110625 2.60455 0.307538 2.40764C0.504451 2.21072 0.771523 2.1001 1.05 2.1001H12.95C13.2285 2.1001 13.4955 2.21072 13.6925 2.40764C13.8894 2.60455 14 2.87162 14 3.1501V4.2001H0V3.1501Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M0 5.6001V10.8501C0 11.1286 0.110625 11.3956 0.307538 11.5926C0.504451 11.7895 0.771523 11.9001 1.05 11.9001H12.95C13.2285 11.9001 13.4955 11.7895 13.6925 11.5926C13.8894 11.3956 14 11.1286 14 10.8501V5.6001H0ZM4.9 8.4001H1.4V7.0001H4.9V8.4001Z"></path>
                            </g>
                            </g>
                            <defs>
                            <clipPath id="clip0_21_344">
                            <rect width="14" height="14"></rect>
                            </clipPath>
                            <clipPath id="clip1_21_344">
                            <rect width="14" height="14"></rect>
                            </clipPath>
                            </defs>
                        </svg>
                        <p>Оплатить картой</p>
                    </div>
                </div>
                <div class="infopay">
                    <h1>ВНИМАНИЕ!</h1>
                    <p>После покупки, имущество попадает на склад. Его необходимо забрать в течение 48 часов с момента совершения сделки. В противном случае имущество отправиться на аукцион.</p>
                </div>
                {/each}
            </div>
        </div>
        {/if}
        <div class="leftmenu">
            <img src="https://cdn.gta5aqua.eu/cdn/cloud/cloud/img/marketplace/marketplace.png" alt=""/>
            <div class="listcat">
                <div class="blockcat" class:active={selectedView === "Main" || selectedView === "Create" || selectedView === "CreateList" || selectedView === "CreateItem" || selectedView === "List" || selectedView === "ListItem"} on:keypress={() => {}} on:click={()=> onSelectedView ("Main")}>
                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M6.11627 9.59198C6.11627 9.76845 5.99862 9.8861 5.82215 9.8861H1.41039C1.32215 9.8861 1.2045 9.82728 1.14568 9.73904C1.08686 9.6508 1.08686 9.53316 1.14568 9.44492L1.73392 8.26845C1.79274 8.18022 1.88097 8.09198 1.99862 8.09198H5.23392C5.35156 8.09198 5.4398 8.15081 5.49862 8.26845L6.05745 9.3861C6.08686 9.44492 6.11627 9.50375 6.11627 9.59198ZM6.23392 2.03316L5.91039 2.59198C5.82215 2.76845 5.61627 2.85669 5.4398 2.85669C5.35156 2.85669 5.26333 2.82728 5.17509 2.79787L4.11627 4.59198C4.23392 4.65081 4.32215 4.76845 4.35156 4.91551C4.38097 5.06257 4.38097 5.20963 4.29274 5.32728L3.99862 5.82728C3.91039 6.00375 3.7045 6.12139 3.52803 6.12139C3.4398 6.12139 3.32215 6.09198 3.23392 6.03316L1.41039 4.97434C1.14568 4.82728 1.05744 4.47434 1.2045 4.20963L1.49862 3.70963C1.64568 3.44492 1.99862 3.35669 2.23392 3.50375L3.26333 1.70963C2.99862 1.56257 2.91039 1.20963 3.08686 0.944924L3.41039 0.386101C3.55745 0.121395 3.91039 0.0331594 4.17509 0.180218L6.02803 1.23904C6.14568 1.32728 6.26333 1.44492 6.29274 1.59198C6.32215 1.73904 6.29274 1.91551 6.23392 2.03316ZM8.79274 6.09198C8.67509 6.32728 8.41039 6.47434 8.14568 6.47434C8.02803 6.47434 7.88097 6.44492 7.76333 6.3861L4.91039 4.70963L4.82215 4.53316L5.4398 3.47434C5.49862 3.47434 5.55745 3.47434 5.64568 3.44492L8.52803 5.12139C8.88097 5.29786 8.99862 5.73904 8.79274 6.09198Z"/>
                    </svg>                        
                    <p>Аукцион</p>
                </div>
                <div class="blockcat" class:active={selectedView === "Cloth"} on:keypress={() => {}} on:click={()=> { onSelectedView ("Cloth"); executeClient('client.marketplace.sell.list'); }}>
                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M6.11627 9.59198C6.11627 9.76845 5.99862 9.8861 5.82215 9.8861H1.41039C1.32215 9.8861 1.2045 9.82728 1.14568 9.73904C1.08686 9.6508 1.08686 9.53316 1.14568 9.44492L1.73392 8.26845C1.79274 8.18022 1.88097 8.09198 1.99862 8.09198H5.23392C5.35156 8.09198 5.4398 8.15081 5.49862 8.26845L6.05745 9.3861C6.08686 9.44492 6.11627 9.50375 6.11627 9.59198ZM6.23392 2.03316L5.91039 2.59198C5.82215 2.76845 5.61627 2.85669 5.4398 2.85669C5.35156 2.85669 5.26333 2.82728 5.17509 2.79787L4.11627 4.59198C4.23392 4.65081 4.32215 4.76845 4.35156 4.91551C4.38097 5.06257 4.38097 5.20963 4.29274 5.32728L3.99862 5.82728C3.91039 6.00375 3.7045 6.12139 3.52803 6.12139C3.4398 6.12139 3.32215 6.09198 3.23392 6.03316L1.41039 4.97434C1.14568 4.82728 1.05744 4.47434 1.2045 4.20963L1.49862 3.70963C1.64568 3.44492 1.99862 3.35669 2.23392 3.50375L3.26333 1.70963C2.99862 1.56257 2.91039 1.20963 3.08686 0.944924L3.41039 0.386101C3.55745 0.121395 3.91039 0.0331594 4.17509 0.180218L6.02803 1.23904C6.14568 1.32728 6.26333 1.44492 6.29274 1.59198C6.32215 1.73904 6.29274 1.91551 6.23392 2.03316ZM8.79274 6.09198C8.67509 6.32728 8.41039 6.47434 8.14568 6.47434C8.02803 6.47434 7.88097 6.44492 7.76333 6.3861L4.91039 4.70963L4.82215 4.53316L5.4398 3.47434C5.49862 3.47434 5.55745 3.47434 5.64568 3.44492L8.52803 5.12139C8.88097 5.29786 8.99862 5.73904 8.79274 6.09198Z"/>
                    </svg>                        
                    <p>Одежда</p>
                </div>
                <div class="blockcat" class:active={selectedView === "Guns"} on:keypress={() => {}} on:click={() => { onSelectedView("Guns"); executeClient('client.marketplace.sell.list'); }}>
                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M6.11627 9.59198C6.11627 9.76845 5.99862 9.8861 5.82215 9.8861H1.41039C1.32215 9.8861 1.2045 9.82728 1.14568 9.73904C1.08686 9.6508 1.08686 9.53316 1.14568 9.44492L1.73392 8.26845C1.79274 8.18022 1.88097 8.09198 1.99862 8.09198H5.23392C5.35156 8.09198 5.4398 8.15081 5.49862 8.26845L6.05745 9.3861C6.08686 9.44492 6.11627 9.50375 6.11627 9.59198ZM6.23392 2.03316L5.91039 2.59198C5.82215 2.76845 5.61627 2.85669 5.4398 2.85669C5.35156 2.85669 5.26333 2.82728 5.17509 2.79787L4.11627 4.59198C4.23392 4.65081 4.32215 4.76845 4.35156 4.91551C4.38097 5.06257 4.38097 5.20963 4.29274 5.32728L3.99862 5.82728C3.91039 6.00375 3.7045 6.12139 3.52803 6.12139C3.4398 6.12139 3.32215 6.09198 3.23392 6.03316L1.41039 4.97434C1.14568 4.82728 1.05744 4.47434 1.2045 4.20963L1.49862 3.70963C1.64568 3.44492 1.99862 3.35669 2.23392 3.50375L3.26333 1.70963C2.99862 1.56257 2.91039 1.20963 3.08686 0.944924L3.41039 0.386101C3.55745 0.121395 3.91039 0.0331594 4.17509 0.180218L6.02803 1.23904C6.14568 1.32728 6.26333 1.44492 6.29274 1.59198C6.32215 1.73904 6.29274 1.91551 6.23392 2.03316ZM8.79274 6.09198C8.67509 6.32728 8.41039 6.47434 8.14568 6.47434C8.02803 6.47434 7.88097 6.44492 7.76333 6.3861L4.91039 4.70963L4.82215 4.53316L5.4398 3.47434C5.49862 3.47434 5.55745 3.47434 5.64568 3.44492L8.52803 5.12139C8.88097 5.29786 8.99862 5.73904 8.79274 6.09198Z"/>
                    </svg>                        
                    <p>Предметы</p>
                </div>
                <!-- <div class="blockcat" class:active={selectedView === "Realty"} on:keypress={() => {}} on:click={() => { onSelectedView("Realty"); executeClient('client.marketplace.sell.list'); }}>
                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M6.11627 9.59198C6.11627 9.76845 5.99862 9.8861 5.82215 9.8861H1.41039C1.32215 9.8861 1.2045 9.82728 1.14568 9.73904C1.08686 9.6508 1.08686 9.53316 1.14568 9.44492L1.73392 8.26845C1.79274 8.18022 1.88097 8.09198 1.99862 8.09198H5.23392C5.35156 8.09198 5.4398 8.15081 5.49862 8.26845L6.05745 9.3861C6.08686 9.44492 6.11627 9.50375 6.11627 9.59198ZM6.23392 2.03316L5.91039 2.59198C5.82215 2.76845 5.61627 2.85669 5.4398 2.85669C5.35156 2.85669 5.26333 2.82728 5.17509 2.79787L4.11627 4.59198C4.23392 4.65081 4.32215 4.76845 4.35156 4.91551C4.38097 5.06257 4.38097 5.20963 4.29274 5.32728L3.99862 5.82728C3.91039 6.00375 3.7045 6.12139 3.52803 6.12139C3.4398 6.12139 3.32215 6.09198 3.23392 6.03316L1.41039 4.97434C1.14568 4.82728 1.05744 4.47434 1.2045 4.20963L1.49862 3.70963C1.64568 3.44492 1.99862 3.35669 2.23392 3.50375L3.26333 1.70963C2.99862 1.56257 2.91039 1.20963 3.08686 0.944924L3.41039 0.386101C3.55745 0.121395 3.91039 0.0331594 4.17509 0.180218L6.02803 1.23904C6.14568 1.32728 6.26333 1.44492 6.29274 1.59198C6.32215 1.73904 6.29274 1.91551 6.23392 2.03316ZM8.79274 6.09198C8.67509 6.32728 8.41039 6.47434 8.14568 6.47434C8.02803 6.47434 7.88097 6.44492 7.76333 6.3861L4.91039 4.70963L4.82215 4.53316L5.4398 3.47434C5.49862 3.47434 5.55745 3.47434 5.64568 3.44492L8.52803 5.12139C8.88097 5.29786 8.99862 5.73904 8.79274 6.09198Z"/>
                    </svg>                        
                    <p>Дома</p>
                </div>
                <div class="blockcat" class:active={selectedView === "Business"} on:keypress={() => {}} on:click={() => { onSelectedView("Business"); executeClient('client.marketplace.sell.list'); }}>
                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M6.11627 9.59198C6.11627 9.76845 5.99862 9.8861 5.82215 9.8861H1.41039C1.32215 9.8861 1.2045 9.82728 1.14568 9.73904C1.08686 9.6508 1.08686 9.53316 1.14568 9.44492L1.73392 8.26845C1.79274 8.18022 1.88097 8.09198 1.99862 8.09198H5.23392C5.35156 8.09198 5.4398 8.15081 5.49862 8.26845L6.05745 9.3861C6.08686 9.44492 6.11627 9.50375 6.11627 9.59198ZM6.23392 2.03316L5.91039 2.59198C5.82215 2.76845 5.61627 2.85669 5.4398 2.85669C5.35156 2.85669 5.26333 2.82728 5.17509 2.79787L4.11627 4.59198C4.23392 4.65081 4.32215 4.76845 4.35156 4.91551C4.38097 5.06257 4.38097 5.20963 4.29274 5.32728L3.99862 5.82728C3.91039 6.00375 3.7045 6.12139 3.52803 6.12139C3.4398 6.12139 3.32215 6.09198 3.23392 6.03316L1.41039 4.97434C1.14568 4.82728 1.05744 4.47434 1.2045 4.20963L1.49862 3.70963C1.64568 3.44492 1.99862 3.35669 2.23392 3.50375L3.26333 1.70963C2.99862 1.56257 2.91039 1.20963 3.08686 0.944924L3.41039 0.386101C3.55745 0.121395 3.91039 0.0331594 4.17509 0.180218L6.02803 1.23904C6.14568 1.32728 6.26333 1.44492 6.29274 1.59198C6.32215 1.73904 6.29274 1.91551 6.23392 2.03316ZM8.79274 6.09198C8.67509 6.32728 8.41039 6.47434 8.14568 6.47434C8.02803 6.47434 7.88097 6.44492 7.76333 6.3861L4.91039 4.70963L4.82215 4.53316L5.4398 3.47434C5.49862 3.47434 5.55745 3.47434 5.64568 3.44492L8.52803 5.12139C8.88097 5.29786 8.99862 5.73904 8.79274 6.09198Z"/>
                    </svg>                        
                    <p>Бизнесы</p>
                </div> -->
                <div class="blockcat" class:active={selectedView === "Transport"} on:keypress={() => {}} on:click={() => { onSelectedView("Transport"); executeClient('client.marketplace.sell.list.car'); }}>
                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M6.11627 9.59198C6.11627 9.76845 5.99862 9.8861 5.82215 9.8861H1.41039C1.32215 9.8861 1.2045 9.82728 1.14568 9.73904C1.08686 9.6508 1.08686 9.53316 1.14568 9.44492L1.73392 8.26845C1.79274 8.18022 1.88097 8.09198 1.99862 8.09198H5.23392C5.35156 8.09198 5.4398 8.15081 5.49862 8.26845L6.05745 9.3861C6.08686 9.44492 6.11627 9.50375 6.11627 9.59198ZM6.23392 2.03316L5.91039 2.59198C5.82215 2.76845 5.61627 2.85669 5.4398 2.85669C5.35156 2.85669 5.26333 2.82728 5.17509 2.79787L4.11627 4.59198C4.23392 4.65081 4.32215 4.76845 4.35156 4.91551C4.38097 5.06257 4.38097 5.20963 4.29274 5.32728L3.99862 5.82728C3.91039 6.00375 3.7045 6.12139 3.52803 6.12139C3.4398 6.12139 3.32215 6.09198 3.23392 6.03316L1.41039 4.97434C1.14568 4.82728 1.05744 4.47434 1.2045 4.20963L1.49862 3.70963C1.64568 3.44492 1.99862 3.35669 2.23392 3.50375L3.26333 1.70963C2.99862 1.56257 2.91039 1.20963 3.08686 0.944924L3.41039 0.386101C3.55745 0.121395 3.91039 0.0331594 4.17509 0.180218L6.02803 1.23904C6.14568 1.32728 6.26333 1.44492 6.29274 1.59198C6.32215 1.73904 6.29274 1.91551 6.23392 2.03316ZM8.79274 6.09198C8.67509 6.32728 8.41039 6.47434 8.14568 6.47434C8.02803 6.47434 7.88097 6.44492 7.76333 6.3861L4.91039 4.70963L4.82215 4.53316L5.4398 3.47434C5.49862 3.47434 5.55745 3.47434 5.64568 3.44492L8.52803 5.12139C8.88097 5.29786 8.99862 5.73904 8.79274 6.09198Z"/>
                    </svg>                        
                    <p>Транспорт</p>
                </div>
            </div>
            <div class="listdop">
                <div class="blockdop" class:active={selectedView === "LikedAds"} on:keypress={() => {}} on:click={() => { onSelectedView("LikedAds"); executeClient('client.like.ads'); }}>
                <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <g clip-path="url(#clip0_70_214)">
                    <path d="M8.75 1.01563H8.12031C8.12348 1.04155 8.12504 1.06764 8.125 1.09375V3.4375C8.12492 3.64467 8.04258 3.84334 7.89609 3.98984C7.74959 4.13633 7.55092 4.21867 7.34375 4.21875H2.65625C2.44908 4.21867 2.25041 4.13633 2.10391 3.98984C1.95742 3.84334 1.87508 3.64467 1.875 3.4375V1.09375C1.87496 1.06764 1.87652 1.04155 1.87969 1.01563H1.25C1.16792 1.0156 1.08664 1.03176 1.0108 1.06316C0.934961 1.09456 0.866053 1.1406 0.808013 1.19864C0.749972 1.25668 0.703935 1.32559 0.672534 1.40142C0.641132 1.47726 0.624979 1.55854 0.625 1.64062V6.23281H9.375V1.64062C9.37502 1.55854 9.35887 1.47726 9.32747 1.40142C9.29606 1.32559 9.25003 1.25668 9.19199 1.19864C9.13395 1.1406 9.06504 1.09456 8.9892 1.06316C8.91336 1.03176 8.83208 1.0156 8.75 1.01563ZM1.5625 4.6875H3.125C3.16644 4.6875 3.20618 4.70396 3.23549 4.73326C3.26479 4.76257 3.28125 4.80231 3.28125 4.84375C3.28125 4.88519 3.26479 4.92493 3.23549 4.95424C3.20618 4.98354 3.16644 5 3.125 5H1.5625C1.52106 5 1.48132 4.98354 1.45201 4.95424C1.42271 4.92493 1.40625 4.88519 1.40625 4.84375C1.40625 4.80231 1.42271 4.76257 1.45201 4.73326C1.48132 4.70396 1.52106 4.6875 1.5625 4.6875ZM4.375 5.625H1.5625C1.52106 5.625 1.48132 5.60854 1.45201 5.57924C1.42271 5.54993 1.40625 5.51019 1.40625 5.46875C1.40625 5.42731 1.42271 5.38757 1.45201 5.35826C1.48132 5.32896 1.52106 5.3125 1.5625 5.3125H4.375C4.41644 5.3125 4.45618 5.32896 4.48549 5.35826C4.51479 5.38757 4.53125 5.42731 4.53125 5.46875C4.53125 5.51019 4.51479 5.54993 4.48549 5.57924C4.45618 5.60854 4.41644 5.625 4.375 5.625ZM1.25 7.17031H8.75C8.9157 7.17011 9.07455 7.10419 9.19171 6.98703C9.30888 6.86986 9.37479 6.71101 9.375 6.54531H0.625C0.625207 6.71101 0.691121 6.86986 0.808287 6.98703C0.925452 7.10419 1.0843 7.17011 1.25 7.17031ZM6.67344 8.17031C6.64364 8.14153 6.60392 8.12531 6.5625 8.125H5.78125V7.48281H4.13281V8.125H3.4375C3.39608 8.12531 3.35636 8.14153 3.32656 8.17031L2.85781 8.63906C2.82903 8.66886 2.81281 8.70858 2.8125 8.75V9.21875C2.81262 9.26015 2.82913 9.29982 2.8584 9.3291C2.88768 9.35837 2.92735 9.37488 2.96875 9.375H7.03125C7.07265 9.37488 7.11232 9.35837 7.1416 9.3291C7.17087 9.29982 7.18738 9.26015 7.1875 9.21875V8.75C7.18719 8.70858 7.17097 8.66886 7.14219 8.63906L6.67344 8.17031Z"/>
                    <path d="M2.65625 3.90625H7.34375C7.46796 3.90588 7.58697 3.85637 7.6748 3.76855C7.76262 3.68072 7.81213 3.56171 7.8125 3.4375V1.09375C7.81213 0.969544 7.76262 0.850531 7.6748 0.762703C7.58697 0.674876 7.46796 0.625371 7.34375 0.625H2.65625C2.53204 0.625371 2.41303 0.674876 2.3252 0.762703C2.23738 0.850531 2.18787 0.969544 2.1875 1.09375V3.4375C2.18787 3.56171 2.23738 3.68072 2.3252 3.76855C2.41303 3.85637 2.53204 3.90588 2.65625 3.90625ZM5.95625 1.8C5.95633 1.67571 6.00575 1.55652 6.09363 1.46864C6.18152 1.38075 6.30071 1.33133 6.425 1.33125H7.09063C7.13207 1.33125 7.17181 1.34771 7.20111 1.37701C7.23041 1.40632 7.24688 1.44606 7.24688 1.4875C7.24688 1.52894 7.23041 1.56868 7.20111 1.59799C7.17181 1.62729 7.13207 1.64375 7.09063 1.64375H6.425C6.3836 1.64387 6.34393 1.66038 6.31465 1.68965C6.28538 1.71893 6.26887 1.7586 6.26875 1.8V1.95625C6.26887 1.99765 6.28538 2.03732 6.31465 2.0666C6.34393 2.09587 6.3836 2.11238 6.425 2.1125H6.77813C6.90242 2.11258 7.0216 2.162 7.10949 2.24989C7.19738 2.33777 7.24679 2.45696 7.24688 2.58125V2.7375C7.2465 2.86171 7.197 2.98072 7.10917 3.06855C7.02134 3.15637 6.90233 3.20588 6.77813 3.20625H6.1125C6.07106 3.20625 6.03132 3.18979 6.00201 3.16049C5.97271 3.13118 5.95625 3.09144 5.95625 3.05C5.95625 3.00856 5.97271 2.96882 6.00201 2.93951C6.03132 2.91021 6.07106 2.89375 6.1125 2.89375H6.77813C6.81953 2.89363 6.8592 2.87712 6.88847 2.84785C6.91775 2.81857 6.93425 2.7789 6.93438 2.7375V2.58125C6.93425 2.53985 6.91775 2.50018 6.88847 2.4709C6.8592 2.44163 6.81953 2.42512 6.77813 2.425H6.425C6.30079 2.42463 6.18178 2.37512 6.09395 2.2873C6.00613 2.19947 5.95662 2.08046 5.95625 1.95625V1.8ZM4.35625 1.4875C4.35619 1.46696 4.36019 1.44662 4.36802 1.42763C4.37585 1.40865 4.38736 1.3914 4.40188 1.37688C4.4164 1.36236 4.43365 1.35085 4.45263 1.34302C4.47162 1.33519 4.49196 1.33119 4.5125 1.33125H5.175C5.23658 1.33117 5.29757 1.34324 5.35448 1.36676C5.41139 1.39029 5.4631 1.42482 5.50664 1.46836C5.55018 1.5119 5.58471 1.56361 5.60824 1.62052C5.63176 1.67743 5.64383 1.73842 5.64375 1.8V2.7375C5.64367 2.86179 5.59425 2.98098 5.50636 3.06886C5.41847 3.15675 5.29929 3.20617 5.175 3.20625H4.5125C4.49196 3.20631 4.47162 3.20231 4.45263 3.19448C4.43365 3.18665 4.4164 3.17514 4.40188 3.16062C4.38736 3.1461 4.37585 3.12885 4.36802 3.10987C4.36019 3.09088 4.35619 3.07054 4.35625 3.05V1.4875ZM2.75313 1.8C2.75321 1.67571 2.80262 1.55652 2.89051 1.46864C2.9784 1.38075 3.09758 1.33133 3.22188 1.33125H3.575C3.69929 1.33133 3.81847 1.38075 3.90636 1.46864C3.99425 1.55652 4.04367 1.67571 4.04375 1.8V3.05C4.04375 3.09144 4.02729 3.13118 3.99799 3.16049C3.96868 3.18979 3.92894 3.20625 3.8875 3.20625C3.84606 3.20625 3.80632 3.18979 3.77701 3.16049C3.74771 3.13118 3.73125 3.09144 3.73125 3.05V2.425H3.06563V3.05C3.06563 3.09144 3.04916 3.13118 3.01986 3.16049C2.99056 3.18979 2.95082 3.20625 2.90938 3.20625C2.86794 3.20625 2.82819 3.18979 2.79889 3.16049C2.76959 3.13118 2.75313 3.09144 2.75313 3.05V1.8Z"/>
                    <path d="M3.73203 1.79688C3.73191 1.75547 3.71541 1.7158 3.68613 1.68653C3.65685 1.65725 3.61718 1.64075 3.57578 1.64063H3.22266C3.18125 1.64075 3.14158 1.65725 3.11231 1.68653C3.08303 1.7158 3.06653 1.75547 3.06641 1.79688V2.10938H3.73203V1.79688ZM5.33203 2.73438V1.79688C5.33209 1.77634 5.32809 1.75599 5.32026 1.73701C5.31243 1.71802 5.30093 1.70077 5.2864 1.68625C5.27188 1.67173 5.25463 1.66022 5.23565 1.65239C5.21666 1.64456 5.19632 1.64056 5.17578 1.64063H4.66953V2.89063H5.17578C5.19632 2.89069 5.21666 2.88669 5.23565 2.87886C5.25463 2.87103 5.27188 2.85952 5.2864 2.845C5.30093 2.83048 5.31243 2.81323 5.32026 2.79424C5.32809 2.77526 5.33209 2.75491 5.33203 2.73438Z"/>
                    </g>
                    <defs>
                    <clipPath id="clip0_70_214">
                    <rect width="10" height="10"/>
                    </clipPath>
                    </defs>
                </svg>                        
                <p>Избранное</p>
            </div>
                <div class="blockdop" class:active={selectedView === "Stock"} on:keypress={() => {}} on:click={()=> onSelectedView ("Stock")}>
                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <g clip-path="url(#clip0_69_210)">
                        <path d="M9.86667 3.28228L5.17917 0.0531128C5.12584 0.0184498 5.0636 0 5 0C4.9364 0 4.87416 0.0184498 4.82083 0.0531128L0.133333 3.28228C0.05 3.34061 0 3.43645 0 3.54061V9.58228C0 9.81145 0.1875 9.99895 0.416667 9.99895H2.08333V5.31145C2.08333 5.13936 2.22417 4.99895 2.39583 4.99895H7.60417C7.77625 4.99895 7.91667 5.13936 7.91667 5.31145V9.99895H9.58333C9.8125 9.99895 10 9.81145 10 9.58228V3.54061C10 3.43645 9.95 3.34061 9.86667 3.28228Z"/>
                        <path d="M2.70703 7.29167H7.29036V8.33333H2.70703V7.29167ZM2.70703 8.95833H7.29036V10H2.70703V8.95833ZM2.70703 5.625H7.29036V6.66667H2.70703V5.625Z"/>
                        </g>
                        <defs>
                        <clipPath id="clip0_69_210">
                        <rect width="10" height="10"/>
                        </clipPath>
                        </defs>
                    </svg>                        
                    <p>Склад хранения</p>
                </div>
                <div class="blockdop" class:active={selectedView === 'MyAds'} on:keypress={() => {}} on:click={handleClick2}>
                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <g clip-path="url(#clip0_70_214)">
                        <path d="M8.75 1.01563H8.12031C8.12348 1.04155 8.12504 1.06764 8.125 1.09375V3.4375C8.12492 3.64467 8.04258 3.84334 7.89609 3.98984C7.74959 4.13633 7.55092 4.21867 7.34375 4.21875H2.65625C2.44908 4.21867 2.25041 4.13633 2.10391 3.98984C1.95742 3.84334 1.87508 3.64467 1.875 3.4375V1.09375C1.87496 1.06764 1.87652 1.04155 1.87969 1.01563H1.25C1.16792 1.0156 1.08664 1.03176 1.0108 1.06316C0.934961 1.09456 0.866053 1.1406 0.808013 1.19864C0.749972 1.25668 0.703935 1.32559 0.672534 1.40142C0.641132 1.47726 0.624979 1.55854 0.625 1.64062V6.23281H9.375V1.64062C9.37502 1.55854 9.35887 1.47726 9.32747 1.40142C9.29606 1.32559 9.25003 1.25668 9.19199 1.19864C9.13395 1.1406 9.06504 1.09456 8.9892 1.06316C8.91336 1.03176 8.83208 1.0156 8.75 1.01563ZM1.5625 4.6875H3.125C3.16644 4.6875 3.20618 4.70396 3.23549 4.73326C3.26479 4.76257 3.28125 4.80231 3.28125 4.84375C3.28125 4.88519 3.26479 4.92493 3.23549 4.95424C3.20618 4.98354 3.16644 5 3.125 5H1.5625C1.52106 5 1.48132 4.98354 1.45201 4.95424C1.42271 4.92493 1.40625 4.88519 1.40625 4.84375C1.40625 4.80231 1.42271 4.76257 1.45201 4.73326C1.48132 4.70396 1.52106 4.6875 1.5625 4.6875ZM4.375 5.625H1.5625C1.52106 5.625 1.48132 5.60854 1.45201 5.57924C1.42271 5.54993 1.40625 5.51019 1.40625 5.46875C1.40625 5.42731 1.42271 5.38757 1.45201 5.35826C1.48132 5.32896 1.52106 5.3125 1.5625 5.3125H4.375C4.41644 5.3125 4.45618 5.32896 4.48549 5.35826C4.51479 5.38757 4.53125 5.42731 4.53125 5.46875C4.53125 5.51019 4.51479 5.54993 4.48549 5.57924C4.45618 5.60854 4.41644 5.625 4.375 5.625ZM1.25 7.17031H8.75C8.9157 7.17011 9.07455 7.10419 9.19171 6.98703C9.30888 6.86986 9.37479 6.71101 9.375 6.54531H0.625C0.625207 6.71101 0.691121 6.86986 0.808287 6.98703C0.925452 7.10419 1.0843 7.17011 1.25 7.17031ZM6.67344 8.17031C6.64364 8.14153 6.60392 8.12531 6.5625 8.125H5.78125V7.48281H4.13281V8.125H3.4375C3.39608 8.12531 3.35636 8.14153 3.32656 8.17031L2.85781 8.63906C2.82903 8.66886 2.81281 8.70858 2.8125 8.75V9.21875C2.81262 9.26015 2.82913 9.29982 2.8584 9.3291C2.88768 9.35837 2.92735 9.37488 2.96875 9.375H7.03125C7.07265 9.37488 7.11232 9.35837 7.1416 9.3291C7.17087 9.29982 7.18738 9.26015 7.1875 9.21875V8.75C7.18719 8.70858 7.17097 8.66886 7.14219 8.63906L6.67344 8.17031Z"/>
                        <path d="M2.65625 3.90625H7.34375C7.46796 3.90588 7.58697 3.85637 7.6748 3.76855C7.76262 3.68072 7.81213 3.56171 7.8125 3.4375V1.09375C7.81213 0.969544 7.76262 0.850531 7.6748 0.762703C7.58697 0.674876 7.46796 0.625371 7.34375 0.625H2.65625C2.53204 0.625371 2.41303 0.674876 2.3252 0.762703C2.23738 0.850531 2.18787 0.969544 2.1875 1.09375V3.4375C2.18787 3.56171 2.23738 3.68072 2.3252 3.76855C2.41303 3.85637 2.53204 3.90588 2.65625 3.90625ZM5.95625 1.8C5.95633 1.67571 6.00575 1.55652 6.09363 1.46864C6.18152 1.38075 6.30071 1.33133 6.425 1.33125H7.09063C7.13207 1.33125 7.17181 1.34771 7.20111 1.37701C7.23041 1.40632 7.24688 1.44606 7.24688 1.4875C7.24688 1.52894 7.23041 1.56868 7.20111 1.59799C7.17181 1.62729 7.13207 1.64375 7.09063 1.64375H6.425C6.3836 1.64387 6.34393 1.66038 6.31465 1.68965C6.28538 1.71893 6.26887 1.7586 6.26875 1.8V1.95625C6.26887 1.99765 6.28538 2.03732 6.31465 2.0666C6.34393 2.09587 6.3836 2.11238 6.425 2.1125H6.77813C6.90242 2.11258 7.0216 2.162 7.10949 2.24989C7.19738 2.33777 7.24679 2.45696 7.24688 2.58125V2.7375C7.2465 2.86171 7.197 2.98072 7.10917 3.06855C7.02134 3.15637 6.90233 3.20588 6.77813 3.20625H6.1125C6.07106 3.20625 6.03132 3.18979 6.00201 3.16049C5.97271 3.13118 5.95625 3.09144 5.95625 3.05C5.95625 3.00856 5.97271 2.96882 6.00201 2.93951C6.03132 2.91021 6.07106 2.89375 6.1125 2.89375H6.77813C6.81953 2.89363 6.8592 2.87712 6.88847 2.84785C6.91775 2.81857 6.93425 2.7789 6.93438 2.7375V2.58125C6.93425 2.53985 6.91775 2.50018 6.88847 2.4709C6.8592 2.44163 6.81953 2.42512 6.77813 2.425H6.425C6.30079 2.42463 6.18178 2.37512 6.09395 2.2873C6.00613 2.19947 5.95662 2.08046 5.95625 1.95625V1.8ZM4.35625 1.4875C4.35619 1.46696 4.36019 1.44662 4.36802 1.42763C4.37585 1.40865 4.38736 1.3914 4.40188 1.37688C4.4164 1.36236 4.43365 1.35085 4.45263 1.34302C4.47162 1.33519 4.49196 1.33119 4.5125 1.33125H5.175C5.23658 1.33117 5.29757 1.34324 5.35448 1.36676C5.41139 1.39029 5.4631 1.42482 5.50664 1.46836C5.55018 1.5119 5.58471 1.56361 5.60824 1.62052C5.63176 1.67743 5.64383 1.73842 5.64375 1.8V2.7375C5.64367 2.86179 5.59425 2.98098 5.50636 3.06886C5.41847 3.15675 5.29929 3.20617 5.175 3.20625H4.5125C4.49196 3.20631 4.47162 3.20231 4.45263 3.19448C4.43365 3.18665 4.4164 3.17514 4.40188 3.16062C4.38736 3.1461 4.37585 3.12885 4.36802 3.10987C4.36019 3.09088 4.35619 3.07054 4.35625 3.05V1.4875ZM2.75313 1.8C2.75321 1.67571 2.80262 1.55652 2.89051 1.46864C2.9784 1.38075 3.09758 1.33133 3.22188 1.33125H3.575C3.69929 1.33133 3.81847 1.38075 3.90636 1.46864C3.99425 1.55652 4.04367 1.67571 4.04375 1.8V3.05C4.04375 3.09144 4.02729 3.13118 3.99799 3.16049C3.96868 3.18979 3.92894 3.20625 3.8875 3.20625C3.84606 3.20625 3.80632 3.18979 3.77701 3.16049C3.74771 3.13118 3.73125 3.09144 3.73125 3.05V2.425H3.06563V3.05C3.06563 3.09144 3.04916 3.13118 3.01986 3.16049C2.99056 3.18979 2.95082 3.20625 2.90938 3.20625C2.86794 3.20625 2.82819 3.18979 2.79889 3.16049C2.76959 3.13118 2.75313 3.09144 2.75313 3.05V1.8Z"/>
                        <path d="M3.73203 1.79688C3.73191 1.75547 3.71541 1.7158 3.68613 1.68653C3.65685 1.65725 3.61718 1.64075 3.57578 1.64063H3.22266C3.18125 1.64075 3.14158 1.65725 3.11231 1.68653C3.08303 1.7158 3.06653 1.75547 3.06641 1.79688V2.10938H3.73203V1.79688ZM5.33203 2.73438V1.79688C5.33209 1.77634 5.32809 1.75599 5.32026 1.73701C5.31243 1.71802 5.30093 1.70077 5.2864 1.68625C5.27188 1.67173 5.25463 1.66022 5.23565 1.65239C5.21666 1.64456 5.19632 1.64056 5.17578 1.64063H4.66953V2.89063H5.17578C5.19632 2.89069 5.21666 2.88669 5.23565 2.87886C5.25463 2.87103 5.27188 2.85952 5.2864 2.845C5.30093 2.83048 5.31243 2.81323 5.32026 2.79424C5.32809 2.77526 5.33209 2.75491 5.33203 2.73438Z"/>
                        </g>
                        <defs>
                        <clipPath id="clip0_70_214">
                        <rect width="10" height="10"/>
                        </clipPath>
                        </defs>
                    </svg>                        
                    <p>Мои объявления</p>
                </div>
                <div class="blockdop" class:active={selectedView === "HistoryBuyer"} on:keypress={() => {}} on:click={() => { onSelectedView("HistoryBuyer"); executeClient('client.purchase.history'); }}>
                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <g clip-path="url(#clip0_69_210)">
                        <path d="M9.86667 3.28228L5.17917 0.0531128C5.12584 0.0184498 5.0636 0 5 0C4.9364 0 4.87416 0.0184498 4.82083 0.0531128L0.133333 3.28228C0.05 3.34061 0 3.43645 0 3.54061V9.58228C0 9.81145 0.1875 9.99895 0.416667 9.99895H2.08333V5.31145C2.08333 5.13936 2.22417 4.99895 2.39583 4.99895H7.60417C7.77625 4.99895 7.91667 5.13936 7.91667 5.31145V9.99895H9.58333C9.8125 9.99895 10 9.81145 10 9.58228V3.54061C10 3.43645 9.95 3.34061 9.86667 3.28228Z"/>
                        <path d="M2.70703 7.29167H7.29036V8.33333H2.70703V7.29167ZM2.70703 8.95833H7.29036V10H2.70703V8.95833ZM2.70703 5.625H7.29036V6.66667H2.70703V5.625Z"/>
                        </g>
                        <defs>
                        <clipPath id="clip0_69_210">
                        <rect width="10" height="10"/>
                        </clipPath>
                        </defs>
                    </svg>                        
                    <p>История покупок</p>
                </div>
            </div>
            <div class="exit" on:keypress={() => {}} on:keypress={() => {}} on:click={() => onSelectedView("mainmenu")}>
                <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <g clip-path="url(#clip0_70_219)">
                    <path d="M9.375 8.125V1.875C9.375 1.54348 9.2433 1.22554 9.00888 0.991117C8.77446 0.756696 8.45652 0.625 8.125 0.625H1.875C1.54348 0.625 1.22554 0.756696 0.991117 0.991117C0.756696 1.22554 0.625 1.54348 0.625 1.875V8.125C0.625 8.45652 0.756696 8.77446 0.991117 9.00888C1.22554 9.2433 1.54348 9.375 1.875 9.375H8.125C8.45652 9.375 8.77446 9.2433 9.00888 9.00888C9.2433 8.77446 9.375 8.45652 9.375 8.125ZM6.47094 3.84156L7.40844 4.77906C7.46702 4.83766 7.49993 4.91714 7.49993 5C7.49993 5.08286 7.46702 5.16234 7.40844 5.22094L6.47094 6.15844C6.44211 6.18828 6.40763 6.21209 6.3695 6.22847C6.33138 6.24485 6.29037 6.25347 6.24888 6.25383C6.20738 6.25419 6.16623 6.24628 6.12783 6.23057C6.08942 6.21486 6.05453 6.19165 6.02519 6.16231C5.99585 6.13297 5.97264 6.09808 5.95693 6.05967C5.94122 6.02127 5.93331 5.98012 5.93367 5.93862C5.93403 5.89713 5.94265 5.85612 5.95903 5.818C5.97541 5.77987 5.99922 5.74539 6.02906 5.71656L6.43313 5.3125H4.375C4.29212 5.3125 4.21263 5.27958 4.15403 5.22097C4.09542 5.16237 4.0625 5.08288 4.0625 5C4.0625 4.91712 4.09542 4.83763 4.15403 4.77903C4.21263 4.72042 4.29212 4.6875 4.375 4.6875H6.43313L6.02906 4.28344C5.97214 4.2245 5.94064 4.14556 5.94135 4.06362C5.94206 3.98169 5.97493 3.90331 6.03287 3.84537C6.09081 3.78743 6.16919 3.75456 6.25112 3.75385C6.33306 3.75314 6.412 3.78464 6.47094 3.84156ZM2.8125 7.5C2.72962 7.5 2.65013 7.46708 2.59153 7.40847C2.53292 7.34987 2.5 7.27038 2.5 7.1875V2.8125C2.5 2.72962 2.53292 2.65013 2.59153 2.59153C2.65013 2.53292 2.72962 2.5 2.8125 2.5H3.75C3.83288 2.5 3.91237 2.53292 3.97097 2.59153C4.02958 2.65013 4.0625 2.72962 4.0625 2.8125C4.0625 2.89538 4.02958 2.97487 3.97097 3.03347C3.91237 3.09208 3.83288 3.125 3.75 3.125H3.125V6.875H3.75C3.83288 6.875 3.91237 6.90792 3.97097 6.96653C4.02958 7.02513 4.0625 7.10462 4.0625 7.1875C4.0625 7.27038 4.02958 7.34987 3.97097 7.40847C3.91237 7.46708 3.83288 7.5 3.75 7.5H2.8125Z"/>
                    </g>
                    <defs>
                    <clipPath id="clip0_70_219">
                    <rect width="10" height="10"/>
                    </clipPath>
                    </defs>
                </svg>                    
                <p>Выйти</p>
            </div>
        </div>
        <div class="rightmenu">
            <div class="headermenu">
                {#if selectedView === "Cloth"}
                    <div class="cataloglisttype">
                        <div class="blocktype" class:active={catlist} on:keypress on:click={opencatlisttype}>
                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <g clip-path="url(#clip0_122_2)">
                                <path d="M10.8525 10.3534L11.8966 11.3975C12.0345 11.5353 12.0345 11.7588 11.8966 11.8966C11.7588 12.0345 11.5353 12.0345 11.3975 11.8966L10.3534 10.8525C9.97402 11.1302 9.50616 11.2941 9 11.2941C7.73299 11.2941 6.70589 10.267 6.70589 9C6.70589 7.73299 7.73299 6.70589 9 6.70589C10.267 6.70589 11.2941 7.73299 11.2941 9C11.2941 9.50616 11.1302 9.97402 10.8525 10.3534ZM9 7.41176C8.12283 7.41176 7.41176 8.12283 7.41176 9C7.41176 9.87717 8.12283 10.5882 9 10.5882C9.87717 10.5882 10.5882 9.87717 10.5882 9C10.5882 8.12283 9.87717 7.41176 9 7.41176ZM0.705891 0H4.2353C4.62516 0 4.94119 0.316031 4.94119 0.705891V4.2353C4.94119 4.62516 4.62516 4.94119 4.2353 4.94119H0.705891C0.316031 4.94119 0 4.62516 0 4.2353V0.705891C0 0.316031 0.316031 0 0.705891 0ZM0.705891 6.70589H4.2353C4.62516 6.70589 4.94119 7.02192 4.94119 7.41178V10.9412C4.94119 11.331 4.62516 11.6471 4.2353 11.6471H0.705891C0.316031 11.6471 0 11.331 0 10.9412V7.41176C0 7.02192 0.316031 6.70589 0.705891 6.70589ZM7.41176 0H10.9412C11.331 0 11.6471 0.316031 11.6471 0.705891V4.2353C11.6471 4.62516 11.331 4.94119 10.9412 4.94119H7.41176C7.0219 4.94119 6.70587 4.62516 6.70587 4.2353V0.705891C6.70589 0.316031 7.02192 0 7.41176 0Z"/>
                                </g>
                                <defs>
                                <clipPath id="clip0_122_2">
                                <rect width="12" height="12" fill="white"/>
                                </clipPath>
                                </defs>
                            </svg>
                            {#if selecttypecat}                            
                                <p>{selecttypecat}</p>
                                {:else}
                                <p>Не выбрано</p>
                            {/if}
                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <g clip-path="url(#clip0_122_6)">
                                <path d="M11.6894 2.56167C11.2753 2.1466 10.6035 2.1466 10.1889 2.56167L6.00017 7.18501L1.81141 2.56167C1.39683 2.1466 0.725501 2.1466 0.310938 2.56167C-0.103646 2.97675 -0.103646 3.64907 0.310938 4.06414L5.18351 9.44271C5.40778 9.66698 5.70648 9.76588 6.00019 9.74741C6.29338 9.76588 6.59259 9.66698 6.81684 9.44271L11.6894 4.06414C12.1035 3.64907 12.1035 2.97676 11.6894 2.56167Z"/>
                                </g>
                                <defs>
                                <clipPath id="clip0_122_6">
                                <rect width="12" height="12" fill="white"/>
                                </clipPath>
                                </defs>
                            </svg>                            
                        </div>
                        <ul class:active={catlist}>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat (false)}>Не выбрано</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Маска")}>Маска</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Перчатки")}>Перчатки</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Наушники")}>Наушники</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Штаны")}>Штаны</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Сумка")}>Сумка</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Обувь")}>Обувь</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Аксессуар")}>Аксессуар</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Нижняя одежда")}>Нижняя одежда</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Бронежилет")}>Бронежилет</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Украшения")}>Украшения</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Верхняя одежда")}>Верхняя одежда</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Головной убор")}>Головной убор</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Очки")}>Очки</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Браслет")}>Браслет</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectTypeCat ("Часы")}>Часы</li>
                        </ul>
                    </div>
                    <div class="cataloglisttype">
                        <div class="blocktype" class:active={genderlist} on:keypress on:click={opengenerlist}>
                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <g clip-path="url(#clip0_130_10)">
                                <path d="M6.67049 7.21764C6.44108 7.1647 6.24696 7.05882 6.05284 6.91764C5.6999 6.65293 5.47049 6.24705 5.41755 5.80587C5.96461 6.12352 6.40578 6.61764 6.67049 7.21764ZM5.85873 8.64705C5.80578 9.40587 5.34696 10.0941 4.58814 10.4118C3.54696 10.8529 2.32931 10.3412 1.90578 9.29999C1.46461 8.25882 1.97637 7.04117 3.01755 6.59999C3.31755 6.47646 3.61755 6.42352 3.91755 6.44117C3.88226 6.28235 3.84696 6.14117 3.82931 5.9647C3.81167 5.75293 3.79402 5.55882 3.81167 5.34705C3.5999 5.34705 3.40578 5.3647 3.19402 5.41764L2.80578 4.49999L3.26461 4.30587C3.52931 4.19999 3.67049 3.88235 3.54696 3.59999C3.42343 3.31764 3.10578 3.19411 2.84108 3.31764L2.38226 3.51176L2.1352 2.9294C2.01167 2.61176 1.64108 2.47058 1.34108 2.59411C1.02343 2.71764 0.882255 3.07058 1.00578 3.38823L1.2352 3.97058L0.758726 4.1647C0.49402 4.27058 0.352844 4.58823 0.476373 4.87058C0.599902 5.15293 0.899902 5.27646 1.18226 5.15293L1.65873 4.95882L2.04696 5.87646C0.846961 6.70587 0.317549 8.29411 0.917549 9.70587C1.58814 11.3118 3.42343 12.0706 5.02931 11.4C6.10578 10.9412 6.81167 9.95293 6.9352 8.87646C6.56461 8.85882 6.19402 8.77058 5.85873 8.64705Z"/>
                                <path d="M11.541 2.92941L11.2587 0.758821C11.241 0.635292 11.1881 0.529409 11.0822 0.458821C10.994 0.388233 10.8704 0.352939 10.7469 0.370586L8.55866 0.635292C8.3116 0.670586 8.13513 0.899998 8.17042 1.14706C8.20572 1.39412 8.43513 1.57059 8.68219 1.53529L9.58219 1.42941L8.47042 2.85882C7.19984 2.22353 5.6116 2.54117 4.7116 3.70588C3.68807 5.02941 3.91748 6.93529 5.24101 7.95882C6.56454 8.98235 8.47042 8.75294 9.49395 7.42941C10.394 6.2647 10.3234 4.64117 9.38807 3.58235C9.47631 3.47647 10.5351 2.1 10.4998 2.15294L10.6057 3.05294C10.641 3.3 10.8704 3.47647 11.1175 3.44117C11.3822 3.42353 11.5587 3.19412 11.541 2.92941ZM8.68219 6.79412C8.0116 7.65882 6.75866 7.81764 5.89395 7.14706C5.02925 6.47647 4.87042 5.22353 5.54101 4.35882C6.2116 3.49412 7.46454 3.33529 8.32925 4.00588C9.19395 4.67647 9.35278 5.92941 8.68219 6.79412Z"/>
                                </g>
                                <defs>
                                <clipPath id="clip0_130_10">
                                <rect width="12" height="12" fill="white"/>
                                </clipPath>
                                </defs>
                            </svg>                                
                            {#if selectgender}                            
                                <p>Мужской</p>
                                {:else}
                                <p>Женский</p>
                            {/if}
                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <g clip-path="url(#clip0_122_6)">
                                <path d="M11.6894 2.56167C11.2753 2.1466 10.6035 2.1466 10.1889 2.56167L6.00017 7.18501L1.81141 2.56167C1.39683 2.1466 0.725501 2.1466 0.310938 2.56167C-0.103646 2.97675 -0.103646 3.64907 0.310938 4.06414L5.18351 9.44271C5.40778 9.66698 5.70648 9.76588 6.00019 9.74741C6.29338 9.76588 6.59259 9.66698 6.81684 9.44271L11.6894 4.06414C12.1035 3.64907 12.1035 2.97676 11.6894 2.56167Z"/>
                                </g>
                                <defs>
                                <clipPath id="clip0_122_6">
                                <rect width="12" height="12" fill="white"/>
                                </clipPath>
                                </defs>
                            </svg>                            
                        </div>
                        <ul class:active={genderlist}>
                            <li on:keypress={() => {}} on:click={()=> onSelectGender (true)}>Мужской</li>
                            <li on:keypress={() => {}} on:click={()=> onSelectGender (false)}>Женский</li>
                        </ul>
                    </div>
                    <div class="cataloglisttype">
                        <div class="blocktype" on:keypress on:click={togglePriceFilter}>
                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <g clip-path="url(#clip0_130_15)">
                                <path d="M10.8621 2.338H1.13788C0.988418 2.33813 0.840397 2.30878 0.702288 2.25164C0.564179 2.1945 0.438691 2.11069 0.333005 2.00501C0.227319 1.89932 0.143509 1.77383 0.0863692 1.63572C0.0292296 1.49761 -0.000117729 1.34959 6.25548e-06 1.20013C-0.000117729 1.05067 0.0292296 0.902647 0.0863692 0.764538C0.143509 0.626429 0.227319 0.500941 0.333005 0.395255C0.438691 0.289569 0.564179 0.205759 0.702288 0.148619C0.840397 0.0914796 0.988418 0.0621323 1.13788 0.0622563H10.8621C11.0116 0.0621323 11.1596 0.0914796 11.2977 0.148619C11.4358 0.205759 11.5613 0.289569 11.667 0.395255C11.7727 0.500941 11.8565 0.626429 11.9136 0.764538C11.9708 0.902647 12.0001 1.05067 12 1.20013C12.0001 1.34959 11.9708 1.49761 11.9136 1.63572C11.8565 1.77383 11.7727 1.89932 11.667 2.00501C11.5613 2.11069 11.4358 2.1945 11.2977 2.25164C11.1596 2.30878 11.0116 2.33813 10.8621 2.338ZM8.30922 6.00145C8.30947 5.85186 8.28022 5.7037 8.22315 5.56543C8.16607 5.42715 8.0823 5.30149 7.97661 5.19563C7.87093 5.08977 7.7454 5.00579 7.60723 4.94849C7.46905 4.89118 7.32093 4.86169 7.17135 4.86169H1.13788C0.988294 4.86169 0.840175 4.89118 0.701999 4.94849C0.563823 5.00579 0.438301 5.08977 0.332614 5.19563C0.226928 5.30149 0.143153 5.42715 0.08608 5.56543C0.0290075 5.7037 -0.00024161 5.85186 6.25548e-06 6.00145C0.000256148 6.30307 0.120249 6.59225 0.333615 6.80544C0.546981 7.01863 0.836261 7.13838 1.13788 7.13838H7.17135C7.47297 7.13838 7.76225 7.01863 7.97561 6.80544C8.18898 6.59225 8.30897 6.30307 8.30922 6.00145ZM8.30922 10.8009C8.30934 10.6514 8.28 10.5034 8.22286 10.3653C8.16572 10.2272 8.08191 10.1017 7.97622 9.99601C7.87054 9.89032 7.74505 9.80651 7.60694 9.74937C7.46883 9.69223 7.32081 9.66289 7.17135 9.66301H1.13788C0.988497 9.66289 0.840554 9.6922 0.702506 9.74928C0.564458 9.80636 0.439013 9.89009 0.333339 9.99568C0.227665 10.1013 0.143835 10.2266 0.0866401 10.3646C0.029445 10.5026 6.20412e-06 10.6506 6.25548e-06 10.7999C-0.000490318 10.9496 0.0285821 11.098 0.0855548 11.2364C0.142528 11.3748 0.226279 11.5007 0.332002 11.6066C0.437725 11.7126 0.563339 11.7967 0.701633 11.854C0.839927 11.9113 0.988179 11.9408 1.13788 11.9406H7.17135C7.32105 11.9408 7.4693 11.9113 7.60759 11.854C7.74589 11.7967 7.8715 11.7126 7.97723 11.6066C8.08295 11.5007 8.1667 11.3748 8.22367 11.2364C8.28065 11.098 8.30972 10.9496 8.30922 10.7999V10.8009Z"/>
                                </g>
                                <defs>
                                <clipPath id="clip0_130_15">
                                <rect width="12" height="12" fill="white"/>
                                </clipPath>
                                </defs>
                            </svg>                                
                            {#if pricefilter}                            
                                <p>По возрастанию цены</p>
                                {:else}
                                <p>По убыванию цены</p>
                            {/if}
                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <g clip-path="url(#clip0_122_6)">
                                <path d="M11.6894 2.56167C11.2753 2.1466 10.6035 2.1466 10.1889 2.56167L6.00017 7.18501L1.81141 2.56167C1.39683 2.1466 0.725501 2.1466 0.310938 2.56167C-0.103646 2.97675 -0.103646 3.64907 0.310938 4.06414L5.18351 9.44271C5.40778 9.66698 5.70648 9.76588 6.00019 9.74741C6.29338 9.76588 6.59259 9.66698 6.81684 9.44271L11.6894 4.06414C12.1035 3.64907 12.1035 2.97676 11.6894 2.56167Z"/>
                                </g>
                                <defs>
                                <clipPath id="clip0_122_6">
                                <rect width="12" height="12" fill="white"/>
                                </clipPath>
                                </defs>
                            </svg>                            
                        </div>
                    </div>
                {/if}
                <div class="money">
                    <div class="nal">
                        <p id="targetMoney">${format("money", userData.Money)}</p>
                        <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M14 5.6592C14 5.46714 13.9237 5.28296 13.7879 5.14715C13.6521 5.01135 13.4679 4.93506 13.2759 4.93506H0.724138C0.532085 4.93506 0.347897 5.01135 0.212095 5.14715C0.0762929 5.28296 0 5.46714 0 5.6592V11.9351C0 12.1271 0.0762929 12.3113 0.212095 12.4471C0.347897 12.5829 0.532085 12.6592 0.724138 12.6592H13.2759C13.4679 12.6592 13.6521 12.5829 13.7879 12.4471C13.9237 12.3113 14 12.1271 14 11.9351V5.6592ZM0.965517 10.4868C0.965517 10.5508 0.990948 10.6122 1.03622 10.6575C1.08148 10.7027 1.14288 10.7282 1.2069 10.7282C1.39895 10.7282 1.58314 10.8045 1.71894 10.9403C1.85474 11.0761 1.93103 11.2602 1.93103 11.4523C1.93103 11.5163 1.95647 11.5777 2.00173 11.623C2.047 11.6682 2.1084 11.6937 2.17241 11.6937H11.8276C11.8916 11.6937 11.953 11.6682 11.9983 11.623C12.0435 11.5777 12.069 11.5163 12.069 11.4523C12.069 11.2602 12.1453 11.0761 12.2811 10.9403C12.4169 10.8045 12.601 10.7282 12.7931 10.7282C12.8571 10.7282 12.9185 10.7027 12.9638 10.6575C13.0091 10.6122 13.0345 10.5508 13.0345 10.4868V7.10747C13.0345 7.04345 13.0091 6.98206 12.9638 6.93679C12.9185 6.89152 12.8571 6.86609 12.7931 6.86609C12.601 6.86609 12.4169 6.7898 12.2811 6.654C12.1453 6.5182 12.069 6.33401 12.069 6.14196C12.069 6.07794 12.0435 6.01654 11.9983 5.97127C11.953 5.92601 11.8916 5.90058 11.8276 5.90058H2.17241C2.1084 5.90058 2.047 5.92601 2.00173 5.97127C1.95647 6.01654 1.93103 6.07794 1.93103 6.14196C1.93103 6.33401 1.85474 6.5182 1.71894 6.654C1.58314 6.7898 1.39895 6.86609 1.2069 6.86609C1.14288 6.86609 1.08148 6.89152 1.03622 6.93679C0.990948 6.98206 0.965517 7.04345 0.965517 7.10747V10.4868Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M1.44824 10.2695V7.32468C1.68009 7.27717 1.89289 7.16264 2.06024 6.99529C2.22758 6.82795 2.34211 6.61515 2.38962 6.3833H11.6103C11.6578 6.61515 11.7723 6.82795 11.9397 6.99529C12.107 7.16264 12.3198 7.27717 12.5517 7.32468V10.2695C12.3198 10.317 12.107 10.4315 11.9397 10.5989C11.7723 10.7662 11.6578 10.979 11.6103 11.2109H2.38962C2.34211 10.979 2.22758 10.7662 2.06024 10.5989C1.89289 10.4315 1.68009 10.317 1.44824 10.2695ZM7.00045 6.86485C6.48823 6.86517 5.9971 7.06881 5.63493 7.43102C5.27276 7.79323 5.06919 8.2844 5.06893 8.79661C5.06919 9.3088 5.27277 9.79994 5.63494 10.1621C5.99712 10.5243 6.48826 10.7279 7.00045 10.7281C7.51266 10.7279 8.00383 10.5243 8.36604 10.1621C8.72825 9.79996 8.93189 9.30883 8.93221 8.79661C8.93195 8.28436 8.72835 7.79315 8.36613 7.43093C8.00391 7.06871 7.5127 6.86511 7.00045 6.86485Z"></path>
                            <path d="M7.00052 10.2454C7.80064 10.2454 8.44928 9.59679 8.44928 8.79666C8.44928 7.99653 7.80064 7.3479 7.00052 7.3479C6.20039 7.3479 5.55176 7.99653 5.55176 8.79666C5.55176 9.59679 6.20039 10.2454 7.00052 10.2454Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M4.47122 4.45208L10.6102 2.80708C10.6408 2.79877 10.6728 2.79659 10.7043 2.80068C10.7357 2.80477 10.7661 2.81504 10.7936 2.8309C10.821 2.84676 10.8451 2.8679 10.8644 2.8931C10.8837 2.9183 10.8978 2.94706 10.9059 2.97773C10.9305 3.0696 10.973 3.15572 11.0308 3.23118C11.0887 3.30663 11.1609 3.36995 11.2432 3.41751C11.3256 3.46508 11.4165 3.49595 11.5108 3.50838C11.6051 3.52081 11.7009 3.51454 11.7927 3.48994C11.8546 3.47349 11.9204 3.48221 11.9758 3.51419C12.0313 3.54618 12.0717 3.59882 12.0884 3.6606L12.3006 4.45208H13.2318L12.5997 2.09236C12.575 2.00049 12.5326 1.91437 12.4747 1.83892C12.4168 1.76347 12.3446 1.70017 12.2622 1.65262C12.1798 1.60508 12.0889 1.57423 11.9946 1.56184C11.9003 1.54944 11.8045 1.55575 11.7126 1.58039L0.995117 4.45208H4.47122Z"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M6.33618 4.45249L10.5253 3.33008C10.6311 3.54176 10.7968 3.71768 11.0018 3.836C11.2067 3.95431 11.4419 4.0098 11.6781 3.99556L11.8005 4.45249H6.33618Z"></path>
                        </svg>
                    </div>
                    <div class="bank">
                        <p>${format("money", userData.Bank)}</p>
                        <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <g clip-path="url(#clip0_21_344)">
                            <g clip-path="url(#clip1_21_344)">
                            <path d="M0 3.1501C0 2.87162 0.110625 2.60455 0.307538 2.40764C0.504451 2.21072 0.771523 2.1001 1.05 2.1001H12.95C13.2285 2.1001 13.4955 2.21072 13.6925 2.40764C13.8894 2.60455 14 2.87162 14 3.1501V4.2001H0V3.1501Z" fill-opacity="0.3"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M0 5.6001V10.8501C0 11.1286 0.110625 11.3956 0.307538 11.5926C0.504451 11.7895 0.771523 11.9001 1.05 11.9001H12.95C13.2285 11.9001 13.4955 11.7895 13.6925 11.5926C13.8894 11.3956 14 11.1286 14 10.8501V5.6001H0ZM4.9 8.4001H1.4V7.0001H4.9V8.4001Z" fill-opacity="0.3"></path>
                            </g>
                            </g>
                            <defs>
                            <clipPath id="clip0_21_344">
                            <rect width="14" height="14"></rect>
                            </clipPath>
                            <clipPath id="clip1_21_344">
                            <rect width="14" height="14"></rect>
                            </clipPath>
                            </defs>
                        </svg>
                    </div>
                </div>
                <div class="createbtn" on:keypress={() => {}} on:click={()=> onSelectedView ("Create")}>
                    <svg width="15" height="15" viewBox="0 0 15 15" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <g clip-path="url(#clip0_70_228)">
                        <path d="M7.5 0.625C6.14026 0.625 4.81105 1.02821 3.68046 1.78365C2.54987 2.53908 1.66868 3.61281 1.14833 4.86905C0.627979 6.12529 0.491831 7.50763 0.757104 8.84125C1.02238 10.1749 1.67716 11.3999 2.63864 12.3614C3.60013 13.3228 4.82514 13.9776 6.15876 14.2429C7.49238 14.5082 8.87471 14.372 10.131 13.8517C11.3872 13.3313 12.4609 12.4501 13.2164 11.3195C13.9718 10.189 14.375 8.85975 14.375 7.5C14.375 5.67664 13.6507 3.92795 12.3614 2.63864C11.0721 1.34933 9.32337 0.625 7.5 0.625ZM10.625 8.125H8.125V10.625C8.125 10.7908 8.05915 10.9497 7.94194 11.0669C7.82473 11.1842 7.66576 11.25 7.5 11.25C7.33424 11.25 7.17527 11.1842 7.05806 11.0669C6.94085 10.9497 6.875 10.7908 6.875 10.625V8.125H4.375C4.20924 8.125 4.05027 8.05915 3.93306 7.94194C3.81585 7.82473 3.75 7.66576 3.75 7.5C3.75 7.33424 3.81585 7.17527 3.93306 7.05806C4.05027 6.94085 4.20924 6.875 4.375 6.875H6.875V4.375C6.875 4.20924 6.94085 4.05027 7.05806 3.93306C7.17527 3.81585 7.33424 3.75 7.5 3.75C7.66576 3.75 7.82473 3.81585 7.94194 3.93306C8.05915 4.05027 8.125 4.20924 8.125 4.375V6.875H10.625C10.7908 6.875 10.9497 6.94085 11.0669 7.05806C11.1842 7.17527 11.25 7.33424 11.25 7.5C11.25 7.66576 11.1842 7.82473 11.0669 7.94194C10.9497 8.05915 10.7908 8.125 10.625 8.125Z"/>
                        </g>
                        <defs>
                        <clipPath id="clip0_70_228">
                        <rect width="15" height="15"/>
                        </clipPath>
                        </defs>
                    </svg>                        
                    <p>Создать</p>
                </div>
                <div class="avatarka">
                    <img src="https://cdn.gta5aqua.eu/cdn/cloud/cloud/img/marketplace/avatar.png" alt=""/>
                </div>
            </div>
            <div class="bgblocks">
                {#if tovarselect}
                    {#each tovarselect as item}
                        <div class="blockadsselect animate">
                            <div class="leftblocks">
                                <!-- <div class="headblocks" style="background-image: url({getPng(item, itemsInfo[item.ItemID])});"> -->
                                    <div class="headblocks" 
     style="background-image: url({item.Type === 'Car' ? `https://cdn.gta5aqua.eu/cdn/cloud/cloud/inventoryItems/vehicle/${item.ItemData}.png` : getPng(item, itemsInfo[item.ItemID])});">
                                    <div class="likebtn" class:true={item.Likeme} on:keypress={() => {}} on:click={(e) => {e.stopPropagation();item.Likeme = !item.Likeme;item.Like += item.Likeme ? 1 : -1;}}>
                                        <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                            <g clip-path="url(#clip0_145_3)">
                                            <path d="M6 11.3313C1.4028 7.70476 0 6.02935 0 4.10277C0 2.21577 1.34534 0.668823 3.1875 0.668823C4.4659 0.668823 5.41446 1.45391 6 2.56761C6.58552 1.45396 7.53408 0.668823 8.8125 0.668823C10.6549 0.668823 12 2.21603 12 4.10277C12 5.86346 10.9323 7.44067 6 11.3313Z"></path>
                                            </g>
                                            <defs>
                                            <clipPath id="clip0_145_3">
                                            <rect width="12" height="12" fill="white"></rect>
                                            </clipPath>
                                            </defs>
                                        </svg>
                                    </div>
                                </div>
                                <div class="blockcomment">
                                    <h1>Комментарий:</h1>
                                    <p>{item.Coment}</p>
                                </div>
                                {#if item.Type === "Car"}
                                    <div class="testdrive">
                                        <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                                            <g clip-path="url(#clip0_181_2)">
                                            <path d="M5 5.58594C5.1618 5.58594 5.29297 5.45477 5.29297 5.29297C5.29297 5.13117 5.1618 5 5 5C4.8382 5 4.70703 5.13117 4.70703 5.29297C4.70703 5.45477 4.8382 5.58594 5 5.58594Z"></path>
                                            <path d="M5 0C2.24691 0 0 2.24705 0 5C0 7.75314 2.24705 10 5 10C7.75313 10 10 7.75295 10 5C10 2.24691 7.75295 0 5 0ZM5 1.19141C6.90084 1.19141 8.48084 2.59117 8.76352 4.41406H7.74752C7.10334 4.41406 6.49131 4.15557 6.06836 3.70486C5.49023 3.08873 4.50982 3.08854 3.93164 3.70484C3.50869 4.15557 2.89666 4.41406 2.25246 4.41406H1.23648C1.51916 2.59117 3.09916 1.19141 5 1.19141ZM5 6.17188C4.51539 6.17188 4.12109 5.77762 4.12109 5.29297C4.12109 4.80832 4.51539 4.41406 5 4.41406C5.48465 4.41406 5.87891 4.80832 5.87891 5.29297C5.87891 5.77762 5.48465 6.17188 5 6.17188ZM1.45352 6.38861C1.78887 6.25705 2.03102 6.17188 2.36328 6.17188C3.43141 6.17188 4.26209 7.12371 4.10119 8.19316H4.10051C4.07665 8.3561 4.02993 8.51486 3.96174 8.66475C2.8141 8.33916 1.88537 7.48775 1.45352 6.38861ZM6.0385 8.66467C5.97017 8.51484 5.92338 8.3561 5.89949 8.19316H5.89881C5.71133 6.94697 6.86172 5.91871 8.05416 6.22176C8.17986 6.25371 8.33717 6.30652 8.54647 6.38863C8.11465 7.48768 7.18602 8.33904 6.0385 8.66467Z"></path>
                                            </g>
                                            <defs>
                                            <clipPath id="clip0_181_2">
                                            <rect width="10" height="10" fill="white"></rect>
                                            </clipPath>
                                            </defs>
                                        </svg>
                                        <p>Тест-драйв транспорта</p>
                                    </div>
                                {/if}
                            </div>
                            <div class="rightblocks">
                                <div class="headselect">
                                    {#if item.Type === "Business" || item.Type === "Car" || item.Type === "House"}
                                    <h2>{item.ItemID}</h2>
                                        {:else}
                                        <h2>{itemsInfo [item.ItemID].Name}</h2>
                                    {/if}
                                    <h2>${item.Price}</h2>
                                </div>
                                <div class="doprightinfo">
                                    <p>Дата объявления: <span>{item.SellTime}</span></p>
                                    <div class="dopi">
                                        <span>
                                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                <g clip-path="url(#clip0_145_3)">
                                                <path d="M6 11.3313C1.4028 7.70476 0 6.02935 0 4.10277C0 2.21577 1.34534 0.668823 3.1875 0.668823C4.4659 0.668823 5.41446 1.45391 6 2.56761C6.58552 1.45396 7.53408 0.668823 8.8125 0.668823C10.6549 0.668823 12 2.21603 12 4.10277C12 5.86346 10.9323 7.44067 6 11.3313Z"></path>
                                                </g>
                                                <defs>
                                                <clipPath id="clip0_145_3">
                                                <rect width="12" height="12" fill="white"></rect>
                                                </clipPath>
                                                </defs>
                                            </svg>
                                            <p>{item.Like}</p>
                                        </span>
                                        <span>
                                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                <g clip-path="url(#clip0_148_8)">
                                                <path d="M6 2.42346C3.70727 2.42346 1.62811 3.67783 0.0938938 5.71527C-0.0312979 5.88219 -0.0312979 6.11539 0.0938938 6.28231C1.62811 8.3222 3.70727 9.57658 6 9.57658C8.29273 9.57658 10.3719 8.3222 11.9061 6.28477C12.0313 6.11785 12.0313 5.88465 11.9061 5.71772C10.3719 3.67783 8.29273 2.42346 6 2.42346ZM6.16447 8.51858C4.64253 8.61432 3.3857 7.35995 3.48144 5.83555C3.55999 4.57872 4.57871 3.56001 5.83553 3.48146C7.35747 3.38572 8.6143 4.64009 8.51856 6.16449C8.43756 7.41886 7.41884 8.43758 6.16447 8.51858ZM6.08837 7.35504C5.26849 7.40659 4.59098 6.73153 4.64498 5.91165C4.68671 5.23414 5.23658 4.68673 5.91408 4.64255C6.73397 4.591 7.41148 5.26605 7.35747 6.08594C7.31329 6.7659 6.76342 7.3133 6.08837 7.35504Z"/>
                                                </g>
                                                <defs>
                                                <clipPath id="clip0_148_8">
                                                <rect width="12" height="12" fill="white"/>
                                                </clipPath>
                                                </defs>
                                            </svg>                                    
                                            <p>{item.View}</p>
                                        </span>
                                    </div>
                                </div>
                                <div class="doprightinfo">
                                    {#if item.Type === "Business" || item.Type === "Car" || item.Type === "House"}
                                        <p>Тип имущества: <span>{item.Type}</span></p>
                                        {:else}
                                        <p>Тип имущества: <span>{itemsInfo [item.ItemID].Type}</span></p>
                                        <p>Тип: <span>{itemsInfo [item.ItemID].Name}</span></p>
                                    {/if}
                                </div>
                                <div class="contactinfo">
                                    <div class="btnbuytovar" on:keypress on:click={pay}>
                                        <svg width="7" height="7" viewBox="0 0 7 7" fill="none" xmlns="http://www.w3.org/2000/svg">
                                            <g clip-path="url(#clip0_88_11)">
                                            <path fill-rule="evenodd" clip-rule="evenodd" d="M3.52239 2.29547C3.50911 2.29627 3.49579 2.29635 3.4825 2.29569C3.44016 2.29699 3.398 2.30184 3.35647 2.31019C3.25881 2.32985 3.16133 2.36973 3.08361 2.43292C2.9918 2.50756 2.942 2.61064 2.94778 2.73014C2.953 2.83776 3.00594 2.91352 3.094 2.97099C3.22551 3.05684 3.40787 3.10038 3.5623 3.12575C3.831 3.16985 4.10863 3.2422 4.34369 3.3841C4.65262 3.57062 4.84217 3.84167 4.88631 4.20537C4.89066 4.24121 4.89256 4.27757 4.89341 4.31364C4.90149 4.65306 4.7548 4.93475 4.48778 5.13736C4.30899 5.27302 4.08931 5.35994 3.86853 5.40431V5.52427C3.86853 5.72763 3.70362 5.89256 3.50026 5.89256C3.29692 5.89256 3.13201 5.72765 3.13201 5.52431V5.39708C2.95833 5.35721 2.79088 5.28868 2.64239 5.18978C2.37725 5.01319 2.19419 4.75904 2.1171 4.44846C2.09377 4.35475 2.10844 4.25561 2.15791 4.17267C2.18282 4.13072 2.21584 4.09416 2.25504 4.06512C2.29423 4.03608 2.33883 4.01514 2.38621 4.00352C2.48016 3.98031 2.57948 3.9952 2.66249 4.04496C2.70422 4.06987 2.7406 4.10281 2.76951 4.14188C2.79843 4.18094 2.8193 4.22535 2.83094 4.27254C2.86281 4.40122 2.93918 4.50399 3.04866 4.57691C3.17428 4.66055 3.32909 4.69982 3.47888 4.70446C3.486 4.70405 3.49314 4.70382 3.50027 4.70382C3.50904 4.70382 3.51781 4.70415 3.52655 4.70477L3.53393 4.70464C3.56982 4.70401 3.60635 4.70024 3.64197 4.69592C3.77811 4.6794 3.93385 4.63643 4.04424 4.55268C4.11742 4.49714 4.16138 4.42496 4.15915 4.33095C4.15885 4.31845 4.15697 4.30466 4.15546 4.29226C4.1401 4.16559 4.07023 4.07858 3.96371 4.01428C3.81407 3.92394 3.61516 3.87927 3.44403 3.85118C3.18462 3.8086 2.91549 3.7319 2.69344 3.58694C2.39922 3.39488 2.23092 3.12104 2.21365 2.76495C2.20143 2.513 2.26953 2.27313 2.4204 2.0702C2.47786 1.99291 2.54536 1.92356 2.62005 1.86283C2.76899 1.74174 2.94637 1.65698 3.13199 1.60874V1.47566C3.13199 1.27232 3.2969 1.10741 3.50025 1.10741C3.70359 1.10741 3.86851 1.27232 3.86851 1.47566V1.60387L3.87157 1.60465C4.29 1.71072 4.61412 1.98689 4.78153 2.38573C4.85989 2.57238 4.7711 2.7894 4.58445 2.86769C4.3978 2.94599 4.18085 2.85723 4.10252 2.67061C4.02668 2.48991 3.88221 2.36631 3.69258 2.31826C3.6369 2.30424 3.5798 2.29659 3.52239 2.29547ZM3.5 0.21875C1.68782 0.21875 0.21875 1.68782 0.21875 3.5C0.21875 5.31218 1.68782 6.78125 3.5 6.78125C5.31218 6.78125 6.78125 5.31218 6.78125 3.5C6.78125 1.68782 5.31218 0.21875 3.5 0.21875Z"/>
                                            </g>
                                            <defs>
                                            <clipPath id="clip0_88_11">
                                            <rect width="7" height="7" fill="white"/>
                                            </clipPath>
                                            </defs>
                                        </svg>                                        
                                        <p>Начать сделку</p>
                                    </div>
                                    <div class="btncall">
                                        <svg width="7" height="7" viewBox="0 0 7 7" fill="none" xmlns="http://www.w3.org/2000/svg">
                                            <g clip-path="url(#clip0_88_14)">
                                            <path d="M5.32179 4.63064C5.0931 4.40486 4.8076 4.40486 4.58036 4.63064C4.40702 4.80252 4.23368 4.9744 4.06326 5.1492C4.01664 5.19727 3.97731 5.20747 3.92051 5.17542C3.80834 5.11424 3.6889 5.06472 3.58111 4.99771C3.07857 4.68162 2.6576 4.27522 2.28471 3.81784C2.09971 3.5906 1.93511 3.34734 1.82004 3.0735C1.79673 3.01815 1.8011 2.98173 1.84626 2.93657C2.0196 2.76906 2.18857 2.59718 2.35899 2.4253C2.59642 2.18641 2.59642 1.90673 2.35754 1.66639C2.22207 1.52947 2.0866 1.39546 1.95114 1.25853C1.8113 1.11869 1.67292 0.977401 1.53163 0.839021C1.30293 0.616156 1.01743 0.616156 0.790199 0.840478C0.615403 1.01236 0.44789 1.18861 0.27018 1.35758C0.105581 1.51344 0.0225525 1.70426 0.00507291 1.92713C-0.0226031 2.28983 0.0662515 2.63214 0.191522 2.96571C0.44789 3.65615 0.838268 4.26939 1.31167 4.83166C1.95114 5.59202 2.71441 6.19361 3.60733 6.62768C4.00936 6.82287 4.42596 6.97291 4.87897 6.99767C5.19069 7.01515 5.46162 6.93649 5.67866 6.69323C5.82724 6.52718 5.99475 6.37569 6.15207 6.21691C6.38513 5.98094 6.38659 5.69544 6.15498 5.46238C5.87822 5.18416 5.6 4.9074 5.32179 4.63064ZM5.04357 3.4697L5.58107 3.37793C5.49658 2.88414 5.26352 2.43695 4.90956 2.08153C4.5352 1.70717 4.0618 1.4712 3.54032 1.39837L3.46458 1.93878C3.86807 1.99559 4.23514 2.17767 4.52501 2.46754C4.79886 2.74139 4.97802 3.08806 5.04357 3.4697ZM5.88405 1.13326C5.26352 0.512735 4.4784 0.120901 3.6117 0L3.53595 0.540411C4.28466 0.645289 4.96346 0.984685 5.4995 1.51927C6.00786 2.02763 6.34143 2.67001 6.46233 3.37648L6.99983 3.28471C6.85854 2.46608 6.47253 1.7232 5.88405 1.13326Z"/>
                                            </g>
                                            <defs>
                                            <clipPath id="clip0_88_14">
                                            <rect width="7" height="7" fill="white"/>
                                            </clipPath>
                                            </defs>
                                        </svg>                                        
                                    </div>
                                    <div class="btnsms">
                                        <svg width="7" height="7" viewBox="0 0 7 7" fill="none" xmlns="http://www.w3.org/2000/svg">
                                            <path d="M6.5625 1.96875V5.03125C6.5625 5.2053 6.49336 5.37222 6.37029 5.49529C6.24722 5.61836 6.0803 5.6875 5.90625 5.6875H1.09375C0.919702 5.6875 0.752782 5.61836 0.629711 5.49529C0.50664 5.37222 0.4375 5.2053 0.4375 5.03125V1.96875C0.43821 1.89394 0.452285 1.81986 0.479063 1.75L3.13688 3.52188C3.24449 3.59336 3.37081 3.6315 3.5 3.6315C3.62919 3.6315 3.75551 3.59336 3.86312 3.52188L6.52094 1.75C6.54771 1.81986 6.56179 1.89394 6.5625 1.96875ZM3.62031 3.15656L6.24531 1.40656C6.14296 1.34493 6.02573 1.31241 5.90625 1.3125H1.09375C0.974811 1.31346 0.858369 1.34673 0.756875 1.40875L3.38188 3.15875C3.41757 3.18149 3.4591 3.19339 3.50142 3.193C3.54374 3.19261 3.58504 3.17995 3.62031 3.15656Z"/>
                                        </svg>                                        
                                    </div>
                                    <div class="userinfodop">
                                        <p>{item.sim}</p>
                                        <span>Тел. номер</span>
                                    </div>
                                    <div class="userinfodop">
                                        <p>{item.Player}</p>
                                        <span>Static: {item.UUID}</span>
                                    </div>
                                </div>
                                {#if item.Type === "Car"}
                                    <div class="vehinfo">
                                        <h1>Технический тюнинг:</h1>
                                        <div class="vilist">
                                            <div class="blockha">
                                                <h1>Двигатель</h1>
                                                <p>
                                                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                        <path d="M9.21875 4.53125H8.59375C8.55231 4.53125 8.51257 4.54771 8.48326 4.57701C8.45396 4.60632 8.4375 4.64606 8.4375 4.6875V5.15625H8.125V4.21875C8.125 4.17731 8.10854 4.13757 8.07924 4.10826C8.04993 4.07896 8.01019 4.0625 7.96875 4.0625H7.58359L7.005 3.19453C6.99073 3.17314 6.97139 3.1556 6.94872 3.14347C6.92604 3.13134 6.90072 3.125 6.875 3.125H5.46875V2.8125H5.9375C5.97894 2.8125 6.01868 2.79604 6.04799 2.76674C6.07729 2.73743 6.09375 2.69769 6.09375 2.65625V2.03125C6.09375 1.98981 6.07729 1.95007 6.04799 1.92076C6.01868 1.89146 5.97894 1.875 5.9375 1.875H4.0625C4.02106 1.875 3.98132 1.89146 3.95201 1.92076C3.92271 1.95007 3.90625 1.98981 3.90625 2.03125V2.65625C3.90625 2.69769 3.92271 2.73743 3.95201 2.76674C3.98132 2.79604 4.02106 2.8125 4.0625 2.8125H4.53125V3.125H3.4375C3.41178 3.125 3.38646 3.13134 3.36378 3.14347C3.34111 3.1556 3.32177 3.17314 3.3075 3.19453L2.72891 4.0625H2.03125C1.98981 4.0625 1.95007 4.07896 1.92076 4.10826C1.89146 4.13757 1.875 4.17731 1.875 4.21875V5.3125H1.5625V4.84375C1.5625 4.80231 1.54604 4.76257 1.51674 4.73326C1.48743 4.70396 1.44769 4.6875 1.40625 4.6875H0.78125C0.73981 4.6875 0.700067 4.70396 0.670765 4.73326C0.641462 4.76257 0.625 4.80231 0.625 4.84375V6.71875C0.625 6.76019 0.641462 6.79993 0.670765 6.82924C0.700067 6.85854 0.73981 6.875 0.78125 6.875H1.40625C1.44769 6.875 1.48743 6.85854 1.51674 6.82924C1.54604 6.79993 1.5625 6.76019 1.5625 6.71875V6.25H1.875V7.34375C1.875 7.38519 1.89146 7.42493 1.92076 7.45424C1.95007 7.48354 1.98981 7.5 2.03125 7.5H3.21656L3.79578 8.07922C3.82508 8.10852 3.86481 8.12499 3.90625 8.125H7.34375C7.38519 8.12499 7.42492 8.10852 7.45422 8.07922L8.07922 7.45422C8.10852 7.42492 8.12499 7.38519 8.125 7.34375V6.40625H8.4375V6.875C8.4375 6.91644 8.45396 6.95618 8.48326 6.98549C8.51257 7.01479 8.55231 7.03125 8.59375 7.03125H9.21875C9.26019 7.03125 9.29993 7.01479 9.32924 6.98549C9.35854 6.95618 9.375 6.91644 9.375 6.875V4.6875C9.375 4.64606 9.35854 4.60632 9.32924 4.57701C9.29993 4.54771 9.26019 4.53125 9.21875 4.53125Z"/>
                                                    </svg>                                                        
                                                    {item.Tuning[0]} ур.
                                                </p>
                                            </div>
                                            <div class="blockha">
                                                <h1>Тормоза</h1>
                                                <p>
                                                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                        <g clip-path="url(#clip0_184_26)">
                                                        <path d="M6.43541 5.29297C6.38529 4.94727 6.25146 4.63119 6.05098 4.36348L5.65707 4.75738L5.24279 4.34312L5.6367 3.9492C5.36898 3.74871 5.05291 3.61488 4.70721 3.56477V4.12109H4.12127V3.56477C3.77557 3.61488 3.45949 3.74871 3.19178 3.9492L3.58568 4.34311L3.17143 4.75738L2.7775 4.36348C2.57701 4.63119 2.44318 4.94727 2.39307 5.29297H2.94939V5.87891H2.39307C2.44318 6.22461 2.57701 6.54068 2.7775 6.8084L3.17141 6.41449L3.58568 6.82875L3.19178 7.22268C3.45949 7.42316 3.77557 7.55699 4.12127 7.60711V7.05078H4.70721V7.60711C5.05291 7.55699 5.36898 7.42316 5.6367 7.22268L5.24279 6.82877L5.65705 6.41449L6.05098 6.8084C6.25146 6.54068 6.38529 6.22461 6.43541 5.87891H5.87908V5.29297H6.43541ZM4.41424 6.46484C3.92961 6.46484 3.53533 6.07055 3.53533 5.58594C3.53533 5.10133 3.92963 4.70703 4.41424 4.70703C4.89885 4.70703 5.29314 5.10133 5.29314 5.58594C5.29314 6.07055 4.89885 6.46484 4.41424 6.46484ZM8.11639 4.70703H10.0002C9.85291 2.19482 7.80535 0.147266 5.29314 0V1.88379C6.69016 2.2148 7.78537 3.31002 8.11639 4.70703Z"/>
                                                        <path d="M4.41406 5.29297C4.2524 5.29297 4.12109 5.42428 4.12109 5.58594C4.12109 5.7476 4.2524 5.87891 4.41406 5.87891C4.57572 5.87891 4.70703 5.7476 4.70703 5.58594C4.70703 5.42428 4.57572 5.29297 4.41406 5.29297Z"/>
                                                        <path d="M7.629 5.29297L7.58781 5.04859C7.36008 3.69965 6.30035 2.63992 4.95141 2.41219L4.70703 2.37098V1.21211C4.60914 1.20566 4.51148 1.19141 4.41406 1.19141C1.99082 1.19141 0 3.1627 0 5.58594C0 8.00918 1.99082 10 4.41406 10C6.8373 10 8.80859 8.00918 8.80859 5.58594C8.80859 5.48852 8.79434 5.39086 8.78791 5.29297H7.629ZM4.41406 8.22266C2.96014 8.22266 1.77734 7.03986 1.77734 5.58594C1.77734 4.13201 2.96014 2.94922 4.41406 2.94922C5.86799 2.94922 7.05078 4.13201 7.05078 5.58594C7.05078 7.03986 5.86799 8.22266 4.41406 8.22266Z"/>
                                                        </g>
                                                        <defs>
                                                        <clipPath id="clip0_184_26">
                                                        <rect width="10" height="10" fill="white"/>
                                                        </clipPath>
                                                        </defs>
                                                    </svg>                                                                                                               
                                                    {item.Tuning[1]} ур.
                                                </p>
                                            </div>
                                            <div class="blockha">
                                                <h1>Трансмиссия</h1>
                                                <p>
                                                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                        <g clip-path="url(#clip0_184_22)">
                                                        <path d="M8.00781 0.892395C7.72537 0.872348 7.44615 0.96262 7.2289 1.14422C7.01165 1.32583 6.87329 1.58461 6.84293 1.86613C6.81257 2.14766 6.89258 2.42999 7.06612 2.65373C7.23966 2.87748 7.49321 3.0252 7.77344 3.06583V4.76583H5.23438V3.06583C5.49778 3.00805 5.73056 2.85499 5.888 2.63604C6.04544 2.4171 6.11645 2.14772 6.08738 1.87962C6.05832 1.61151 5.93124 1.3636 5.73054 1.18348C5.52984 1.00336 5.26967 0.903739 5 0.903739C4.73033 0.903739 4.47017 1.00336 4.26947 1.18348C4.06877 1.3636 3.94169 1.61151 3.91262 1.87962C3.88356 2.14772 3.95457 2.4171 4.11201 2.63604C4.26945 2.85499 4.50222 3.00805 4.76563 3.06583V4.76583H2.22657V3.06583C2.48997 3.00805 2.72275 2.85499 2.88019 2.63604C3.03763 2.4171 3.10863 2.14772 3.07957 1.87962C3.05051 1.61151 2.92342 1.3636 2.72273 1.18348C2.52203 1.00336 2.26186 0.903739 1.99219 0.903739C1.72252 0.903739 1.46235 1.00336 1.26165 1.18348C1.06096 1.3636 0.933873 1.61151 0.90481 1.87962C0.875748 2.14772 0.946754 2.4171 1.10419 2.63604C1.26163 2.85499 1.49441 3.00805 1.75782 3.06583V6.93458C1.49441 6.99237 1.26163 7.14543 1.10419 7.36437C0.946754 7.58331 0.875748 7.8527 0.90481 8.1208C0.933873 8.3889 1.06096 8.63681 1.26165 8.81693C1.46235 8.99705 1.72252 9.09668 1.99219 9.09668C2.26186 9.09668 2.52203 8.99705 2.72273 8.81693C2.92342 8.63681 3.05051 8.3889 3.07957 8.1208C3.10863 7.8527 3.03763 7.58331 2.88019 7.36437C2.72275 7.14543 2.48997 6.99237 2.22657 6.93458V5.23458H4.76563V6.93458C4.50222 6.99237 4.26945 7.14543 4.11201 7.36437C3.95457 7.58331 3.88356 7.8527 3.91262 8.1208C3.94169 8.3889 4.06877 8.63681 4.26947 8.81693C4.47017 8.99705 4.73033 9.09668 5 9.09668C5.26967 9.09668 5.52984 8.99705 5.73054 8.81693C5.93124 8.63681 6.05832 8.3889 6.08738 8.1208C6.11645 7.8527 6.04544 7.58331 5.888 7.36437C5.73056 7.14543 5.49778 6.99237 5.23438 6.93458V5.23458H8.00781C8.06997 5.23458 8.12959 5.20989 8.17354 5.16594C8.2175 5.12198 8.24219 5.06237 8.24219 5.00021V3.06583C8.52242 3.0252 8.77597 2.87748 8.94951 2.65373C9.12305 2.42999 9.20306 2.14766 9.1727 1.86613C9.14234 1.58461 9.00398 1.32583 8.78673 1.14422C8.56948 0.96262 8.29026 0.872348 8.00781 0.892395Z"/>
                                                        </g>
                                                        <defs>
                                                        <clipPath id="clip0_184_22">
                                                        <rect width="10" height="10" fill="white"/>
                                                        </clipPath>
                                                        </defs>
                                                    </svg>                                                                                                               
                                                    {item.Tuning[2]} ур.
                                                </p>
                                            </div>
                                            <div class="blockha">
                                                <h1>Подвеска</h1>
                                                <p>
                                                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                        <g clip-path="url(#clip0_184_18)">
                                                        <path d="M9.6207 0.379726C8.90119 -0.33982 7.6846 0.0193276 7.44829 0.985655L7.30538 0.842745C7.18323 0.720595 6.98494 0.721259 6.86345 0.842745L6.16882 1.53737C6.04697 1.65943 6.04697 1.85725 6.16882 1.9793L6.41098 2.22146L6.15832 2.47411L5.91617 2.23196C5.79415 2.10995 5.59633 2.10995 5.47429 2.23196C5.35228 2.35398 5.35228 2.55182 5.47429 2.67383C6.1366 3.33612 6.10612 3.30661 6.10807 3.30761C6.11409 3.3139 5.13981 2.86105 5.07902 2.84533C4.76969 2.7647 4.55866 3.14763 4.77971 3.36844L5.41356 4.0023C4.36994 3.52791 4.4082 3.53601 4.32715 3.53064C4.06518 3.51301 3.90001 3.80791 4.05071 4.02171C4.07387 4.05473 4.03606 4.01401 4.71899 4.69694C3.69978 4.23367 3.74729 4.25437 3.74534 4.25437C3.4763 4.13066 3.20073 4.4086 3.33093 4.67433C3.36083 4.73534 3.37151 4.73862 3.63266 4.99977L3.37996 5.25247L3.13781 5.01032C3.01576 4.88826 2.81794 4.88826 2.69588 5.01032L2.00125 5.70494C1.8792 5.827 1.8792 6.02482 2.00125 6.14687L2.04148 6.1871L1.11837 7.42228C0.0699677 7.56698 -0.380027 8.8592 0.380588 9.61981C1.14304 10.3823 2.43387 9.92731 2.57813 8.88203L3.8133 7.95892C3.87042 8.01604 3.93694 8.09054 4.07459 8.09054C4.15739 8.09054 4.23687 8.05773 4.29546 7.99915L4.99009 7.30452C5.11214 7.18247 5.11214 6.98464 4.99009 6.86259L4.74793 6.62044L5.00063 6.36774L5.24278 6.60989C5.36494 6.73202 5.56221 6.73198 5.68471 6.60989C5.80657 6.48784 5.80657 6.29002 5.68471 6.16796C5.13362 5.6171 5.27737 5.76087 5.05103 5.53428C6.09415 6.00842 6.04878 5.99371 6.11272 6.00314C6.4033 6.04579 6.57924 5.70582 6.39561 5.49154C6.38069 5.47406 6.42596 5.52015 5.74537 4.83956C6.81912 5.32763 6.76903 5.3208 6.8805 5.3109C7.10799 5.29049 7.23654 5.04121 7.12365 4.8444C7.09356 4.79189 7.11961 4.82462 6.43996 4.14495C7.48323 4.61916 7.43808 4.60451 7.50176 4.61391C7.7037 4.64396 7.87583 4.47641 7.85868 4.27854C7.84689 4.13989 7.78231 4.09808 7.52629 3.84206L7.77895 3.5894L8.0211 3.83156C8.14274 3.9532 8.34105 3.95353 8.46303 3.83156L9.15766 3.13693C9.27971 3.01488 9.27971 2.81705 9.15766 2.695L9.01475 2.55209C9.99537 2.31228 10.3301 1.08916 9.6207 0.379726ZM1.76984 9.17789C1.50849 9.43923 1.0849 9.44027 0.822517 9.17789C0.560113 8.91546 0.561167 8.49191 0.822517 8.23056C1.08361 7.96946 1.50855 7.96946 1.76984 8.23056C2.03094 8.49185 2.03094 8.91679 1.76984 9.17789ZM9.17881 1.7689C8.91761 2.03006 8.49265 2.03006 8.23148 1.7689C7.97031 1.50773 7.97031 1.08275 8.23148 0.821577C8.49328 0.559778 8.91697 0.559778 9.17881 0.821577C9.44058 1.08336 9.44062 1.50706 9.17881 1.7689Z"/>
                                                        </g>
                                                        <defs>
                                                        <clipPath id="clip0_184_18">
                                                        <rect width="10" height="10" fill="white"/>
                                                        </clipPath>
                                                        </defs>
                                                    </svg>                                                                                                              
                                                    {item.Tuning[3]} ур.
                                                </p>
                                            </div>
                                            <div class="blockha">
                                                <h1>Турбонадув</h1>
                                                <p>
                                                    <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                        <g clip-path="url(#clip0_184_11)">
                                                        <path d="M0 6.76045V9.70695C0 9.86875 0.131172 9.99992 0.292969 9.99992H2.65723C2.81902 9.99992 2.9502 9.86875 2.9502 9.70695V9.19518C1.67623 8.80436 0.617441 7.91729 0 6.76045ZM3.18141 6.40637C3.4172 6.55297 3.6773 6.65623 3.94943 6.71127C3.52559 6.29914 3.33859 5.66184 3.54617 5.04225C3.45268 4.91362 3.38914 4.76573 3.3602 4.60938C2.61256 4.91908 2.50266 5.94932 3.18141 6.40637Z"/>
                                                        <path d="M7.20873 3.53516C7.31195 3.8626 7.35471 4.21996 7.3426 4.48785L7.3425 4.49145C7.34238 4.49391 7.34234 4.49637 7.34223 4.49881C7.29701 6.08311 5.99381 7.34361 4.41406 7.34361C2.78729 7.34361 1.48367 6.01615 1.48367 4.41416C1.48367 2.80768 2.7915 1.48471 4.41406 1.48471C5.47086 1.48471 6.42965 2.0516 6.95016 2.94922H8.22266V0H4.41406C1.98014 0 0 1.98014 0 4.41406C0 6.84799 1.98014 8.82812 4.41406 8.82812C6.84799 8.82812 8.82812 6.84799 8.82812 4.41406C8.82812 4.11553 8.79863 3.82203 8.74053 3.53516H7.20873Z"/>
                                                        <path d="M2.07031 4.41416C2.07031 4.67516 2.11324 4.92631 2.19234 5.16098C2.3452 4.55578 2.82857 4.1007 3.43512 3.97762C3.50028 3.83234 3.59683 3.70332 3.71783 3.59982C3.54504 3.46736 3.32918 3.3884 3.09512 3.3884C2.53547 3.3884 2.07031 3.84125 2.07031 4.41416ZM9.7068 0H8.80836V2.94922H9.7068C9.86859 2.94922 9.99977 2.81805 9.99977 2.65625V0.292969C9.99977 0.131172 9.86859 0 9.7068 0ZM5.28172 3.786C5.3752 3.91462 5.43873 4.06252 5.46768 4.21887C6.21947 3.9074 6.3217 2.87701 5.64766 2.42262C5.41136 2.27551 5.15061 2.17195 4.87777 2.11686C5.3085 2.53531 5.48684 3.17377 5.28172 3.786ZM6.75662 4.47104C6.7632 4.19635 6.72234 3.92594 6.63564 3.66836C6.48641 4.25314 6.02102 4.72404 5.39197 4.85191C5.32681 4.99669 5.23047 5.12527 5.10982 5.22848C5.75861 5.72574 6.71139 5.29436 6.75662 4.47104ZM5.53016 6.47432C5.77105 6.34308 5.98722 6.17083 6.16893 5.96531C5.57422 6.13287 4.93811 5.94705 4.52541 5.48035C4.36674 5.49702 4.20635 5.47795 4.05602 5.42453C3.95006 6.23031 4.79445 6.84103 5.53016 6.47432ZM4.30227 3.34797C4.46093 3.33131 4.62131 3.35038 4.77164 3.40379C4.87895 2.58783 4.02568 1.99096 3.29814 2.35367C3.057 2.48494 2.84063 2.6573 2.65877 2.86299C3.25348 2.69545 3.88957 2.88127 4.30227 3.34797Z"/>
                                                        <path d="M4.4143 4.90037C4.68275 4.90037 4.90037 4.68275 4.90037 4.4143C4.90037 4.14585 4.68275 3.92822 4.4143 3.92822C4.14585 3.92822 3.92822 4.14585 3.92822 4.4143C3.92822 4.68275 4.14585 4.90037 4.4143 4.90037Z"/>
                                                        </g>
                                                        <defs>
                                                        <clipPath id="clip0_184_11">
                                                        <rect width="10" height="10" fill="white"/>
                                                        </clipPath>
                                                        </defs>
                                                    </svg>                                                                                                            
                                                    {item.Tuning[4]} ур.
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                {/if}
                            </div>
                        </div>
                    {/each}
                    {:else if selectedHouse}
                        <div class="blockadads animate" >
                            <h1>Обложка объявления</h1>
                            <div class="blockinfoadads">
                                <p>Стандартная обложка</p>
                                <div class="obloads">
                                    <img class="house" src="http://gta5dev.online/gta5dev/house/house%20{selectCharData.houseId}.png" alt="">               
                                </div>
                            </div>
                            <h1>Категория объявления</h1>
                            <div class="blockinfoadads">
                                <p>Недвижимость</p>
                            </div>
                            <h1>Комментарий</h1>
                            <textarea class="comment" bind:value={texthouse}></textarea>
                            <h1>Введите стоимость продажи</h1>
                            <input class="price" bind:value={pricehouse}>
                            <div class="btncreate" on:keypress={() => {}} on:click={Housepay}>
                                <p>Разместить объявления</p>
                            </div>
                        </div>
                    {:else if selectedBiz}
                        <div class="blockadads animate" >
                            <h1>Обложка объявления</h1>
                            <div class="blockinfoadads">
                                <p>Стандартная обложка</p>
                                <div class="obloads">
                                    <img class="house" src="https://cdn.gta5aqua.eu/cdn/cloud/cloud/img/business/{selectCharData.BizId}.jpg" alt="">                
                                </div>
                            </div>
                            <h1>Категория объявления</h1>
                            <div class="blockinfoadads">
                                <p>Бизнес</p>
                            </div>
                            <h1>Комментарий</h1>
                            <textarea class="comment" bind:value={textbiz}></textarea>
                            <h1>Введите стоимость продажи</h1>
                            <input class="price" bind:value={pricebiz}>
                            <div class="btncreate" on:keypress={() => {}} on:click={Bizpay}>
                                <p>Разместить объявления</p>
                            </div>
                        </div>
                    {:else if selectedCarsView}
                        {#each selectedCars as item}
                            <div class="blockadads animate" >
                                <h1>Обложка объявления</h1>
                                <div class="blockinfoadads">
                                    <p>Стандартная обложка</p>
                                    <div class="obloads">
                                        <img class="house" src="{document.cloud}inventoryItems/vehicle/{item[1]}.png" alt="">                 
                                    </div>
                                </div>
                                <h1>Категория объявления</h1>
                                <div class="blockinfoadads">
                                    <p>Автомобиль</p>
                                </div>
                                <h1>Комментарий</h1>
                                <textarea class="comment" bind:value={textcars}></textarea>
                                <h1>Введите стоимость продажи</h1>
                                <input class="price" bind:value={pricecars}>
                                <div class="btncreate" on:keypress={() => {}} on:click={Carspay}>
                                    <p>Разместить объявления</p>
                                </div>
                            </div>
                        {/each}
                    {:else if selectedItemsView}
                        {#each selectedItems as item}
                            <div class="blockadads animate" >
                                <h1>Обложка объявления</h1>
                                <div class="blockinfoadads">
                                    <p>Стандартная обложка</p>
                                    <div class="obloads">
                                        <img src="{getPng1(item, itemsInfo[item.ItemId])}" alt=""/>               
                                    </div>
                                </div>
                                <h1>Категория объявления</h1>
                                <div class="blockinfoadads">
                                    <p>{itemsInfo [item.ItemId].Type}</p>
                                </div>
                                <h1>Комментарий</h1>
                                <textarea class="comment" bind:value={textitems}></textarea>
                                <h1>Введите стоимость продажи</h1>
                                <input class="price" bind:value={priceitems}>
                                <div class="btncreate" on:keypress={() => {}} on:click={Itemspay}>
                                    <p>Разместить объявления</p>
                                </div>
                            </div>
                        {/each}
                    {:else}
                        {#if !isLoad}
                            <div></div>
                        {:else}
                        <svelte:component this={views[selectedView]} {pricefilter} {selectgender} {selecttypecat} {onSelectedItem} {onSelectedHouse} {onSelectedBiz} {onSelectedCars} {selectCharData} {carsList} {selectitem} {itemstovar} {itemliststock} {onSelectedView}/>
                        {/if}
                    {/if}
            </div>
        </div>
    </div>
</div>