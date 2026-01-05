<script>
    //import { translateText } from 'lang'
    import { format } from '@api/formatter'
    import {executeClient, executeClientAsync} from '@api/rage'
    import { accountAquacoins, accountSubscribe } from '@store/account'
    import { GetTime } from '@api/moment'
    import moment from 'moment';


    const Bool = (text) => {
        return String(text).toLowerCase() === "false";
    }
    const showPopup = (item, index) => {
        if (item.id === 0) {
            if (Bool ($accountSubscribe) && $accountAquacoins < item.price)
                return window.notificationAdd(4, 9, `Недостаточно Aquacoins!`, 3000);
        }
        else if ($accountAquacoins < item.price)
            return window.notificationAdd(4, 9, `Недостаточно Aquacoins!`, 3000);
        executeClient ("client.donate.buy.premium", item.id);
    }

    const onReward = () => {
        executeClient ("client.donate.reward");
    }

	import { onMount, onDestroy } from 'svelte';

    let unixTime = 0;
    let unixInterval = null;

    accountSubscribe.subscribe(value => {
        if (Bool (value))
            return;
        unixTime = (value !== false ? GetTime (value).diff(GetTime ()) : 0);
        if (unixTime > (86500 - (1000 * 60))) unixTime -= (1000 * 60);
    });

	onMount(() => {
		unixInterval = setInterval(() => {
            if (unixTime > 0) {
                unixTime = GetTime ($accountSubscribe).diff(GetTime ());
                if (unixTime > (86500 - (1000 * 60))) unixTime -= (1000 * 60);
            }            
        }, 1000)
    });
    
	onDestroy(() => {
        clearInterval (unixInterval);
        unixInterval = null;
	});

    let vipLists = []
    executeClientAsync("donate.vipLists").then((result) => {
        if (result && typeof result === "string") {
            vipLists = JSON.parse(result);
        }
    });
</script>

<div class="list4">
    {#each vipLists as item, index}
        <div class="blockpersprem">
            <img src="https://imgur.com/d7M9IRa.png" alt=""/>
            <h1>{item.name}</h1>
            <div class="buypersprem">
                {#if item.id === 0}
                    {#if Bool ($accountSubscribe)}
                        <p>
                            <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                                <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                            </svg>
                            {format("money", item.price)}                                       
                        </p>
                        <div class="buybtnpprem" on:keypress on:click={() => showPopup (item, index)}>Приобрести</div>
                    {:else if unixTime > 0}
                        <div class="buybtnpprem" on:keypress on:click={onReward}>{moment.utc(unixTime).format("HH:mm")}</div>
                    {:else}
                        <div class="buybtnpprem" on:keypress on:click={onReward}>{('Забрать')}</div>
                    {/if}
                {:else}
                    <p>
                        <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                            <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                        </svg>   
                        {format("money", item.price)}                                       
                    </p>
                    <div class="buybtnpprem" on:keypress on:click={() => showPopup (item, index)}>Приобрести</div>
                {/if}
            </div>
            <div class="infopersprem">
                <p>Подробнее</p>
                <span>Привилегия действует 30 дней.</span>
                {#each item.list as text, index}
                    <b>- {text}</b>
                {/each}
            </div>
        </div>
    {/each}
</div>