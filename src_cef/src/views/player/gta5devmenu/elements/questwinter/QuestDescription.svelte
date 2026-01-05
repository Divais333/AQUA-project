<div class="description-container">
  <div class="description-content">
    <h2 class="description-title">Описание:</h2>
    <p class="description-text">
      Для разблокировки награды из раздела "Календарь", Вам необходимо выполнить все ежедневные задания.
    </p>
  </div>
  <img
    loading="lazy"
    src="https://cdn.builder.io/api/v1/image/assets/TEMP/fc41e1735bf903645ba41c083a5f8b6ef820991e7244d13bad1c6e23a4f3580b?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
    class="description-image"
    alt="Quest description illustration"
  />
</div>

<style>
  .description-container {
    border-radius: 12px;
    background-color: rgba(255, 255, 255, 0.03);
    align-self: stretch;
    display: flex;
    margin-top: 26px;
    align-items: start;
    gap: 40px 86px;
    font-family: SF Pro Display, sans-serif;
    font-weight: 600;
    flex-wrap: wrap;
    padding: 25px 35px;
  }

  .description-content {
    display: flex;
    flex-direction: column;
    flex-grow: 1;
    flex-basis: 0;
    width: fit-content;
  }

  .description-title {
    color: rgba(255, 255, 255, 1);
    font-size: 16px;
    align-self: start;
  }

  .description-text {
    color: rgba(255, 255, 255, 0.5);
    font-size: 14px;
    margin-top: 16px;
  }

  .description-image {
    aspect-ratio: 1;
    object-fit: contain;
    object-position: center;
    width: 67px;
    margin-top: 5px;
  }

  @media (max-width: 991px) {
    .description-container {
      max-width: 100%;
      padding: 0 20px;
    }

    .description-content {
      max-width: 100%;
    }

    .description-text {
      max-width: 100%;
    }
  }
</style>