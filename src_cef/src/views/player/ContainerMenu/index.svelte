<script lang="ts">
	import { executeClient } from '../../../api/rage'


    import './index.sass'
    import RangeSlider from 'svelte-range-slider-pips';


    let waitSeconds = 0; // Начальное количество секунд (пример - 2 минуты)
    let formattedTime = "0 мин. 0 сек."; // Формат времени, который выводится
    let timeExtensions = []; // Массив для хранения сообщений о продлении времени

    // Функция для форматирования числа с ведущим нулем
    function formatZero(num: number): string {
      return num < 10 ? `0${num}` : `${num}`;
    }
  
    // Функция для обновления таймера
    function updateTimer() {
      if (waitSeconds <= 0) {
        waitSeconds = 0;
        return;
      }
  
      const minutes = Math.floor(waitSeconds / 60);
      const seconds = Math.floor(waitSeconds % 60);
  
      formattedTime = `${formatZero(minutes)} мин. ${formatZero(seconds)} сек.`;
    }
  

    function updateFormattedTime() {
  waitSeconds = Math.round(waitSeconds); // Округляем значение до целого числа

  const minutes = Math.floor(waitSeconds / 60);
  const seconds = waitSeconds % 60;

  formattedTime = `${formatZero(minutes)} мин. ${formatZero(seconds)} сек.`;
  console.log("Обновленное время:", formattedTime); // Для проверки в консоли
}

    // Запускаем таймер, который обновляет время каждую секунду
    const timerInterval = setInterval(() => {
      if (waitSeconds > 0) {
        waitSeconds--;
        updateTimer(); // Обновляем формат времени
      } else {
        clearInterval(timerInterval); // Останавливаем таймер, если время истекло
      }
    }, 1000);
  
    // Обновляем таймер при первом запуске
    updateTimer();
    let model_window_isactive = false;

    let model_window_winer = false;

    const setModal = (state) => {
        model_window_isactive = state
    }

    let input = 0

    let id, type, name, price, step;

// Определяем глобальную функцию, которая будет вызываться клиентом
    window.containersMenu = function (_id, _type, _name, _price, _step, _waitSeconds, _prizes, _bets, _winPrize) {
    // Присваиваем переданные значения реактивным переменным
    id = _id;
    type = _type;
    name = _name;
    price = _price;
    step = _step;
    waitSeconds = _waitSeconds;
    prizes = _prizes;
    bets = _bets;
    winPrize = _winPrize;
    console.log(bets);
    // Открывать окно победителя, если есть выигрыш
    if (winPrize && Object.keys(winPrize).length > 0) {
      model_window_winer = true;
    }
    };

    window.containersBetsUpdate = function (_type, _data) {
  switch (_type) {
    case 'waitSeconds':
    const previousWaitSeconds = waitSeconds;
    waitSeconds = Math.round(_data); // Округляем количество секунд ожидания
    updateFormattedTime(); // Обновляем отформатированное время

    // Добавляем информацию о продлении времени
    if (_data > previousWaitSeconds) {
        const extendedTime = _data - previousWaitSeconds;
        const extendedMinutes = Math.floor(extendedTime / 60);
        const extendedSeconds = extendedTime % 60;

        let newMessage;
        if (extendedMinutes > 0) {
        newMessage = `Аукцион продлён на 2 мин.`;
        } else if (extendedSeconds > 0) {
        newMessage = `Аукцион продлён на ${extendedSeconds} сек.`;
        }

        // Создаем новый массив timeExtensions, чтобы триггерить реактивность
        if (newMessage) {
        timeExtensions = [...timeExtensions, newMessage];
        }
    }

    console.log("Сообщения о продлении:", timeExtensions);
    break;

    case 'bets':
      bets = [..._data]; // Обновляем массив ставок
      console.log("Обновленные ставки:", bets); // Проверить, обновился ли массив ставок
      break;

    default:
      console.warn("Неизвестный тип данных:", _type);
  }
};
    let prizes = [
    // {"Price": 0, "Model": "asbo", "Name": "asbo"},
    // {"Price": 0, "Model": "verus", "Name": "verus"},
    // {"Price": 0, "Model": "issi2", "Name": "issi2"}
  ];

  let bets = [
    // {
    //   Login: "pashdom1",
    //   Uuid: 10,
    //   Name: "Dima_Pokovskiy",
    //   Price: 50000
    // }
  ];

  let winPrize = {
    Model: "asbo",
    Price: 0,
    IsDonate: false,
    Chance: 30,
    Name: "asbo"
  };

  function getImageUrl(model) {
    return `https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/${model}.png`;
  }


  function betContainer(pricebet){
    model_window_isactive = false;
    executeClient("client.containers.menu.place_bet", pricebet);
    // executeClient("client.containers.menu.try_close");
  }

  function ContainerAction(type){
    executeClient("client.containers.menu.prize_action", type);
    executeClient("client.containers.menu.try_close");
  }

  function CloseMenu(){
    executeClient("client.containers.menu.try_close");
  }

  const HandleKeyDown = (event) => {
		const { keyCode } = event
		if (keyCode !== 27) return
        executeClient("client.containers.menu.try_close");
	}
</script>

<svelte:window on:keyup={HandleKeyDown} />
<div class="containers">
    <div class="containers-main">
        <div class="container-info">
            <div class="container-image">
                <img data-v-570dd2ba="" src="https://cdn.majestic-files.com/public/master/static/img/containers/containers/1.png" alt="" class="container-image__picture">
            </div>
            <div class="container-metadata">
                <div class="title-data">
                    <span class="title-data__title">контейнер: {name}</span>
                    <div class="title-data-info">
                        <img data-v-570dd2ba="" src="https://cdn.majestic-files.com/public/master/static/img/containers/timer.svg" alt="" class="title-data-info__image">
                        <span class="title-data-info__title">{formattedTime}</span>
                    </div>
                </div>
                <div class="bet-fields">
                    <div class="row-block">
                        <span class="bet-fields__title">Шаг ставки:</span>
                        <span class="bet-fields__value">${step}</span>
                    </div>
                    <div class="row-block">
                        <span class="bet-fields__title">Начальная цена:</span>
                        <span class="bet-fields__value">${price}</span>
                    </div>
                </div>
            </div>
            <div class="container-content">
                <span class="container-content__title">Возможное содержимое</span>
                <div class="prizes-list">
                {#each prizes as prize}
                    <div class="prize-container gold">
                    <div class="color-indicator"></div>
                    <div class="gradient"></div>
                    <img class="prize-container__picture" src={getImageUrl(prize.Model)} alt={prize.Name}>
                    <span class="prize-container__title">{prize.Name}</span>
                    </div>
                {/each}
                </div>
            </div>
        </div>
        <div class="trades">
            <div class="trades-header">
                <div class="header-title">
                    <div class="row-block">
                        <span data-v-570dd2ba="" class="header-title__title">Ход торгов</span>
                    </div>
                    <div class="close-block">
                        <span on:click={CloseMenu} data-v-570dd2ba="" class="close-block__title">Закрыть</span>
                        <div on:click={CloseMenu} data-v-570dd2ba="" class="close-block__key">ESC</div>
                    </div>
                </div>
                <div class="bet-data">
                    <span class="bet-data__title">Текущая ставка</span>
                    <span class="bet-data__value">${bets[bets.length - 1]?.Price ?? 0}&nbsp;&nbsp;</span>
                </div>
            </div>
            <div class="trades-body"> 
                {#each bets as bet}
                  <div class="chat-element people">
                    <div class="chat-cell">
                      <div class="cell-header">
                        <div class="row-block">
                          <div class="cell-header__title-name">{bet.Name ?? "Unknown"}</div>
                          <div class="cell-header__title-id">#{bet.Uuid ?? "0"}</div>
                        </div>
                        <div class="cell-header__title-date">09:15:23</div>
                      </div>
                      <div class="cell-body">
                        Повысил (-а) ставку на <div class="highlighted">${bet.Price ?? 0}</div>
                      </div>
                    </div>
                  </div>
                {/each}
                <!-- <div class="chat-element you">
                    <div class="chat-cell">
                        <div class="cell-header">
                            <div class="row-block">
                                <div class="cell-header__title-name">Вы</div>
                            </div>
                            <div class="cell-header__title-date">09:15:23</div>
                        </div>
                        <div class="cell-body">
                            Повысили ставку на <div class="highlighted">$200 000</div>
                        </div>
                    </div>
                </div> -->
                <div class="chat-elements">
                    {#each timeExtensions as extension}
                      <div class="chat-element timeadd">
                        <div class="line"></div>
                        <div class="time-container">
                          <img src="https://cdn.majestic-files.com/public/master/static/img/containers/clock-gray.svg" alt="" class="time-container__icon">
                          <div class="time-container__title">
                            {extension}
                          </div>
                        </div>
                        <div class="line"></div>
                      </div>
                    {/each}
                  </div>                  
            </div>
            <div class="trades-footer">
                <div on:click={() => setModal(true)} class="footer-button-place-bet">
                    <img data-v-570dd2ba="" class="footer-button__picture" src="https://cdn.majestic-files.com/public/master/static/img/containers/bet.svg" alt="">
                    <span  class="footer-button__title">Сделать ставку</span>
                </div>
                <div on:click={CloseMenu} class="footer-button-leave">
                    <img on:click={CloseMenu} data-v-570dd2ba="" class="footer-button__picture" src="https://cdn.majestic-files.com/public/master/static/img/containers/exit.svg" alt="">
                    <span on:click={CloseMenu} data-v-570dd2ba="" class="footer-button__title">Выйти</span>
                </div>
            </div>
        </div>
    </div>
    {#if model_window_isactive}
    <div class="modal-window">
        <div class="modal-container">
            <div class="modal-header">
                <span class="modal-header__title">Сделать ставку</span>
                <div on:click={() => setModal(false)} class="close-modal-block">
                    <svg data-v-570dd2ba="" xmlns="http://www.w3.org/2000/svg" width="1.5853703703703703vh" height="1.5852777777777776vh" viewBox="0 0 17.122 17.121">
                        <g transform="translate(1.061 1.061)" stroke="#fff">
                          <path d="M0,0,15,15" fill="none" stroke-linecap="square" stroke-miterlimit="10" stroke-width="2"></path>
                          <path d="M6.929,0l-15,15" transform="translate(8.071)" stroke-linecap="square" stroke-miterlimit="10" stroke-width="2"></path>
                        </g>
                    </svg>
                </div>
            </div>
            <div class="modal-body">
                <div class="data-blocks">
                    <div class="container-data">
                        <span data-v-570dd2ba="" class="container-data__title">Текущая ставка</span>
                        <span data-v-570dd2ba class="container-data__value">${bets[bets.length - 1]?.Price ?? 0}</span>
                    </div>
                    <!-- <div class="container-data">
                        <span data-v-570dd2ba="" class="container-data__title">Текущая ставка</span>
                        <span data-v-570dd2ba class="container-data__value">${bets[0]?.Price ?? 0}</span>
                    </div> -->
                </div>
                <div class="bet-size">
                    <span data-v-570dd2ba="" class="bet-size__title">Размер ставки</span>
                    <div class="bet-input-container">
                        <div class="bet-block">
                            <div class="bet-block__sign">$</div>
                            <div class="bet-block__value">{input}</div>
                        </div>
                        <div class="bet-step">Шаг ставки: $50 000</div>
                        <RangeSlider range="min" max={5000000} bind:value={input} step={50000}/>
                    </div>
                    <div class="pay-sum">
                        <span data-v-570dd2ba="" class="pay-sum__title">Сумма к оплате</span>
                        <span data-v-570dd2ba="" class="pay-sum__value">${input}</span>
                    </div>
                    <div class="payment-buttons">
                        <div class="payment-button" on:click={() => betContainer(input)}>
                            <img data-v-570dd2ba="" class="payment-button__image" src="https://cdn.majestic-files.com/public/master/static/img/containers/cash.svg" alt="">
                            <span data-v-570dd2ba="" class="payment-button__title">Оплатить наличными</span>
                        </div>
                        <div class="payment-button" on:click={() => betContainer(input)}>
                            <img data-v-570dd2ba="" class="payment-button__image" src="https://cdn.majestic-files.com/public/master/static/img/containers/card.svg" alt="">
                            <span data-v-570dd2ba="" class="payment-button__title">Оплатить картой</span>
                        </div>
                    </div>
                    <div class="warning">
                        <div class="warning-header">
                            <img class="warning-header__picture" src="https://cdn.majestic-files.com/public/master/static/img/containers/warning.svg" alt="">
                            <span class="warning-header__title">ВНИМАНИЕ</span>
                        </div>
                        <span data-v-570dd2ba="" class="warning__text">В случае отсуствия гаражных мест, содержимое контейнера продаеться в гос. Так же при выграше у вас есть 1 минута для принятие решения. В противном случае выграш будет автоматически продан.</span>
                    </div>
                </div>
            </div>
        </div>
    </div>
    {/if}
    {#if model_window_winer}
    <div class="modal-window_winer">
        <div class="modal-container">
            <div class="modal-header">
                <span class="modal-header__title">ВЫГРАШ</span>
                <div on:click={() => setModal(false)} class="close-modal-block">
                    <svg data-v-570dd2ba="" xmlns="http://www.w3.org/2000/svg" width="1.5853703703703703vh" height="1.5852777777777776vh" viewBox="0 0 17.122 17.121">
                        <g transform="translate(1.061 1.061)" stroke="#fff">
                            <path d="M0,0,15,15" fill="none" stroke-linecap="square" stroke-miterlimit="10" stroke-width="2"></path>
                            <path d="M6.929,0l-15,15" transform="translate(8.071)" stroke-linecap="square" stroke-miterlimit="10" stroke-width="2"></path>
                        </g>
                    </svg>
                </div>
            </div>
            <div class="prizes-list-wrapper">
                <div class="prizes-item gold">
                  <div class="color-indicator"></div>
                  <div class="prizes-item__img-container">
                    <img class="prizes-item__img" src={getImageUrl(winPrize.Model)} alt={winPrize.Name} />
                    <span class="prizes-item__title">{winPrize.Name}</span>
                  </div>
                </div>
              </div>
            <div class="modal-body">
                <div class="data-blocks">
                </div>
                <div class="bet-size">  
                    <div class="pay-sum">
                        <span data-v-570dd2ba="" class="pay-sum__title">Сумма за продажу выграша</span>
                        <span data-v-570dd2ba="" class="pay-sum__value">${input}</span>
                    </div>
                    <div class="payment-buttons">
                        <div class="payment-button" on:click={() => ContainerAction("take")}>
                            <img data-v-570dd2ba="" class="payment-button__image" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/carsvgcontainer.svg" alt="">
                            <span data-v-570dd2ba="" class="payment-button__title">Забрать</span>
                        </div>
                        <div class="payment-button" on:click={() => ContainerAction("sell")}>
                            <img data-v-570dd2ba="" class="payment-button__image" src="https://cdn.majestic-files.com/public/master/static/img/containers/card.svg" alt="">
                            <span data-v-570dd2ba="" class="payment-button__title">Продать</span>
                        </div>
                    </div>
                    <div class="warning">
                        <div class="warning-header">
                            <img class="warning-header__picture" src="https://cdn.majestic-files.com/public/master/static/img/containers/warning.svg" alt="">
                            <span class="warning-header__title">ВНИМАНИЕ</span>
                        </div>
                        <span data-v-570dd2ba="" class="warning__text">В случае отсуствия гаражных мест, содержимое контейнера продаеться в гос. Так же при выграше у вас есть 1 минута для принятие решения. В противном случае выграш будет автоматически продан.</span>
                    </div>
                </div>
            </div>
        </div>
    </div>
    {/if}
</div>
