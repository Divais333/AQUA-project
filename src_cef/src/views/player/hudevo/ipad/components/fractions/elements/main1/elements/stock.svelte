<script>
    //import { translateText } from 'lang'
    import { Loc } from '@api/localization_cef'
    import { executeClientToGroup, executeClientAsyncToGroup } from "@api/rage";

    let stock = {}

    const getStock = () => {
        executeClientAsyncToGroup("getStock").then((result) => {
            if (result && typeof result === "string")
                stock = JSON.parse(result);
        });
    }
    getStock();

    import { addListernEvent } from "@api/functions";
    addListernEvent ("table.isStock", getStock)

    const updateGunStock = () => {
        executeClientToGroup("updateGunStock")
    }

    const updateStock = () => {
        executeClientToGroup("updateStock")
    }
</script>

{#if stock.isGunAccessStock}
    <div class="btns">
        {#if stock.isGunAccessStock}
        <div class="btnappf">
            <p on:keypress={() => {}} on:click={updateGunStock}>
                {stock.isGunStock ? $Loc('IPADORGANIZATION::CLOSE_STOCK') : $Loc('IPADORGANIZATION::OPEN_STOCK')}
            </p>
        </div>
        {/if}
        {#if stock.isAccessStock}
        <div class="btnappf">
            <p on:keypress={() => {}} on:click={updateStock}>
                {stock.isStock ? $Loc('IPADORGANIZATION::FORBID_CRAFT') : $Loc('IPADORGANIZATION::ALLOW_CRAFT')}
            </p>
        </div>
        {/if}
    </div>
{:else}
    <div class="info">
        <h1>{$Loc('IPADORGANIZATION::STOCK_TITLE')}</h1>
        <div class="dop">
            <p>{$Loc('IPADORGANIZATION::CRAFT_LABEL')}</p>
            <span>{stock.isStock ? $Loc('IPADORGANIZATION::ALLOWED') : $Loc('IPADORGANIZATION::FORBIDDEN')}</span>
        </div>
    </div>

    {#if stock.isAccessStock}
        <div class="btnappf">
            <p on:keypress={() => {}} on:click={updateStock}>
                {stock.isStock ? $Loc('IPADORGANIZATION::FORBID_CRAFT') : $Loc('IPADORGANIZATION::ALLOW_CRAFT')}
            </p>
        </div>
    {/if}
{/if}