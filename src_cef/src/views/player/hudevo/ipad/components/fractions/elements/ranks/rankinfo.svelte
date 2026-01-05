<script>
    import { Loc } from '@api/localization_cef'
    //import { translateText } from 'lang'
    import { executeClientToGroup } from "@api/rage";
    import { format } from '@api/formatter'
    import { onInputFocus, onInputBlur } from "@views/player/hudevo/ipad/fractions.js";
    export let settings;

    import Access from '../access/index.svelte'

    executeClientToGroup('rankAccessLoad', settings.id)

    export let onSettings;

    let rankName = "";
    const onUpdateName = () => {
        let check = format("rank", rankName);
        if (!check.valid) {
            window.notificationAdd(4, 9, check.text, 3000);
            return;
        }

        executeClientToGroup('updateRankName', settings.id, rankName)
        rankName = "";
    }

    // Score system removed - ranks managed through RP only
</script>
<div class="appmenufrac access">
    <div class="leftacce">
        <h1>{$Loc('IPADORGANIZATION::CHANGE_NAME_TITLE')}</h1>
        <input on:focus={onInputFocus} on:blur={onInputBlur} bind:value={rankName} type="text" placeholder={$Loc('IPADORGANIZATION::ENTER_NAME_PLACEHOLDER')}>
        <div class="btnrank" on:keypress={() => {}} on:click={onUpdateName}>{$Loc('IPADORGANIZATION::CHANGE_BUTTON')}</div>
        
        <!-- XP/Score system removed - ranks are now managed purely through RP -->
    </div>
    <div class="rightacce">
        <div class="listacce">
            <Access title={{
                icon: 'fractionsicon-rank',
                name: settings.name
            }}
            itemId={settings.id}
            executeName="updateRankAccess"
            isSelector={true}
            mainScroll="h-568"
            clsScroll="big" />
        </div>
    </div>
</div>
