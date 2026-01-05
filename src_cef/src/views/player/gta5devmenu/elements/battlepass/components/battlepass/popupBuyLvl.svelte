<script>
    //import { translateText } from 'lang'
    import { Loc } from '@api/localization_cef'
    import { isPopupLvlOpened } from '../../stores.js'
    import { format } from '@api/formatter'
    import { accountAquacoins } from '@store/account'
    import { setGroup, executeClientToGroup} from '@api/rage'
    setGroup (".battlepass.");

    const prices = [
        {
            name: $Loc('BATTLEPASS::1LVL'),
            lvl: 1,
            priceRB: 1600
        },
        {
            name: $Loc('BATTLEPASS::5LVL'),
            lvl: 5,
            priceRB: 6666
        },
        {
            name: $Loc('BATTLEPASS::25LVL'),
            lvl: 25,
            priceRB: 29999
        },
        
    ]

    const onBuyLvl = (index) => {
        if (!window.loaderData.delay ("battlePass.onBuyLvl", 1))
            return;
        else if ($accountAquacoins < prices.priceRB)
            return window.notificationAdd(4, 9, $Loc('BATTLEPASS:NO::AC'), 3000);

        executeClientToGroup ("buyLvl", index);
        window.notificationAdd(3, 9, `Поздравляем с покупкой уровня(ней)! `, 5000);

        onClose ();
    }

    const onClose = () => isPopupLvlOpened.set(false);
</script>

<div class="battlepass1">
    <div class="head">
        <img src="https://imgur.com/WemQvXG.png" alt=""/>
        <span>{$Loc('GAMEMENU::WINTER_PASS')}</span>
    </div>
    <div class="selectexp">
        {#each prices as item, index}
            <div class="blockexp">
                <h1>{item.name}</h1>
                <span>
                    {format("money", item.priceRB)}
                    <img src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/acoin.svg" alt="" width="17" height="17" style="position: relative; left: 5px; top: 0px;">
       
                </span>
                <div class="blockexpname">
                    <svg width="72" height="72" viewBox="0 0 72 72" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M71.9324 36.5L35.4324 71.5L0 36.5H21.9324V0H49.9324V36.5H71.9324Z" fill="url(#paint0_linear_691_905)"/>
                        <defs>
                        <linearGradient id="paint0_linear_691_905" x1="35.9662" y1="0" x2="35.9662" y2="71.5" gradientUnits="userSpaceOnUse">
                        <stop offset="0.035" stop-color="white" stop-opacity="0"/>
                        <stop offset="0.965" stop-color="white" stop-opacity="0.2"/>
                        </linearGradient>
                        </defs>
                    </svg>
                    <div class="tablenameexp">
                        <p>{$Loc('GAMEMENU::RAISE_LEVELS')} {item.lvl} {$Loc('GAMEMENU::RAISE_LEVELS:1')} </p>
                    </div>                                        
                </div>
                <span>
                    {item.lvl * 50}
                    <svg width="22" height="22" viewBox="0 0 22 22" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M7.33027 17.3556L3.6582 11.0003L7.33027 4.64502H14.6694L18.3415 11.0003L14.6694 17.3556H7.33027Z" fill="#73E7FF"/>
                        <path d="M11 4.64502V17.3556H14.6696L18.3416 11.0003L14.6696 4.64502H11Z" fill="#66CCFF"/>
                        <path d="M16.5308 1.42236L16.5179 4.96728L13.927 5.93408H8.07457L5.48355 4.96728L5.4707 1.42236H16.5308Z" fill="#66CCFF"/>
                        <path d="M22 11L16.5301 20.5777L13.861 19.4756L13.9262 16.066L16.8523 11L19.1875 9.71094L22 11ZM8.07383 16.066L8.06094 18.3219L5.46996 20.5777L0 11L2.72323 9.71094L5.1477 11L8.07383 16.066Z" fill="#59ABFF"/>
                        <path d="M8.07383 5.93408L5.1477 11.0001H0L5.46997 1.42236L8.07383 5.93408Z" fill="#4D87FF"/>
                        <path d="M16.5308 20.5776H5.4707L8.07457 16.0659H13.927L16.5308 20.5776Z" fill="#66CCFF"/>
                        <path d="M11 20.5776H16.5301L13.9262 16.0659H11V20.5776Z" fill="#4D87FF"/>
                        <path d="M11 5.93408H13.9262L16.5172 4.96728L16.5301 1.42236H11V5.93408Z" fill="#59ABFF"/>
                        <path d="M21.9996 11.0001H16.8519L13.9258 5.93408L16.5296 1.42236L21.9996 11.0001Z" fill="#4D87FF"/>
                    </svg>                                        
                </span>
                <div class="btnexpbuy" on:keypress={() => {}} on:click={() => onBuyLvl (index)}>
                    <p>{$Loc('BATTLEPASS::PURCHASE_FOR')}</p>
                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                        <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                    </svg>                                   
                    <p>{format("money", item.priceRB)}</p>
                </div>
            </div>
        {/each}
    </div>
</div>