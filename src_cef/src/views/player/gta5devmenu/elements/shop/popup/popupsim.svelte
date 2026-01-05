
<script>
    import { format } from "@api/formatter";
    import {accountRedbucks} from "@store/account";
    import { charWanted, charMoney, charBankMoney } from '@store/chars'
    import {executeClient} from "@api/rage";
    import {validate} from "@api/validation";
    export let SetPopup;

    let number = "";

    const getPrice = (text) => {
        text = Number(text);

        const length = text.toString().length;
        if (length == 1)
            return [50000, "", "Люкс"];
        else if (length == 2)
            return [40000, "", "Люкс"];
        else if (length == 3)
            return [30000, "", "Люкс"];
        else if (length == 4)
            return [20000, "", "Редкий"];
        else if (length == 5)
            return [15000, "", "Редкий"];
        else if (length == 6)
            return [10000, "", "Уникальный"];
        else if (length == 7)
            return [7500, "", "Уникальный"];
        else if (length == 8)
            return [5000, "", "Уникальный"];
        else if (length == 9)
            return [2500, "", "Обычный"];

        return [0, "", "Обычный"];
    }

    const onBuy = () => {
        const sim = Number (number);
        let check = validate("phonenumber", sim);
        if(!check.valid) {
            window.notificationAdd(4, 9, check.text, 3000);
            return;
        }
        
        const numberData = getPrice (sim);

        if (numberData[1] === "RB" && $accountRedbucks < numberData[0])
            return window.notificationAdd(4, 9, `Недостаточно Redbucks!`, 3000);
        else {

            if (!window.loaderData.delay ("donate.onBuy", 1.5))
                return;


            executeClient ("client.donate.buySim", sim);
        }
    }

    const exit = () => {
        SetPopup ()
    }
</script>

<div class="opendialogpersm"  on:mouseenter on:mouseleave>
    <div class="dialogpm">
        <div class="headdial">
            <h1>Номер телефона</h1>
            <span on:keypress on:click={exit}>
                <svg width="13" height="13" viewBox="0 0 13 13" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <path d="M1.5 1.5L6.5 6.5M11.5 11.5L6.5 6.5M6.5 6.5L11.5 1.5L1.5 11.5" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                </svg>                                        
            </span>                                    
        </div>
        <div class="infodial">
            <p>Введите желаемый номер. Номер не должен начинаться с 0. Ваш {getPrice (number)[2]} номер телефона подчеркнет индивидуальность и позволит ощутить себя по-настоящему эксклюзивно! Цена формируется динамически в зависимости от количества символов.</p>
        </div>
        <input type="text" placeholder="AQUA" bind:value={number} maxLength={8}>
        <div class="infodialdop">
            <div class="lineidp"></div>
            <div class="idilp">
                <b>Подробнее:</b>
                <p>Введите желаемый номер. Номер не должен начинаться с 0. Ваш {getPrice (number)[2]} номер телефона подчеркнет индивидуальность и позволит ощутить себя по-настоящему эксклюзивно! Цена формируется динамически в зависимости от количества символов.</p>
            </div>
        </div>
        <div class="btnsdial">
            <div class="btndial" on:keypress on:click={onBuy}>
                <p>Купить за</p>
                <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                    <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                </svg>
                <b>{format("money", getPrice (number)[0])}{getPrice (number)[1]}</b>                                        
            </div>
            <div class="btndial" on:keypress on:click={exit}>
                <p>Отмена</p>                                       
            </div>
        </div>
    </div>
</div>