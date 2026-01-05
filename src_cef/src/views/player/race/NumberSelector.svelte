<script>
  export let imageSrc = "";
  export let text = "";
  export let hasRightIcon = true;
  export let value = 1; // Число от 1 до 4

  function increase() {
    if (value < 4) value++;
  }

  function decrease() {
    if (value > 1) value--;
  }
</script>

<div class="option-toggle">
  <img src={imageSrc} alt="" class="toggle-icon" />
  <span class="toggle-text">{text}</span>
  {#if hasRightIcon}
    <div class="number-toggle">
      <button on:click={decrease} disabled={value === 1}>⭠</button>
      <span>{value}</span>
      <button on:click={increase} disabled={value === 4}>⭢</button>
    </div>
  {/if}
</div>

<style>
  .option-toggle {
    border-radius: 6px;
    background-color: rgba(18, 18, 18, 1);
    border: 1px solid rgba(36, 36, 36, 1);
    display: flex;
    margin-top: 9px;
    margin-right: 20px;
    min-height: 40px;
    padding: 0 15px;
    align-items: center;
    gap: 10px;
    font-family: ABeeZee, -apple-system, Roboto, Helvetica, sans-serif;
    font-size: 14px;
    color: #ffffff;
    font-weight: 400;
    justify-content: space-between;
    width: 50%;
  }

  .toggle-icon {
    width: 13px;
  }

  .toggle-text {
    flex: 1;
  }

  .number-toggle {
    display: flex;
    align-items: center;
    gap: 8px;
    font-size: 16px;
  }

  .number-toggle button {
    background: none;
    border: none;
    color: white;
    font-size: 18px;
    cursor: pointer;
    transition: transform 0.2s ease;
  }

  .number-toggle button:disabled {
    opacity: 0.3;
    cursor: default;
  }

  .number-toggle button:not(:disabled):active {
    transform: scale(1.2);
  }
</style>
