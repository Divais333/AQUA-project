<script>
  // Header component for the item submission UI
</script>

<header class="header">
  <div class="header-content">
    <h1 class="title">Гонки</h1>
    <p class="subtitle">
      Выберите карту для гонки
    </p>
  </div>
 
</header>

<style>
  .header {
    display: flex;
    min-height: 57px;
    width: 664px;
    max-width: 100%;
    align-items: start;
    gap: 40px 100px;
    justify-content: space-between;
    flex-wrap: wrap;
  }

  .header-content {
    width: 235px;
  }

  .title {
    color: rgba(255, 255, 255, 1);
    font-size: 20px;
    font-family: Proxima Nova, -apple-system, Roboto, Helvetica, sans-serif;
    font-weight: 700;
    margin: 0;
  }

  .subtitle {
    color: #ffffff;
    font-size: 14px;
    font-family: ABeeZee, -apple-system, Roboto, Helvetica, sans-serif;
    font-weight: 400;
    margin-top: 17px;
    margin-bottom: 0;
  }

  .close-icon {
    aspect-ratio: 1;
    object-fit: contain;
    object-position: center;
    width: 24px;
    flex-shrink: 0;
  }
</style>