<script>
//    import { translateText } from 'lang'
    import { Loc } from '@api/localization_cef'
    import { executeClient } from '@api/rage'
    import { format } from '@api/formatter'
    import { charBankMoney } from '@store/chars';
    export let activeMain;
    export let subdata;
    export let type;
    export let placeholder;
    export let menuItem;

    let value = "";
    let icon = 'dollar';
    $: {
        if (placeholder === 'Transfer account') {
            icon = 'card';
        } else {
            icon = 'dollar';
        }
    }
    const onNext = () => {
        executeClient ('atmVal', value);
        value = ""
    }

    const onPrev = () => {
        executeClient ('atmCB', type, 0);
        value = ""
    }
	const onHandleInput = (value, num) => {
        value = Math.round(value.replace(/\D+/g, ""));
        if (value < 1) value = 1;
        else if (num === 6 && value > 9999999) value = 9999999;
        else if (num === 10 && value > 99999999) value = 99999999;
    }
</script>
<div class="inputmenu2">
    {#if activeMain === 2 || activeMain === 3}
        <h1>{menuItem [activeMain].title}</h1>
        <div class="balance">
            <h1>{$Loc('ATM-7')}:</h1>
            <p>$ {format("money", $charBankMoney)}</p>
            <span>{placeholder}</span>
            {#if icon == "card"}
                <input bind:value={value} type="text" on:input={(event) => onHandleInput (event.target.value, 10)} placeholder="000" maxLength={10}/>
                {:else}
                <input bind:value={value} type="text" on:input={(event) => onHandleInput (event.target.value, 6)} placeholder="000" maxLength={8}/>
            {/if}
        </div>
        {#if subdata.length}
            <div class="balancedop">
                <p>{$Loc('ATM-8')}:<span>${format("money", subdata.split('/')[0])}</span></p>
                <p>{$Loc('ATM-9')}:<span>${format("money", subdata.split('/')[1])}</span></p>
            </div>
        {/if}
        {:else}
        <h1>{menuItem [activeMain].title}</h1>
        <div class="balance">
            <h1>{$Loc('ATM-7')}:</h1>
            <p>$ {format("money", $charBankMoney)}</p>
            <span>{placeholder}</span>
            {#if icon == "card"}
                <input bind:value={value} type="text" on:input={(event) => onHandleInput (event.target.value, 10)} placeholder="000" maxLength={10}/>
                {:else}
                <input bind:value={value} type="text" on:input={(event) => onHandleInput (event.target.value, 6)} placeholder="000" maxLength={8}/>
            {/if}
        </div>
    {/if}
    <div class="btnatm">
        <div class="blockbtny" on:keypress={() => {}} on:click={onNext}>
            <p>{$Loc('ATM-10')}</p>
        </div>
        <div class="blockbtnn" on:keypress={() => {}} on:click={onPrev}>
            <p>{$Loc('ATM-11')}</p>
        </div>
    </div>
</div>
