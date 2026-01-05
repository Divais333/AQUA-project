<script>
    import { Loc } from '@api/localization_cef'
    //import { translateText } from 'lang'
    import { isPopupBuyOpened } from '../../stores.js'
    import { format } from '@api/formatter'
    import { accountRedbucks } from '@store/account'
    import { setGroup, executeClient, executeClientToGroup, executeClientAsyncToGroup} from '@api/rage'
    import { serverDonatMultiplier, serverId } from '@store/server'
    
    setGroup (".battlepass.");

    const pricePremium = 19999;

    let isPremium = 0;
    executeClientAsyncToGroup("getPremium").then((result) => {
        isPremium = result;
    });

    export let popupData;

    if (!popupData) popupData = {
        id: 0,
        title: "Покупка випр",
        data: [
            1000,
            500
        ]
    }


    let selectType = 0;


    const config = {
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded'
        }
    }

    const onDonate1 = () => {
        if (!selectType) {
          // window.notificationAdd(4, 9, `Вы начали процесс покупки Battle Pass. Совершите донат через личный кабинет (aquapro.fun/donate.html в размере 500 руб, вы получите 1000 AC и Battle Pass в подарок!`, 25000);
            executeClient("client.donatepack.rb", 0, "1000rub");
            executeClient ("client.donatepack.close");
        } else {
          //  window.notificationAdd(4, 9, `Вы начали процесс покупки Battle Pass. Совершите донат через личный кабинет (aquapro.fun/donate.html в размере 500 руб, вы получите 1000 AC и Battle Pass в подарок!`, 25000);
            executeClient ("client.donatepack.rb", 0, "1000rub");
            executeClient ("client.donatepack.close");
        }
    }

    const onDonate2 = () => {
        if (!selectType) {
           // window.notificationAdd(4, 9, `Вы начали процесс покупки Battle Pass. Совершите донат через личный кабинет (aquapro.fun/donate.html в размере 500 руб, вы получите 1000 AC и Battle Pass в подарок!`, 25000);
            executeClient("client.donatepack.rb", 0, "5000rub");
            executeClient ("client.donatepack.close");
        } else {
            
           // window.notificationAdd(4, 9, `Вы начали процесс покупки Battle Pass. Совершите донат через личный кабинет (aquapro.fun/donate.html в размере 500 руб, вы получите 1000 AC и Battle Pass в подарок!`, 25000);
            executeClient ("client.donatepack.rb", 0, "5000rub");
            executeClient ("client.donatepack.close");
        }
    }

    const onDonate3 = () => {
        if (!selectType) {
           // window.notificationAdd(4, 9, `Вы начали процесс покупки Battle Pass. Совершите донат через личный кабинет (aquapro.fun/donate.html в размере 500 руб, вы получите 1000 AC и Battle Pass в подарок!`, 25000);
            executeClient("client.donatepack.rb", 0, "10000rub");
            executeClient ("client.donatepack.close");
        } else {
            
           // window.notificationAdd(4, 9, `Вы начали процесс покупки Battle Pass. Совершите донат через личный кабинет (aquapro.fun/donate.html в размере 500 руб, вы получите 1000 AC и Battle Pass в подарок!`, 25000);
            executeClient ("client.donatepack.rb", 0, "10000rub");
            executeClient ("client.donatepack.close");
        }
    }

    const getPrice = (price, type) => {
        if (type === 1)
            return price;

        return Math.floor (price / $serverDonatMultiplier);
    }

    const onBuyPremium = () => {
        if (isPremium)
            return;
        else if (!window.loaderData.delay ("battlePass.onBuyPremium", 1))
            return;

        executeClientToGroup ("buyPremium");

        onClose ();
    }

    const onClose = () => isPopupBuyOpened.set(false);
</script>

<div class="battlepass1">
    <div class="head">
        <img src="https://imgur.com/WemQvXG.png" alt=""/>
        <span>{$Loc('BATTLEPASS::TITLE')}</span>
    </div>
    <div class="selectexp">
        <div class="blockupgradebp">
            <h1>{$Loc('BATTLEPASS::STARTER_TITLE')}</h1>
            <span>{$Loc('BATTLEPASS::STARTER_DESC1')}</span>
            <span>{$Loc('BATTLEPASS::STARTER_DESC2')}</span>
            <div class="btnlist">
                <div class="btnbpbuy" on:keypress={() => {}} on:click={onClose}>
                    <p>{$Loc('BATTLEPASS::KEEP_STARTER')}</p>
                </div>
            </div>
        </div>
        <div class="blockupgradebp">
            <h1>{$Loc('BATTLEPASS::PREMIUM_TITLE')}</h1>
            <span>{$Loc('BATTLEPASS::PREMIUM_DESC')}</span>
            <div class="btnlist">
                <div class="btnbpbuy" on:keypress on:click={onDonate1}>
                    <p>{$Loc('BATTLEPASS::PURCHASE_FOR')}</p>
                    <svg width="21" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <g clip-path="url(#clip0_498_3111)">
                        <rect x="0.203125" width="20.9091" height="20" rx="2" fill="#66CCFF"></rect>
                        <path d="M6.72412 4.43115H10.6865C11.7119 4.43115 12.5469 4.75342 13.1914 5.39795C13.8408 6.04248 14.1655 6.87744 14.1655 7.90283C14.1655 8.93311 13.8359 9.77295 13.1768 10.4224C12.5225 11.0669 11.6753 11.3892 10.6353 11.3892H8.36475V15H6.72412V4.43115ZM8.36475 5.81543V10.0122H10.2471C10.96 10.0122 11.5117 9.8291 11.9023 9.46289C12.293 9.09668 12.4883 8.5791 12.4883 7.91016C12.4883 7.24609 12.293 6.73096 11.9023 6.36475C11.5166 5.99854 10.9673 5.81543 10.2544 5.81543H8.36475Z" fill="white"></path>
                        </g>
                        <defs>
                        <clipPath id="clip0_498_3111">
                        <rect width="20.9091" height="20" fill="white"></rect>
                        </clipPath>
                        </defs>
                    </svg>                                   
                    <p>1000</p>
                </div>
                <!-- <div class="btnbpbuy" on:keypress on:click={onDonate1}>
                    <p>Приобрести за</p>
                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                        <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                    </svg>                       
                    <p>{popupData.data[0]}</p>
                </div> -->
            </div>
        </div>
        <div class="blockupgradebp">
            <h1>{$Loc('BATTLEPASS::GOLD_TITLE')}</h1>
            <span>{$Loc('BATTLEPASS::GOLD_DESC')}</span>
            <div class="btnlist">
                <div class="btnbpbuy" on:keypress on:click={onDonate2}>
                    <p>{$Loc('BATTLEPASS::PURCHASE_FOR')}</p>
                    <svg width="21" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <g clip-path="url(#clip0_498_3111)">
                        <rect x="0.203125" width="20.9091" height="20" rx="2" fill="#66CCFF"></rect>
                        <path d="M6.72412 4.43115H10.6865C11.7119 4.43115 12.5469 4.75342 13.1914 5.39795C13.8408 6.04248 14.1655 6.87744 14.1655 7.90283C14.1655 8.93311 13.8359 9.77295 13.1768 10.4224C12.5225 11.0669 11.6753 11.3892 10.6353 11.3892H8.36475V15H6.72412V4.43115ZM8.36475 5.81543V10.0122H10.2471C10.96 10.0122 11.5117 9.8291 11.9023 9.46289C12.293 9.09668 12.4883 8.5791 12.4883 7.91016C12.4883 7.24609 12.293 6.73096 11.9023 6.36475C11.5166 5.99854 10.9673 5.81543 10.2544 5.81543H8.36475Z" fill="white"></path>
                        </g>
                        <defs>
                        <clipPath id="clip0_498_3111">
                        <rect width="20.9091" height="20" fill="white"></rect>
                        </clipPath>
                        </defs>
                    </svg>                                
                    <p>5.000</p>
                </div>
                <!-- <div class="btnbpbuy" on:keypress on:click={onDonate1}>
                    <p>Приобрести за</p>
                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                        <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                    </svg>                       
                    <p>{popupData.data[0]}</p>
                </div> -->
            </div>
        </div>
        <div class="blockupgradebp">
            <h1>{$Loc('BATTLEPASS::ROYAL_TITLE')}</h1>
            <span>{$Loc('BATTLEPASS::ROYAL_DESC')}</span>
            <div class="btnlist">
                <div class="btnbpbuy" on:keypress on:click={onDonate3}>
                    <p>{$Loc('BATTLEPASS::PURCHASE_FOR')}</p>
                    <svg width="21" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <g clip-path="url(#clip0_498_3111)">
                        <rect x="0.203125" width="20.9091" height="20" rx="2" fill="#66CCFF"></rect>
                        <path d="M6.72412 4.43115H10.6865C11.7119 4.43115 12.5469 4.75342 13.1914 5.39795C13.8408 6.04248 14.1655 6.87744 14.1655 7.90283C14.1655 8.93311 13.8359 9.77295 13.1768 10.4224C12.5225 11.0669 11.6753 11.3892 10.6353 11.3892H8.36475V15H6.72412V4.43115ZM8.36475 5.81543V10.0122H10.2471C10.96 10.0122 11.5117 9.8291 11.9023 9.46289C12.293 9.09668 12.4883 8.5791 12.4883 7.91016C12.4883 7.24609 12.293 6.73096 11.9023 6.36475C11.5166 5.99854 10.9673 5.81543 10.2544 5.81543H8.36475Z" fill="white"></path>
                        </g>
                        <defs>
                        <clipPath id="clip0_498_3111">
                        <rect width="20.9091" height="20" fill="white"></rect>
                        </clipPath>
                        </defs>
                    </svg>                                
                    <p>10.000</p>
                </div>
                <!-- <div class="btnbpbuy" on:keypress on:click={onDonate1}>
                    <p>Приобрести за</p>
                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                        <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                    </svg>                       
                    <p>{popupData.data[0]}</p>
                </div> -->
            </div>
        </div>
    </div>
</div>
