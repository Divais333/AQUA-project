<script>
  export let imageSrc = "";
  export let text = "";
  export let hasRightIcon = true;
  export let isChecked = false; // Состояние переключателя (true/false)
</script>

<div class="option-toggle">
  <img src={imageSrc} alt="" class="toggle-icon" />
  <span class="toggle-text">{text}</span>
  {#if hasRightIcon}
    <label class="switch">
      <input type="checkbox" bind:checked={isChecked} />
      <span class="slider"></span>
    </label>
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

  .switch {
    position: relative;
    display: inline-block;
    width: 34px;
    height: 20px;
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

  @media (max-width: 991px) {
    .option-toggle {
      margin-right: 10px;
    }
  }
</style>
