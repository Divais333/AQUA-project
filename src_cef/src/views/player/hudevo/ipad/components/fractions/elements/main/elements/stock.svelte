<script>
    import { Loc } from '@api/localization_cef'
    //import { translateText } from 'lang'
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
                {stock.isGunStock ? $Loc('IPAD::CLOSE_STOCK') : $Loc('IPAD::OPEN_STOCK')}
            </p>
        </div>
        {/if}
        {#if stock.isAccessStock}
        <div class="btnappf">
            <p on:keypress={() => {}} on:click={updateStock}>
                {stock.isStock ? $Loc('IPAD::FORBID_CRAFT') : $Loc('IPAD::ALLOW_CRAFT')}
            </p>
        </div>
        {/if}
    </div>
{:else}
    <div class="info">
        <h1>{$Loc('IPAD::STOCK')}</h1>
        <div class="dop">
            <p>{$Loc('IPAD::CRAFT')}</p>
            <span>{stock.isStock ? $Loc('IPAD::ALLOWED') : $Loc('IPAD::FORBIDDEN')}</span>
        </div>
    </div>

    {#if stock.isAccessStock}
        <div class="btnappf">
            <p on:keypress={() => {}} on:click={updateStock}>
                {stock.isStock ? $Loc('IPAD::FORBID_CRAFT') : $Loc('IPAD::ALLOW_CRAFT')}
            </p>
        </div>
    {/if}
{/if}
