<script>
  // Confirm button component
</script>

<button class="confirm-button">Подтвердить</button>

<style>

.confirm-button {
  align-self: stretch; /* Stretch vertically if container allows */
  border-radius: 6px;
  background-color: rgba(72, 86, 249, 1); /* Default background color */
  border-color: rgba(255, 255, 255, 0.11);
  border-style: solid;
  border-width: 1px;
  margin-top: 22px;
  min-height: 53px;
  padding: 0 15px;
  font-family: Proxima Nova, -apple-system, Roboto, Helvetica, sans-serif;
  font-size: 14px;
  color: rgba(255, 255, 255, 1); /* Text color */
  font-weight: 600;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 100%; /* Make the button take the full width of the container */
}

/* Hover effect */
.confirm-button:hover {
  background-color: rgba(56, 68, 217, 1); /* Change background color on hover */
  border-color: rgba(255, 255, 255, 0.3); /* Optionally change border color on hover */
  transform: scale(1.05); /* Slight scale-up effect for visual feedback */
}

@media (max-width: 991px) {
  .confirm-button {
    white-space: initial;
  }
}


</style>