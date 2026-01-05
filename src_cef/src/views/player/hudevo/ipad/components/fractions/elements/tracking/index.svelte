<script>
    import { Loc } from '@api/localization_cef'
    import { executeClientToGroup } from '@api/rage'
    import { addListernEvent } from '@api/functions'
    import './style.sass'

    let targetName = '';
    let lastTrackingTime = 0;
    let cooldownRemaining = 0;
    let trackingInterval;

    const TRACKING_COOLDOWN = 300000; // 5 minutes in milliseconds

    const updateCooldown = () => {
        const now = Date.now();
        const timePassed = now - lastTrackingTime;
        if (timePassed < TRACKING_COOLDOWN) {
            cooldownRemaining = Math.ceil((TRACKING_COOLDOWN - timePassed) / 1000);
        } else {
            cooldownRemaining = 0;
            if (trackingInterval) {
                clearInterval(trackingInterval);
                trackingInterval = null;
            }
        }
    };

    const formatTime = (seconds) => {
        const minutes = Math.floor(seconds / 60);
        const secs = seconds % 60;
        return `${minutes}:${secs < 10 ? '0' : ''}${secs}`;
    };

    // Event-Listener für erfolgreiche Ortung
    addListernEvent('government.trackingSuccess', () => {
        // Timer nur bei Erfolg starten
        lastTrackingTime = Date.now();
        cooldownRemaining = TRACKING_COOLDOWN / 1000;

        if (!trackingInterval) {
            trackingInterval = setInterval(updateCooldown, 1000);
        }
    });

    // Event-Listener für fehlgeschlagene Ortung
    addListernEvent('government.trackingFailed', (reason) => {
        // Timer NICHT starten bei Fehler
        // Fehlermeldung wird vom Client-Script (tracking.js) angezeigt
    });

    const trackPlayer = () => {
        const now = Date.now();
        const timeSinceLastTracking = now - lastTrackingTime;

        if (timeSinceLastTracking < TRACKING_COOLDOWN) {
            updateCooldown();
            return;
        }

        if (!targetName || targetName.trim() === '') {
            return;
        }

        // Namen validieren - sollte mindestens Vorname_Nachname Format haben
        const nameParts = targetName.trim().split('_');
        if (nameParts.length < 2 || nameParts.some(part => part.length === 0)) {
            return;
        }

        // Sende Event an Server - Timer wird erst bei Erfolg gestartet
        executeClientToGroup('government.trackPlayer', targetName.trim());
    };

    $: canTrack = cooldownRemaining === 0 && targetName && targetName.trim() !== '';
</script>

<div class="tracking-container">
    <div class="tracking-header">
        <div class="tracking-icon">📍</div>
        <div class="tracking-title">{$Loc('GOVERNMENT::TRACKING::TITLE') || 'Spieler orten'}</div>
    </div>

    <div class="tracking-content">
        <div class="tracking-description">
            {$Loc('GOVERNMENT::TRACKING::DESCRIPTION') || 'Geben Sie die UUID des Spielers ein, den Sie orten möchten. Die Ortung kann alle 5 Minuten durchgeführt werden.'}
        </div>

        <div class="tracking-input-group">
            <label class="tracking-label">{$Loc('GOVERNMENT::TRACKING::NAME_LABEL') || 'Spieler Name:'}</label>
            <input 
                type="text" 
                class="tracking-input" 
                bind:value={targetName}
                placeholder={$Loc('GOVERNMENT::TRACKING::NAME_PLACEHOLDER') || 'Vorname_Nachname eingeben'}
                disabled={cooldownRemaining > 0}
            />
        </div>

        {#if cooldownRemaining > 0}
            <div class="tracking-cooldown">
                <div class="cooldown-icon">⏱️</div>
                <div class="cooldown-text">
                    {$Loc('GOVERNMENT::TRACKING::COOLDOWN') || 'Nächste Ortung verfügbar in:'} {formatTime(cooldownRemaining)}
                </div>
            </div>
        {/if}

        <button 
            class="tracking-button" 
            class:disabled={!canTrack}
            on:click={trackPlayer}
            disabled={!canTrack}
        >
            {$Loc('GOVERNMENT::TRACKING::BUTTON') || 'Spieler orten'}
        </button>

        <div class="tracking-info">
            <div class="info-icon">ℹ️</div>
            <div class="info-text">
                {$Loc('GOVERNMENT::TRACKING::INFO') || 'Der Spieler wird mit einem Marker auf der Karte markiert. Der Marker zeigt die Position zum Zeitpunkt der Ortung und bewegt sich nicht.'}
            </div>
        </div>
    </div>
</div>
