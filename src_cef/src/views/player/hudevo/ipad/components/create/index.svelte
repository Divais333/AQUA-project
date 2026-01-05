<script>
    import { Loc } from '@api/localization_cef'
    //import { translateText } from 'lang'
    import { format } from "@api/formatter";
    import { executeClient } from "@api/rage";

    import './main.sass' 

    export let selectedView;

    let isCrime = false;
    const onSelectType = (_isCrime) => {
        isCrime = _isCrime;
    }


    let orgName = ""

    const onCreate = () => {
        let check = format("createOrg", orgName);
        if (!check.valid) {
            window.notificationAdd(4, 9, check.text, 3000);
            return;
        }

        executeClient('client.org.create.buy', isCrime, orgName)
    }

    const onClose = () => {
        executeClient('client.org.create.close')

    }
    const onKeyUp = (event) => {
        const { keyCode } = event;


        if (keyCode == 13)
            onCreate ()

        if (keyCode == 27)
            onClose ()
    }
</script>

<svelte:window on:keyup={onKeyUp}/>
<div id="fractionscreate">
    <div class="newproject__buttonblock" on:keypress={() => {}} on:click={onClose}>
        <div class="newproject__button">ESC</div>
        <div>{$Loc('IPAD::CLOSE')}</div>
    </div>
    <div class="fractionscreate__title">{$Loc('IPAD::CREATE_ORG_TITLE')}</div>
    <div class="fractionscreate__subtitle">{$Loc('IPAD::CREATE_ORG_SUBTITLE')}</div>
    <div class="fractionscreate__text_title">{$Loc('IPAD::ORG_TYPE')}</div>
    <div class="fractionscreate__element mb-32" class:active={isCrime} on:keypress={() => {}} on:click={() => onSelectType(true)}>
        <div class="fractionscreate__checkbox">
            <div class="active"></div>
        </div>
        <div class="box-column">
            <div class="box-flex">
                <div class="fractionscreate__icon crime"></div>
                <div class="fractionscreate__element_title">{$Loc('IPAD::CRIME_ORG_TITLE')}</div>
            </div>
            <div class="fractionscreate__element_type crime">{$Loc('IPAD::CRIME_ORG_TYPE')}</div>
            <div class="fractionscreate__element_text">{$Loc('IPAD::CRIME_ORG_DESC')}</div>
        </div>
    </div>
    <div class="fractionscreate__element" class:active={!isCrime} on:keypress={() => {}} on:click={() => onSelectType(false)}>
        <div class="fractionscreate__checkbox">
            <div class="active"></div>
        </div>
        <div class="box-column">
            <div class="box-flex">
                <div class="fractionscreate__icon gos"></div>
                <div class="fractionscreate__element_title">{$Loc('IPAD::LEGAL_ORG_TITLE')}</div>
            </div>
            <div class="fractionscreate__element_type gos">{$Loc('IPAD::LEGAL_ORG_TYPE')}</div>
            <div class="fractionscreate__element_text">{$Loc('IPAD::LEGAL_ORG_DESC')}</div>
        </div>
    </div>
    <div class="fractionscreate__text_title">{$Loc('IPAD::ORG_NAME')}</div>
    <div class="box-flex">
        <input class="fractionscreate__input" placeholder={$Loc('IPAD::ORG_NAME_PLACEHOLDER')} bind:value={orgName}>
        <div class="box-column">
            <div class="fractionscreate__small">{$Loc('IPAD::CREATE_COST')}</div>
            <div>$ 15.000.000</div>
        </div>
    </div>
    <div class="fractionscreate__info">
        {$Loc('IPAD::ORG_NAME_RULES')}
    </div>
    <div class="fractionscreate__button" on:keypress={() => {}} on:click={onCreate}>
        {$Loc('IPAD::CREATE_ORG_BUTTON')}
    </div>
</div>