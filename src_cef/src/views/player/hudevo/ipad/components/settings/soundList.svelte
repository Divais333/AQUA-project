<script>
    //import { translateText } from 'lang'
    import { fade } from 'svelte/transition'
    import {executeClient, executeClientAsyncToGroup, executeClientToGroup} from "@api/rage";
    export let onSelectedView;

    const soundList = [
        {
            name: (Jingle Bells'),
            url: "cdn/cloud/sound/iphone/calls/jingle.ogg"
        },
        {
            name: (Кабы не было зимы'),
            url: "cdn/cloud/sound/iphone/calls/kaby.ogg"
        },
        {
            name: (Last Christmas'),
            url: "cdn/cloud/sound/iphone/calls/lastc.ogg"
        },
        {
            name: (Новогодняя 1'),
            url: "cdn/cloud/sound/iphone/calls/mczali.ogg"
        },
        {
            name: (Новогодняя 2'),
            url: "cdn/cloud/sound/iphone/calls/ngbaby.ogg"
        },
        
        {
            name: (Стандартный 1'),
            url: "cdn/cloud/sound/iphone/calls/call1.ogg"
        },
        {
            name: (Стандартный 2'),
            url: "cdn/cloud/sound/iphone/calls/call2.ogg"
        },
        {
            name: (Маяк'),
            url: "cdn/cloud/sound/iphone/calls/beacon.ogg"
        },
        {
            name: (Перезвон'),
            url: "cdn/cloud/sound/iphone/calls/chimes.ogg"
        },
        {
            name: (Электросхема'),
            url: "cdn/cloud/sound/iphone/calls/circuit.ogg"
        },
        {
            name: (Волны'),
            url: "cdn/cloud/sound/iphone/calls/constellation.ogg"
        },
        {
            name: (Космос'),
            url: "cdn/cloud/sound/iphone/calls/cosmic.ogg"
        },
        {
            name: (Кристаллы'),
            url: "cdn/cloud/sound/iphone/calls/crystals.ogg"
        },
        {
            name: (Сова'),
            url: "cdn/cloud/sound/iphone/calls/night-owl.ogg"
        },
        {
            name: (Час потехи'),
            url: "cdn/cloud/sound/iphone/calls/playtime.ogg"
        },
        {
            name: (Скорей, скорей'),
            url: "cdn/cloud/sound/iphone/calls/presto.ogg"
        },
        {
            name: (Радар'),
            url: "cdn/cloud/sound/iphone/calls/radar.ogg"
        },
        {
            name: (Свечение'),
            url: "cdn/cloud/sound/iphone/calls/radiate.ogg"
        },
        {
            name: (Зыбь'),
            url: "cdn/cloud/sound/iphone/calls/ripples.ogg"
        },
        {
            name: (Сентя'),
            url: "cdn/cloud/sound/iphone/calls/sencha.ogg"
        },
        {
            name: (Сигнал'),
            url: "cdn/cloud/sound/iphone/calls/signal.ogg"
        },
        {
            name: (Шёлк'),
            url: "cdn/cloud/sound/iphone/calls/silk.ogg"
        },
        {
            name: (Медленно в гору'),
            url: "cdn/cloud/sound/iphone/calls/slow-rise.ogg"
        },
        {
            name: (Мерцание'),
            url: "cdn/cloud/sound/iphone/calls/stargaze.ogg"
        },
        {
            name: (Вступление'),
            url: "cdn/cloud/sound/iphone/calls/summit.ogg"
        },
        {
            name: (Свечение'),
            url: "cdn/cloud/sound/iphone/calls/twinkle.ogg"
        },
        {
            name: (Подъем'),
            url: "cdn/cloud/sound/iphone/calls/uplift.ogg"
        },
        {
            name: (Волны'),
            url: "cdn/cloud/sound/iphone/calls/waves.ogg"
        },
        {
            name: "Lida",
            url: "cdn/cloud/sound/iphone/calls/lida.ogg"
        },
        {
            name: (Снова я напиваюсь'),
            url: "cdn/cloud/sound/iphone/calls/snova.ogg"
        },
        {
            name: (Белла, чао!'),
            url: "cdn/cloud/sound/iphone/calls/bella.ogg"
        },
        {
            name: (Миллион дорог'),
            url: "cdn/cloud/sound/iphone/calls/million.ogg"
        },
        {
            name: "Astral Step",
            url: "cdn/cloud/sound/iphone/calls/astral.ogg"
        },
        {
            name: (Ауф'),
            url: "cdn/cloud/sound/iphone/calls/auf.ogg"
        },
        {
            name: (Пёсик'),
            url: "cdn/cloud/sound/iphone/calls/pes.ogg"
        },
        {
            name: (Братва на связи'),
            url: "cdn/cloud/sound/iphone/calls/bratva.ogg"
        },
        {
            name: (Человечек'),
            url: "cdn/cloud/sound/iphone/calls/chelovek.ogg"
        },
        {
            name: "Astronaut In The Ocean",
            url: "cdn/cloud/sound/iphone/calls/astronaut.ogg"
        },
        {
            name: (Ты горишь как огонь'),
            url: "cdn/cloud/sound/iphone/calls/gorish.ogg"
        },
        {
            name: "My Enemy",
            url: "cdn/cloud/sound/iphone/calls/dragons.ogg"
        },
        {
            name: "Suicidal Thoughts",
            url: "cdn/cloud/sound/iphone/calls/suicid.ogg"
        },
        {
            name: "Toxic",
            url: "cdn/cloud/sound/iphone/calls/toxic.ogg"
        },
        {
            name: "Money",
            url: "cdn/cloud/sound/iphone/calls/money.ogg"
        },
        {
            name: "Everyday",
            url: "cdn/cloud/sound/iphone/calls/everyday.ogg"
        },
        {
            name: (Я как Федерико Феллини'),
            url: "cdn/cloud/sound/iphone/calls/federico.ogg"
        },
        {
            name: (Солнце, монако'),
            url: "cdn/cloud/sound/iphone/calls/solnce.ogg"
        },
        {
            name: "All i need",
            url: "cdn/cloud/sound/iphone/calls/allineed.ogg"
        },
        {
            name: "Baby mama",
            url: "cdn/cloud/sound/iphone/calls/mama.ogg"
        },
        {
            name: "Rampampam",
            url: "cdn/cloud/sound/iphone/calls/rampampam.ogg"
        },
        {
            name: "Squid Game",
            url: "cdn/cloud/sound/iphone/calls/squidgame.ogg"
        },
        {
            name: (Куриный рэп'),
            url: "cdn/cloud/sound/iphone/calls/chick.ogg"
        },
        {
            name: (Ржач Лошади'),
            url: "cdn/cloud/sound/iphone/calls/loshad.ogg"
        },
        {
            name: (Большие башмаки'),
            url: "cdn/cloud/sound/iphone/calls/bashmak.ogg"
        },
        {
            name: (Мама звонит...'),
            url: "cdn/cloud/sound/iphone/calls/mamaz.ogg"
        },
        {
            name: (Что такое доброта?'),
            url: "cdn/cloud/sound/iphone/calls/dobrota.ogg"
        },
        {
            name: (Губка Боб'),
            url: "cdn/cloud/sound/iphone/calls/sponge.ogg"
        },
        {
            name: "Xanax",
            url: "cdn/cloud/sound/iphone/calls/xanax.ogg"
        },
        {
            name: "Ukraine",
            url: "cdn/cloud/sound/iphone/calls/ukraine.ogg"
        },
        {
            name: "Antihype",
            url: "cdn/cloud/sound/iphone/calls/antihype.ogg"
        },
        {
            name: "Deadinside",
            url: "cdn/cloud/sound/iphone/calls/dedinsid.ogg"
        },
        {
            name: (Куртец'),
            url: "cdn/cloud/sound/iphone/calls/kurtec.ogg"
        },
        {
            name: "Minecraft",
            url: "cdn/cloud/sound/iphone/calls/minecraft.ogg"
        },
        {
            name: "Fortnite",
            url: "cdn/cloud/sound/iphone/calls/fortnite.ogg"
        },
        {
            name: "Bones",
            url: "cdn/cloud/sound/iphone/calls/bones.ogg"
        },
        {
            name: "Lipsi Ha Slow",
            url: "cdn/cloud/sound/iphone/calls/lipsislow.ogg"
        },
        {
            name: (Губка Боб 2'),
            url: "cdn/cloud/sound/iphone/calls/sponge2.ogg"
        },
        {
            name: "Internal",
            url: "cdn/cloud/sound/iphone/calls/internal.ogg"
        },
        {
            name: (Реальные Пацаны'),
            url: "cdn/cloud/sound/iphone/calls/pacani.ogg"
        },
        {
            name: (Втюрилась'),
            url: "cdn/cloud/sound/iphone/calls/dora.ogg"
        },
        {
            name: (Барбисайз'),
            url: "cdn/cloud/sound/iphone/calls/barbiesize.ogg"
        },
        {
            name: "Back In Black",
            url: "cdn/cloud/sound/iphone/calls/acdc.ogg"
        },
        {
            name: (Стикер'),
            url: "cdn/cloud/sound/iphone/calls/stiker.ogg"
        },
        {
            name: "Can You Feel My Heart",
            url: "cdn/cloud/sound/iphone/calls/bmth.ogg"
        },
        {
            name: (Малиновый закат'),
            url: "cdn/cloud/sound/iphone/calls/lada.ogg"
        },
        {
            name: (Фотографирую закат'),
            url: "cdn/cloud/sound/iphone/calls/zakat.ogg"
        },
        {
            name: (Просто друг'),
            url: "cdn/cloud/sound/iphone/calls/drug.ogg"
        },
        {
            name: (Я не знаю'),
            url: "cdn/cloud/sound/iphone/calls/yaneznayu.ogg"
        },
        {
            name: (Батарейка'),
            url: "cdn/cloud/sound/iphone/calls/batarejka.ogg"
        },
        {
            name: (На Луне'),
            url: "cdn/cloud/sound/iphone/calls/nalune.ogg"
        },
        {
            name: "Run",
            url: "cdn/cloud/sound/iphone/calls/run.ogg"
        },
        {
            name: "Rock Queen",
            url: "cdn/cloud/sound/iphone/calls/queen.ogg"
        },
        {
            name: "Bitches Come And Go",
            url: "cdn/cloud/sound/iphone/calls/yunglean.ogg"
        },
        {
            name: "Aomine Daiki",
            url: "cdn/cloud/sound/iphone/calls/aomine.ogg"
        },
        {
            name: (Дурак и молния'),
            url: "cdn/cloud/sound/iphone/calls/kish.ogg"
        },
        {
            name: (Шипучка'),
            url: "cdn/cloud/sound/iphone/calls/shipu4ka.ogg"
        },
        {
            name: (Мятой'),
            url: "cdn/cloud/sound/iphone/calls/myatoy.ogg"
        },
        {
            name: (Ромашки'),
            url: "cdn/cloud/sound/iphone/calls/romashki.ogg"
        },
        {
            name: (Звездное Лето'),
            url: "cdn/cloud/sound/iphone/calls/leto.ogg"
        },
        {
            name: (Если я спал с тобой'),
            url: "cdn/cloud/sound/iphone/calls/spal.ogg"
        },
        {
            name: (Мальчик на девятке'),
            url: "cdn/cloud/sound/iphone/calls/malchik.ogg"
        },
        {
            name: (Три на три'),
            url: "cdn/cloud/sound/iphone/calls/3x3.ogg"
        },
        {
            name: (Занни ща во мне'),
            url: "cdn/cloud/sound/iphone/calls/milliontape.ogg"
        },
        {
            name: (Город под подошвой'),
            url: "cdn/cloud/sound/iphone/calls/gorodpod.ogg"
        },
        {
            name: (Звезда упала'),
            url: "cdn/cloud/sound/iphone/calls/zvezda.ogg"
        },
        {
            name: (Все хотят от меня шоу'),
            url: "cdn/cloud/sound/iphone/calls/show.ogg"
        },
        {
            name: (Знаю ты далеко'),
            url: "cdn/cloud/sound/iphone/calls/daleko.ogg"
        },
        {
            name: (Всё будет хорошо'),
            url: "cdn/cloud/sound/iphone/calls/horosho.ogg"
        },
        {
            name: (Чувства'),
            url: "cdn/cloud/sound/iphone/calls/chuvst.ogg"
        },
        {
            name: "Industry Baby",
            url: "cdn/cloud/sound/iphone/calls/industr.ogg"
        },
        {
            name: "Abcdefu",
            url: "cdn/cloud/sound/iphone/calls/abcdefu.ogg"
        },
        {
            name: (Я всё решу'),
            url: "cdn/cloud/sound/iphone/calls/reshu.ogg"
        },
        {
            name: (Аризона Бошки'),
            url: "cdn/cloud/sound/iphone/calls/arizona.ogg"
        },
        {
            name: "So Icy Nihao",
            url: "cdn/cloud/sound/iphone/calls/nihao.ogg"
        },
        {
            name: "Errbody Sleeping",
            url: "cdn/cloud/sound/iphone/calls/err.ogg"
        },
        {
            name: "99 Problems (Marimba)",
            url: "cdn/cloud/sound/iphone/calls/99mar.ogg"
        },
        {
            name: "99 Problems",
            url: "cdn/cloud/sound/iphone/calls/99pr.ogg"
        },
        {
            name: "Baby Walker",
            url: "cdn/cloud/sound/iphone/calls/babyw.ogg"
        },
    ]

    let data = []

    soundList.forEach((ute) => {
        data.push(ute.url)
    })

    let selectIndex = 0;
    let defaultIndex = 0;
    const onSelectItem = (url, index) => {
        selectIndex = index;
        executeClientToGroup("settings.play", url)
    }

    executeClientAsyncToGroup("settings.bellId").then((result) => {
        selectIndex = result;
        defaultIndex = selectIndex;
    });

    import { onDestroy } from 'svelte'
    onDestroy(() => {
        executeClient ("sounds.stop", "phoneSound")
        if (defaultIndex !== selectIndex)
            executeClientToGroup("settings.bellId", selectIndex)
    });
</script>
<div class="newphone__settings_flex newphone__project_padding16" in:fade>
    <div class="box-flex" on:keypress={() => {}} on:click={()=> onSelectedView(null)}>
        <div class="phoneicons-Vector-Stroke"></div>
        <div>{(Назад')}</div>
    </div>
    <div style="margin-left: 16px">{(Рингтоны')}</div>
    <div class="box-flex"></div>
</div>
<div class="newphone__contacts_list n-p big">
    {#each soundList as item, index}
    <div class="newphone__settings_element" on:keypress={() => {}} on:click={() => onSelectItem (item.url, index)}>
        <div class="newphone__settings_icon">
            {#if selectIndex === index}
            <div class="phoneicons-asdasd"></div>
            {/if}
        </div>
        <div class="box-between w-1">
            <div>{item.name}</div>
            <div></div>
        </div>
    </div>
    {/each}
</div>