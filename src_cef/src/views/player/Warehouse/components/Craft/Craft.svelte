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
  
  export let item = null;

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

  let quantity = 0;
  let isDragging = false;
  
  $: if (item) {
    quantity = 0; 
  }
  
  $: maxQuantity = getMaxQuantity(item);
  
  function getMaxQuantity(item) {
    if (!item) return 0;
    
    let categoryMax = 0;
    switch (item.category) {
      case 0: categoryMax = 20; break;  // Оружие
      case 1: categoryMax = 240; break; // Патроны
      case 2: categoryMax = 10; break;  // Разное
      default: categoryMax = 20;
    }
    
    return Math.min(categoryMax, item.quantity || 0);
  }
  
  function handleSliderClick(event) {
    if (!item) return;
    
    const slider = event.currentTarget;
    const rect = slider.getBoundingClientRect();
    const percentage = ((event.clientX - rect.left) / rect.width) * 100;
    
    quantity = Math.max(1, Math.min(Math.round((percentage / 100) * maxQuantity), maxQuantity));
  }
  
  function handleSliderDragStart() {
    isDragging = true;
    window.addEventListener('mousemove', handleSliderDrag);
    window.addEventListener('mouseup', handleSliderDragEnd);
  }
  
  function handleSliderDrag(event) {
    if (!isDragging || !item) return;
    
    const slider = document.querySelector('.slider');
    if (!slider) return;
    
    const rect = slider.getBoundingClientRect();
    const percentage = ((event.clientX - rect.left) / rect.width) * 100;
    
    quantity = Math.max(1, Math.min(Math.round((percentage / 100) * maxQuantity), maxQuantity));
  }
  
  function handleSliderDragEnd() {
    isDragging = false;
    window.removeEventListener('mousemove', handleSliderDrag);
    window.removeEventListener('mouseup', handleSliderDragEnd);
  }
  
  function updateQuantityFromInput(event) {
    const value = parseInt(event.target.value);
    if (!isNaN(value)) {
      quantity = Math.max(1, Math.min(value, maxQuantity));
    }
  }
  
  $: sliderPercentage = maxQuantity > 0 ? (quantity / maxQuantity) * 100 : 0;

  function createItem() {
    if (item && quantity > 0) {
      console.log(`Создание предмета: ID ${item.id}, количество ${quantity}`);
      executeClient('cef:client:createItemWarehouse', {
        id: item.id, 
        quantity: quantity
      });
    }
  }

  function takeItem() {
    if (item) {
      console.log(`Взятие предмета: ID ${item.id}`);
      executeClient('cef:client:takeItem', {
        id: item.id
      });
    }
  }
  
  function returnItem() {
    if (item) {
      console.log(`Возврат предмета: ID ${item.id}`);
      executeClient('cef:client:returnItem', {
        id: item.id
      });
    }
  }

  function formatNumber(num) {
    return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, " ");
  }
</script>

<div class="Craft">
  {#if item}
    <div class="title">
      <span class="category">{item.detailCategory}</span>
      <span class="name">{item.name}</span>
    </div>
    <div class="info">
      {#if item.ammo}
        <div class="cell">
          <img class="icon" src={getImageSrc('ammo')} alt="" />
          <div class="textInfo">
            <span class="name">Калибр</span>
            <span class="value">{item.ammo}</span>
          </div>
        </div>
      {/if}
      {#if item.quantity}
      <div class="cell">
        <img class="icon" src={getImageSrc('list')} alt="" />
        <div class="textInfo">
          <span class="name">В наличии</span>
          <span class="value">{formatNumber(item.quantity)} шт.</span>
        </div>
      </div>
      {/if}
      {#if item.material}
      <div class="cell">
        <img class="icon" src={getImageSrc('box')} alt="" />
        <div class="textInfo">
          <span class="name">За 1 шт.</span>
          <span class="value">{item.material}</span>
        </div>
      </div>
      {/if}
    </div>
    <div class="buttons">
      <div class="button" on:click={takeItem}>
        <span class="name">Взять</span> 
      </div>
      <div class="button" on:click={returnItem}>
        <span class="name">Вернуть</span> 
      </div>
    </div>
    <div class="scrollBarBlock">
      <div class="description">
        <span class="title">Требуется материалов</span>
        <img class="icon" src={getImageSrc('whiteBox')} alt="" />
        <span class="value">{item ? item.material * quantity : 0}</span>
      </div>
      <div class="scrollBar">
        <div 
          class="slider" 
          on:click={handleSliderClick} 
          on:mousedown={handleSliderDragStart}
        >
          <div class="activeSlider" style="width: {sliderPercentage}%">
            <div class="slider"></div>
          </div>
        </div>
        <div class="inputBlock">
          <input 
            type="text" 
            bind:value={quantity} 
            on:input={updateQuantityFromInput}
            placeholder="0" 
          />
        </div>
      </div>
    </div>
    <div class="accept" on:click={createItem}>
      <span>Создать</span>
    </div>
  {/if}
</div>
