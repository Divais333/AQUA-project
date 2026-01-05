<script>
  import { itemsInfo } from '@json/itemsInfo.js';
  import { configImages } from '../../getPng.js';
  
  export let id;
  export let name;
  export let price;
  export let quantity;
  export let setQuantity;
  export let deleteItem;
  export let itemId;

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

<div class="cart-product">
  <div class="img-container">
    <img src={imageUrl} alt={name} on:error={handleImageError} />
  </div>
  <div class="content">
    <div class="title">{name}</div>
    <div class="price">$ {(price)}</div>
    <div class="quantity">
      <button on:click={() => setQuantity(Math.max(0, quantity - 1))}>-</button>
      <span>{quantity}</span>
      <button on:click={() => setQuantity(quantity + 1)}>+</button>
    </div>
  </div>
  <button class="delete" on:click={deleteItem}>×</button>
</div>
  
  <style lang="scss">
  .cart-product {
    padding: 1.2vh;
    display: flex;
    align-items: center;
    position: relative;
    background: #fff;
    border: 0.2vh solid #e8e8e8;
    border-radius: 0.8vh;
    margin-bottom: 0.8vh;
  
    .img-container {
      width: 7vh;
      height: 7vh;
      background-color: #f7f8f9;
      border-radius: 0.4vh;
      display: flex;
      align-items: center;
      justify-content: center;
      
      img {
        max-width: 90%;
        max-height: 90%;
        width: auto;
        height: auto;
        object-fit: contain;
      }
    }
  
    .content {
      margin-left: 1.2vh;
      flex: 1;
  
      .title {
        color: #101010;
        font-size: 1.4vh;
        font-weight: 600;
        margin-bottom: 0.4vh;
      }
  
      .price {
        color: #01ac77;
        font-size: 1.8vh;
        font-weight: 500;
        margin-bottom: 0.8vh;
      }
  
      .quantity {
        display: flex;
        align-items: center;
        gap: 1vh;
  
        button {
          width: 2.4vh;
          height: 2.4vh;
          display: flex;
          align-items: center;
          justify-content: center;
          background: #f7f8f9;
          border: none;
          border-radius: 0.4vh;
          color: #7b8292;
          font-size: 1.4vh;
          cursor: pointer;
          transition: 0.2s;
  
          &:hover {
            background: #e8e8e8;
          }
  
          &:active {
            background: #d1d1d1;
          }
        }
  
        span {
          color: #101010;
          font-size: 1.4vh;
          font-weight: 500;
          min-width: 2vh;
          text-align: center;
        }
      }
    }
  
    .delete {
      position: absolute;
      top: 1vh;
      right: 1vh;
      width: 2.4vh;
      height: 2.4vh;
      display: flex;
      align-items: center;
      justify-content: center;
      background: none;
      border: none;
      color: #b1b8c8;
      font-size: 2vh;
      cursor: pointer;
      transition: 0.2s;
      padding: 0;
  
      &:hover {
        color: #ed3a33;
      }
  
      &:active {
        color: #bb2b26;
      }
    }
  }
  </style>