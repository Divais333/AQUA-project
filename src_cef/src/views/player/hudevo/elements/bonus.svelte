<script>
    import { fly } from 'svelte/transition';
    import { serverDonatMultiplier } from '@store/server';
    import { isHelp } from '@store/hud';

    $: bonusPercent = $serverDonatMultiplier > 1 ? Math.round(($serverDonatMultiplier - 1) * 100) : 0;
    $: hasBonus = bonusPercent > 0;
</script>

{#if hasBonus && $isHelp}
<div class="bonus-display" in:fly={{ y: -50, duration: 500 }} out:fly={{ y: -50, duration: 250 }}>
    <div class="bonus-card">
        <div class="bonus-header">
            <div class="bonus-icon">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <path d="M12 2L15.09 8.26L22 9.27L17 14.14L18.18 21.02L12 17.77L5.82 21.02L7 14.14L2 9.27L8.91 8.26L12 2Z" fill="currentColor"/>
                </svg>
            </div>
            <div class="bonus-title">Aktiver Bonus</div>
        </div>
        <div class="bonus-content">
            <div class="bonus-value">+{bonusPercent}%</div>
            <div class="bonus-text">EDBucks & AquaCoins</div>
        </div>
    </div>
</div>
{/if}

<style>
    .bonus-display {
        position: relative;
        margin-bottom: 16px;
    }

    .bonus-card {
        background: linear-gradient(135deg, rgba(96, 165, 250, 0.15) 0%, rgba(59, 130, 246, 0.1) 100%);
        border: 2px solid rgba(96, 165, 250, 0.4);
        border-radius: 12px;
        padding: 12px 16px;
        backdrop-filter: blur(10px);
        box-shadow: 0 4px 12px rgba(96, 165, 250, 0.2);
        min-width: 220px;
    }

    .bonus-header {
        display: flex;
        align-items: center;
        gap: 8px;
        margin-bottom: 8px;
    }

    .bonus-icon {
        width: 20px;
        height: 20px;
        color: #60a5fa;
        animation: pulse 2s ease-in-out infinite;
    }

    @keyframes pulse {
        0%, 100% {
            transform: scale(1);
            opacity: 1;
        }
        50% {
            transform: scale(1.1);
            opacity: 0.8;
        }
    }

    .bonus-title {
        font-family: 'Gilroy', 'SF Pro', sans-serif;
        font-size: 13px;
        font-weight: 700;
        color: rgba(255, 255, 255, 0.9);
        text-transform: uppercase;
        letter-spacing: 0.5px;
    }

    .bonus-content {
        display: flex;
        align-items: baseline;
        gap: 8px;
    }

    .bonus-value {
        font-family: 'Gilroy', 'SF Pro', sans-serif;
        font-size: 24px;
        font-weight: 800;
        color: #60a5fa;
        line-height: 1;
        text-shadow: 0 2px 8px rgba(96, 165, 250, 0.4);
    }

    .bonus-text {
        font-family: 'SF Pro', sans-serif;
        font-size: 12px;
        font-weight: 500;
        color: rgba(255, 255, 255, 0.7);
    }
</style>
