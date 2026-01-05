<script>
  import Header from './Header.svelte';
  import ItemCard from './ItemCard.svelte';
  import ItemCategory from './ItemCategory.svelte';
  import OptionToggle from './OptionToggle.svelte';
  import Slider from './Slider.svelte';
  import RewardSection from './RewardSection.svelte';
  import ConfirmButton from './ConfirmButton.svelte';
  import NumberSelector from './NumberSelector.svelte';
  import { executeClient } from '@api/rage'

  let ModelValue = "";
  let MoneyWinner = "";

  let donateEnabled = false;
  let healOnTeleport = false;

  let isArmor = false;
  let isHeal = false;
  let IsWeapon = false;
 // $: console.log("selectedValue updated:", selectedValue);

  let items = [
    { name: 'Chiliad', imageSrc: 'https://i.imgur.com/ipxLLEC.png' },
    { name: 'Saspa', imageSrc: 'https://i.imgur.com/6ivFUIu.png' },
    { name: '', imageSrc: '' },
    { name: '', imageSrc: '' }
  ];



  let selectedValue = 2; 
  let selectedLocation;

  $: selectedLocation = items[selectedValue - 1];


// Отправляем все данные на клиент


function handleConfirmClick() {
    if (ModelValue && MoneyWinner) {
      // Логируем данные, которые отправляем
      console.log("Отправляемые данные:", selectedLocation.name, ModelValue, MoneyWinner, donateEnabled, healOnTeleport, isArmor, isHeal, IsWeapon);

      // Отправляем параметры по отдельности
      executeClient("client.race.menu", 
        selectedLocation.name, // Только name
        ModelValue, 
        MoneyWinner, 
        donateEnabled, 
        healOnTeleport, 
        isArmor, 
        isHeal, 
        IsWeapon
      );
    } else {
      window.notificationAdd(4, 9, `Что бы запустить гонки нужно заполнить модель и денежный выиграшь для гонки!`, 2000);
    }
  }

</script>

<main class="app-container">
  <section class="app-content">
    <div class="main-panel">
      <Header />

      <div class="item-cards">
        {#each items as item}
          <ItemCard
            imageSrc={item.imageSrc}
            name={item.name}
            simpleLayout={false}
          />
        {/each}
      </div>

      

      <div class="options-section">
        <div class="categories-container">
          <div class="categories-row">
            <!-- Слайдер для "Запрещено" -->
            <ItemCategory
              toggleColor="rgba(255, 255, 255, 0.1)"
              images={["https://cdn.builder.io/api/v1/image/assets/TEMP/d92a7a7d3df6e3a273e6c9bd60aa443bd934747f29949a98b4be27540cb5578b?placeholderIfAbsent=true&apiKey=50a11b74018e47a89619c6789ef09c69", "https://cdn.builder.io/api/v1/image/assets/TEMP/173ac8cc69b969f578fb04022e6f3e2fce971649599a4bd85aeee9985f388c50?placeholderIfAbsent=true&apiKey=50a11b74018e47a89619c6789ef09c69"]} 
              text={isArmor ? "Разрешено" : "Запрещено"} 
              bind:isChecked={isArmor} 
            />
            <!-- Слайдер для "Разрешено" -->
            <ItemCategory
              toggleColor="rgba(209, 39, 39, 1)"
              images={["https://cdn.builder.io/api/v1/image/assets/TEMP/7d9e3cd6c1c821972eeaa6a0cfd8e4f054edb43365c4d0dc6c168f49f6daa9a0?placeholderIfAbsent=true&apiKey=50a11b74018e47a89619c6789ef09c69"]}
              text={isHeal ? "Разрешено" : "Запрещено"} 
              bind:isChecked={isHeal}
            />
            <ItemCategory
              toggleColor="rgba(209, 39, 39, 1)"
              images={["https://cdn.builder.io/api/v1/image/assets/TEMP/50ab49f82e7203fb6f195a34662e8c44c9ab8749c39a4a3bc7a347b1e1e12ea1?placeholderIfAbsent=true&apiKey=50a11b74018e47a89619c6789ef09c69"]}
              text={IsWeapon ? "Разрешено" : "Запрещено"} 
              bind:isChecked={IsWeapon}
            />
          </div>
        </div>

        <div class="input-settings-container">
          <div class="inputs-section">
            <OptionToggle 
              imageSrc="https://cdn.builder.io/api/v1/image/assets/TEMP/eeb03e0b0996eaae8910ee78e050421eee3f338079f4b2aae5ac0badb8f0cbb2"
              text="Введите модель"
              hasRightIcon={false}
              bind:inputValue={ModelValue}
            />
        
            <OptionToggle
              imageSrc="https://cdn.builder.io/api/v1/image/assets/TEMP/eeb03e0b0996eaae8910ee78e050421eee3f338079f4b2aae5ac0badb8f0cbb2"
              text="Выиграшь"
              hasRightIcon={false}
              bind:inputValue={MoneyWinner}
            />
        
            <Slider
              imageSrc="https://cdn.builder.io/api/v1/image/assets/TEMP/1b3621297b9d1bee512d79e334ad9386e7924220baf2883b26d99539fcc7748e"
              text="Донат"
              hasRightIcon={true}
              bind:isChecked={donateEnabled}
            />
        
            <Slider
              imageSrc="https://cdn.builder.io/api/v1/image/assets/TEMP/e25cf782fdbf49a407e104822c5df5ba8ec08360b222aa8935e3bc56eeeb31bf"
              text="При телепорте пополнять хп"
              hasRightIcon={true}
              bind:isChecked={healOnTeleport}
            />
        
            <NumberSelector 
            imageSrc="https://cdn.builder.io/api/v1/image/assets/TEMP/e25cf782fdbf49a407e104822c5df5ba8ec08360b222aa8935e3bc56eeeb31bf"
            text="Выбрать локацию"
            hasRightIcon={true}
            bind:value={selectedValue}
            items={location}
          />
          
          <div class="settings-section">
            <RewardSection 
              {healOnTeleport} 
              {donateEnabled} 
              modelValue={ModelValue}
              moneyWinner={MoneyWinner} 
              isArmor={isArmor} 
              isHeal={isHeal} 
              IsWeapon={IsWeapon}
              location={selectedLocation}
            />
          </div>
        </div>
    
        <button class="confirm-button" on:click={handleConfirmClick}>Подтвердить</button>
      </div>
    </div>

   
  </section>
</main>

<style>
.confirm-button {
  align-self: stretch; /* Stretch vertically if container allows */
  border-radius: 6px;
  background-color: rgba(72, 86, 249, 1); /* Default background color */
  border-color: rgba(255, 255, 255, 0.11);
  border-style: solid;
  border-width: 1px;
  margin-top: 22px;
  min-height: 53px;
  padding: 0 15px;
  font-family: Proxima Nova, -apple-system, Roboto, Helvetica, sans-serif;
  font-size: 14px;
  color: rgba(255, 255, 255, 1); /* Text color */
  font-weight: 600;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 100%; /* Make the button take the full width of the container */
}

/* Hover effect */
.confirm-button:hover {
  background-color: rgba(56, 68, 217, 1); /* Change background color on hover */
  border-color: rgba(255, 255, 255, 0.3); /* Optionally change border color on hover */
  transform: scale(1.05); /* Slight scale-up effect for visual feedback */
}

@media (max-width: 991px) {
  .confirm-button {
    white-space: initial;
  }
}
  

    .spacer {
    display: block;
    height: 20px; /* Можно изменить размер */
  }
  
  .app-container {
    display: flex;
    padding: 115px 70px 42px;
    margin-right: 100px;
    flex-direction: column;
    overflow: hidden;
    align-items: center;
  }

  .app-content {
    border-radius: 9px;
    background-color: rgba(26, 26, 26, 1);
    display: flex;
    margin-left: 86px;
    width: 754px;
    max-width: 100%;
    padding: 15px 26px 48px;
    align-items: stretch;
    gap: 3px;
    flex-wrap: wrap;
  }

  .main-panel {
    width: fit-content;
    flex-grow: 1;
    flex-shrink: 0;
    flex-basis: 0;
  }

  .item-cards {
    display: flex;
    margin-top: 24px;
    height: 123px;
    align-items: center;
    gap: 15px;
    justify-content: start;
    flex-wrap: wrap;
  }

  .options-section {
    display: flex;
    margin-top: 50px;
    width: 100%;
    padding-left: 15px;
    flex-direction: column;
    align-items: stretch;
  }

  .categories-container {
    width: 463px;
    max-width: 100%;
  }

  .categories-row {
    gap: 20px;
    display: flex;
  }

  .bottom-section {
    align-self: start;
    margin-top: 33px;
  }

  .vertical-line {
    border-color: rgba(255, 255, 255, 0.44);
    border-style: solid;
    border-width: 2px;
    z-index: 10;
    flex-shrink: 0;
    height: 80px;
  }

  .bottom-image {
    aspect-ratio: 0;
    object-fit: contain;
    object-position: center;
    width: 1px;
    margin-top: -27px;
  }

  @media (max-width: 991px) {
    .app-container {
      padding-left: 20px;
      padding-right: 20px;
    }

    .app-content {
      padding-left: 20px;
      padding-right: 20px;
    }

    .main-panel {
      max-width: 100%;
    }

    .item-cards {
      margin-right: 10px;
    }

    .options-section {
      max-width: 100%;
      margin-top: 40px;
    }

    .categories-row {
      flex-direction: column;
      align-items: stretch;
      gap: 0px;
    }
  }
</style>
