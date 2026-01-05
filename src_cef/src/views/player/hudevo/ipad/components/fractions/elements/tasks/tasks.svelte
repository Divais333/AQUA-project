<script>
    import Element from './elements/index.svelte';
    import { Loc } from '@api/localization_cef'
    export let onSetLoad;

    let rewardList = [];

    onSetLoad (true);
    const updateLoad = (json) => {
        onSetLoad (false);

        rewardList = JSON.parse(json)
    }

    import { addListernEvent } from '@api/functions';
    addListernEvent("table.tasks", updateLoad);
</script>

<div class="appmenufrac task1">
    <div class="tasknav">
        <p>{$Loc('IPADORGANIZATION::TASK_LABEL')}</p>
        <p>{$Loc('IPADORGANIZATION::REWARD_LABEL')}</p>
        <p>{$Loc('IPADORGANIZATION::PROGRESS_LABEL')}</p>
        <p>{$Loc('IPADORGANIZATION::TIME_LEFT_LABEL')}</p>
    </div>
    <div class="tasklist">
        {#each rewardList as item}
            <Element {item} />
        {/each}
    </div>
</div>