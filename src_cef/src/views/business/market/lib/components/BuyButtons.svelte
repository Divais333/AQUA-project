<script>
  import { executeClient } from '@api/rage';
  import { shopStore } from '../stores/shop';
  
  export let moneyDisable = false;
  // export let moneyCB;
  // export let cashCB;

  async function buyItems(isCash = false) {
    // Получаем все предметы из корзины
    const cartItems = Object.values($shopStore.cartData);
    
    // Для каждого предмета в корзине
    for (const item of cartItems) {
      // Для каждого количества предмета
      for (let i = 0; i < item.quantity; i++) {
        await executeClient('client.sm.click', item.id);
      }
    }

    // После покупки всех предметов очищаем корзину
    shopStore.removeAllFromCart();
  }
</script>

<div class="buy-buttons">
  <div class="button" on:click={() => buyItems(true)}>
    <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 18 18" fill="none">
      <path
        d="M1.5 6.75H15.75C15.9489 6.75 16.1397 6.82902 16.2803 6.96967C16.421 7.11032 16.5 7.30109 16.5 7.5V15C16.5 15.1989 16.421 15.3897 16.2803 15.5303C16.1397 15.671 15.9489 15.75 15.75 15.75H2.25C2.05109 15.75 1.86032 15.671 1.71967 15.5303C1.57902 15.3897 1.5 15.1989 1.5 15V6.75ZM2.25 2.25H13.5V5.25H1.5V3C1.5 2.80109 1.57902 2.61032 1.71967 2.46967C1.86032 2.32902 2.05109 2.25 2.25 2.25ZM11.25 10.5V12H13.5V10.5H11.25Z"
      />
    </svg>
    {moneyDisable ? 'Купить' : 'Наличными'}
  </div>
  {#if !moneyDisable}
    <div class="button" on:click={() => buyItems(false)}>
      <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 18 18" fill="none">
        <path
          d="M16.5 7.5V15C16.5 15.1989 16.421 15.3897 16.2803 15.5303C16.1397 15.671 15.9489 15.75 15.75 15.75H2.25C2.05109 15.75 1.86032 15.671 1.71967 15.5303C1.57902 15.3897 1.5 15.1989 1.5 15V7.5H16.5ZM16.5 6H1.5V3C1.5 2.80109 1.57902 2.61032 1.71967 2.46967C1.86032 2.32902 2.05109 2.25 2.25 2.25H15.75C15.9489 2.25 16.1397 2.32902 16.2803 2.46967C16.421 2.61032 16.5 2.80109 16.5 3V6ZM11.25 12V13.5H14.25V12H11.25Z"
        />
      </svg>
      Картой
    </div>
  {/if}
  
</div>

<style lang="scss">
.buy-buttons {
  display: flex;
  justify-content: space-between;
  gap: 1.5vh;
  .button {
    width: 100%;
    padding: 1.5vh 0;
    background-color: rgba(246, 246, 246, 1);
    display: flex;
    justify-content: center;
    align-items: center;
    color: #7b8292;
    font-size: 1.4vh;
    font-weight: 500;
    border-radius: 0.4vh;
    transition: 0.2s;
    cursor: pointer;
    svg {
      margin-right: 0.8vh;
      width: 1.8vh;
      height: 1.8vh;
      fill: #b1b8c8;
      transition: fill 0.2s;
    }
    &:hover {
      background-color: rgb(233, 230, 230);
    }
    &:active {
      background-color: rgb(228, 228, 228);
      color: #626875;
      svg {
        fill: #727988;
      }
    }
  }
}
</style>