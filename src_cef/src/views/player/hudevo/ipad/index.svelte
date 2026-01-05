<script>
    import { fly } from 'svelte/transition';

    import { onDestroy } from 'svelte';

    import { onMount } from 'svelte';
    import { setGroup, executeClientAsyncToGroup, executeClient, executeClientToGroup } from '@api/rage'
    import {addListernEvent} from "@api/functions";
    executeClient ("client.phone.cars.load");
    executeClient ("client.gta5devmenucars");
    addListernEvent("phoneCarsLoad", true);

    import {currentPage, selectedImage, selectedImageFunc, selectNumber} from './stores'

    setGroup (".phone.");

    const isipadCall = () => {
        executeClientAsyncToGroup("isCall").then((result) => {
            if (result)
                currentPage.set("callView");
            else if ($currentPage === "callView")
                currentPage.set("mainmenu");
        });
    }

    isipadCall ();
    addListernEvent ("isipadCall", isipadCall)

//    import './main.sass';
    import './main.css';

    import mainmenu from './components/mainmenu.svelte'
    import Table from "./components/fractions/index.svelte";
    import orgcreate from "./components/create/index.svelte";
    import armorManager from "./components/armorManager/index.svelte";
    import activityWar from "./components/fractions/elements/main/activityWar/index.svelte";
    import AirdropInfo from "./components/fractions/elements/main/AirdropInfo/index.svelte";
    import auction from './components/auction/index.svelte'
    import CaptureTablet from "./components/CaptureTablet/index.svelte";


    import './assets/fonts/fonts/style.css'
    import './assets/fonts/smiles/style.css'


    import router from "@router";

    const views = {
        mainmenu,
        Fractions: Table,
        Organization: Table,
        orgcreate,
        armorManager,
        activityWar,
        AirdropInfo,
        auction,
        CaptureTablet
    }

    let isLoad = true;

    let selectedView = "mainmenu"

    onMount(async () => {
        isLoad = false;
    });

    const onSelectedView = (view) => selectedView = view;

    const onKeyUp = (event) => {
        if (!$router.opacity)
            return;

        const { keyCode } = event;

        const isCamera = $router.popup === "PopupCamera";

        if(keyCode == 27 && !isCamera) {
            executeClientToGroup ("close")
        }
    }

    onDestroy(() => {
        currentPage.set("mainmenu");
        selectNumber.set(null);
        selectedImage.set(false);
        selectedImageFunc.set(false);
    });


    const onMain = () => {
        currentPage.set("mainmenu")
        selectNumber.set(null)
    }

</script>

<svelte:window on:keyup={onKeyUp} />

<div class="gta5devpad">
    <div class="menupad">
        <div class="btnback" on:keypress={() => {}} on:keypress={() => {}} on:click={() => onSelectedView("mainmenu")}></div>
        <svelte:component this={views[selectedView]} {onSelectedView} {selectedView} />
    </div>
</div>