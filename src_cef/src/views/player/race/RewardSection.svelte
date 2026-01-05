<script>
  export let donateEnabled = false;
  export let moneyWinner = "";
  export let modelValue = "";
  export let healOnTeleport = false;
  export let isArmor = false;
  export let isHeal = false;
  export let IsWeapon = false;
  export let location;

  // Функция форматирования числа с разделителями тысяч
  function formatMoney(amount) {
    if (!amount) return "0";
    return new Intl.NumberFormat("ru-RU").format(amount);
  }
</script>

<section class="reward-container">
  
  <!-- Левая колонка: Призовой фонд -->
  <div class="reward-section">

  </div>

  <!-- Правая колонка: Настройки мероприятия -->
  <div class="event-settings">
    <h2 class="reward-title">Настройки мероприятия:</h2>
    <!-- Отображаем картинку машины, если модель введена -->
    <p class="event-setting-text">
      Транспорт: <b>{modelValue}</b>
    </p>
    {#if modelValue}
    <img src={`https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/${modelValue}.png`} alt="" class="vehicle-image" />
  {/if}

    <p class="event-setting-text">
      При телепорте пополнять хп: <b>{healOnTeleport ? "Включено" : "Выключено"}</b>
    </p>
    <p class="event-setting-text">
      Броня: <b>{isArmor ? "Разрешено" : "Запрещено"}</b>
    </p>
    <p class="event-setting-text">
      Исцеление: <b>{isHeal ? "Разрешено" : "Запрещено"}</b>
    </p>
    <p class="event-setting-text">
      Оружие: <b>{IsWeapon ? "Разрешено" : "Запрещено"}</b>
    </p>
    <p class="event-setting-text">
      Локация: <b>{location.name}</b>
    </p>
    <img src={location.imageSrc} alt={location.name} class="location-image" />
    <h2 class="reward-title">Призовой фонд:</h2>
    <div class="reward-items">
      {#if moneyWinner}
        <div class="reward-item">
          <img
            src={donateEnabled 
              ? "https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/acoin.svg" 
              : "https://cdn.builder.io/api/v1/image/assets/TEMP/b91504c204fe93b1634594d838d4302a3335c6c76558c0fdf47d53cf1a946b6f"}
            alt="currency"
            class="reward-icon"
          />
          <span class="reward-amount">{formatMoney(moneyWinner)}</span>
        </div>
      {/if}
    </div>
  </div>
</section>


<style>

.location-image {
    width: 100px;
    height: auto;
    border-radius: 6px;
    margin-top: 10px;
  }
  
    .vehicle-image {
    width: 100%; /* Или нужная вам ширина */
    max-width: 100px; /* Максимальная ширина картинки */
    height: auto;
    margin-bottom: 20px;
  }

  .reward-container {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    width: 100%;
  }

  .event-settings {
    border-radius: 8px;
    background-color: rgba(36, 36, 36, 1);
    padding: 14px 15px;
    width: 48%;
    margin-top: -240px;
  }

  .reward-title {
    color: #ffffff;
    font-size: 14px;
    font-family: ABeeZee, -apple-system, Roboto, Helvetica, sans-serif;
    font-weight: 400;
    margin: 0 0 10px 0;
  }

  .reward-items {
    display: flex;
    align-items: center;
    gap: 10px;
    font-size: 16px;
    color: rgba(255, 255, 255, 1);
    font-weight: 600;
  }

  .reward-item {
    display: flex;
    align-items: center;
    gap: 10px;
  }

  .reward-icon {
    width: 19px;
  }

  .reward-amount {
    font-size: 16px;
  }

  .event-setting-text {
    font-size: 14px;
    color: rgba(255, 255, 255, 0.8);
  }

  @media (max-width: 991px) {
    .reward-container {
      flex-direction: column;
      gap: 15px;
    }

    .reward-section, .event-settings {
      width: 100%;
    }
  }
</style>
