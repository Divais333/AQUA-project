<script>
    //import { translateText } from 'lang'
    import { Loc } from '@api/localization_cef'
    import { onInputFocus, onInputBlur } from "@views/player/hudevo/ipad/fractions.js";

    export let departments;
    export let onSelectDepartment;

    let searchText = ""
    const filterCheck = (elText, text) => {
        if (!text || !text.length)
            return true;

        text = text.toUpperCase();

        if (elText.toString().toUpperCase().includes(text))
            return true;

        return false;
    }


    import { setPopup } from "../../data";
    import { executeClientToGroup } from "@api/rage";
    import { format } from '@api/formatter'

    const onCreateCallback = (name, tag) => {
        let check = format("rank", name);
        if (!check.valid) {
            window.notificationAdd(4, 9, check.text, 3000);
            return;
        }

        check = format("tag", tag);
        if (!check.valid) {
            window.notificationAdd(4, 9, check.text, 3000);
            return;
        }

        executeClientToGroup('createDepartment', name, tag)
    }

    const onCreate = () => {
    setPopup("Input", {
        headerTitle: $Loc('IPADORGANIZATION::CREATE_SQUAD_TITLE'),
        headerIcon: "fractionsicon-squads",
        inputs: [
            {
                title: $Loc('IPADORGANIZATION::SQUAD_NAME_TITLE'),
                placeholder: $Loc('IPADORGANIZATION::SQUAD_NAME_PLACEHOLDER'),
                maxLength: 36,
            },
            {
                title: $Loc('IPADORGANIZATION::SQUAD_TAG_TITLE'),
                placeholder: $Loc('IPADORGANIZATION::SQUAD_TAG_PLACEHOLDER'),
                maxLength: 5
            }
        ],
        button: $Loc('IPADORGANIZATION::CONFIRM_BUTTON'),
        callback: onCreateCallback
    });
};

    import { executeClientAsyncToGroup } from "@api/rage";
    let settings = {};
    const getSettings = () => {
        executeClientAsyncToGroup("getSettings").then((result) => {
            if (result && typeof result === "string")
                settings = JSON.parse(result);
        });
    }
    getSettings();
</script>

<div class="squadnav">
    <p>{$Loc('IPADORGANIZATION::DEPARTMENT_NAME')}</p>
    <p>{$Loc('IPADORGANIZATION::CHIEF_NAME')}</p>
    <p>{$Loc('IPADORGANIZATION::SQUAD_TAG')}</p>
    <p>{$Loc('IPADORGANIZATION::MEMBERS_COUNT')}</p>
    <div class="btns">
        {#if settings.createDepartment}
            <div class="btn" on:keypress={() => {}} on:click={onCreate}>{$Loc('IPADORGANIZATION::CREATE_SQUAD')}</div>
        {/if}
    </div>
</div>
<div class="squadlist">
    {#each departments.filter(el => filterCheck(el.name, searchText)) as item}
        <div class="squad">
            <p>{item.name}</p>
            <b>{item.chiefName}</b>
            <b>#{item.tag}</b>
            <b>{item.playerCount} {$Loc('IPADORGANIZATION::PERSONS')}</b>
            <div class="btns">
                <div class="btn" on:keypress={() => {}} on:click={() => onSelectDepartment(item)}>{$Loc('IPADORGANIZATION::INFO_BUTTON')}</div>
            </div>
        </div>
    {/each}
</div>