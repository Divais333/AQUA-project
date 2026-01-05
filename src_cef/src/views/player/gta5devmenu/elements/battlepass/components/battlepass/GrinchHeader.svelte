<div class="header-column">
  <div class="header-content">
    <div class="header-info">
      <img
        loading="lazy"
        src="https://cdn.builder.io/api/v1/image/assets/TEMP/eb77f41025fb6b45acd348f458486b203a7329a9326e67ba7e03d12024ace8d5?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
        class="header-image"
        alt="Grinch tracking status icon"
      />
      <div class="header-text">
        <span class="header-date">31 декабря</span>
        <h2 class="header-stage">Этап 2: Шалость</h2>
      </div>
    </div>
    <p class="header-description">
      В городе ходят странные слухи, говорят видели ностоящего Гринча на крыше одного из домов...
    </p>
  </div>
</div>

<style>
  .header-column {
    display: flex;
    flex-direction: column;
    line-height: normal;
    width: 50%;
    margin-left: 0;
  }

  .header-content {
    display: flex;
    width: 100%;
    flex-direction: column;
    font-weight: 400;
  }

  .header-info {
    display: flex;
    gap: 14px;
    font-family: 'ADLaM Display', sans-serif;
  }

  .header-image {
    aspect-ratio: 0.82;
    object-fit: contain;
    object-position: center;
    width: 54px;
  }

  .header-text {
    display: flex;
    flex-direction: column;
    margin: auto 0;
  }

  .header-date {
    color: rgb(134, 133, 133);
    font-size: 15px;
  }

  .header-stage {
    color: rgb(255, 255, 255);
    font-size: 20px;
    margin: 0;
  }

  .header-description {
    color: rgb(255, 255, 255);
    margin-top: 17px;
    width: 240px;
    font: 14px 'Abril Fatface', sans-serif;
  }

  @media (max-width: 991px) {
    .header-column {
      width: 100%;
    }

    .header-content {
      margin-top: 40px;
    }

    .header-description {
      margin-right: 10px;
    }
  }
</style>