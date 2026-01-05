<script>
//   import {  } from 'lang'
    import './main.sass'
    import './main.css'
    import './fonts/style.css'
    import Item from './item.svelte'
    import { format } from '@api/formatter';
    import Color from './color.svelte'
    import { executeClient } from '@api/rage'
    import { charMoney } from '@store/chars'

    let
        color = false,
        colorListsId = 0, // 0 - default, 1 - (0 - 159), 2 - (-1 - 12 Headlight Colors)
        category = [],
        selectCategory = -1,
        BackCategory = false,
        lists = [],
        mstats_speed = 100,
        mstats_brakes = 100,
        mstats_boost = 100,
        mstats_clutch = 100,
        stats_speed = 12,
        stats_brakes = 52,
        stats_boost = 50,
        stats_clutch = 50,
        selectItem = -1
    window.events.addEvent("cef.custom.color", (toggled, type) => {
        color = toggled;
        colorListsId = type;
    });

    window.events.addEvent("cef.custom.categories", (_category) => {
        document.querySelector("ul.items").scrollTop = 0;
        category = JSON.parse (_category);
        selectCategory = -1;
        color = false;
        colorListsId = 0;
        lists = [];
        selectItem = -1;
    });

    window.events.addEvent("cef.custom.vehicleMaxStats", (_stats_speed, _stats_brakes, _stats_boost, _stats_clutch) => {
        mstats_speed = _stats_speed;
        mstats_brakes = _stats_brakes;
        mstats_boost = _stats_boost;
        mstats_clutch = _stats_clutch;
    });

    window.events.addEvent("cef.custom.vehicleStats", (_stats_speed, _stats_brakes, _stats_boost, _stats_clutch) => {
        stats_speed = _stats_speed;
        stats_brakes = _stats_brakes;
        stats_boost = _stats_boost;
        stats_clutch = _stats_clutch;
    });
    
    window.events.addEvent("cef.custom.lists", (_lists) => {
        lists = JSON.parse (_lists);
        selectItem = -1;
        setTimeout(() => {                
            document.querySelector("ul.items.select").scrollTop = 0;
        }, 0)
    });
    import { onDestroy } from 'svelte'
    onDestroy(() => {

        window.events.removeEvent("cef.custom.color", (toggled, type) => {
            color = toggled;
            colorListsId = type;
        });

        window.events.removeEvent("cef.custom.categories", (_category) => {
            document.querySelector("ul.items").scrollTop = 0;
            category = JSON.parse (_category);
            selectCategory = -1;
            color = false;
            colorListsId = 0;
            lists = [];
            selectItem = -1;
        });

        window.events.removeEvent("cef.custom.vehicleMaxStats", (_stats_speed, _stats_brakes, _stats_boost, _stats_clutch) => {
            mstats_speed = _stats_speed;
            mstats_brakes = _stats_brakes;
            mstats_boost = _stats_boost;
            mstats_clutch = _stats_clutch;
        });

        window.events.removeEvent("cef.custom.vehicleStats", (_stats_speed, _stats_brakes, _stats_boost, _stats_clutch) => {
            stats_speed = _stats_speed;
            stats_brakes = _stats_brakes;
            stats_boost = _stats_boost;
            stats_clutch = _stats_clutch;
        });
        
        window.events.removeEvent("cef.custom.lists", (_lists) => {
            lists = JSON.parse (_lists);
            selectItem = -1;
            setTimeout(() => {
                document.querySelector("ul.items.select").scrollTop = 0;
            }, 0)
        });
    });

    const GetSpec = (num, max) => {
        
        let step;
        let array = [];

        let percentArray = [];
        for (step = 1; step <= 10; step++) {
            let progress = 0;
            if (num >= (step * 10)) progress = 100;
            else if (num < (step * 10) && num >= (10 * (step - 1))) progress = num - (((step - 1) * 10) * 100 / max);
            percentArray.push (progress);
        }
        
        percentArray.forEach((step, index) => {
            array.push (`<li class="sort" style="background: linear-gradient(to right, #FFFFFF ${step}%, #434A5B 0%)"></li>`)
        })    
        return percentArray
    }

    const onSelectCategory = (index) => {
        selectCategory = index;
        lists = [];
        color = false;
        colorListsId = false;
        executeClient ('client.custom.category', category[index].category);
    }

    const onSelectItem = (index) => {
        selectItem = index;
    }
</script>

<div class="lscpika">
    <div class="lscpclosed">
        <p>Выйти из меню</p>
        <b on:keypress={() => {}} on:click={() => executeClient("client.custom.exit")}>X</b>
    </div>
    <div class="lscpdesc">
        <p>Изменение угла обзора
            <svg width="14" height="19" viewBox="0 0 14 19" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path fill-rule="evenodd" clip-rule="evenodd" d="M13.9745 5.49996H9.00001V4.99994C8.99661 4.09074 8.38036 3.29823 7.5 3.07093V0H8.00002C11.1172 0.00453124 13.7126 2.39374 13.9745 5.49996Z" fill="white" fill-opacity="0.7"></path>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M6.99999 4C7.55229 4 7.99997 4.44769 7.99997 4.99999V6.99996C7.99997 7.55226 7.55229 7.99995 6.99999 7.99995C6.44769 7.99995 6 7.55226 6 6.99996V4.99999C6 4.44774 6.44769 4 6.99999 4Z" fill="white" fill-opacity="0.7"></path>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M5.99988 0H6.4999V3.07098C5.61954 3.29828 5.00329 4.09079 4.99989 4.99999V5.50001H0.0253906C0.287296 2.39374 2.88262 0.00453123 5.99988 0Z" fill="#FF9900"></path>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M7.99999 19H6.00001C2.68777 18.9965 0.00356837 16.3123 0 13V6.5H5.00002V7.00002C5.00002 8.10457 5.89545 9.00001 7 9.00001C8.10455 9.00001 8.99998 8.10457 8.99998 7.00002V6.5H14V13C13.9964 16.3123 11.3122 18.9965 7.99999 19Z" fill="white" fill-opacity="0.7"></path>
            </svg>                     
        </p>
        <p>Увеличение / уменьшение масштаба
            <svg width="14" height="19" viewBox="0 0 14 19" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path fill-rule="evenodd" clip-rule="evenodd" d="M13.9745 5.49996H9.00001V4.99994C8.99661 4.09074 8.38036 3.29823 7.5 3.07093V0H8.00002C11.1172 0.00453124 13.7126 2.39374 13.9745 5.49996Z" fill="white" fill-opacity="0.7"></path>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M6.99999 4C7.55229 4 7.99997 4.44769 7.99997 4.99999V6.99996C7.99997 7.55226 7.55229 7.99995 6.99999 7.99995C6.44769 7.99995 6 7.55226 6 6.99996V4.99999C6 4.44774 6.44769 4 6.99999 4Z" fill="#FF9900"></path>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M5.99988 0H6.4999V3.07099C5.61954 3.29828 5.00329 4.09079 4.99989 4.99999V5.50001H0.0253906C0.287296 2.39374 2.88262 0.00453123 5.99988 0Z" fill="white" fill-opacity="0.7"></path>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M7.99999 19H6.00001C2.68777 18.9965 0.00356837 16.3123 0 13V6.5H5.00002V7.00002C5.00002 8.10457 5.89545 9.00001 7 9.00001C8.10455 9.00001 8.99998 8.10457 8.99998 7.00002V6.5H14V13C13.9964 16.3123 11.3122 18.9965 7.99999 19Z" fill="white" fill-opacity="0.7"></path>
            </svg>                                      
        </p>
    </div>
    <div class="lscpleft">
        <div class="lscplhead">
            <img class="logolsc" src="" alt="">
        </div>
        <h1>Добро пожаловать</h1>
        <span>Выберите категорию</span>
        <div class="lscplist" on:mouseenter={() => executeClient("client.camera.toggled", false)} on:mouseleave={() => executeClient("client.camera.toggled", true)}>
            {#each category as item, index}
                <div class="lscprblock" class:active={selectCategory === index} on:keypress={() => {}} on:click={() => onSelectCategory (index)}>
                    <p>{item.title}</p>
                </div>
            {/each}
        </div>
    </div>
    <div class="lscpright">
        <div class="infocar">
            <div class="infocarblock">
                <p>Скорость</p>
                <div class="icbbar">
                    {#each GetSpec(stats_speed, mstats_speed) as step, _} 
                        <svg class={step} width="16" height="14" viewBox="0 0 16 14" fill="" xmlns="http://www.w3.org/2000/svg">
                            <path d="M9.05672 0H15.5757L7.10102 13.038H0.582031L9.05672 0Z"></path>
                        </svg> 
                    {/each}
                </div>    
            </div>
            <div class="infocarblock">
                <p>Ускорение</p>
                <div class="icbbar">
                    {#each GetSpec(stats_boost, mstats_boost) as step, _} 
                        <svg class={step} width="16" height="14" viewBox="0 0 16 14" fill="" xmlns="http://www.w3.org/2000/svg">
                            <path d="M9.05672 0H15.5757L7.10102 13.038H0.582031L9.05672 0Z"></path>
                        </svg> 
                    {/each}
                </div>    
            </div>
            <div class="infocarblock">
                <p>Торможение</p>
                <div class="icbbar">
                    {#each GetSpec(stats_brakes, mstats_brakes) as step, _} 
                        <svg class={step} width="16" height="14" viewBox="0 0 16 14" fill="" xmlns="http://www.w3.org/2000/svg">
                            <path d="M9.05672 0H15.5757L7.10102 13.038H0.582031L9.05672 0Z"></path>
                        </svg> 
                    {/each}
                </div>    
            </div>
            <div class="infocarblock">
                <p>Сцепление</p>
                <div class="icbbar">
                    {#each GetSpec(stats_clutch, mstats_clutch) as step, _}
                        <svg class={step} width="16" height="14" viewBox="0 0 16 14" fill="" xmlns="http://www.w3.org/2000/svg">
                            <path d="M9.05672 0H15.5757L7.10102 13.038H0.582031L9.05672 0Z"></path>
                        </svg> 
                    {/each}
                </div>    
            </div>
            {#if color}
                <Color title={category[selectCategory] ? category[selectCategory].title : ""} lists={colorListsId} />
            {/if}
        </div>
    </div>
    <div class="listitemlsc" on:mouseenter={() => executeClient("client.camera.toggled", false)} on:mouseleave={() => executeClient("client.camera.toggled", true)}>
        {#each lists as item, index}
                <Item
                    title={category[selectCategory] ? category[selectCategory].title : ""}
                    id={item.index}
                    icon={category[selectCategory].category}
                    text={item.name}
                    price={item.price}
                    onSelectItem={onSelectItem}
                    selectItem={selectItem} 
                />
            {/each}
    </div>
</div>

<div id="lscustoms" style="display: none;">
    <div class="leftSide">
        <div class="box-flex">
            <div class="categoryBlock" class:min={(lists.length > 0 && category[selectCategory] !== undefined)}>
                <div class="box-header" style="flex-direction: column">
                    <div class="img-logo" />
                    <div class="flex">
                        <div class="desc">
                            <span class="icon-money cash" />
                            {#if !(lists.length > 0 && category[selectCategory] !== undefined)}
                                {('Баланс')}:
                            {/if}
                            
                            <span class="money">${format("money", $charMoney)}</span>
                        </div>
                    </div>
                </div>

                <ul class="items" on:mouseenter={() => executeClient("client.camera.toggled", false)} on:mouseleave={() => executeClient("client.camera.toggled", true)}>
                    {#each category as item, index}
                    <li class="listitems" class:active={selectCategory === index} on:keypress={() => {}} on:click={() => onSelectCategory (index)}>
                        {#if (lists.length > 0 && category[selectCategory] !== undefined) && typeof item.category == "number"}
                            <div class="listitems-title">
                                {item.title}
                            </div>
                        {:else}
                        <i class="icon ilsc-{item.category}" />
                        {/if}                                        
                        <div class="flex">
                            <div class="title">
                                {item.title}
                            </div>
                            <div class="desc">
                                {item.desc}
                            </div>
                        </div>
                    </li>
                    {/each}
                </ul>
            </div>
            {#if (lists.length > 0 && category[selectCategory] !== undefined)}
            <div class="categoryBlock popups">
                <div class="box-header">
                    <i class={'icon ilsc-' + category[selectCategory].category} />
                    <div class="flex">
                        <div class="title">
                            {category[selectCategory].title}
                        </div>
                    </div>
                </div>
                <ul class="items select" on:mouseenter={() => executeClient("client.camera.toggled", false)} on:mouseleave={() => executeClient("client.camera.toggled", true)}>
                    {#each lists as item, index}
                        <Item
                            id={item.index}
                            icon={category[selectCategory].category}
                            text={item.name}
                            price={item.price}
                            onSelectItem={onSelectItem}
                            selectItem={selectItem} />
                    {/each}
                </ul>
            </div>
            {/if}
        </div>
        <div class="box-button">
            <div class="button" on:keypress={() => {}} on:click={() => executeClient("client.custom.exit")}>
                {('Выйти')}
            </div>
        </div>

    </div>
    <div class="centerSide">
        <div class="buttonInfo">
            <div class="btn">ESC</div>
            <div class="text">{('Выйти/Назад')}</div>
        </div>
        <div class="buttonInfo">
            <div class="btn"><i class="range"/></div>
        </div>
    </div>
    <div class="rightSide">
        <div class="spec">
            <div class="head">{('Характеристики')}</div>
            <div class="lb">
                <div class="title"><i class="ic1"/>{('Скорость')}</div>
                <ul class="specProc">
                    {#each GetSpec(stats_speed, mstats_speed) as step, _} 
                        <li class="sort" style="background: linear-gradient(to right, #FFFFFF {step}%, #434A5B 0%)" />
                    {/each}
                </ul>
            </div>
            <div class="lb">
                <div class="title"><i class="ic2"/>{('Ускорение')}</div>
                <ul class="specProc">
                    {#each GetSpec(stats_boost, mstats_boost) as step, _} 
                        <li class="sort" style="background: linear-gradient(to right, #FFFFFF {step}%, #434A5B 0%)" />
                    {/each}
                </ul>
            </div>
            <div class="lb">
                <div class="title"><i class="ic3"/>{('Торможение')}</div>
                <ul class="specProc">
                    {#each GetSpec(stats_brakes, mstats_brakes) as step, _} 
                        <li class="sort" style="background: linear-gradient(to right, #FFFFFF {step}%, #434A5B 0%)" />
                    {/each}
                </ul>
            </div>
            <div class="lb">
                <div class="title"><i class="ic4"/>{('Сцепление')}</div>
                <ul class="specProc">
                    {#each GetSpec(stats_clutch, mstats_clutch) as step, _} 
                        <li class="sort" style="background: linear-gradient(to right, #FFFFFF {step}%, #434A5B 0%)" />
                    {/each}
                </ul>
            </div>
        </div>
        {#if color}
        <Color title={category[selectCategory] ? category[selectCategory].title : ""} lists={colorListsId} />
        {/if}
            
    </div>
</div>