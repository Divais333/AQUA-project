<script>
	import './style.sass'

  import { executeClient } from '@api/rage'
  import Craft from './components/Craft/Craft.svelte'
  import Inventory from './components/Inventory/Inventory.svelte'

	import close from './assets/close.svg'
  import ammo from './assets/ammo.svg'
  import box from './assets/box.svg'
  import search from './assets/search.svg'
  import weight from './assets/weight.svg'
  import whiteBox from './assets/whiteBox.svg'
  import plus from './assets/plus.svg'

	let images = {
		close: close,
    ammo: ammo,
    box: box,
    search: search,
    weight: weight,
    whiteBox: whiteBox,
    plus: plus,
	}

	const getImageSrc = (imageName) => images[imageName] || ''

  let userBalance = 0

	window.FractionMaterialsBalance = function (_balance) {
		userBalance = _balance
	}

  //categories filter
  let categories = [
    { id: 0, name: 'Оружие' },
    { id: 1, name: 'Патроны' },
    { id: 2, name: 'Разное' },
  ]

  let activeCategory = null;
  let searchQuery = '';

  let items = [
    { id: 0, name: 'Название', image: 'https://i.imgur.com/uMpKwsA.png', material: 100, quantity: 10000, weight: 1000, category: 0, detailCategory: "Оружие", ammo: ".500 S&W", isCraft: false },
    { id: 4, name: 'Name', image: 'https://i.imgur.com/uMpKwsA.png', material: 100, quantity: 10000, weight: 1000, category: 0, detailCategory: "Оружие", ammo: ".500 S&W", isCraft: true },
    { id: 1, name: 'Name', image: 'https://i.imgur.com/uMpKwsA.png', material: 100, quantity: 10000, weight: 1000, category: 1, detailCategory: "Патроны", isCraft: false },
    { id: 2, name: 'Название', image: 'https://i.imgur.com/uMpKwsA.png', material: 100, quantity: 10000, weight: 1000, category: 2, detailCategory: "Разное", isCraft: false },  
  ]

  window.OpenStockFraction = function (item) {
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
  };

  $: filteredItems = items.filter(item => {
    const categoryMatch = activeCategory === null || item.category === activeCategory;
    
    const searchMatch = searchQuery === '' || 
      (item.name && item.name.toLowerCase().includes(searchQuery.toLowerCase()));
    
    return categoryMatch && searchMatch;
  });

  function toggleCategory(categoryId) {
    if (activeCategory === categoryId) {
      activeCategory = null;
    } else {
      activeCategory = categoryId;
    }
  }

  let selectedItem = null;
  let isInventoryVisible = false;

  function selectItem(item) {
    isInventoryVisible = false;
    selectedItem = item;
  }

  function selectInventory() {
    isInventoryVisible = true;
    selectedItem = null;
  }

  function closeWarehouse() {
    console.log(`closeWarehouse`);
    executeClient('cef:client:closeWarehouse');
  }

  function formatNumber(num) {
    return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, " ");
  }
</script>

<div class="Warehouse">
  <div class="container">
    <div class="header">
      <div class="title">
        <span id="title">Склад</span>
        <span id="description">Выберите предметы из списка ниже</span>
      </div>
      <div class="actions">
        <div class="materials">
          <img src={getImageSrc('box')} alt="">
          <span>{userBalance}</span>
        </div>
        <!-- <div class="switchButton">
          <img src="">
        </div> -->
        <div class="closeButton" on:click={closeWarehouse}>
          <img src={getImageSrc('close')} alt="">
        </div>
      </div>
    </div>
    <div class="content">
      <div class="list">
        <div class="categories">
          {#each categories as category}
            <div 
              class="category" 
              class:active={activeCategory === category.id}
              on:click={() => toggleCategory(category.id)}
            >
              <span>{category.name}</span>
            </div>
          {/each}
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
            <div class="item" on:click={() => selectItem(item)} class:active={selectedItem?.id === item.id}>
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
              <!-- <img class="image" src={item.image} alt=""> -->
              <img class="image" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/items/{item.ItemId}.png" alt="">
            </div>
          {/each}
          <div class="item" on:click={selectInventory} class:active={isInventoryVisible}>
            <div class="topRect"></div>
            <div class="bottomRect"></div>
            <img class="plus" src={getImageSrc('plus')} alt="">
          </div>
        </div>
      </div>
      <div class="focus">
        {#if selectedItem}
          <Craft item={selectedItem} />
        {/if}
        {#if isInventoryVisible}
          <Inventory/>
        {/if}
      </div>
    </div>
  </div>
</div>
