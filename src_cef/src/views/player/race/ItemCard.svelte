<script>
  export let imageSrc = "";
  export let name = "";
  export let simpleLayout = false;
  export let selected = false;

// console.log('ItemCard props - simpleLayout:', simpleLayout, 'selected:', selected);
</script>

{#if simpleLayout}
  <div class="item-card {selected ? 'selected' : ''}">
    <div class="simple-card">
      <img src={imageSrc} alt={name} class="card-background" />
      {name}<br />
    </div>
  </div>
{:else}
  <div class="item-card {selected ? 'selected' : ''}">
    <div class="card-content">
      <div class="top-indicator">
        <div class="indicator-bar"></div>
      </div>
      <img src={imageSrc} alt={name} class="card-background" />
      <h3 class="card-title">{name}<br /></h3>
      <div class="bottom-indicator">
      </div>
    </div>
  </div>
{/if}

<style>
  .item-card {
    border-radius: 11px;
    background-color: rgba(36, 36, 36, 1);
    border-color: rgba(45, 45, 45, 1);
    border-style: solid;
    border-width: 1px;
    align-self: stretch;
    margin-top: auto;
    margin-bottom: auto;
    overflow: hidden;
    flex-grow: 1;
    flex-shrink: 1;
    width: 127px;
    cursor: pointer;
  }

  .item-card.selected {
    border: 30px solid rgba(72, 86, 249, 1);  /* Синяя обводка */
    box-shadow: 0 0 30px rgba(72, 86, 249, 0.6);  /* Синяя тень */
  }

  .card-content {
    display: flex;
    flex-direction: column;
    position: relative; 
    aspect-ratio: 1.233;
    width: 159px;
    padding-left: 13px;
    padding-right: 13px;
    align-items: center;
  }

  .simple-card {
    display: flex;
    flex-direction: column;
    position: relative;
    aspect-ratio: 1.233;
    width: 159px;
    padding: 13px 13px 95px 13px;
    font-family: ABeeZee, -apple-system, Roboto, Helvetica, sans-serif;
    font-size: 11px;
    color: rgba(255, 255, 255, 1);
    font-weight: 400;
  }

  .card-background {
    position: absolute;
    inset: 0;
    height: 100%;
    width: 100%;
    object-fit: cover;
    object-position: center;
    left: 1%;
  }

    .top-indicator {
    position: absolute;
    top: 0;
    left: 50%;
    transform: translateX(-50%);
    width: 100%; /* Ensure it takes the full width of the parent container */
    z-index: 1;
  }

  .indicator-bar {
    border-radius: 10px;
    background-color: rgba(72, 86, 249, 1);
    height: 4px;
    width: 100%; /* Stretch it to match the full width of the parent */
    flex-shrink: 0;
  }


  .card-title {
    position: relative;
    color: rgba(255, 255, 255, 1);
    font-size: 11px;
    font-family: ABeeZee, -apple-system, Roboto, Helvetica, sans-serif;
    font-weight: 400;
    margin-top: 9px;
    margin-bottom: 0;
    z-index: 2; 
  }

  .bottom-indicator {
    position: absolute;
    bottom: 0;  
    left: 50%;
    transform: translateX(-50%);
    width: 80%;
    z-index: 1;  
  }

  @media (max-width: 991px) {
    .card-content {
      padding-right: 20px;
    }

    .simple-card {
      padding-right: 20px;
      white-space: initial;
    }
  }
</style>
