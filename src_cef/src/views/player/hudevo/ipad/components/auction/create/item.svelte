<script>
//    import { translateText } from 'lang'
    import { categorieName } from "@views/player/hudevo/ipad/components/auction/data";
    import { onInputFocus, onInputBlur } from "@views/player/hudevo/ipad/data";
    import { executeClient, executeClientAsyncToGroup, executeClientToGroup} from "@api/rage";
    import { fade } from 'svelte/transition'

    let categoryId = 0;
    executeClientAsyncToGroup("auction.getCategory").then((result) => {
        categoryId = Number(result);
    });

    let cameraLink = false;
    const updateCameraLink = (link) => {
        cameraLink = link;
    }

    import {addListernEvent, hasJsonStructure} from '@api/functions';
    import { validate } from "@api/validation";

    addListernEvent ("cameraLink", updateCameraLink);

    const updateCameraToggled = () => {
        if (cameraLink == true) {
            return window.notificationAdd(4, 9, ('Фотография загружается'), 3000);
        }
        //return window.notificationAdd(4, 9, "Временно не работает", 3000);
        window.router.setPopUp("PopupCamera", updateCameraLink)
        executeClient ("camera.open")
    }

    let title = "";
    let text = "";
    let price = "";

    const onSend = () => {
        if (!window.loaderData.delay ("auction.onSend", 1.5))
            return;

        let check;

        /*check = validate("titleAd", title);
        if(!check.valid) {
            window.notificationAdd(4, 9, check.text, 3000);
            return;
        }*/

        check = validate("textAd", text);
        if(!check.valid) {
            window.notificationAdd(4, 9, check.text, 3000);
            return;
        }

        const priceVal = Number (String(price).replace(/[^0-9,\s]/g,""));

        if(!priceVal || typeof priceVal !== "number") {
            window.notificationAdd(4, 9, ('Неверная цена'), 3000);
            return;
        }

        if (priceVal && priceVal <= 2000000000) {
            // Логика для допустимой цены
        } else if (priceVal > 2000000000) {
            window.notificationAdd(4, 9, ('Цена не может быть выше 2.000.000.000$'), 3000);
            return; // Завершение выполнения кода, если цена превышает 2.000.000.000
        }


        executeClientToGroup ("auction.add", text, !cameraLink ? "" : cameraLink, priceVal)
        executeClient('client.ipad.close');
    }

    import { onDestroy } from 'svelte'
    onDestroy(() => {
        onInputBlur ();
    });

    let isConfirmed = false;
</script>

<div class="blockadads animate" >
    <h1>Обложка объявления</h1>
    <div class="blockinfoadads">
        <p>Стандартная обложка</p>
        <div class="obloads">
            <svg width="50" height="50" viewBox="0 0 50 50" fill="none" xmlns="http://www.w3.org/2000/svg">
                <g clip-path="url(#clip0_99_184)">
                <path fill-rule="evenodd" clip-rule="evenodd" d="M33.2162 49.9996H2.09786C1.10674 49.9996 0.300781 49.1937 0.300781 48.2025V1.80489C0.300781 0.813773 1.10674 0.0078125 2.09786 0.0078125H33.2162C34.2074 0.0078125 35.0133 0.813773 35.0133 1.80489V48.2025C35.0133 49.1937 34.2074 49.9993 33.2162 49.9993V49.9996ZM28.5571 9.37816H6.75696C5.98557 9.37816 5.98557 8.20657 6.75696 8.20657H28.5571C29.3285 8.20657 29.3285 9.37816 28.5571 9.37816ZM28.5571 17.4838H6.75696C5.98557 17.4838 5.98557 16.3122 6.75696 16.3122H28.5571C29.3285 16.3122 29.3285 17.4838 28.5571 17.4838ZM28.5571 25.5891H6.75696C5.98557 25.5891 5.98557 24.4175 6.75696 24.4175H28.5571C29.3285 24.4175 29.3285 25.5891 28.5571 25.5891ZM28.5571 33.6952H6.75696C5.98586 33.6952 5.98586 32.5237 6.75696 32.5237H28.5571C29.3282 32.5237 29.3282 33.6952 28.5571 33.6952ZM28.5571 41.8008H18.6964C17.9253 41.8008 17.9253 40.6293 18.6964 40.6293H28.5571C29.3282 40.6293 29.3282 41.8008 28.5571 41.8008ZM7.93763 44.2902C6.597 44.2902 6.66731 41.761 6.48596 41.4033C6.11096 40.6627 7.11233 40.1989 7.49729 40.8156C7.77122 41.2545 7.7847 42.5558 8.04251 43.0911C10.8377 42.4457 9.64535 39.4378 11.3777 39.6648C12.1078 39.7603 12.1453 41.5038 12.9164 42.3048C14.9159 40.6003 13.1715 37.353 14.5473 37.353C15.2759 37.353 15.1318 38.2257 15.1476 38.8128C15.1898 40.3893 14.9396 42.4674 13.2876 43.4796C12.4256 44.0075 11.554 42.4574 11.1773 41.5369C10.8799 42.4697 10.2588 43.8552 8.11868 44.272C8.05804 44.2846 7.99739 44.2905 7.93733 44.2905L7.93763 44.2902ZM42.0742 49.01C41.8164 49.01 41.5893 48.8418 41.514 48.5948L38.5908 38.9303H45.5825L42.6346 48.5948C42.5982 48.715 42.524 48.8202 42.4232 48.895C42.3223 48.9697 42.2 49.01 42.0745 49.01H42.0742ZM38.4135 37.7587V14.407H45.7275L45.7094 37.7587H38.4135ZM38.4135 13.2351V5.28713C38.4135 3.26886 40.0559 1.62676 42.0742 1.62676C44.0925 1.62676 45.7346 3.26886 45.7346 5.28713L45.7284 13.2351H38.4135Z" fill="#292929" fill-opacity="0.26"/>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M49.1144 25.704C48.5214 25.704 48.0403 25.2226 48.0403 24.63V9.62023C48.0403 9.11866 47.6319 8.71056 47.1307 8.71056H45.1467C43.7322 8.71056 43.7325 6.5625 45.1467 6.5625H47.1307C48.817 6.5625 50.1884 7.93389 50.1884 9.62023V24.6302C50.1884 25.2232 49.7073 25.704 49.1144 25.704Z" fill="#292929" fill-opacity="0.26"/>
                </g>
                <defs>
                <clipPath id="clip0_99_184">
                <rect width="50" height="50" fill="white"/>
                </clipPath>
                </defs>
            </svg>                
        </div>
    </div>
    <h1>Категория объявления</h1>
    <div class="blockinfoadads">
        <p>{categorieName[categoryId]}</p>
    </div>
    <h1>Комментарий</h1>
    <textarea class="comment" bind:value={text}></textarea>
    <h1>Введите стоимость продажи</h1>
    <input class="price" bind:value={price}>
    <div class="btncreate" on:keypress={() => {}} on:click={onSend}>
        <p>Разместить объявления</p>
    </div>
</div>