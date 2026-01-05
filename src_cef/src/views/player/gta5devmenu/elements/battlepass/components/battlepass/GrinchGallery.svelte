<div class="gallery-column">
  <div class="gallery-grid">
    <div class="gallery-row">
      <div class="image-container">
        <img
          loading="lazy"
          src="https://cdn.builder.io/api/v1/image/assets/TEMP/e862ae2939f5ec3072db7e84678d3fa761d630b82509da3a8119ea3689063e97?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
          class="gallery-image"
          alt="Grinch tracking location 1"
        />
        <span class="image-count">150 шт</span>
      </div>
      <div class="image-container">
        <img
          loading="lazy"
          src="https://cdn.builder.io/api/v1/image/assets/TEMP/5eb22ad38f311d4409aaf1dcef6e352c29fe9586252de26ba5161eae39f6d63f?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
          class="gallery-image"
          alt="Grinch tracking location 2"
        />
        <span class="image-count">150 шт</span>
      </div>
    </div>
    <div class="gallery-row">
      <div class="image-container">
        <img
          loading="lazy"
          src="https://cdn.builder.io/api/v1/image/assets/TEMP/9068a2cf6af485ad2aa763563df5aaa8bdaca898bcb4412b1e1b0234506d73b9?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
          class="gallery-image"
          alt="Grinch tracking location 3"
        />
        <span class="image-count">150 шт</span>
      </div>
      <div class="image-container">
        <img
          loading="lazy"
          src="https://cdn.builder.io/api/v1/image/assets/TEMP/9b83a21c41847935478503e62ebd9fda1965f363b5900d488a42d565d9f18b39?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
          class="gallery-image"
          alt="Grinch tracking location 4"
        />
        <img
          loading="lazy"
          src="https://cdn.builder.io/api/v1/image/assets/TEMP/51a7c94d6757e99e13a1b8fe1830c531cb62ca99edd388930f39983c7878470f?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
          class="overlay-image"
          alt="Grinch overlay icon"
        />
        <span class="image-count">150 шт</span>
      </div>
    </div>
  </div>
</div>

<style>
  .gallery-column {
    display: flex;
    flex-direction: column;
    line-height: normal;
    width: 50%;
    margin-left: 20px;
  }

  .gallery-grid {
    display: flex;
    width: 100%;
    flex-direction: column;
    color: rgb(255, 255, 255);
    font: 700 10px 'Roboto Flex', sans-serif;
  }

  .gallery-row {
    display: flex;
    gap: 8px;
    margin-top: 4px;
  }

  .gallery-row:first-child {
    margin-top: 0;
  }

  .image-container {
    display: flex;
    flex-direction: column;
    border-radius: 0;
    position: relative;
    aspect-ratio: 1.265;
    width: 129px;
    align-items: end;
    padding: 77px 26px 5px;
  }

  .gallery-image {
    position: absolute;
    inset: 0;
    height: 100%;
    width: 100%;
    object-fit: cover;
    object-position: center;
  }

  .overlay-image {
    aspect-ratio: 1.14;
    object-fit: contain;
    object-position: center;
    width: 57px;
    align-self: center;
    position: relative;
  }

  .image-count {
    position: relative;
    border-radius: 5px;
    background-color: rgb(43, 43, 43);
    padding: 4px;
  }

  @media (max-width: 991px) {
    .gallery-column {
      width: 100%;
      margin-left: 0;
    }

    .gallery-grid {
      margin-top: 40px;
    }

    .image-container {
      padding-left: 20px;
    }
  }
</style>