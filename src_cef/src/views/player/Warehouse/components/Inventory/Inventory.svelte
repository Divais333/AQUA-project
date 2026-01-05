<script>
	import './style.sass'

	import close from '../../assets/close.svg'
  import ammo from '../../assets/ammo.svg'
  import box from '../../assets/box.svg'
  import search from '../../assets/search.svg'
  import weight from '../../assets/weight.svg'
  import whiteBox from '../../assets/whiteBox.svg'
  import list from '../../assets/list.svg'

	import { executeClient } from '@api/rage'

	let images = {
		close: close,
    ammo: ammo,
    box: box,
    search: search,
    weight: weight,
    whiteBox: whiteBox,
    list: list,
	}

	const getImageSrc = (imageName) => images[imageName] || ''

  let itemsInventory = [
    { id: 0, name: 'Назвewrewrwrwrwrwerание', image: 'https://i.imgur.com/uMpKwsA.png', isAvailable: true },
    { id: 4, name: 'Name', image: 'https://i.imgur.com/uMpKwsA.png', isAvailable: false },
    { id: 1, name: 'Name', image: 'https://i.imgur.com/uMpKwsA.png', isAvailable: true },
    { id: 2, name: 'Название', image: 'https://i.imgur.com/uMpKwsA.png', isAvailable: false },  
  ]

  window.updateItemsInventory = function (item) {
    if (Array.isArray(item)) {
        item.forEach(i => {
            const existingItemIndex = itemsInventory.findIndex((iItem) => iItem.id === i.id);
            
            if (existingItemIndex !== -1) {
                itemsInventory[existingItemIndex] = { ...itemsInventory[existingItemIndex], ...i };
            } else {
                itemsInventory.push(i);
            }
        });
    } else {
        const existingItemIndex = itemsInventory.findIndex((iItem) => iItem.id === item.id);
        
        if (existingItemIndex !== -1) {
            itemsInventory[existingItemIndex] = { ...itemsInventory[existingItemIndex], ...item };
        } else {
            itemsInventory.push(item);
        }
    }
    itemsInventory = itemsInventory; 
  };

  let selectedItems = [];

  function toggleSelectItem(item) {
    if (!item.isAvailable) return; 
    
    const index = selectedItems.findIndex(id => id === item.id);
    
    if (index !== -1) {
      selectedItems = selectedItems.filter(id => id !== item.id);
    } else {
      selectedItems = [...selectedItems, item.id];
    }
  }

  function confirmSelection() {
    if (selectedItems.length === 0) return;
    executeClient('cef:client:confirmInventoryWarehouse', {
      selectedItems: selectedItems
    });
    selectedItems = [];
  }
</script>

<div class="Inventory">
  <div class="title">
    <span class="name">Ваш инвентарь</span>
    <span class="description">Выберите предметы из списка ниже</span>
  </div>
  <div class="list">
    {#each itemsInventory as item}
      <div 
        class="item" 
        class:disabled={!item.isAvailable}
        class:active={selectedItems.includes(item.id)}
        on:click={() => toggleSelectItem(item)}
      >
        <div class="topRect"></div>
        <div class="bottomRect"></div>
        <span class="name">{item.name}</span>
        <img class="image" src={item.image} alt="" />
      </div>
    {/each}
  </div>
  <div class="button" on:click={confirmSelection}>
    <span>Подтвердить</span>
  </div>
</div>
