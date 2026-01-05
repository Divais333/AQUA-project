<script>
    //import { translateText } from 'lang'
    import Logo from '../other/logo.svelte'
</script>
<div class="fractions__header">
    <div class="box-flex">
        <Logo/>
        <div class="box-column">
            <div class="box-flex">
                <span class="fractionsicon-gov"></span>
                <div class="fractions__header_title">{('Война за территории')}</div>
            </div>
            <div class="fractions__header_subtitle">{('Здесь вы можете управлять владениями вашей организации')}</div>
        </div>
    </div>
    <div class="fractions__main_button extra mr-10">{('Режим карты')}</div>
</div>
<div class="fractions__content backgr h-fit">
    <div class="fractions__main_head box-between mb-0">
        <div class="box-flex">
            <span class="fractionsicon-gov"></span>
            <div class="fractions__main_title">{('Список территорий')}</div>
        </div>
    </div>
    <div class="fractions__notification">
        <div class="box-flex">
            <div class="fractionsicon-warning"></div>
            <div>Attention!</div>
        </div>
        <div class="fractions__notification_text">
            For business No. 24, war was clogged at 20:00, be ready!
        </div>
    </div>
    <div class="fractions__war_grid">
        {#each new Array(12) as item}
        <div class="fractions__war_element">
            <div class="fractions__war_smallgrid">
                {#each new Array(18) as item, i}
                    <div class="fractions__war_border">
                        <div class="fractions__war_biz lcn">{i+1}</div>
                    </div>
                {/each}
            </div>  
            <div class="fractions__war_stats">
                <div>Gas station</div>
                <div class="fractions__war_price">$ 300/hour</div>
            </div>
        </div>
        {/each}
    </div>
</div>