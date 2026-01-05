<script>
	import './style.sass'
  import { Loc } from '@api/localization_cef'
  import diamondIcon from "./assets/svg/diamond.svg"
  import freeIcon from "./assets/svg/free.svg"
  import blueCurrencyIcon from '../../assets/svg/blueCurrency.svg'
  import orangeCurrencyIcon from '../../assets/svg/orangeCurrency.svg'

  import { executeClient } from '@api/rage'

  export let closeModalPass;

  let images = {
		diamond: diamondIcon,
    free: freeIcon,
    blueCurrency: blueCurrencyIcon,
    orangeCurrency: orangeCurrencyIcon
	}

  let value, currency

  let priceInfo = {
    value: 1500,
    currency: false
  }

  
  const getImageSrc = (imageName) => images[imageName] || ''

  window.updatePriceInfo = function (_value, _currency) {
		value = _value;
		currency = _currency
	}

  const handleClick  = () => {
    closeModalPass();
  };

  const pickPass = () => {
    executeClient("cef:client:pickPass")
  };

  const buyPass = () => {
    executeClient("client.buy.reward.pass")
  };
</script>

<div class="ModalPass">
  <div class="ModalPassOverlay" on:click={handleClick}></div>
  <div class="ModalPassWrapper">
    <div class="headerPass">
      <div class="titleHeaderPass">
        <div class="defaultTitle">
          <span>{$Loc('DAILYREWARD-19')}</span>
        </div>
        <div class="customTitle">
          <span>{$Loc('DAILYREWARD-20')}</span>
          <div class="backgroundLight">
            <span>{$Loc('DAILYREWARD-20')}</span>
          </div>
        </div>
      </div>
      <div class="descriptionHeaderPass">
        <span>{$Loc('DAILYREWARD-21')}</span>
      </div>
    </div>
    <div class="bodyPass">
      <div class="blocksPass">
        <div class="blockPass">
          <div class="topBlockPass">
            <div class="headerBlockPass">
              <div class="iconHeader">
                <img src={getImageSrc('free')} alt="" />
              </div>
              <div class="titleHeader"><span>{$Loc('DAILYREWARD-22')}</span></div>
            </div>
            <div class="descriptionBlockPass">
              <div class="descriptionCell">
                <span>{$Loc('DAILYREWARD-23')}</span>
              </div>
              <div class="descriptionCell">
                <span>{$Loc('DAILYREWARD-24')}</span>
              </div>
            </div>
          </div>
          <div class="bottomBlockPass">
            <div class="buttonWrapper">
              <div class="buttonBlock" on:click={handleClick}>
                <span id="light">{$Loc('DAILYREWARD-25')}</span>
                <span id="bold">{$Loc('DAILYREWARD-26')}</span>
              </div>
            </div>
          </div>
        </div>
        <div class="blockPass">
          <div class="topBlockPass">
            <div class="headerBlockPass">
              <div class="iconHeader">
                <img src={getImageSrc('diamond')} alt="" />
              </div>
              <div class="titleHeader"><span>{$Loc('DAILYREWARD-27')}</span></div>
            </div>
            <div class="descriptionBlockPass">
              <div class="descriptionCell">
                <span>{$Loc('DAILYREWARD-28')}</span>
              </div>
            </div>
          </div>
          <div class="bottomBlockPass">
            <div class="buttonWrapper">
              <div class="buttonBlock" on:click={buyPass}>
                <span id="light">{$Loc('DAILYREWARD-29')}</span>
                <span id="bold">{priceInfo.value}</span>
                {#if priceInfo.currency == true}
                  <img src={getImageSrc('blueCurrency')} alt="">
                  <svg width="21" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <g clip-path="url(#clip0_498_3111)">
                        <rect x="0.203125" width="20.9091" height="20" rx="2" fill="#6ACA00"></rect>
                        <path d="M6.72412 4.43115H10.6865C11.7119 4.43115 12.5469 4.75342 13.1914 5.39795C13.8408 6.04248 14.1655 6.87744 14.1655 7.90283C14.1655 8.93311 13.8359 9.77295 13.1768 10.4224C12.5225 11.0669 11.6753 11.3892 10.6353 11.3892H8.36475V15H6.72412V4.43115ZM8.36475 5.81543V10.0122H10.2471C10.96 10.0122 11.5117 9.8291 11.9023 9.46289C12.293 9.09668 12.4883 8.5791 12.4883 7.91016C12.4883 7.24609 12.293 6.73096 11.9023 6.36475C11.5166 5.99854 10.9673 5.81543 10.2544 5.81543H8.36475Z" fill="white"></path>
                    </g>
                    <defs>
                        <clipPath id="clip0_498_3111">
                            <rect width="20.9091" height="20" fill="white"></rect>
                        </clipPath>
                    </defs>
                </svg>   
                {:else if priceInfo.currency == false}
                <svg width="21" height="20" viewBox="0 0 21 20" fill="none" xmlns="http://www.w3.org/2000/svg">
                  <g clip-path="url(#clip0_498_3111)">
                      <rect x="0.203125" width="20.9091" height="20" rx="2" fill="#6ACA00"></rect>
                      <path d="M6.72412 4.43115H10.6865C11.7119 4.43115 12.5469 4.75342 13.1914 5.39795C13.8408 6.04248 14.1655 6.87744 14.1655 7.90283C14.1655 8.93311 13.8359 9.77295 13.1768 10.4224C12.5225 11.0669 11.6753 11.3892 10.6353 11.3892H8.36475V15H6.72412V4.43115ZM8.36475 5.81543V10.0122H10.2471C10.96 10.0122 11.5117 9.8291 11.9023 9.46289C12.293 9.09668 12.4883 8.5791 12.4883 7.91016C12.4883 7.24609 12.293 6.73096 11.9023 6.36475C11.5166 5.99854 10.9673 5.81543 10.2544 5.81543H8.36475Z" fill="white"></path>
                  </g>
                  <defs>
                      <clipPath id="clip0_498_3111">
                          <rect width="20.9091" height="20" fill="white"></rect>
                      </clipPath>
                  </defs>
              </svg>   
                {/if}
                <span id="bold">Coins</span>
              </div>
              <div class="buttonBlock" on:click={pickPass}>
                <span id="light">{$Loc('DAILYREWARD-30')}</span>
                <span id="bold">{$Loc('DAILYREWARD-31')}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</div>