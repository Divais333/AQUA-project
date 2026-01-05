<script>
    import SmoothScroll from './SmoothScroll.svelte';
    import { itemsInfo } from '@json/itemsInfo.js';
    import { configImages } from '../../getPng.js';
    
    export let name;
    export let id;
    export let price;
    export let btnHandler;
    export let itemId;
  
    let isActive = false;
    
    // Get item description from itemsInfo
    $: itemDescription = itemsInfo[itemId]?.Description || "Описание отсутствует";
  
    // Get image URL based on configImages or default path
    $: imageUrl = (() => {
      const configImage = configImages.find(img => img.name === name || (itemsInfo[itemId] && img.name === itemsInfo[itemId].Name));
      if (configImage) {
        return `https://gta5ghost.eu/cdn/cdn/cloud/cloud/${configImage.url}`;
      }
      return `https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/items/${Math.abs(itemId)}.png`;
    })();
  
    function handleImageError(e) {
      e.target.src = 'https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/items/default.png';
    }
  </script>
  
  <div
    class="product-item"
    class:active={isActive}
    on:mouseenter={() => (isActive = true)}
    on:mouseleave={() => (isActive = false)}
  >
    <div class="img-container">
        <img 
            src={imageUrl}
            alt={name}
            on:error={handleImageError}
        />
    </div>
    <div class="content">
        <div class="title">{name}</div>
        <div class="descr">
            <SmoothScroll
                enableScrollBar={isActive}
                styles={{ height: '5.4vh', 'padding-right': '0.4vh' }}
            >
                {itemDescription}
            </SmoothScroll>
        </div>
        <div class="price">$ {(price)}<span>,00</span></div>
        <div class="button" on:click={btnHandler}>
            <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 18 18" fill="white">
                <path
                    d="M11.5245 2.57849L13.9327 6.74999H16.5V8.24999H15.6248L15.057 15.0622C15.0414 15.2497 14.9559 15.4244 14.8176 15.5518C14.6792 15.6791 14.4981 15.7499 14.31 15.75H3.69C3.50193 15.7499 3.32077 15.6791 3.18242 15.5518C3.04406 15.4244 2.95861 15.2497 2.943 15.0622L2.3745 8.24999H1.5V6.74999H4.0665L6.4755 2.57849L7.7745 3.32849L5.799 6.74999H12.2003L10.2255 3.32849L11.5245 2.57849V2.57849ZM9.75 9.74999H8.25V12.75H9.75V9.74999ZM6.75 9.74999H5.25V12.75H6.75V9.74999ZM12.75 9.74999H11.25V12.75H12.75V9.74999Z"
                />
            </svg>
            В корзину
        </div>
    </div>
  </div>
  
  <style lang="scss">

  </style>