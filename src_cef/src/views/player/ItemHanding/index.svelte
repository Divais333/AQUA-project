<script>
	import './style.sass'
	import { executeClient } from '@api/rage'

	import close from './assets/close.svg'
  import box from './assets/box.svg'
  import search from './assets/search.svg'
  import weight from './assets/weight.svg'
  import coin from './assets/coin.svg'

	let images = {
    close: close,
    box: box,
    search: search,
    weight: weight,
    coin: coin,
	}

	const getImageSrc = (imageName) => images[imageName] || ''

  let searchQuery = '';
  let selectedItems = [];

	let items = [
    // { id: 0, name: 'Назв3456747567567ание', image: 'https://i.imgur.com/uMpKwsA.png', quantity: 10000, weight: 1000, cost: 1000, isAvailable: true },
    // { id: 4, name: 'Name', image: 'https://i.imgur.com/uMpKwsA.png', material: 100, quantity: 10000, weight: 1000, cost: 1000, isAvailable: false },
    // { id: 1, name: 'Name', image: 'https://i.imgur.com/uMpKwsA.png', material: 100, quantity: 10000, weight: 1000, cost: 1000, isAvailable: true },
    // { id: 2, name: 'Название', image: 'https://i.imgur.com/uMpKwsA.png', material: 100, quantity: 10000, weight: 1000, cost: 1000, isAvailable: true },
  ]

  $: filteredItems = items.filter(item => {
    return searchQuery === '' || 
      (item.name && item.name.toLowerCase().includes(searchQuery.toLowerCase()));
  });

  window.updateItems = function (item) {
    if (Array.isArray(item)) {
        item.forEach(i => {
            const existingItemIndex = items.findIndex((iItem) => iItem.id === i.id);
            
            if (existingItemIndex !== -1) {
                items[existingItemIndex] = { ...items[existingItemIndex], ...i };
            } else {
                items.push(i);
            }
        });
    } else {
        const existingItemIndex = items.findIndex((iItem) => iItem.id === item.id);
        
        if (existingItemIndex !== -1) {
            items[existingItemIndex] = { ...items[existingItemIndex], ...item };
        } else {
            items.push(item);
        }
    }
    items = items;
  };

  function toggleSelectItem(item) {
    if (!item.isAvailable) return;
    
    const index = selectedItems.findIndex(id => id === item.id);
    
    if (index !== -1) {
      selectedItems = selectedItems.filter(id => id !== item.id);
    } else {
      selectedItems = [...selectedItems, item.id];
    }
  }

  function submitItems() {
  if (selectedItems.length === 0) return;
  
  selectedItems.forEach(id => {
    const item = items.find(i => i.id === id);
    if (item) {
      console.log(item.arrayNames, item.id, item.name, item.quantity, item.ItemId)
      executeClient('cef:client:submitItems', item.arrayNames, item.id, item.name, item.quantity, item.ItemId);
    }
  });
  selectedItems = [];
}


  function closeItemHanding() {
    console.log(`closeItemHanding`);
    executeClient('cef:client:closeItemHanding');
  }

  $: totalCoin = selectedItems.reduce((sum, itemId) => {
    const item = items.find(i => i.id === itemId);
    return item ? sum + (item.cost || 0) : sum;
  }, 0);

  $: totalMaterial = selectedItems.reduce((sum, itemId) => {
    const item = items.find(i => i.id === itemId);
    return item ? sum + (item.material || 0) : sum;
  }, 0);

  function formatNumber(num) {
    return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, " ");
  }
</script>

<div class="ItemHanding">
  <div class="container">
    <div class="header">
      <div class="title">
        <span id="title">Сдача предметов</span>
        <span id="description">Выберите предметы из списка ниже</span>
      </div>
      <div class="actions">
        <div class="closeButton" on:click={closeItemHanding}>
          <img src={getImageSrc('close')} alt="">
        </div>
      </div>
    </div>
    <div class="search">
      <img src={getImageSrc('search')} alt="">
      <input 
        type="text" 
        placeholder="Поиск" 
        bind:value={searchQuery}
        on:input={() => searchQuery = searchQuery}
      >
    </div>
    <div class="roster">
      {#each filteredItems as item}
      <div 
          class="item" 
          class:disabled={!item.isAvailable}
          class:active={selectedItems.includes(item.id)}
          on:click={() => toggleSelectItem(item)}
        >
          <div class="topRect"></div>
          <div class="bottomRect"></div>
          <div class="topItem">
            <span class="name">{item.name}</span>
            {#if item.material}
              <div class="materialsBlock">
                <span class="material">{item.material}</span>
                <img src={getImageSrc('box')} alt="" class="materialIcon">
              </div>
            {/if}
          </div>
          <div class="bottomItem">
            <span class="quantity">{formatNumber(item.quantity)} шт.</span>
            <div class="weightBlock">
              <span class="weight">{item.weight}</span>
              <img src={getImageSrc('weight')} alt="" class="weightIcon">
            </div>
          </div>
          <img class="image" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/items/{item.ItemId}.png" alt="">
        </div>
      {/each}
    </div>
    <div class="sums">
      <span class="title">Награда за сданные предметы</span>
      <div class="sumsBlock">
        <div class="sumsStroke">
          <img src={getImageSrc('coin')} alt="">
          <span class="sum">{formatNumber(totalCoin)}</span>
        </div>
        <div class="sumsStroke">
          <img src={getImageSrc('box')} alt="">
          <span class="sum">{formatNumber(totalMaterial)}</span>
        </div>
      </div>
    </div>
    <div class="button" on:click={submitItems}>
      <span>Сдать предметы</span>
    </div>
  </div>
</div>
