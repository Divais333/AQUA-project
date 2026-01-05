<script>
    import liveryConfig from "./configs/livery.json";
    import { getStickerPicture } from "./modules/picture";
    import { executeClient } from "@api/rage";

    import "./style.scss";
    export let viewData;

    $: if (viewData != null) {
        viewData = JSON.parse(viewData);
        layers = viewData.stickers;
    }

    let items = liveryConfig.stickers,
        selectedItem = null,
        layers = [{ Id: 1 }];

    function selectSticker(item) {
        if (selectedItem == item) {
            selectedItem = null;
            executeClient("e-dev.vehicleLivery.remove_currentLayer");
        }
        else {
            if (selectedItem != null)
                executeClient("e-dev.vehicleLivery.remove_currentLayer");

            selectedItem = item;
            executeClient("e-dev.vehicleLivery.add_sticker", JSON.stringify(item));
        }
    }

    function buy() {
        if (selectedItem == null)
            return;

        executeClient("e-dev.vehicleLivery.buy", selectedItem.Id);
    }

    function removeLayer(index) {
        executeClient("e-dev.vehicleLivery.remove_layer", index);
    }

    window.vehicleLivery.onRejectBuy = (toggle) => {
        if (toggle) {
            selectedItem = null;
        }
    };

    window.vehicleLivery.updateLayers = (jsonLayers) => {
        if (typeof jsonLayers == "string")
            jsonLayers = JSON.parse(jsonLayers);

        layers = jsonLayers;
    }

    
</script>



<div class="vehicleLivery">
    <div class="header-info">
        <div class="title">
            ВИНИЛ <b>АТЕЛЬЕ</b>
        </div>

        <div class="help">
            <div class="help-row">
                <div class="help-button">W</div>
                <div class="help-button">A</div>
                <div class="help-button">S</div>
                <div class="help-button">D</div>
                <div class="help-text">
                    Перемещение
                </div>
            </div>
            <div class="help-row">
                <div class="help-button">CTRL + W/A/S/D</div>
                <div class="help-text">
                    Масштаб
                </div>
            </div>
            <div class="help-row">
                <div class="help-button">Q</div>
                <div class="help-button">E</div>
                <div class="help-text">
                    Вращать
                </div>
            </div>
            <div class="help-row">
                <div class="help-button">Z</div>
                <div class="help-text">
                    Отразить по вертикали
                </div>

                <div class="help-button">X</div>
                <div class="help-text">
                    Отразить по горизонтали
                </div>
            </div>
            <div class="help-row">
                <div class="help-button">UP</div>
                <div class="help-button">DOWN</div>
                <div class="help-text">
                    Индекс слоев
                </div>
            </div>
        </div>
    </div>

    <div class="layers-block">
        {#each layers as item, index }
            <div class="layer-item">
                <div class="layer-name">{items.find(x => x.Id == item.Id).Name}</div>
                <button on:click={() => removeLayer(index)} class="layer-button delete">

                </button>
            </div>
        {/each}
    </div>

    <div class="bottom-block">
        <div class="elements-block">
            {#each items as item, index}
                <button on:click={() => selectSticker(item)} class="element" class:selected={selectedItem == item}>
                    <div class="photo">
                        <img src={getStickerPicture(item.Path)} alt="">
                    </div>
    
                    <div class="name-block">
                        <div class="name">{item.Name}</div>
                        <div class="price">{item.Cost} {
                            item.PaymentType == 0 ? "$" : "AC"
                        }</div>
                    </div>
                </button>
            {/each}
        </div>

        <div class="buy-block">
            <div class="payment-info">
                <div class="payment-text">
                    К оплате
                </div>

                <div class="payment-total">
                    { selectedItem != null ? selectedItem.Cost : 0 } {
                        selectedItem == null || selectedItem.PaymentType == 0 ? "$" : "AC"
                    }
                </div>
            </div>

            <button on:click={() => buy()} class="payment-button buy">
                Купить
            </button>
        </div>
    </div>
</div>