<script>
    import { Loc } from '@api/localization_cef'
    import { executeClient } from '@api/rage'
    import { selected, reportsData, text } from '../../../reports/index'
    import { onDestroy } from 'svelte'
    
    let
        reports = [],
        answer = $text;

    onDestroy(() => {
        text.set(answer) 
    });

    reportsData.subscribe(value => {
		reports = value;
    });

    let antiSpam = new Date().getTime();
    const onSelectReport = (report, index) => {
        if (report.blocked) return;
        else if ($selected) return;
        else if (new Date().getTime() - antiSpam < 500) return;
        antiSpam = new Date().getTime();

        selected.set (report);
        //if (index != undefined && reports[index]) {
        //    reports[index].blocked = true;
        //    reports[index].blockedBy = $charName;
        //}
        executeClient ("takereport", report.id);
    }

    const onSendAnswer = (report) => {
        if (!report) return;
        else if (!answer) return;
        
        executeClient ("sendreport", report.id, answer);
        selected.set(false);
        answer = "";
    }

    const onKeyBan = (e) => {
        if (event.key === 'Enter') {
            event.preventDefault();
        }
    }

    const sendsms = (event) => {
        const { keyCode } = event;
        if (keyCode !== 13) return;

        setTimeout(() => {
            onSendAnswer($selected);
        }, 50);

    }
</script>

<svelte:window on:keyup={sendsms} />

<div class="reportmenu">
    <div class="reportleft">
        <div class="reporthead">{$Loc('GAMEMENU::HISTORY')}</div>
        <div class="reportlist">
            {#each reports as report, index}
                <div class="reportblock" on:keypress={() => {}} on:click={e => onSelectReport(report, index)}>
                    <div class="headblock">
                        <p>{$Loc('GAMEMENU::REPORT')}<b>#{report.id}</b></p>
                        {#if report.blocked}
                        <span>{report.blockedBy}</span>
                        {/if}
                        <div class="timedata">{report.author}</div>
                    </div>
                    <div class="textreport">
                        <p>{report.text}</p>
                    </div>
                </div>
            {/each}
        </div>
    </div>
    <div class="reportright">
        <div class="reporthead">{$Loc('GAMEMENU::REPORT')} {#if $selected}#{$selected.id}{:else}{$Loc('GAMEMENU::NOT_SELECTED')}{/if}</div>
        <div class="bgreportmessage">
            {#if $selected}
                <div class="messageuser">
                    <div class="messleft">
                        <div class="headmess">
                            <p>#{$selected.id}<b>{$selected.author}</b></p>
                        </div>
                        <div class="messus">
                            <p>{$selected.text}</p>
                        </div>
                    </div>
                    <div class="messright">
                        <img src="https://imgur.com/yGsjlYC.png" alt=""/>
                    </div>
                </div>
            {/if}
        </div>
        <div class="inputbg">
            <input onKeyPress={e => onKeyBan(e)} ref="answerBox" bind:value={answer} placeholder="Напишите сообщение...">
        </div>
    </div>
</div>