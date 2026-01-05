<script>
    //import { translateText } from 'lang'
    import { accountData, accountIsSession } from '@store/account'
    import './main.sass';
    import { storeSettings } from '@store/settings'
    import { executeClient } from '@api/rage'
    import InputBlock from './input_item.svelte';
    import ListButton from './listbutton.svelte';
    import InputCustom from '@components/input/index.svelte'

    let replacements = [
        { word: 'Main', replacement: 'Настройки персонажа' },
        { word: 'Hud', replacement: 'Настройки худа' },
        { word: 'Chat', replacement: 'Настройки чата' },
        { word: 'Sound', replacement: 'Настройки игры и звуков' },
        { word: 'Pricel', replacement: 'Настройки прицела' },
        { word: 'Acc', replacement: 'Настройки аккаунта' },
        { word: 'Language', replacement: 'Язык' },
    ];

    let SettingsList = {
        WalkStyle: {
            type: "WalkStyle",
            title: ('Основные'),
            categorie: "Main",
            selectId: $storeSettings.WalkStyle,
            name: ('Стиль походки'),
            desc: ('Настройка стиля походки, который будет использовать при ходьбе ваш персонаж.'),
            list: [
                ('Стандартная'),
                ('Стремительный'),
                ('Уверенный'),
                ('Подшофе'),
                ('Вразвалку'),
                ('Грустный'),
                ('Женственный'),
                ('Громила'),
                ('Непринужденная'),
                ('Ковбой'),
                ('Гэнгстерская'),
                ('Пританцовывая'),
                ('Бегунья'),
                ('Важная'),
                ('Подвыпивший'),
                ('Дворник'),
                ('Женская'),
                ('Широкий'),
                ('Женская 2'),
                ('Широкий 2'),
                ('Подвыпивший 2'),
                ('Опасный'),
                ('Важная'),
                ('Напуганная'),
                ('Дерзкая'),
            ]
        },
        FacialEmotion: {
            type: "FacialEmotion",
            categorie: "Main",
            selectId: $storeSettings.FacialEmotion,
            name: ('Лицевая эмоция'),
            desc: ('Настройка эмоции на лице, с которой будет ходить ваш персонаж.'),
            list: [
                ('Стандартная'),
                ('Презрение'),
                ('Хмурость'),
                ('Подшофе'),
                ('Веселье'),
                ('Удивление'),
                ('Злость'),
                ('Спать'),
                ('Без сознания'),
                ('Электрический'),
                ('Есть'),
                ('Пить'),
                ('Дуться'),
                ('Кашель'),
                ('Шок 1'),
                ('Шок 2'),
                ('Напряженный 1'),
                ('Напряженный 2'),
                ('Боль 1'),
                ('Боль 2'),
                ('Боль 3'),
                ('Курить 1'),
                ('Курить 2'),
                ('Курить 3'),
            ]
        },
        Deaf: {
            type: "Deaf",
            categorie: "Main",
            toggled: $storeSettings.Deaf,
            name: ('Я не слышу'),
            desc: ('Настройка, которая выключает у вас звуки других игроков. Другие игроки видят у вас над головой статус Я не слышу'),
        },
        TagsHead: {
            type: "TagsHead",
            categorie: "Main",
            toggled: $storeSettings.TagsHead,
            name: ('Теги над головой'),
            desc: ('Настройка, которая отключает всю информацию над головой у других персонажей.'),
        },
        //hud
        HudToggled: {
            type: "HudToggled",
            title: ('Настройка худа'),
            categorie: "Hud",
            toggled: $storeSettings.HudToggled,
            name: ('Худ'),
            desc: ('Настройка, которая отвечает за отображение худа.'),
        },
        HudStats: {
            type: "HudStats",
            categorie: "Hud",
            toggled: $storeSettings.HudStats,
            name: ('Статистика'),
            desc: ('Настройка, которая отвечает за отображение статистики в худе.'),
        },
        HudSpeed: {
            type: "HudSpeed",
            categorie: "Hud",
            toggled: $storeSettings.HudSpeed,
            name: ('Спидометр'),
            desc: ('Настройка, которая отвечает за отображение спидометра в худе.'),
        },
        HudLocation: {
            type: "HudLocation",
            categorie: "Hud",
            toggled: $storeSettings.HudLocation,
            name: ('Локация'),
            desc: ('Настройка, которая отвечает за отображение текущей локации в худе.'),
        },
        HudKey: {
            type: "HudKey",
            categorie: "Hud",
            toggled: $storeSettings.HudKey,
            name: ('Горячие клавиши'),
            desc: ('Настройка, которая отвечает за отображение горячих клавишей в худе.'),
        },
        HudMap: {
            type: "HudMap",
            categorie: "Hud",
            toggled: $storeSettings.HudMap,
            name: ('Карта'),
            desc: ('Настройка, которая отвечает за отображение карты в худе.'),
        },
        HudCompass: {
            type: "HudCompass",
            categorie: "Hud",
            toggled: $storeSettings.HudCompass,
            name: ('Компас'),
            desc: ('Настройка, которая отвечает за отображение компаса в худе.'),
        },
        /*CircleVehicle: {
            type: "CircleVehicle",
            toggled: $storeSettings.CircleVehicle,
            name: "Тип спидометра",
            desc: "",
        },*/
        //Чат
        Widthsize: {
            type: "Widthsize",
            title: "Chat",
            categorie: "Chat",
            name: ('Длина чата'),
            desc: ('Настройка, которая отвечает за длину чата в худе.'),
            value: $storeSettings.Widthsize,
            min: 0,
            max: 100,
        },
        ChatOpacity: {
            type: "ChatOpacity",
            categorie: "Chat",
            name: ('Прозрачность чата'),
            desc: ('Настройка, которая отвечает за прозрачность чата в худе.'),
            value: $storeSettings.ChatOpacity,
            min: 0,
            max: 100,
        },
        Transition: {
            type: "Transition",
            categorie: "Chat",
            name: ('Плавность анимации'),
            desc: ('Настройка, которая отвечает за плавность анимации чата в худе.'),
            value: $storeSettings.Transition,
            min: 0,
            max: 100,
        },
        Pagesize: {
            type: "Pagesize",
            categorie: "Chat",
            name: ('Кол-во строк'),
            desc: ('Настройка, которая отвечает за максимальное количество строк чата в худе.'),
            value: $storeSettings.Pagesize,
            min: 5,
            max: 20,
        },
        Fontsize: {
            type: "Fontsize",
            categorie: "Chat",
            name: ('Размер шрифта'),
            desc: ('Настройка, которая отвечает за размер шрифта чата в худе.'),
            value: $storeSettings.Fontsize,
            min: 10,
            max: 20,
        },
        Timestamp: {
            type: "Timestamp",
            categorie: "Chat",
            toggled: $storeSettings.Timestamp,
            name: ('Время'),
            desc: ('Настройка, которая отвечает за отображение времени в чате.'),
        },
        ChatShadow: {
            type: "ChatShadow",
            categorie: "Chat",
            toggled: $storeSettings.ChatShadow,
            name: ('Обводка чата'),
            desc: ('Включает обводку в чате.'),
        },
		APunishments: {
            type: "APunishments",
            categorie: "Chat",
            toggled: $storeSettings.APunishments,
            name: ('Наказания'),
            desc: ('Настройка, которая отвечает за отображение наказаний в чате.'),
        },
        //Звук
        //
        VolumeInterface: {
            type: "VolumeInterface",
            title: ('Звук'),
            categorie: "Sound",
            name: ('Громкость звуков интерфейса'),
            desc: ('Настройка, которая отвечает за громкость звуков интерфейса, например: перетаскивание вещей в инвентаре, открытие инвентаря.'),
            value: $storeSettings.VolumeInterface,
            min: 0,
            max: 100,
        },
        VolumeQuest: {
            type: "VolumeQuest",
            categorie: "Sound",
            name: ('Громкость квестовых персонажей'),
            desc: ('Настройка, которая отвечает за громкость голоса квестовых персонажей.'),
            value: $storeSettings.VolumeQuest,
            min: 0,
            max: 100,
        },
        VolumeAmbient: {
            type: "VolumeAmbient",
            categorie: "Sound",
            name: ('Громкость окружения'),
            desc: ('Настройка, которая отвечает за громкость звуков окружения, например: звуки переодевания, звуки еды.'),
            value: $storeSettings.VolumeAmbient,
            min: 0,
            max: 100,
        },
        VolumePhoneRadio: {
            type: "VolumePhoneRadio",
            categorie: "Sound",
            name: ('Громкость Exsight FM'),
            desc: ('Настройка, которая отвечает за громкость звуков радио Exsight FM, которое можно включить в телефоне..'),
            value: $storeSettings.VolumePhoneRadio,
            min: 0,
            max: 100,
        },
        //
        VolumeVoice: {
            type: "VolumeVoice",
            categorie: "Sound",
            name: ('Громкость голосового чата'),
            desc: ('Настройка, которая отвечает за громкость голосового чата (то, как вы слышите других игроков).'),
            value: $storeSettings.VolumeVoice,
            min: 0,
            max: 100,
        },
        VolumeRadio: {
            type: "VolumeRadio",
            categorie: "Sound",
            name: ('Громкость рации'),
            desc: ('Настройка, которая отвечает за громкость рации (то, как вы слышите других игроков из рации).'),
            value: $storeSettings.VolumeRadio,
            min: 0,
            max: 100,
        },
        VolumeBoombox: {
            type: "VolumeBoombox",
            categorie: "Sound",
            name: ('Громкость бумбокса'),
            desc: ('Настройка, которая отвечает за громкость бумбокса.'),
            value: $storeSettings.VolumeBoombox,
            min: 0,
            max: 100,
        },
		FirstMute: {
            type: "FirstMute",
            categorie: "Sound",
            toggled: $storeSettings.FirstMute,
            name: ('Новички в мьюте'),
            desc: ('Настройка, которая делает так, чтобы вы не слышали звуки от игроков ниже второго уровня.'),
        },
        //Дополнительно
        DistancePlayer: {
            type: "DistancePlayer",
            title: ('Дополнительно'),
            categorie: "Sound",
            name: ('Дистанция прогрузки игроков'),
            desc: ('Настройка, которая отвечает за дистанцию прогрузки моделей игроков. Может помочь оптимизировать игру на слабых ПК.'),
            value: $storeSettings.DistancePlayer,
            min: 0,
            max: 50,
        },
        DistanceVehicle: {
            type: "DistanceVehicle",
            categorie: "Sound",
            name: ('Дистанция прогрузки авто'),
            desc: ('Настройка, которая отвечает за дистанцию прогрузки моделей автомобилей. Может помочь оптимизировать игру на слабых ПК.'),
            value: $storeSettings.DistanceVehicle,
            min: 0,
            max: 50,
        },
        //
        hitPoint: {
            type: "hitPoint",
            categorie: "Pricel",
            title: ('Отображение урона'),
            name: ('Отображение исходящего урона'),
            desc: ('Позволяет видеть циферки в момент нанесения урона по другому персонажу.'),
            toggled: $storeSettings.hitPoint,
        },
        hitSounds: {
            type: "hitSounds",
            categorie: "Pricel",
            selectId: $storeSettings.hitSounds,
            name: ('Звук при попадании'),
            desc: ('Настройка, которая включает кастомный эффект при попадании по другому игроку.'),
            list: [
                ('Нет'),
                ('Хит'),
                ('Колокол'),
            ]
        },
        SelectLanguage: {
            type: "SelectLanguage",
            categorie: "Language",
            selectId: $storeSettings.SelectLanguage,
            name: ('Выбор языка'),
            desc: ('Настройка, которая позволяет переключаться между языками'),
            list: [
                ('RU'),
                ('DE'),
                ('EN')
            ]
        },
        //Прицел
        cPToggled: {
            type: "cPToggled",
            categorie: "Pricel",
            title: ('Прицел'),
            name: ('Персональный прицел'),
            desc: ('Настройка, которая отвечает за включение кастомного прицела.'),
            toggled: $storeSettings.cPToggled,
        },
        cPWidth: {
            type: "cPWidth",
            categorie: "Pricel",
            name: ('Ширина'),
            desc: ('Настройка, которая отвечает за ширину кастомного прицела.'),
            value: $storeSettings.cPWidth,
            min: 0,
            max: 36,
        },
        cPGap: {
            type: "cPGap",
            categorie: "Pricel",
            name: ('Зазор'),
            desc: ('Настройка, которая отвечает за зазор кастомного прицела.'),
            value: $storeSettings.cPGap,
            min: 0,
            max: 20,
        },
        cPDot: {
            type: "cPDot",
            categorie: "Pricel",
            name: ('Точка в центре'),
            desc: ('Настройка, которая включает точку в центре кастомного прицела.'),
            toggled: $storeSettings.cPDot,
        },
        cPThickness: {
            type: "cPThickness",
            categorie: "Pricel",
            name: ('Толщина'),
            desc: ('Настройка, отвечает за толщину кастомного прицела.'),
            value: $storeSettings.cPThickness,
            min: 0,
            max: 9,
        },
        cPColorR: {
            type: "cPColorR",
            categorie: "Pricel",
            name: ('Цвет R'),
            desc: ('Настройка, отвечает за цвет кастомного прицела.'),
            value: $storeSettings.cPColorR,
            min: 0,
            max: 255,
        },
        cPColorG: {
            type: "cPColorG",
            categorie: "Pricel",
            name: ('Цвет G'),
            desc: ('Настройка, отвечает за цвет кастомного прицела.'),
            value: $storeSettings.cPColorG,
            min: 0,
            max: 255,
        },
        cPColorB: {
            type: "cPColorB",
            categorie: "Pricel",
            name: ('Цвет B'),
            desc: ('Настройка, отвечает за цвет кастомного прицела.'),
            value: $storeSettings.cPColorB,
            min: 0,
            max: 255,
        },
        cPOpacity: {
            type: "cPOpacity",
            categorie: "Pricel",
            name: ('Прозрачность'),
            desc: ('Настройка, отвечает за прозрачность кастомного прицела.'),
            value: $storeSettings.cPOpacity,
            min: 0,
            max: 9,
        },
		cPCheck: {
            type: "cPCheck",
            categorie: "Pricel",
            name: ('Индикатор при наведении'),
            desc: ('Настройка, отвечает за индикацию при наведении прицела на игрока.'),
            toggled: $storeSettings.cPCheck,
        },
		//Эффекты
		cEfValue: {
            type: "cEfValue",
            categorie: "Pricel",
            selectId: $storeSettings.cEfValue,
            name: ('Эффект при стрельбе'),
            desc: ('Настройка, которая включает кастомный эффект при попадании по другому игроку.'),
            list: [
                ('Нет'),
                ('Молнии'),
                ('Знаки'),
            ]
        },
        notifCount: {
            type: "notifCount",
            categorie: "Hud",
            name: ('Количество уведомлений'),
            desc: ('Настройка, которая отвечает за максимальное одновременное количество уведомлений.'),
            value: $storeSettings.notifCount,
            min: 1,
            max: 5,
        },
        
    }

    let SelectCategorie = "Main";

    let UseListButton = -1;
    let isUpdate = false;
    const OnChangeList = (type, change) => {
        SettingsList [type].selectId += change;

        let appearancesList = SettingsList [type].list;
        
        if (SettingsList [type].selectId >= appearancesList.length) SettingsList [type].selectId = 0;
        else if (SettingsList [type].selectId < 0) SettingsList [type].selectId = appearancesList.length - 1;
        isUpdate = true;
    }

    const OnSwitch = (type, change) => {
        SettingsList [type].toggled = !SettingsList [type].toggled;
        isUpdate = true;
        if (type === "HudToggled") {
            SettingsList ["ChatOpacity"].value = 50;
            SettingsList ["HudStats"].toggled = 
            SettingsList ["HudSpeed"].toggled = 
            SettingsList ["HudOnline"].toggled = 
            SettingsList ["HudLocation"].toggled = 
            SettingsList ["HudKey"].toggled = 
            SettingsList ["HudMap"].toggled = 
            SettingsList ["HudCompass"].toggled = SettingsList ["HudToggled"].toggled;

            
        } else if (type === "HudStats" ||
                    type === "HudSpeed" ||
                    type === "HudOnline" ||
                    type === "HudLocation" ||
                    type === "HudKey" ||
                    type === "HudMap" ||
                    type === "HudCompass"||
                    type === "ChatOpacity") {
            SettingsList ["HudToggled"].toggled = true;            
        }
    }

    const OnProgress = (type, value) => {
        SettingsList [type].value = value;
        isUpdate = true;
    }

    import { onDestroy } from 'svelte'
    onDestroy(() => {
        SaveData ();
    });
    export let visible;
    $: {
        if (!visible && isUpdate) {
            SaveData ();
        }
    }

    let saveDataDefault = {};
    storeSettings.subscribe((value) => {
        if (saveDataDefault !== value) {
            saveDataDefault = value;
            
            for (let key in saveDataDefault) {
                if (SettingsList [key]) {
                    if (SettingsList [key].list !== undefined && SettingsList [key].selectId !== undefined) SettingsList [key].selectId = saveDataDefault [key];
                    else if (SettingsList [key].toggled !== undefined) SettingsList [key].toggled = saveDataDefault [key];
                    else if (SettingsList [key].min !== undefined && SettingsList [key].max !== undefined) SettingsList [key].value = saveDataDefault [key];
                }
            }
        }
    });

    const SaveData = () => {
        let saveData = {};
        Object.values (SettingsList).forEach((item) => {
            if (item.list !== undefined && item.selectId !== undefined) saveData[item.type] = item.selectId;
            else if (item.toggled !== undefined) saveData[item.type] = item.toggled;
            else if (item.min !== undefined && item.max !== undefined) saveData[item.type] = item.value;
        })
        executeClient("chatconfig", JSON.stringify (saveData));
    }

    const onDefaultButton = () => {
        const DefaultAllAccess = {
            Timestamp: false, // 0
            ChatShadow: true,
			APunishments: false, // 0
            Fontsize: 16, // 16
            ChatOpacity: 50, // 100
            Chatalpha: 1, // 100            
            Pagesize: 10, // 10
            Widthsize: 100, // 50
            Transition: 0, // 0
            WalkStyle: 0, // 0
            FacialEmotion: 0, // 0
            Deaf: false, // 0
            TagsHead: true, // 0
            HudToggled: true, // 0
            HudStats: true, // 0
            HudSpeed: true, // 0
            HudOnline: true, // 0
            HudLocation: true, // 0
            HudKey: true, // 0
            HudMap: true, // 0
            VolumeInterface: 100, // 100
            VolumeQuest: 50, // 100
            VolumeAmbient: 50, // 100
            VolumePhoneRadio: 50, // 100
            VolumeVoice: 100, // 100
            VolumeRadio: 70,
            VolumeBoombox: 70,
			FirstMute: false, // 0
            DistancePlayer: 50, // 100
            DistanceVehicle: 50, // 100
            
            cPToggled: false,
            cPWidth: 2,
            cPGap: 2,
            cPDot: true,
            cPThickness: 0,
            cPGtaCross: true,
            cPColorR: 255,
            cPColorG: 255,
            cPColorB: 255,
            cPOpacity: 9,
            cPCheck: true,
            CircleVehicle: false,
			
			cEfValue: 0,
            
            notifCount: 2,

            hitPoint: false
        }

        for (let key in DefaultAllAccess) {
            if (SettingsList [key]) {
                if (SettingsList [key].list !== undefined && SettingsList [key].selectId !== undefined) SettingsList [key].selectId = DefaultAllAccess [key];
                else if (SettingsList [key].toggled !== undefined) SettingsList [key].toggled = DefaultAllAccess [key];
                else if (SettingsList [key].min !== undefined && SettingsList [key].max !== undefined) SettingsList [key].value = DefaultAllAccess [key];
            }
        }
    }
    
    const handleKeyDown = (event) => {
        const { keyCode } = event;
        if (keyCode !== 9) return;
        event.preventDefault();
    }

    const OnSession = () => {
        if (!window.loaderData.delay ("OnSession", 5))
            return;

        executeClient("client.session.update");
    }

    let changePass = "";


    import { validate } from '@api/validation';

    let confirmEmain = $accountData.Email;

    const onConfirmEmain = () => {
        let check;

        check = validate("email", confirmEmain);

        if(!check.valid) {
            window.notificationAdd(4, 9, check.text, 3000);
            return;
        }

        if (!window.loaderData.delay ("onConfirmEmain", 1.5))
            return;

        executeClient("client.email.confirm", confirmEmain);

    }

</script>

<svelte:window on:keydown={handleKeyDown}/>

<div class="menusetting">
    <div class="settingleft">
        <div class="headsetting">
            <h1>ВЫБОР КАТЕГОРИИ</h1>
        </div>
        <div class="settinglist">
            <div class="settingblock" on:keypress={() => {}} on:click={() => SelectCategorie = "Main"} class:active={SelectCategorie == "Main"}>
                <p>{('Настройки персонажа')}</p>
            </div>
            <div class="settingblock" on:keypress={() => {}} on:click={() => SelectCategorie = "Hud"} class:active={SelectCategorie == "Hud"}>
                <p>{('Настройки худа')}</p>
            </div>
            <div class="settingblock" on:keypress={() => {}} on:click={() => SelectCategorie = "Chat"} class:active={SelectCategorie == "Chat"}>
                <p>{('Настройки чата')}</p>
            </div>
            <div class="settingblock" on:keypress={() => {}} on:click={() => SelectCategorie = "Sound"} class:active={SelectCategorie == "Sound"}>
                <p>{('Настройки игры и звуков')}</p>
            </div>
            <div class="settingblock" on:keypress={() => {}} on:click={() => SelectCategorie = "Pricel"} class:active={SelectCategorie == "Pricel"}>
                <p>{('Настройки прицела')}</p>
            </div>
            <div class="settingblock" on:keypress={() => {}} on:click={() => SelectCategorie = "Acc"} class:active={SelectCategorie == "Acc"}>
                <p>{('Настройки аккаунта')}</p>
            </div>
            <div class="settingblock" on:keypress={() => {}} on:click={() => SelectCategorie = "Language"} class:active={SelectCategorie == "Language"}>
                <p>{('Выбор языка')}</p>
            </div>
        </div>
    </div>
    <div class="settingright">
        <div class="headsetting">
            <h1>{replacements.find(r => SelectCategorie === r.word)?.replacement ?? SelectCategorie}</h1>
        </div>
        <div class="settingblockbg">
            {#if SelectCategorie == "Acc"}
                <div class="settingblockr">
                    <p>{('Сохранение сессии')}</p>
                    <div class="sound__input-block switch-box">
                        <label class="switch" on:keypress={() => {}} on:click={OnSession}>
                            <input type="checkbox" checked={$accountIsSession} disabled >
                            <span class="slider round"></span>
                        </label>
                    </div> 
                </div>
                {#if !/[0-9]{8,11}[.][0-9]{8,11}/i.test($accountData.Ga)}
                <div class="settingblockr">
                    <p>{('Подтверждение почты')}</p>
                    <div class="sound__input-block box-center">
                        <div class="box-flex box-center">
                            <InputCustom placeholder="Enter your email.." type="text" settingsClass={true} settingsMargin={true} setValue={(value) => confirmEmain = value} value={confirmEmain}/>
                            <div class="main__button_square box-center" on:keypress={() => {}} on:click={onConfirmEmain}>
                                Изменить
                            </div>
                        </div>
                    </div>  
                </div>
                {/if}
            {:else}
                {#each Object.values (SettingsList) as item, index}
                    {#if item.categorie == SelectCategorie}
                        <div class="settingblockr">
                                {#if item.type === "cPColorR" || item.type === "cPColorG" || item.type === "cPColorB"}
                                <p>{item.name} ({item.value})</p>
                                {:else}
                                <p>{item.name}</p>
                                {/if}
                            {#if item.list !== undefined && item.selectId !== undefined}
                                    <ListButton
                                        name={item.list [item.selectId]}
                                    on:keypress={() => {}} on:click={e => UseListButton = index}
                                        active={UseListButton === index}
                                        onChange={(change) => OnChangeList (item.type, change)} />
                            {:else if item.toggled !== undefined}
                                <div class="sound__input-block switch-box">
                                    <label class="switch" on:keypress={() => {}} on:click={() => OnSwitch (item.type)}>
                                        <input type="checkbox" checked={item.toggled} disabled >
                                        <span class="slider round"></span>
                                    </label>
                                </div>
                            {:else if item.min !== undefined && item.max !== undefined}
                                <InputBlock
                                    id={"index_" + index}
                                    leftText="0"
                                    rightText="100"
                                    step={1}
                                    min={item.min}
                                    max={item.max}
                                    value={item.value}
                                    callback={newvalue => OnProgress (item.type, newvalue)} />

                            {/if}
                        </div>
                    {/if}
                {/each}    
            {/if}
        </div>
    </div>
</div>