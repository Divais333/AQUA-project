<script>
  import { onMount, onDestroy } from 'svelte';
  import { shopStore } from './lib/stores/shop';
  import { money, cash, donate, loaderShow } from './lib/stores/app';
  import { formatNumberWithCommas, getEndLetters } from './lib/utils';
  import { executeClient } from '@api/rage';
  import { ItemType, itemsInfo, ItemId } from '@json/itemsInfo.js';
  import { charUUID, charWanted, charMoney, charBankMoney } from '@store/chars';
  import { getPng } from './getPng.js';
  import './style.scss';
  
  import NavBar from './lib/components/NavBar.svelte';
  import SmoothScroll from './lib/components/SmoothScroll.svelte';
  import ProductItem from './lib/components/ProductItem.svelte';
  import CartProduct from './lib/components/CartProduct.svelte';
  import BuyButtons from './lib/components/BuyButtons.svelte';

  let selectedItem = 0;
  let userData = {
    targetMoney: 0,
    changeMoney: 0,
    timerIdMoney: 0,
    Money: 0,
    targetBank: 0,
    changeBank: 0,
    timerIdBank: 0,
    Bank: 0,
  };

  const categories = [
    {
      name: 'Продукты',
      type: "products",
      svg: '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path d="M11 9H9V2H7v7H5V2H3v7c0 2.12 1.66 3.84 3.75 3.97V22h2.5v-9.03C11.34 12.84 13 11.12 13 9V2h-2v7zm5-3v8h2.5v8H21V2c-2.76 0-5 2.24-5 4z"/></svg>',
      items: [17, 4, 3, 249, 6, 7, 8, 9, 10, 702]
    },
    {
      name: 'Техника',
      type: "tech",
      svg: '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path d="M3 13h8V3H3v10zm0 8h8v-6H3v6zm10 0h8V11h-8v10zm0-18v6h8V3h-8z"/></svg>',
      items: [225, 229, 231, 194, 228, 233, 232, 191, 41, 243, 184, 182, 400]
    },
    {
      name: 'Другое',
      type: "other",
      svg: '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path d="M3 2l2.01 18.23C5.13 21.23 5.97 22 7 22h10c1.03 0 1.87-.77 1.99-1.77L21 2H3zm9 17c-1.66 0-3-1.34-3-3 0-2 3-5.4 3-5.4s3 3.4 3 5.4c0 1.66-1.34 3-3 3zm6.33-11H5.67l-.44-4h13.53l-.43 4z"/></svg>',
      items: [223, 2, 230, 0, -5, 224, 226]
    }
  ];

  onMount(() => {
    charMoney.subscribe(value => {
      if (userData.Money !== value) {
        CounterUpdate("Money", value);
      }
    });
    charBankMoney.subscribe(value => {
      if (userData.Bank !== value) {
        CounterUpdate("Bank", value);
      }
    });

    if ($shopStore.show) {
      window.addEventListener('keydown', handleKeyDown);
    }

    // Create shop items array from all categories
    const shopItems = [];
    let idCounter = 1;

    // Flatten all items from categories into a single array
    categories.forEach(category => {
      category.items.forEach(itemId => {
        const itemInfo = itemsInfo[itemId];
        if (itemInfo) {
          shopItems.push({
            Id: idCounter++,
            Name: itemInfo.Name || `Item ${itemId}`,
            Icon: "",
            Price: String(Math.floor(Math.random() * 1000) + 100),
            ItemId: itemId
          });
        }
      });
    });

    // Open shop with all items
   window.smOpen("Shop", "", "", JSON.stringify(shopItems));
  });

  onDestroy(() => {
    window.removeEventListener('keydown', handleKeyDown);
  });

  function CounterUpdate(args, value) {
    if (userData["timerId" + args]) {
      clearTimeout(userData["timerId" + args]);
    }
    userData["change" + args] = userData[args] > value ? (0 - (userData[args] - value)) : (value - userData[args]);
    userData[args] = value;
    userData["timerId" + args] = setTimeout(() => {
      userData["timerId" + args] = 0;
      userData["change" + args] = 0;
      if (!userData["target" + args]) {
        userData["target" + args] = new CountUp("target" + args, value);
      } else {
        userData["target" + args].update(value);
      }
    }, !userData["target" + args] ? 0 : 5000);
  }

  window.smOpen = (_title, _titleIcon, _btn, _json) => {
    const elements = JSON.parse(_json);
    shopStore.setProducts(elements);
    shopStore.setShow(true);
  };

  function handleKeyDown(e) {
    if (e.keyCode === 27) {
      executeClient('client.sm.exit');
      shopStore.setShow(false);
      shopStore.removeAllFromCart();
      selectedItem = 0;
    }
  }

  function setSelectedItem(i) {
    selectedItem = i;
  }

  function buyItems(isMoney) {
    const totalCost = getTotalSum($shopStore.cartData);
    if (isMoney && $money < totalCost) return;
    if (!isMoney && $cash < totalCost) return;

    const buyData = Object.values($shopStore.cartData).map(item => ({
      id: item.id,
      quantity: item.quantity
    }));

    if (buyData.length < 1) return;

    const json = JSON.stringify(buyData);
    $loaderShow = true;
    executeClient('shop.buy', json, isMoney);
  }

  function getTotalSum(cartData) {
    return Object.values(cartData).reduce(
      (total, item) => total + (item.price * item.quantity),
      0
    );
  }

  $: totalSum = getTotalSum($shopStore.cartData);
  $: totalSumFormatted = formatNumberWithCommas(totalSum);

  function getTotalItems(cartData) {
    return Object.values(cartData).reduce(
      (total, item) => total + item.quantity,
      0
    );
  }

  $: totalItems = getTotalItems($shopStore.cartData);

  $: filteredShopProducts = selectedItem === 0 
    ? $shopStore.shopData.products 
    : $shopStore.shopData.products.filter(product => {
        const categoryItems = categories[selectedItem - 1]?.items || [];
        return categoryItems.includes(product.itemId);
      });
</script>

{#if $shopStore.show}
  <div class="shop-window">
    <div class="header">
      <div class="flex">
        <div class="logo">
          <img src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/business/247/logo.png" alt="" />
        </div>
        <NavBar
          {selectedItem}
          {setSelectedItem}
          itemsData={categories}
        />
      </div>
      <div class="money">
        <div class="nal">
          <p id="targetMoney">${formatNumberWithCommas(userData.Money)}</p>
          <!-- <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
            <path fill-rule="evenodd" clip-rule="evenodd" d="M14 5.6592C14 5.46714 13.9237 5.28296 13.7879 5.14715C13.6521 5.01135 13.4679 4.93506 13.2759 4.93506H0.724138C0.532085 4.93506 0.347897 5.01135 0.212095 5.14715C0.0762929 5.28296 0 5.46714 0 5.6592V11.9351C0 12.1271 0.0762929 12.3113 0.212095 12.4471C0.347897 12.5829 0.532085 12.6592 0.724138 12.6592H13.2759C13.4679 12.6592 13.6521 12.5829 13.7879 12.4471C13.9237 12.3113 14 12.1271 14 11.9351V5.6592Z" fill="#009EFF"/>
          </svg> -->
        </div>
        <div class="bank">
          <p>${formatNumberWithCommas(userData.Bank)}</p>
          <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
            <path d="M0 3.1501C0 2.87162 0.110625 2.60455 0.307538 2.40764C0.504451 2.21072 0.771523 2.1001 1.05 2.1001H12.95C13.2285 2.1001 13.4955 2.21072 13.6925 2.40764C13.8894 2.60455 14 2.87162 14 3.1501V4.2001H0V3.1501Z" fill="white" fill-opacity="0.3"/>
          </svg>
        </div>
      </div>
      <button class="close" on:click={() => executeClient('client.sm.exit')}></button>
    </div>

    <div class="flex" style="margin-top: -0.1vh">
      <div class="products">
        <SmoothScroll styles={{ padding: '0vh 3.2vh 0 2.6vh', height: '58vh' }} enableScrollBar={true}>
          <div class="products-container">
            {#each filteredShopProducts as product (product.id)}
              <ProductItem
                {...product}
                imgPath={getPng(product, itemsInfo[product.itemId])}
                btnHandler={() => shopStore.addProductToCart(product.id)}
              />
            {/each}
          </div>
        </SmoothScroll>
      </div>

      <div class="cart">
        <div class="info">
          <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 18 18" fill="none">
            <path d="M9 16.5C4.85775 16.5 1.5 13.1423 1.5 9C1.5 4.85775 4.85775 1.5 9 1.5C13.1423 1.5 16.5 4.85775 16.5 9C16.5 13.1423 13.1423 16.5 9 16.5ZM9 15C10.5913 15 12.1174 14.3679 13.2426 13.2426C14.3679 12.1174 15 10.5913 15 9C15 7.4087 14.3679 5.88258 13.2426 4.75736C12.1174 3.63214 10.5913 3 9 3C7.4087 3 5.88258 3.63214 4.75736 4.75736C3.63214 5.88258 3 7.4087 3 9C3 10.5913 3.63214 12.1174 4.75736 13.2426C5.88258 14.3679 7.4087 15 9 15ZM8.25 5.25H9.75V6.75H8.25V5.25ZM8.25 8.25H9.75V12.75H8.25V8.25Z" fill="#B1B8C8"/>
          </svg>
          <div>Проверьте внимательно свою корзину перед покупкой товара, чтобы избежать ошибок!</div>
        </div>

        <div class="cart_content">
          <svg class="background" width="380" height="537" viewBox="0 0 380 537" fill="none" xmlns="http://www.w3.org/2000/svg">
            <path fill-rule="evenodd" clip-rule="evenodd" d="M0 6C0 2.68629 2.68629 0 6 0H374C377.314 0 380 2.68629 380 6V366C379.992 366 379.985 366 379.977 366C373.35 366 367.977 371.373 367.977 378C367.977 384.627 373.35 390 379.977 390C379.985 390 379.992 390 380 390V531C380 534.314 377.314 537 374 537H0V389.997C0.0923097 389.999 0.184877 390 0.27769 390C6.90511 390 12.2777 384.627 12.2777 378C12.2777 371.373 6.90511 366 0.27769 366C0.184877 366 0.0923097 366.001 0 366.003V6Z" fill="#FEFEFE"/>
            <line x1="21" y1="378.5" x2="358" y2="378.5" stroke="#101010" stroke-opacity="0.15" stroke-dasharray="22 22"/>
          </svg>

          <div class="cart_content_header">
            <div class="flex">
              Корзина
              <span>
                {Object.keys($shopStore.cartData).length}
                {getEndLetters('товар', Object.keys($shopStore.cartData).length)}
              </span>
            </div>
            <div class="remove-all" on:click={() => shopStore.removeAllFromCart()}>
              <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 18 18" fill="#ED3A33">
                <path d="M3 6H15V15.75C15 15.9489 14.921 16.1397 14.7803 16.2803C14.6397 16.421 14.4489 16.5 14.25 16.5H3.75C3.55109 16.5 3.36032 16.421 3.21967 16.2803C3.07902 16.1397 3 15.9489 3 15.75V6ZM4.5 7.5V15H13.5V7.5H4.5ZM6.75 9H8.25V13.5H6.75V9ZM9.75 9H11.25V13.5H9.75V9ZM5.25 3.75V2.25C5.25 2.05109 5.32902 1.86032 5.46967 1.71967C5.61032 1.57902 5.80109 1.5 6 1.5H12C12.1989 1.5 12.3897 1.57902 12.5303 1.71967C12.671 1.86032 12.75 2.05109 12.75 2.25V3.75H16.5V5.25H1.5V3.75H5.25ZM6.75 3V3.75H11.25V3H6.75Z"/>
              </svg>
              Очистить все
            </div>
          </div>

          <SmoothScroll
            styles={{ padding: '0vh 1.8vh 0 2.1vh', height: '32vh' }}
            enableScrollBar={true}
            scrollbarRatio={0.8}
          >
            {#each Object.entries($shopStore.cartData) as [id, item] (id)}
              <CartProduct
                {...item}
                imgPath={getPng(item, itemsInfo[item.itemId])}
                setQuantity={(quantity) => shopStore.setCartProductQuantity({ index: id, quantity })}
                deleteItem={() => shopStore.deleteProductFromCart(id)}
              />
            {/each}
          </SmoothScroll>

          {#if Object.keys($shopStore.cartData).length < 1}
            <div class="none-list">
              <svg xmlns="http://www.w3.org/2000/svg" width="46" height="46" viewBox="0 0 46 46" fill="none">
                <path d="M29.4517 6.58948L35.6061 17.25H42.1668V21.0833H39.9301L38.4792 38.4924C38.4393 38.9713 38.2209 39.4178 37.8673 39.7434C37.5137 40.0689 37.0508 40.2497 36.5702 40.25H9.43016C8.94955 40.2497 8.48658 40.0689 8.133 39.7434C7.77943 39.4178 7.56105 38.9713 7.52116 38.4924L6.06833 21.0833H3.8335V17.25H10.3923L16.5487 6.58948L19.8683 8.50614L14.8198 17.25H31.1786L26.132 8.50614L29.4517 6.58948ZM24.9168 24.9166H21.0835V32.5833H24.9168V24.9166ZM17.2502 24.9166H13.4168V32.5833H17.2502V24.9166ZM32.5835 24.9166H28.7502V32.5833H32.5835V24.9166Z" fill="#E8E8E8" fill-opacity="0.2"/>
              </svg>
              <div class="title">Корзина пуста</div>
              <div class="descr">Выберите товары в нашем магазине, чтобы иметь возможность приобрести их</div>
            </div>
          {/if}

          <div class="buy-container">
            <div class="summ">
              <div>
                <div class="label">К оплате</div>
                <div class="price"><span>$</span> {totalSumFormatted}</div>
              </div>
              <div class="items">
                {totalItems} {getEndLetters('предмет', totalItems)}
              </div>
            </div>
            <BuyButtons
              moneyCB={() => buyItems(true)}
              cashCB={() => buyItems(false)}
              moneyDisable={$shopStore.type === 'criminalData'}
            />
          </div>
        </div>
      </div>
    </div>
  </div>
{/if}