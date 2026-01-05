<script>
    //    import { translateText } from 'lang'
        import { executeClient } from '@api/rage'
        import './css/main.sass'
        import './style.css'
        //import './fonts/style.css'
        import { ItemType, itemsInfo, ItemId } from '@json/itemsInfo.js'
        import { getPng } from './getPng.js' 
    
    
    
        let
            title = '',
            titleIcon = '',
            btn = '',
            elements = [
                { Id: 1, Name: "Мешок", Icon: "", Price: "10002", ItemId: 17 },
                { Id: 2, Name: "Burger", Icon: "", Price: "23", ItemId: 6 },
                { Id: 3, Name: "HotDog", Icon: "", Price: "56656", ItemId: 7 },
                { Id: 4, Name: "Vape", Icon: "", Price: "555", ItemId: 225 },
                { Id: 5, Name: "PistolAmmo", Icon: "", Price: "", ItemId: 200 },
                { Id: 6, Name: "Stun Gun", Icon: "", Price: "", ItemId: 109 },
            ],
            type = 0;
    
            let originalElements = [];
    
            window.smOpenFraction = (_title, _titleIcon, _btn, _json, _type = 0) => {
                title = _title;
                titleIcon = _titleIcon;
                btn = _btn;
                originalElements = JSON.parse(_json);
                elements = [...originalElements];
                type = _type;

                console.log(_json);
            }
        const configImages = [
            { name: 'Сим-карта', url: 'inventoryItems/items/sm-icon-sim.png' },
            { name: 'Рабочий топор', url: 'inventoryItems/items/244.png' },
            { name: 'Обычная кирка', url: 'inventoryItems/items/234.png' },
            { name: 'Усиленная кирка', url: 'inventoryItems/items/235.png' },
            { name: 'Профессиональная кирка', url: 'inventoryItems/items/236.png' },
            { name: 'Сумка', url: 'inventoryItems/clothes/male/bags/40_0.png' },
            { name: 'Сумка с дрелью', url: 'inventoryItems/items/15.png' },
            { name: 'Стяжки', url: 'inventoryItems/items/18.png' },
            { name: 'Мешок', url: 'inventoryItems/items/17.png' },
            { name: 'Бронежилет', url: 'inventoryItems/items/-9.png' },
            { name: 'Отмычка для замков', url: 'inventoryItems/items/11.png' },
            { name: 'Военная отмычка', url: 'inventoryItems/items/16-war.png' },
            { name: 'Радиоперехватчик', url: 'inventoryItems/items/279.png' },
            { name: 'QR-код', url: 'inventoryItems/items/270.png' },
            { name: 'Услуга по отмыву денег', url: 'inventoryItems/items/otmyv.png' },
            { name: 'Понизить розыск', url: 'inventoryItems/items/rozysk.png' },
            { name: 'Взломать наручники', url: 'inventoryItems/items/naruchniki.png' },
            { name: 'Мед. карта', url: 'inventoryItems/items/med.png' },
            { name: 'Лотерейный билет', url: 'inventoryItems/items/lottery.png' },
            { name: 'Лицензия на оружие', url: 'inventoryItems/items/litsenzia.png' },
            { name: 'Угон автотранспорта', url: 'inventoryItems/items/ugon.png' },
            { name: 'Перевозка автотранспорта', url: 'inventoryItems/items/perevozkaa.png' },
            { name: 'Перевозка оружия', url: 'inventoryItems/items/perevozkaw.png' },
            { name: 'Перевозка денег', url: 'inventoryItems/items/perevozkam.png' },
            { name: 'Перевозка трупов', url: 'inventoryItems/items/perevozkat.png' },
            { name: 'Сдать бронежилет', url: 'inventoryItems/items/-9.png' },
            { name: 'Дубинка', url: 'inventoryItems/items/181.png' },
            { name: 'Stun Gun', url: 'inventoryItems/items/109.png' },
            { name: 'Combat Pistol', url: 'inventoryItems/items/101.png' },
            { name: 'Heavy Pistol', url: 'inventoryItems/items/104.png' },
            { name: 'Pistol Mk2', url: 'inventoryItems/items/112.png' },
            { name: 'Pistol 50', url: 'inventoryItems/items/102.png' },
            { name: 'Ceramic Pistol', url: 'inventoryItems/items/151.png' },
            { name: 'Pump Shotgun Mk2', url: 'inventoryItems/items/149.png' },
            { name: 'Carbine Rifle Mk2', url: 'inventoryItems/items/133.png' },
            { name: 'Special Carbine', url: 'inventoryItems/items/129.png' },
            { name: 'Special Carbine Mk2', url: 'inventoryItems/items/134.png' },
            { name: 'SMG', url: 'inventoryItems/items/117.png' },
            { name: 'Bullpup Shotgun', url: 'inventoryItems/items/143.png' },
            { name: 'SawnOff Shotgun', url: 'inventoryItems/items/142.png' },
            { name: 'Heavy Shotgun', url: 'inventoryItems/items/146.png' },
            { name: 'Carbine Rifle', url: 'inventoryItems/items/127.png' },
            { name: 'Sniper Rifle', url: 'inventoryItems/items/136.png' },
            { name: 'Combat PDW', url: 'inventoryItems/items/119.png' },
            { name: 'Combat MG', url: 'inventoryItems/items/121.png' },
            { name: 'Combat MG Mk2', url: 'inventoryItems/items/125.png' },
            { name: 'Bullpup Rifle', url: 'inventoryItems/items/130.png' },
            { name: 'Аптечка', url: 'inventoryItems/items/1.png' },
            { name: 'Дробь', url: 'inventoryItems/items/204.png' },
            { name: 'Малый калибр', url: 'inventoryItems/items/201.png' },
            { name: 'Автоматный калибр', url: 'inventoryItems/items/202.png' },
            { name: 'Снайперский калибр', url: 'inventoryItems/items/203.png' },
            { name: 'Пистолетный калибр', url: 'inventoryItems/items/200.png' },
            { name: 'AP Pistol', url: 'inventoryItems/items/108.png' },
            { name: 'Assault SMG', url: 'inventoryItems/items/118.png' },
            { name: 'Sweeper Shotgun', url: 'inventoryItems/items/148.png' },
            { name: 'Assault Shotgun', url: 'inventoryItems/items/144.png' },
            { name: 'Advanced Rifle', url: 'inventoryItems/items/128.png' },
            { name: 'Bullpup Rifle Mk2', url: 'inventoryItems/items/135.png' },
            { name: 'Heavy Sniper', url: 'inventoryItems/items/137.png' },
            { name: 'Marksman Rifle Mk2', url: 'inventoryItems/items/140.png' },
            { name: 'Бейдж', url: 'inventoryItems/items/-7.png' },
            { name: 'Фейерверк обычный', url: 'inventoryItems/items/216.png' },
            { name: 'Фейерверк звезда', url: 'inventoryItems/items/217.png' },
            { name: 'Фейерверк взрывной', url: 'inventoryItems/items/218.png' },
            { name: 'Фейерверк фонтан', url: 'inventoryItems/items/219.png' },
            { name: 'Материалы', url: 'inventoryItems/items/13.png' },
            { name: 'Наркотики', url: 'inventoryItems/items/14.png' },
            { name: 'Эксклюзивный кейс', url: 'inventoryItems/items/281.png' },
            { name: 'Стул', url: 'inventoryItems/items/313.png' },
            { name: 'Конус', url: 'inventoryItems/items/371.png' },
            { name: 'Светящийся конус', url: 'inventoryItems/items/372.png' },
            { name: 'Отбойник', url: 'inventoryItems/items/373.png' },
            { name: 'Отбойник', url: 'inventoryItems/items/374.png' },
            { name: 'Перекрытие', url: 'inventoryItems/items/375.png' },
            { name: 'Знак STOP', url: 'inventoryItems/items/376.png' },
            { name: 'Знак НЕТ ПРОЕЗДА', url: 'inventoryItems/items/377.png' },
            { name: 'КПП', url: 'inventoryItems/items/378.png' },
            { name: 'Большой забор', url: 'inventoryItems/items/379.png' },
            { name: 'Маленький забор', url: 'inventoryItems/items/380.png' },
            { name: 'Ночной свет', url: 'inventoryItems/items/381.png' },
            { name: 'Камера видеонаблюдения', url: 'inventoryItems/items/382.png' },
            { name: 'Камера видеонаблюдения', url: 'inventoryItems/items/383.png' },
    
    
        ];
    
        const getOtherImageUrl = (name) => {
            let ind = configImages.findIndex(x => x.name === name);
            let url = document.cloud + configImages[ind].url;
            return url;
        }
    
        const getTypeName = (type) => {
            if(!type) return `Купить`;
            else if(type == 1) return `Взять`;
            else return `Сдать`;
        }
    
        const HandleKeyDown = (event) => {
            const { keyCode } = event;
            if (keyCode !== 27) return;
            executeClient ('client.sm.exit')
        };
    
        const categories = [
            {
                Name: "Оружие",
                Type: "products",
                Icon: "burgerimg",
                
                Items: [100, 109, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116, 117, 118, 119, 120, 121, 122, 123, 124, 125, 126, 127, 128, 129, 130, 131, 132, 133, 134, 135, 266, 136, 138, 139, 140, 141, 142, 143, 144, 145, 146, 147, 148, 149, 150, 151, 183]
            },
            {
                Name: "Снаряжение",
                Type: "tech",
                Icon: "lampochka",
    
                Items: [-9, 1, 200, 201, 202, 203, 204, 96, 830]
            },
            {
                Name: "Остальное",
                Type: "other",
                Icon: "other",
    
                Items: []
            }
        ];
        
        let currentCategory = categories[0].Type;
    
        const selectCategory = (type) => {
            currentCategory = type;
        };
    
    </script>
    <svelte:window on:keyup={HandleKeyDown} />
    
    <div class="magaz">
        <div class="header">
            <div class="title">СКЛАДСКОЙ</div>
            <div class="subtitle">Здесь все для выполненние боевых задач</div>
        </div>
        <div class="main">
            <div class="leftbtns">
                <div class="line"></div>
    
                {#each categories as item, index}
                    <button class:selected={ currentCategory == item.Type } on:click={() => selectCategory(item.Type)}>
                        <div class="text">
                            <div class="imgtext { item.Icon }"></div>
                            { item.Name }
                        </div>
                    </button>
                {/each}
                
                <div class="secondline"></div>
            </div>
            <div class="mainbtns">
                {#each elements.filter(x => categories.find(x => x.Type == currentCategory).Items.includes(Number(x.ItemId))) as value, index}
                    <div class="box">
                        <div class="rectanagle burger">
                            {#if value.ItemId == 0}
                                <img src="{getOtherImageUrl(value.Name)}">
                                <div class="pic"><img src="{getOtherImageUrl(value.Name)}"></div>
                            {:else}
                                <img src="{getPng(value, itemsInfo[value.ItemId])}">
                                <div class="pic"><img src="{getPng(value, itemsInfo[value.ItemId])}"></div>
                            {/if}
                                <div class="title">{@html value.Name}</div>
                            {#if value.Price}
                                <div class="price">
                                    {value.Price.replace(/[^\d]+/g, '')}
                                    <span class="green"> {value.Price.replace(/[0-9]+/, '')}</span>
                                </div>
                            {/if}
                        </div>
                        <div class="buy" on:click={() => executeClient ('client.sm.click', value.Id)}>Взять</div>
                    </div>
                {/each}
            </div>
        </div>
    </div>