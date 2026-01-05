<script>
    //import { translateText } from 'lang'
    import { onInputFocus, onInputBlur } from "@views/player/hudevo/ipad/fractions.js";
</script>
<div class="fractions__content backgr extrabig">
    <div class="fractions__main_head box-between mb-0">
        <div class="box-flex">
            <span class="fractionsicon-squads"></span>
            <div class="fractions__main_title">{('Список отрядов')}</div>
        </div>
        <div class="fractions__input large">
            <div class="fractionsicon-loop"></div>
            <input on:focus={onInputFocus} on:blur={onInputBlur} type="text" placeholder={('Поиск..')}>
        </div>
        <div class="fractions__main_button extra">
            <span class="fractionsicon-plus mr-5"></span>
            {('Создать отряд')}
        </div>
    </div>
    <div class="box-between pr-22 pl-8 pr-210">
        <div class="fractions_stats_title fs-14 name mr-8">{('Название')}:</div>
        <div class="fractions_stats_title fs-14 name">{('Ранг')}:</div>
        <div class="fractions_stats_title fs-14 descr">{('Снаряжение')}:</div>
        <div class="fractions_stats_title fs-14 date">{('Участники')}:</div>
    </div>
    <div class="fractions__main_scroll big extrabig">
        {#each new Array(45)  as item}
            <div class="fractions__scroll_element mb-0 hover p-20">
                <div class="fractions_stats_title fs-14 name whitecolor m-0">Set of pedic</div>
                <div class="fractions_stats_title fs-14 name whitecolor m-0">12</div>
                <div class="fractions_stats_title fs-14 descr whitecolor m-0 box-flex">
                    <div class="fractions__weapon_box"></div>
                    <div class="fractions__weapon_box"></div>
                    <div class="fractions__weapon_box"></div>
                    <div class="fractions__weapon_box"></div>
                    <div class="fractions__weapon_box"></div>
                </div>
                <div class="fractions_stats_title fs-14 date whitecolor m-0">37 people.</div>
                <div class="box-flex hidden">
                    <div class="fractions__main_button black">{('Редактировать')}</div>
                    <div class="fractionsicon-fired"></div>
                </div>
            </div>
        {/each}
    </div>
</div>
