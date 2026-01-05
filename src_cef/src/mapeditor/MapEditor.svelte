<script>
    import { onMount } from 'svelte';
    
    let selectedObjectId = -1;
    let objectsData = [];
    let activeTab = 'create';
    let modelName = '';
    let createDimension = 0;
    let searchPlaced = '';
    let propDimension = 0;
    let propAlpha = 255;
    let propFrozen = true;
    let selectedObjModel = '-';
    let selectedObjX = '0';
    let selectedObjY = '0';
    let selectedObjZ = '0';

    // Tab switching
    function switchTab(tab) {
        activeTab = tab;
        if (tab === 'manage') {
            refreshObjectList();
        }
    }

    // Start object placement
    function startPlacement() {
        if (!modelName.trim()) {
            alert('Bitte Model Name eingeben!');
            return;
        }
        mp.trigger('mapeditor:cef:startPlacement', modelName, createDimension);
    }

    // Update object list
    function updateObjectList(objects) {
        objectsData = objects;
    }

    // Refresh object list
    function refreshObjectList() {
        mp.trigger('mapeditor:cef:updateObjectList');
    }

    // Select object from list
    function selectObjectFromList(obj) {
        selectedObjectId = obj.id;
        selectedObjModel = obj.model;
        selectedObjX = obj.x;
        selectedObjY = obj.y;
        selectedObjZ = obj.z;
        propDimension = obj.dimension;
        
        mp.trigger('mapeditor:cef:selectObject', obj.id);
    }

    // Delete object
    function deleteObject(id) {
        mp.trigger('mapeditor:cef:deleteObject', id);
        setTimeout(refreshObjectList, 500);
    }

    // Delete selected object
    function deleteSelectedObject() {
        if (selectedObjectId === -1) return;
        mp.trigger('mapeditor:cef:deleteObject', selectedObjectId);
        selectedObjectId = -1;
        setTimeout(refreshObjectList, 500);
    }

    // Duplicate object
    function duplicateObject(id) {
        mp.trigger('mapeditor:cef:duplicateObject', id);
        setTimeout(refreshObjectList, 500);
    }

    // Update property
    function updateProperty(property, value) {
        if (selectedObjectId === -1) return;

        if (property === 'dimension') {
            mp.trigger('mapeditor:cef:setDimension', selectedObjectId, parseInt(value));
        } else if (property === 'alpha') {
            mp.trigger('mapeditor:cef:setAlpha', selectedObjectId, parseInt(value));
        } else if (property === 'frozen') {
            mp.trigger('mapeditor:cef:setFrozen', selectedObjectId, value);
        }
    }

    // Close editor
    function closeEditor() {
        mp.trigger('mapeditor:close');
    }

    // Filter placed objects
    $: filteredObjects = objectsData.filter(obj => {
        const search = searchPlaced.toLowerCase();
        return obj.model.toLowerCase().includes(search) || 
               obj.id.toString().includes(search) ||
               obj.dimension.toString().includes(search);
    });

    // Expose to window
    onMount(() => {
        window.updateObjectList = updateObjectList;
    });
</script>

<div class="editor-container">
    <div class="editor-header">
        <h2>🗺️ Map Editor</h2>
        <button class="close-btn" on:click={closeEditor}>×</button>
    </div>

    <div class="editor-content">
        <div class="tab-buttons">
            <button class="tab-btn" class:active={activeTab === 'create'} on:click={() => switchTab('create')}>Erstellen</button>
            <button class="tab-btn" class:active={activeTab === 'manage'} on:click={() => switchTab('manage')}>Verwalten</button>
            <button class="tab-btn" class:active={activeTab === 'help'} on:click={() => switchTab('help')}>Hilfe</button>
        </div>

        <!-- Create Tab -->
        {#if activeTab === 'create'}
        <div class="tab-content">
            <div class="dimension-selector">
                <label>Model Name:</label>
                <input type="text" class="dimension-input" bind:value={modelName} placeholder="z.B. prop_barrier_work05">
            </div>

            <div class="dimension-selector">
                <label>Dimension (0 = Alle Dimensionen):</label>
                <input type="number" class="dimension-input" bind:value={createDimension} min="0" max="999">
            </div>

            <button class="action-btn primary" on:click={startPlacement}>
                🎯 Objekt platzieren
            </button>

            <div class="info-box">
                <strong>Platzierung:</strong><br>
                • Model Name eingeben<br>
                • Dimension wählen<br>
                • "Objekt platzieren" klicken<br>
                • Objekt folgt der Kamera<br>
                • ↑/↓ für Höhe<br>
                • ←/→ für Rotation<br>
                • Mausrad für Distanz<br>
                • Linksklick = Platzieren<br>
                • Rechtsklick/ESC = Abbrechen
            </div>
        </div>
        {/if}

        <!-- Manage Tab -->
        {#if activeTab === 'manage'}
        <div class="tab-content">
            <button class="action-btn" on:click={refreshObjectList}>
                🔄 Liste aktualisieren
            </button>

            <input type="text" class="search-box" bind:value={searchPlaced} placeholder="Platzierte Objekte suchen...">

            <div class="placed-objects-container">
                {#if filteredObjects.length === 0}
                <div class="no-objects">Keine Objekte platziert</div>
                {:else}
                <ul class="object-list">
                    {#each filteredObjects as obj}
                    <li class="object-list-item">
                        <div class="object-info">
                            <div class="object-id">#{obj.id}</div>
                            <div class="object-model">{obj.model}</div>
                            <div class="object-pos">Dim: {obj.dimension} | Pos: {obj.x}, {obj.y}, {obj.z}</div>
                        </div>
                        <div class="object-actions">
                            <button class="action-btn small" on:click={() => selectObjectFromList(obj)}>Auswählen</button>
                            <button class="action-btn small" on:click={() => duplicateObject(obj.id)}>Duplizieren</button>
                            <button class="action-btn small delete" on:click={() => deleteObject(obj.id)}>Löschen</button>
                        </div>
                    </li>
                    {/each}
                </ul>
                {/if}
            </div>

            {#if selectedObjectId !== -1}
            <div class="property-controls">
                <h3>Objekt #{selectedObjectId} Eigenschaften</h3>
                
                <div class="property-row">
                    <label>Model: <span class="value">{selectedObjModel}</span></label>
                </div>

                <div class="property-row">
                    <label>Position:</label>
                    <div class="position-info">
                        X: {selectedObjX}<br>
                        Y: {selectedObjY}<br>
                        Z: {selectedObjZ}
                    </div>
                </div>
                
                <div class="property-row">
                    <label>Dimension:</label>
                    <input type="number" bind:value={propDimension} min="0" max="999" on:change={() => updateProperty('dimension', propDimension)}>
                </div>

                <div class="property-row">
                    <label>Transparenz (0-255): <span class="value">{propAlpha}</span></label>
                    <input type="range" bind:value={propAlpha} min="0" max="255" on:input={() => updateProperty('alpha', propAlpha)}>
                </div>

                <div class="property-row">
                    <label>
                        <input type="checkbox" bind:checked={propFrozen} on:change={() => updateProperty('frozen', propFrozen)}>
                        Physik einfrieren
                    </label>
                </div>

                <div class="property-row">
                    <button class="action-btn delete full-width" on:click={deleteSelectedObject}>
                        🗑️ Objekt löschen
                    </button>
                </div>
            </div>
            {/if}
        </div>
        {/if}

        <!-- Help Tab -->
        {#if activeTab === 'help'}
        <div class="tab-content">
            <div class="info-box">
                <strong>Command:</strong><br>
                /mapmenu - Map Editor öffnen (Admin Level 5+)<br><br>

                <strong>Platzierung:</strong><br>
                • Model Name eingeben (z.B. prop_barrier_work05)<br>
                • Objekt folgt automatisch der Kamera<br>
                • ↑/↓ - Höhe anpassen<br>
                • ←/→ - Rotation<br>
                • Mausrad - Distanz zur Kamera<br>
                • Linksklick - Platzieren<br>
                • Rechtsklick/ESC - Abbrechen<br><br>

                <strong>Bearbeitung:</strong><br>
                • Objekt aus Liste auswählen<br>
                • W/S/A/D - Horizontal bewegen<br>
                • Q/E - Vertikal bewegen<br>
                • Pfeiltasten - Rotation<br>
                • Entf - Löschen<br>
                • ESC - Abwählen<br><br>

                <strong>UI:</strong><br>
                F9 - Menü öffnen/schließen<br><br>

                <strong>Dimension System:</strong><br>
                0 = Objekt in allen Dimensionen sichtbar<br>
                1-999 = Nur in dieser Dimension sichtbar<br><br>

                <strong>Beliebte Props:</strong><br>
                prop_barrier_work05, prop_container_01a,<br>
                prop_bench_01a, prop_table_01,<br>
                prop_trafficcone01a, prop_boxpile_01a
            </div>
        </div>
        {/if}
    </div>
</div>

<style>
    .editor-container {
        position: fixed;
        top: 20px;
        right: 20px;
        width: 400px;
        max-height: 90vh;
        background: rgba(20, 20, 20, 0.95);
        border: 2px solid rgba(0, 255, 0, 0.5);
        border-radius: 10px;
        overflow: hidden;
        box-shadow: 0 0 30px rgba(0, 0, 0, 0.8);
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        color: #fff;
    }

    .editor-header {
        background: linear-gradient(135deg, #1a1a1a 0%, #2a2a2a 100%);
        padding: 15px 20px;
        border-bottom: 2px solid rgba(0, 255, 0, 0.5);
        display: flex;
        justify-content: space-between;
        align-items: center;
    }

    .editor-header h2 {
        font-size: 18px;
        color: #0f0;
        text-shadow: 0 0 10px rgba(0, 255, 0, 0.5);
        margin: 0;
    }

    .close-btn {
        background: #f00;
        border: none;
        color: #fff;
        width: 30px;
        height: 30px;
        border-radius: 50%;
        cursor: pointer;
        font-size: 18px;
        transition: all 0.3s;
    }

    .close-btn:hover {
        background: #ff3333;
        box-shadow: 0 0 10px rgba(255, 0, 0, 0.5);
    }

    .editor-content {
        padding: 15px;
        max-height: calc(90vh - 80px);
        overflow-y: auto;
    }

    .editor-content::-webkit-scrollbar {
        width: 8px;
    }

    .editor-content::-webkit-scrollbar-track {
        background: rgba(0, 0, 0, 0.3);
    }

    .editor-content::-webkit-scrollbar-thumb {
        background: rgba(0, 255, 0, 0.5);
        border-radius: 4px;
    }

    .tab-buttons {
        display: flex;
        gap: 10px;
        margin-bottom: 15px;
    }

    .tab-btn {
        flex: 1;
        padding: 10px;
        background: rgba(40, 40, 40, 0.8);
        border: 1px solid rgba(0, 255, 0, 0.3);
        color: #fff;
        cursor: pointer;
        border-radius: 5px;
        transition: all 0.3s;
    }

    .tab-btn:hover {
        background: rgba(60, 60, 60, 0.8);
        border-color: rgba(0, 255, 0, 0.6);
    }

    .tab-btn.active {
        background: rgba(0, 255, 0, 0.2);
        border-color: #0f0;
        box-shadow: 0 0 10px rgba(0, 255, 0, 0.3);
    }

    .tab-content {
        display: flex;
        flex-direction: column;
        gap: 15px;
    }

    .dimension-selector {
        display: flex;
        flex-direction: column;
        gap: 8px;
    }

    .dimension-selector label {
        color: #0f0;
        font-size: 14px;
    }

    .dimension-input, .search-box {
        width: 100%;
        padding: 10px;
        background: rgba(30, 30, 30, 0.8);
        border: 1px solid rgba(0, 255, 0, 0.3);
        border-radius: 5px;
        color: #fff;
        font-size: 14px;
        box-sizing: border-box;
    }

    .dimension-input:focus, .search-box:focus {
        outline: none;
        border-color: #0f0;
        box-shadow: 0 0 10px rgba(0, 255, 0, 0.2);
    }

    .action-btn {
        padding: 10px 15px;
        background: rgba(0, 255, 0, 0.2);
        border: 1px solid #0f0;
        color: #fff;
        cursor: pointer;
        border-radius: 5px;
        font-size: 14px;
        transition: all 0.3s;
    }

    .action-btn:hover {
        background: rgba(0, 255, 0, 0.4);
        box-shadow: 0 0 10px rgba(0, 255, 0, 0.3);
    }

    .action-btn.primary {
        width: 100%;
        padding: 15px;
        font-size: 16px;
    }

    .action-btn.small {
        padding: 5px 10px;
        font-size: 12px;
    }

    .action-btn.delete {
        background: rgba(255, 0, 0, 0.2);
        border-color: #f00;
    }

    .action-btn.delete:hover {
        background: rgba(255, 0, 0, 0.4);
        box-shadow: 0 0 10px rgba(255, 0, 0, 0.3);
    }

    .action-btn.full-width {
        width: 100%;
        margin-top: 10px;
    }

    .info-box {
        padding: 15px;
        background: rgba(0, 100, 0, 0.2);
        border: 1px solid rgba(0, 255, 0, 0.3);
        border-radius: 5px;
        font-size: 12px;
        line-height: 1.6;
    }

    .info-box strong {
        color: #0f0;
    }

    .placed-objects-container {
        max-height: 300px;
        overflow-y: auto;
    }

    .no-objects {
        padding: 20px;
        text-align: center;
        color: #888;
    }

    .object-list {
        list-style: none;
        padding: 0;
        margin: 0;
    }

    .object-list-item {
        padding: 10px;
        margin: 5px 0;
        background: rgba(40, 40, 40, 0.8);
        border: 1px solid rgba(0, 255, 0, 0.2);
        border-radius: 5px;
        display: flex;
        justify-content: space-between;
        align-items: center;
        gap: 10px;
    }

    .object-list-item:hover {
        border-color: #0f0;
    }

    .object-info {
        flex: 1;
        min-width: 0;
    }

    .object-id {
        color: #0f0;
        font-weight: bold;
    }

    .object-model {
        font-size: 12px;
        color: #aaa;
    }

    .object-pos {
        font-size: 11px;
        color: #666;
    }

    .object-actions {
        display: flex;
        gap: 5px;
        flex-shrink: 0;
        flex-wrap: wrap;
    }

    .property-controls {
        padding: 15px;
        background: rgba(40, 40, 40, 0.8);
        border: 1px solid rgba(0, 255, 0, 0.3);
        border-radius: 5px;
    }

    .property-controls h3 {
        margin: 0 0 10px 0;
        color: #0f0;
        font-size: 14px;
    }

    .property-row {
        margin: 10px 0;
    }

    .property-row label {
        display: block;
        margin-bottom: 5px;
        font-size: 13px;
    }

    .property-row input[type="number"],
    .property-row input[type="range"] {
        width: 100%;
        padding: 8px;
        background: rgba(30, 30, 30, 0.8);
        border: 1px solid rgba(0, 255, 0, 0.3);
        border-radius: 3px;
        color: #fff;
        font-size: 13px;
        box-sizing: border-box;
    }

    .property-row input[type="checkbox"] {
        width: auto;
        margin-right: 10px;
    }

    .value {
        color: #0f0;
    }

    .position-info {
        font-size: 12px;
        color: #aaa;
    }
</style>
