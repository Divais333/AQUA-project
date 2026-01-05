<script>
    //import { translateText } from 'lang'
    import { Loc } from '@api/localization_cef'
    import Access from '../access/index.svelte'
    import { executeClientToGroup } from "@api/rage";
    import { format } from '@api/formatter'
    import { onInputFocus, onInputBlur } from "@views/player/hudevo/ipad/fractions.js";

    export let departmentId;
    export let selectRank;
    export let onSelectRank;

    executeClientToGroup('rankAccessInit', JSON.stringify(selectRank.access), JSON.stringify(selectRank.lock))

    let rankName = "";
    const onUpdateName = () => {
        let check = format("rank", rankName);
        if (!check.valid) {
            window.notificationAdd(4, 9, check.text, 3000);
            return;
        }

        executeClientToGroup('updateDepartmentRankName', departmentId, selectRank.id, rankName)
        rankName = "";
    }
</script>
<div class="appmenufrac access">
    <div class="leftacce">
        <h1>{$Loc('IPADORGANIZATION::CHANGE_NAME_TITLE')}</h1>
        <input on:focus={onInputFocus} on:blur={onInputBlur} bind:value={rankName} type="text" placeholder={$Loc('IPADORGANIZATION::ENTER_NAME_PLACEHOLDER')}>
        <div class="btnrank" on:keypress={() => {}} on:click={onUpdateName}>{$Loc('IPADORGANIZATION::CHANGE_BUTTON')}</div>
    </div>
    <div class="rightacce">
        <div class="listacce">
            <Access title={{
                icon: 'fractionsicon-rank',
                name: selectRank.name
            }}
            itemId={`${departmentId}|${selectRank.id}`}
            executeName="updateDepartmentRankAccess"
            isSelector={true}
            isSkip={true}
            mainScroll="h-568"
            clsScroll="big" />
        </div>
    </div>
</div>