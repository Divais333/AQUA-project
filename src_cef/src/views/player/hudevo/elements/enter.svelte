<script>
//    import { translateText } from 'lang'
    import { fly } from 'svelte/transition';
    import keys from '@store/keys'
    import keysName from '@json/keys.js'
    import { isDemorgan } from '@store/hud'

    const InfoData = {
        Warehouse: ('Lager öffnen'),
        DriveSchool: ('Fahrschulmenü öffnen'),
        RentCar: ('Mietmenü öffnen'),
        Festive: ('Coin-Austausch öffnen'),
        SaluteShop: ('Feuerverksladen öffnen'),
        BlackMarket: ('Schwarzmarkt öffnen'),
        TankRoyale: ('Tank Royale registrieren'),
        Casino: ('Eingang zum Casino'),
        Atm: ('Geldautomatenmenü öffnen'),
        Electrician: ('Umziehen'),
        Repair: ('Fahrzeug reparieren'),
        SeatingArrangements: ('Interagieren'),
        BuyPoints: ('Alkohol kaufen'),
        EnterGarage: ('Garage betreten'),
        ExitGarage: ('Garage verlassen'),
        EnterHouse: [
            {
            text: ('Haus betreten'),
            key: 9
            },
            {
            text: ('Haus öffnen/schließen'),
            key: 39
            }
        ],
        ExitHouse: ('Haus verlassen'),
        HealkitHouse: ('Erste-Hilfe-Kasten verwenden'),
        EnterHotel: ('Hotel betreten'),
        ExitHotel: ('Hotel verlassen'),
        CarRentHotel: ('Roller mieten'),
        FractionCityhallBeginWorkDay: ('Umkleidekabine CityHall'),
        FractionCityhallGunMenu: ('Waffenlager CityHall'),
        JobGoPosta: ('Postboten-Arbeit beginnen'),
        JobGoPostaCar: ('Arbeitsfahrzeug nehmen'),
        TakeMoney: ('Geldsack nehmen'),
        ChangeAutoNumber: ('Nummernwechsel-Menü öffnen'),
        ElectionPoint: ('Wahlmenü öffnen'),
        Bear: ('Klicken um den Bären hochzuheben'),
        BoatFix: ('Klicken um das Boot zu reparieren'),
        buyMetro: ('Fahrkarte kaufen'),
        exitMetro: ('Zum Ausgang'),
        Seating: ('Zum Sitzen'),
        SeatingUp: ('Aufstehen'),
    }

    let visible = false;
    window.hudEnter = (text) => {
        if (text === -1)
            visible = false;
        else
            visible = InfoData[text] ? InfoData[text] : ('Drücke für Interaktion');
    }
</script>

{#if visible && !$isDemorgan}
    {#if typeof visible == "string"}
        <div class="hud_hints">
            <p>Drücke</p>
            <a style="margin-left: .65vh;">E</a>
            <p>zum Interagieren</p>
        </div>
    {/if}
{/if}