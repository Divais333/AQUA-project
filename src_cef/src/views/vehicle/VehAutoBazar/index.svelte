<script>
    import './main.sass'
    import { executeClient } from '@api/rage'
    import { format } from '@api/formatter'  
    const BuyVehicle = () => {
    executeClient('client.carmarket.buy', marketIddata.MarketId, infodata.Number);
    // window.router.setView(''); // Разкомментируйте, если нужно изменить вид
};

const BackVehicle = () => {
    executeClient('client.carmarket.back', marketIddata.MarketId, infodata.Number);
    // window.router.setView(''); // Разкомментируйте, если нужно изменить вид
};
  // this.CallServer("Carmarket.Buy", this.MarketId, this.Data.Number);

    const Close = () =>{
        executeClient ('Carmarket.Close');
        // window.router.setView('');
    };
    var infodata = {
    "Model": "comet2",
    "Owner": {
        "Id": "player.GetUUID()",
        "Name": "player.Name"
    },
    "Price": "limit",
    "FuelType": "Regular",
    "Mile": "1000",
    "Slots": "vMain.GetMaxSlots(NAPI.Util.GetHashKey(vehicleData.Model))",
    "NumberPlate": "vehicleData.Number",
    "Components": {
        "Engine": "vehicleData.Components.Engine",
        "Brakes": "vehicleData.Components.Brakes",
        "Transmission": "vehicleData.Components.Transmission",
        "Suspension": "vehicleData.Components.Suspension",
        "Turbo": "vehicleData.Components.Turbo"
    }
};

var marketIddata = { "MarketId": "" };
var visiblevehsale = false;

window.OpenAutoBazarMenu = (data) => {
    // Консоль лог для отладки
    console.info(data);

    // Если data это строка, то её нужно распарсить
    let parsedData = typeof data === 'string' ? JSON.parse(data) : data;

    // Убедитесь, что parsedData имеет нужную структуру
    if (parsedData && parsedData.MarketId && parsedData.Data) {
        // Доступ к MarketId и другим данным через parsedData
        marketIddata.MarketId = parsedData.MarketId; // Присваиваем MarketId
        infodata = parsedData.Data; // Присваиваем Data

        visiblevehsale = true; // Открываем видимость меню
    } else {
      //  console.error('Данные не содержат ожидаемую структуру:', parsedData);
    }
};


    var checkboxselected = false;
</script>
{#if (visiblevehsale)}
    <div id="Veh-Sell-Menu">
        <div class="box_sell_menu">
            <div on:click={() => Close} class="close">
                <svg xmlns="http://www.w3.org/2000/svg" width="1.5853703703703703vh" height="1.5852777777777776vh" viewBox="0 0 17.122 17.121">
                    <g transform="translate(1.061 1.061)" stroke="#fff">
                    <path d="M0,0,15,15" fill="none" stroke-linecap="square" stroke-miterlimit="10" stroke-width="2"></path>
                    <path d="M6.929,0l-15,15" transform="translate(8.071)" stroke-linecap="square" stroke-miterlimit="10" stroke-width="2"></path>
                    </g>
                </svg>
            </div>
            <div class="seller-info">
                <div class="seller-info__text-hint">Продавец:</div>
                <div class="seller-info__text-nickname">{ infodata.Owner.Name }</div>
                <div class="seller-info__text-id">#{ infodata.Owner.Id }</div>
            </div>
            <div class="picture-viewbox">
                <div class="vehicle-name">
                    <div class="title-container">
                        <span class="vehicle-name__text">{ infodata.Model }</span>
                    </div>
                </div>
                <div class="vehicle-data">
                    <div class="vehicle-number">
                        <span class="vehicle-number__text">{ infodata.NumberPlate }</span>
                    </div>
                    <div class="capacity">
                        <span class="capacity__text">{ infodata.Slots }</span>
                        <svg data-v-071716d7="" xmlns="http://www.w3.org/2000/svg" width="1.2962962962962963vh" height="1.2962962962962963vh" viewBox="0 0 14 14" class="capacity__icon">
                            <g id="вес" transform="translate(-1 -1)">
                            <rect width="14" height="14" rx="3" transform="translate(1 1)" fill="#fcfcfc" opacity="0.2"></rect>
                            <path d="M5.309-1.808H3.835L2.4-4.244l-.439.691v1.745H.708V-8.033H1.959v2.828L3.713-8.033H5.169L3.181-5.1Zm2.6.112A2.342,2.342,0,0,1,6-2.583a3.576,3.576,0,0,1-.723-2.333A3.572,3.572,0,0,1,6-7.254a2.347,2.347,0,0,1,1.909-.882,2.034,2.034,0,0,1,1.274.4,2.588,2.588,0,0,1,.8,1.031l-1.017.476a1.135,1.135,0,0,0-1.055-.793,1.121,1.121,0,0,0-.975.56,2.8,2.8,0,0,0-.369,1.549,2.8,2.8,0,0,0,.369,1.549,1.121,1.121,0,0,0,.975.56,1.2,1.2,0,0,0,.943-.373v-.943H7.689v-1.1h2.352v2.539A2.671,2.671,0,0,1,7.913-1.7Z" transform="translate(2.625 12.916)" fill="#fcfcfc"></path>
                            </g>
                        </svg>
                    </div>
                </div>
                <img class="vehicle-picture" src="https://cdn.majestic-files.com/public/master/static/img/vehicles/{infodata.Model}.png">
                <div class="vehicle-meta">
                    <div class="original-price">
                        <span class="original-price__text">Гос. цена:</span>
                        <span class="original-price__value">${format("money", infodata.govPrice)}</span>
                    </div>
                    <div class="fuel-type">
                        <span class="fuel-type__text">Тип топлива:</span>
                        <span class="fuel-type__value">{ infodata.FuelType }</span>
                    </div>
                    <!-- <div class="mileage">
                        <span class="mileage__text">Пробег:</span>
                        <span class="mileage__value">100.24 км</span>
                    </div> -->
                </div>
            </div>
            <div class="container">
                <div class="content">
                    <div class="tuning">
                        <div class="tuning__title">Технический тюнинг:</div>
                        <div class="tune-items">
                            <div class="tune">
                                <img class="tune__picture" src="https://cdn.majestic-files.com/public/master/static/img/trade/tune/11.svg" alt="">
                                <div class="tune__level">{ infodata.Components.Engine }</div>
                            </div>
                            <div class="tune">
                                <img data-v-071716d7="" class="tune__picture" src="https://cdn.majestic-files.com/public/master/static/img/trade/tune/12.svg" alt="">
                                <div class="tune__level">{ infodata.Components.Brakes }</div>
                            </div>
                            <div class="tune">
                                <img data-v-071716d7="" class="tune__picture" src="https://cdn.majestic-files.com/public/master/static/img/trade/tune/13.svg" alt="">
                                <div class="tune__level">{ infodata.Components.Transmission }</div>
                            </div>
                            <div class="tune">
                                <img data-v-071716d7="" class="tune__picture" src="https://cdn.majestic-files.com/public/master/static/img/trade/tune/15.svg" alt="">
                                <div class="tune__level">{ infodata.Components.Suspension }</div>
                            </div>
                            <div class="tune">
                                <img data-v-071716d7="" class="tune__picture" src="https://cdn.majestic-files.com/public/master/static/img/trade/tune/18.svg" alt="">
                                <div class="tune__level">{ infodata.Components.Turbo }</div>
                            </div>
                        </div>
                        <!-- <div class="vehicle-status">
                            <div class="vehicle-status__title">Состояние транспорта:</div>
                            <div class="list"></div>
                        </div> -->
                    </div>
                    <div class="vehicle-price">
                        <span class="vehicle-price__text">Стоимость транспорта:</span>
                        <span class="vehicle-price__value">${format("money", infodata.Price)}</span>
                    </div>
                    <div class="confirm-action">
                        <div class={'checkbox ' + (checkboxselected ? 'confirmed' : '')}>
                            <input on:change={ (e) => checkboxselected = e.target.checked } id="confirm" type="checkbox" class="checkbox__input">
                            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 13.398 10.113"><path data-v-071716d7="" d="M5.435,8.915l3.816,3.73,8.184-8" transform="translate(-4.736 -3.929)" fill="none" stroke-width="2"></path></svg>
                        </div>
                        <label for="confirm" class="confirm-action__text">Чтобы продолжить нажмите галочку</label>
                    </div>
                </div>
                <div class="control-buttons">
                    <div on:click={() => BuyVehicle()} class={'control-button '+ 'opasitybutton ' + (!checkboxselected ? 'disable' : 'active')}>Купить</div>
                    <div on:click={() => BackVehicle()} class="control-button">Забрать авто с продажи</div>
                </div>
            </div>
        </div>
    </div>
{/if}