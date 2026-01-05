<script>
    import { format } from "@api/formatter";
    import { executeClientAsync } from '@api/rage'
    import { addListernEvent } from '@api/functions';

    let selectTaxi = { price: 0 }
    let hasPassenger = false;

    const getCounter = () => {
        executeClientAsync("phone.taxi.getCounter").then((result) => {
            if (result && typeof result === "string") {
                try {
                    selectTaxi = JSON.parse(result);
                    // Auto-open wenn Preis > 0 (Passagier an Bord)
                    hasPassenger = selectTaxi.price > 0;
                } catch (e) {
                    selectTaxi = { price: 0 };
                    hasPassenger = false;
                }
            }
        });
    }

    getCounter();
    addListernEvent("hud.taxi.updateCounter", getCounter);
</script>

{#if hasPassenger && selectTaxi && selectTaxi.price !== undefined && selectTaxi.price > 0}
    <div class="hudevo__taxicount">
        <div class="taxicount__header">
            <div class="taxicount__icon">
                <svg width="24" height="24" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <path d="M18.92 5.01C18.72 4.42 18.16 4 17.5 4H6.5C5.84 4 5.29 4.42 5.08 5.01L3 11V19C3 19.55 3.45 20 4 20H5C5.55 20 6 19.55 6 19V18H18V19C18 19.55 18.45 20 19 20H20C20.55 20 21 19.55 21 19V11L18.92 5.01ZM6.5 15C5.67 15 5 14.33 5 13.5C5 12.67 5.67 12 6.5 12C7.33 12 8 12.67 8 13.5C8 14.33 7.33 15 6.5 15ZM17.5 15C16.67 15 16 14.33 16 13.5C16 12.67 16.67 12 17.5 12C18.33 12 19 12.67 19 13.5C19 14.33 18.33 15 17.5 15ZM5 10L6.5 5.5H17.5L19 10H5Z" fill="white"/>
                </svg>
            </div>
            <div class="taxicount__label">Taxameter</div>
        </div>
        <div class="taxicount__divider"></div>
        <div class="taxicount__value">${format("money", selectTaxi.price)}</div>
        <div class="taxicount__pulse"></div>
    </div>
{/if}

<style>
.hudevo__taxicount {
    position: absolute;
    left: 2vh;
    top: 2vh;
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 1.5vh;
    background: linear-gradient(180deg, #FFD700 0%, #FFA500 100%);
    backdrop-filter: blur(10px);
    border-radius: 1.5vh;
    padding: 2.5vh 3vh;
    box-shadow: 0 0.4vh 1.2vh rgba(255, 215, 0, 0.5), 
                0 0.15vh 0.4vh rgba(0, 0, 0, 0.3),
                inset 0 0.08vh 0.25vh rgba(255, 255, 255, 0.4);
    border: 0.2vh solid rgba(255, 255, 255, 0.4);
    overflow: hidden;
    animation: slideIn 0.4s cubic-bezier(0.16, 1, 0.3, 1);
    min-width: 18vh;
    min-height: 22vh;
}

@keyframes slideIn {
    from {
        opacity: 0;
        transform: translateY(-2vh);
    }
    to {
        opacity: 1;
        transform: translateY(0);
    }
}

.taxicount__pulse {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: linear-gradient(180deg, 
        transparent 0%, 
        rgba(255, 255, 255, 0.15) 50%, 
        transparent 100%);
    animation: shimmerVertical 3s ease-in-out infinite;
    pointer-events: none;
}

@keyframes shimmerVertical {
    0%, 100% {
        transform: translateY(-100%);
    }
    50% {
        transform: translateY(100%);
    }
}

.taxicount__header {
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 1.2vh;
    z-index: 1;
    width: 100%;
}

.taxicount__icon {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 6vh;
    height: 6vh;
    background: rgba(0, 0, 0, 0.25);
    border-radius: 50%;
    z-index: 1;
}

.taxicount__icon svg {
    width: 3.5vh;
    height: 3.5vh;
    filter: drop-shadow(0 0.15vh 0.3vh rgba(0, 0, 0, 0.4));
}

.taxicount__label {
    font-family: 'SF Pro Display', -apple-system, BlinkMacSystemFont, sans-serif;
    font-size: 1.8vh;
    font-weight: 700;
    color: rgba(0, 0, 0, 0.8);
    text-transform: uppercase;
    letter-spacing: 0.12em;
    line-height: 1.2;
    text-align: center;
}

.taxicount__divider {
    width: 85%;
    height: 0.2vh;
    background: linear-gradient(90deg, 
        transparent 0%, 
        rgba(0, 0, 0, 0.3) 50%, 
        transparent 100%);
    z-index: 1;
    margin: 0.6vh 0;
}

.taxicount__value {
    font-family: 'SF Pro Display', -apple-system, BlinkMacSystemFont, sans-serif;
    font-size: 3.2vh;
    font-weight: 900;
    color: #FFFFFF;
    text-shadow: 0 0.2vh 0.6vh rgba(0, 0, 0, 0.6);
    letter-spacing: 0.04em;
    line-height: 1.3;
    z-index: 1;
    text-align: center;
    padding-bottom: 0.6vh;
    white-space: nowrap;
}
</style>