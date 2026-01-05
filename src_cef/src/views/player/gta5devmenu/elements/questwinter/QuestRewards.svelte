<div class="rewards-section">
  <h2 class="rewards-title">Предметы в награду:</h2>
  <div class="rewards-grid">
    <div class="rewards-row">
      <div class="reward-slot">
        <img
          loading="lazy"
          src="https://cdn.builder.io/api/v1/image/assets/TEMP/90ca8a7f375204e9cc6a31f02a3e4d0e1ea4ae73653057a84b5efa7553123ecd?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
          class="reward-image"
          alt="Quest reward item"
        />
      </div>
      <div class="reward-slot">
        <img
        loading="lazy"
        src="https://cdn.builder.io/api/v1/image/assets/TEMP/90ca8a7f375204e9cc6a31f02a3e4d0e1ea4ae73653057a84b5efa7553123ecd?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
        class="reward-image"
        alt="Quest reward item"
      />
      </div>
      <div class="reward-slot">
        <img
        loading="lazy"
        src="https://cdn.builder.io/api/v1/image/assets/TEMP/90ca8a7f375204e9cc6a31f02a3e4d0e1ea4ae73653057a84b5efa7553123ecd?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
        class="reward-image"
        alt="Quest reward item"
      />
      </div>
      <div class="reward-slot">
        <img
        loading="lazy"
        src="https://cdn.builder.io/api/v1/image/assets/TEMP/90ca8a7f375204e9cc6a31f02a3e4d0e1ea4ae73653057a84b5efa7553123ecd?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
        class="reward-image"
        alt="Quest reward item"
      />
      </div>
    </div>
  </div>
</div>

<style>
  .rewards-section {
    width: 608px;
    max-width: 100%;
    margin: 28px 0 -71px 30px;
  }

  .rewards-title {
    color: rgba(255, 255, 255, 1);
    font: 600 16px SF Pro Display, sans-serif;
    margin-bottom: 29px;
  }

  .rewards-row {
    gap: 20px;
    display: flex;
  }

  .reward-slot {
    display: flex;
    flex-direction: column;
    line-height: normal;
    width: 25%;
  }

  .reward-image {
    aspect-ratio: 1;
    object-fit: contain;
    object-position: center;
    width: 122px;
    border-radius: 0;
    max-width: 100%;
  }

  .empty-slot {
    border-radius: 12px;
    background-color: rgba(255, 255, 255, 0.03);
    display: flex;
    width: 122px;
    height: 122px;
    margin: 0 auto;
    border: 1px solid rgba(255, 255, 255, 0.1);
  }

  @media (max-width: 991px) {
    .rewards-section {
      margin-bottom: 10px;
      margin-left: 10px;
    }

    .rewards-row {
      flex-direction: column;
      align-items: stretch;
      gap: 0;
    }

    .reward-slot {
      width: 100%;
    }

    .reward-image,
    .empty-slot {
      margin-top: 40px;
    }
  }
</style>