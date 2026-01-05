<script>
  export let imageSrc = "";
  export let text = "";
  export let rightIconSrc = "";
  export let hasRightIcon = true;

  // Привязываем переменную к input для двустороннего связывания
  export let inputValue = "";

  // Function to ensure the value is within the limit of 15 characters
  function validateInput(event) {
    let value = event.target.value;

    // Remove anything that is not a letter or number (a-z, A-Z, 0-9)
    value = value.replace(/[^a-zA-Z0-9]/g, '');

    // Ensure that the input value doesn't exceed 15 characters
    if (value.length > 15) {
      value = value.slice(0, 15);
    }

    // Update the input value
    inputValue = value;
  }
</script>

<div class="option-toggle">
  <img src={imageSrc} alt="" class="toggle-icon" />
  <input 
    class="toggle-input" 
    bind:value={inputValue} 
    placeholder={text} 
    on:input={validateInput} 
    maxlength="15" 
    type="text"
  />
  {#if hasRightIcon && rightIconSrc}
    <img src={rightIconSrc} alt="" class="right-icon" />
  {/if}
</div>

<style>
  .option-toggle {
    border-radius: 6px;
    background-color: rgba(18, 18, 18, 1);
    border-color: rgba(36, 36, 36, 1);
    border-style: solid;
    border-width: 1px;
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
    justify-content: start;
    width: 50%;
  }

  .toggle-input {
    background: transparent;
    border: none;
    color: #ffffff;
    font-size: 14px;
    flex: 1;
    outline: none;
  }

  .toggle-icon {
    width: 13px;
    flex-shrink: 0;
  }

  .right-icon {
    width: 22px;
    flex-shrink: 0;
    margin-left: auto;
  }

  @media (max-width: 991px) {
    .option-toggle {
      margin-right: 10px;
    }
  }
</style>
