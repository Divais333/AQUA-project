<div class="objectives-container">
  <div class="objectives-content">
    <h2 class="objectives-title">Цели:</h2>
    <div class="objective-item">
      <img
        loading="lazy"
        src="https://cdn.builder.io/api/v1/image/assets/TEMP/5ad7c029e1972cf46d6fdaf2786853fe0fc0e218382f73752c7f31bd3f36798e?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
        class="objective-icon"
        alt="Objective status icon"
      />
      <p class="objective-text">
        Поздоровайтесь с игроками <span class="objective-progress">0 / 15</span>
      </p>
    </div>
  </div>
  <img
    loading="lazy"
    src="https://cdn.builder.io/api/v1/image/assets/TEMP/b51914ead786feb09d58b2a2552be17216a7e668d65c1dd74468862281b9d4f7?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
    class="objectives-image"
    alt="Quest objectives illustration"
  />
</div>

<style>
  .objectives-container {
    border-radius: 12px;
    background-color: rgba(255, 255, 255, 0.03);
    align-self: stretch;
    display: flex;
    margin-top: 20px;
    align-items: start;
    gap: 20px;
    font-family: SF Pro Display, sans-serif;
    font-weight: 600;
    flex-wrap: wrap;
    justify-content: space-between;
    padding: 25px 35px;
  }

  .objectives-content {
    display: flex;
    flex-direction: column;
  }

  .objectives-title {
    color: rgba(255, 255, 255, 1);
    font-size: 16px;
    align-self: start;
  }

  .objective-item {
    display: flex;
    margin-top: 15px;
    gap: 10px;
    font-size: 14px;
    color: rgba(255, 255, 255, 0.5);
    letter-spacing: 0.4px;
  }

  .objective-icon {
    aspect-ratio: 1;
    object-fit: contain;
    object-position: center;
    width: 21px;
    border-radius: 0;
  }

  .objective-text {
    flex-grow: 1;
    width: 237px;
    margin: auto 0;
  }

  .objective-progress {
    color: rgba(255, 255, 255, 1);
  }

  .objectives-image {
    aspect-ratio: 1;
    object-fit: contain;
    object-position: center;
    width: 67px;
    margin-top: 5px;
  }

  @media (max-width: 991px) {
    .objectives-container {
      max-width: 100%;
      padding: 0 20px;
    }
  }
</style>