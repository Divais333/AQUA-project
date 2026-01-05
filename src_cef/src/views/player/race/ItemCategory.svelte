<script> 
  export let toggleColor = "rgba(255, 255, 255, 0.1)";
  export let images = [];
  export let text = "";
  export let isChecked = false; // Состояние слайдера
</script>

<div class="category-column">
  <div class="category-content">
    <label class="switch">
      <input type="checkbox" bind:checked={isChecked} style="background-color: {toggleColor}" />
      <span class="slider"></span>
    </label>

    {#if images.length === 1}
      <img src={images[0]} alt="" class="category-image" />
    {:else if images.length === 2}
      <div class="image-container">
        <img src={images[0]} alt="" class="image-background" />
        <img src={images[1]} alt="" class="image-overlay" />
      </div>
    {/if}

    <p class="category-text">{text}</p>
  </div>
</div>

<style>
  .category-column {
    display: flex;
    flex-direction: column;
    align-items: stretch;
    line-height: normal;
    width: 33%;
    margin-left: 0px;
  }

  .category-content {
    border-radius: 5px;
    border-color: rgba(255, 255, 255, 0.04);
    border-style: solid;
    border-width: 1px;
    display: flex;
    flex-grow: 1;
    padding: 9px 29px 18px 9px;
    flex-direction: column;
    align-items: center;
  }

  .switch {
    position: relative;
    display: inline-block;
    width: 34px;
    height: 20px;
    margin-left: -45px; /* Сдвигаем слайдер немного влево */
  }

  .switch input {
    opacity: 0;
    width: 0;
    height: 0;
  }

  .slider {
    position: absolute;
    cursor: pointer;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background-color: #555;
    transition: 0.4s;
    border-radius: 34px;
  }

  .slider:before {
    position: absolute;
    content: "";
    height: 14px;
    width: 14px;
    left: 3px;
    bottom: 3px;
    background-color: white;
    transition: 0.4s;
    border-radius: 50%;
  }

  input:checked + .slider {
    background-color: #4caf50;
  }

  input:checked + .slider:before {
    transform: translateX(14px);
  }

  .category-image {
    aspect-ratio: 1.07;
    object-fit: contain;
    object-position: center;
    width: 60px;
    margin-top: 14px;
  }

  .image-container {
    display: flex;
    flex-direction: column;
    position: relative;
    aspect-ratio: 0.921;
    margin-top: 4px;
    width: 70px;
    padding-top: 49px;
  }

  .image-background {
    position: absolute;
    inset: 0;
    height: 100%;
    width: 100%;
    object-fit: cover;
    object-position: center;
  }

  .image-overlay {
    aspect-ratio: 2.59;
    object-fit: contain;
    object-position: center;
    width: 100%;
  }

  .category-text {
    color: rgba(255, 255, 255, 1);
    font-size: 14px;
    font-family: SF Pro Display, -apple-system, Roboto, Helvetica, sans-serif;
    font-weight: 400;
    margin-top: 16px;
    margin-bottom: 0;
  }

  @media (max-width: 991px) {
    .category-column {
      width: 100%;
    }

    .category-content {
      margin-top: 10px;
      padding-right: 20px;
    }
  }
</style>
