<script>
    //import { translateText } from 'lang'
    import { format } from '@api/formatter'
    import { accountAquacoins, accountUnique } from '@store/account'
    import { executeClient, executeClientAsync } from '@api/rage'

    const onToServer = (item) => {
        if ($accountAquacoins < getPrice (item.price, item.id, $accountUnique))
            return window.notificationAdd(4, 9, `Недостаточно Aquacoins!`, 3000);
        executeClient ("client.donate.buy.set.ac", item.id);
    }

    const getPrice = (price, index, unique) => {
        if (unique && unique.split("_")) {
            let getData = unique.split("_");
            if (getData[0] === "packages" && Number (getData[1]) === index && Number (getData[2]) === 0) {
                price = Math.round (price * 0.7);
            }
        }
        return price;
    }

    let shopList = [];
executeClientAsync("donate.getPack").then((result) => {
    if (result && typeof result === "string") {
        shopList = JSON.parse(result).map((item, index) => ({
            ...item,
            image: getImageForItem(index) // Assuming getImageForItem returns a URL based on index or item properties
        }));
    }
});

function getImageForItem(index) {
    // Example function to return image URLs based on index
    const images = [
        'https://i.imgur.com/3wFZvk1.png',
        '',
        // Add more URLs or logic to generate URLs
    ];
    return images[index % images.length]; // Loop through images if there are more items than images
}
</script>

<div class="list1">
    {#each shopList as item, index}
    <div class="blockstartnabor">
        <div class="headstna">
            <img src="{item.image}" alt="{item.name}"/>
        </div>
        <h1>Стартовый пак: {item.name}</h1>
            {#each item.list as text, index}
                <span>- {text}</span>
            {/each} 
        <div class="blockbuy">
            <div class="blockprice">
                <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="20" height="20" xml:space="preserve" version="1.1" viewBox="0 0 22 22" style="margin-left: 5px;">
                    <image width="20" height="20" xlink:href="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABYAAAAWCAYAAADEtGw7AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAALBSURBVEhLjVXPaxNBFH7WitAqVkUFDyIoKHjx5MWDd/HiHyBYbwriUaEVjyL07l3wJFo9SJtmNyYapai0jb8qoiltwya72TS/0yZpnL638ya702ysH3y8ycx733x5k5lAX7y2DoHp3EC+BDP/E2NN0htPQtQehenVg5y9A0xnF0xZQxB17uO4jBQ7sIQcw5phVgiB6QxA1D2B8TMX+Yz1GftMQTx3GuMgqzHIqZk9BYZjBZIl3+Rl/FYRF3/X9DmNeQsShTM43uOLTmcP4EJKT2Syw4/VtiBAgkXDnX9Fg8cworjp7EbRh4FFn8rZQtkTJdxeaehr22k4ExiHAN0ex0FVWySSI+ZsRbolNDt/BXwo+Dkq+hvVIJo9S47v8IROlfijypI+JrIbck0JE+OBb2DYYyQc6U4oqgJMTq9vspwO+FSUOWEtMZw4CS/3LHDylXSNZXrxrNDScnXmV0m4rk0qt+9c0cB+KtDXv7ZU508SMF+Sub3iDRJuaJMs/Ci7zuXC2wCS8sDo8BQS5bbMV/R16oCN9lsRWLz8pyauYivIJR2g+v3eyzRYVgK+V2SN7nqJHMe7Eyw8jsWxUlu8KrY8TiFXNjriqdsU8L4grGaHZYX41diUokHXhh0BfKXGg6IwV+KSXjxfkwd2c1nv9SV11ZVGLH8LYCZ3Hj/IA8SdUzX/MgQxU8R+Up+pGA821/Jdt7Ht3UtDr+Lb4lFqxRHkY2+SfuR4fb3TRuce1Vj1UF2E2TUBKc79gjHpsmP7Aa4PkPAwmPjkxRx6wNWu4VTi+kH5jDlzYGT2qddtELkf4u4F/GHb3q5hDBcKrme897wLsk3PnOfcPYdxHtkr8i8a9gIkcidZMQDvoVcbWCN41//3r6mIPb0LT9J7WakP5AZyk0jmMDoZxfEkchFJTytxETd+ATH7OiTLI1y5DQBbJsi1zk9zzRgAAAAASUVORK5CYII="/>
                </svg>   
                <p>{format("money", getPrice(item.price, index, $accountUnique))}</p>                                        
            </div>
            <div class="blockbuybtn" on:keypress on:click={() => onToServer(item)}>Приобрести</div>
        </div>
    </div>
    {/each} 
</div>
