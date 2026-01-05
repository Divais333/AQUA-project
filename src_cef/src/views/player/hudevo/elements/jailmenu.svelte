<script>
    import { Loc } from '@api/localization_cef'

    export let jailtimede;
    export let jailreasonde;
    export let jailadminde;

    let days = 0;
    let hours = 0;
    let minutes = 0;
    let seconds = 0;
    let intervalId = null;

    function updateCountdown() {
        days = Math.floor(jailtimede / 86400);
        hours = Math.floor((jailtimede % 86400) / 3600);
        minutes = Math.floor((jailtimede % 3600) / 60);
        seconds = jailtimede % 60;
    }

    function startCountdown() {
        intervalId = setInterval(() => {
        jailtimede -= 1;
        updateCountdown();
        if (jailtimede <= 0) {
            clearInterval(intervalId);
            jailtimede = 0;
        }
        }, 1000); // 1 second interval
    }

    startCountdown();
</script>
{#if jailtimede > 0}
<div class="jaildemaqua" style="position: fixed; bottom: 3vh; left: 50%; transform: translateX(-50%); width: auto; height: auto; background: rgba(0, 0, 0, 0.3); border-radius: 1.5vh; padding: 2vh 3vh; backdrop-filter: blur(5px); display: flex; flex-direction: column; align-items: center;">
    <h1 style="font-weight: 700; margin-bottom: 0.5vh;">{$Loc('HUDJAILL-1')}</h1>
    <p style="font-weight: 700; margin-bottom: 1vh;">{jailadminde}</p>
    <h1 style="font-weight: 700; margin-bottom: 0.5vh;">{$Loc('HUDJAILL-2')}</h1>
    <div class="timerjail" style="margin-bottom: 1vh;">
        <div class="blocktimer">
            <p style="font-weight: 700;">{days}</p>
            <span style="font-weight: 600;">{$Loc('HUDJAILL-3')}</span>
        </div>
        <div class="blocktimer">
            <p style="font-weight: 700;">{hours}</p>
            <span style="font-weight: 600;">{$Loc('HUDJAILL-4')}</span>
        </div>
        <div class="blocktimer">
            <p style="font-weight: 700;">{minutes}</p>
            <span style="font-weight: 600;">{$Loc('HUDJAILL-5')}</span>
        </div>
        <div class="blocktimer">
            <p style="font-weight: 700;">{seconds}</p>
            <span style="font-weight: 600;">{$Loc('HUDJAILL-6')}</span>
        </div>
    </div>
    <h1 style="font-weight: 700; margin-bottom: 0.5vh;">{$Loc('HUDJAILL-7')}</h1>
    <p style="font-weight: 700;">{jailreasonde}</p>
</div>
{/if}