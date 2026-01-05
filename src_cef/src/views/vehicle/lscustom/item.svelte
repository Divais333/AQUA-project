<script>
//    import { translateText } from 'lang'
    import { executeClient } from '@api/rage'
    export let id;
    export let icon;
    export let text;
    export let title;
    export let price;
    export let onSelectItem;
    export let selectItem;
    export let lvl = false;

    const onSelect = (index) => {
        onSelectItem (index);
        executeClient ('client.custom.item', index);
    }

    const onBuy = () => {
        executeClient ('client.custom.buy')
    }
</script>

<div class={"itemlsc " + (selectItem !== id || "active")} on:keypress={() => {}} on:click={onBuy} on:mouseenter={e => onSelect (id)}>
    <p>{@html text}</p>
    <img class="itemlsc1" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/business/lsc/{title}.png" alt="">
    <span>{price}$</span>
</div>
