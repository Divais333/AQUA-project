<script>
  import { executeClient } from "@api/rage";
//  import { translateText } from "lang";
  import { format } from "@api/formatter";
  import './css/main.sass';
//  import "./style.css";
//  import "./fonts/style.css";
  import authInfo from "./authInfo";
  import mb from './images/mecredes.png';
  import bmw from './images/bmw.png';
  import porsche from './images/porsche.png';
  import audi from './images/audi.png';
  import wolskvagen from './images/wolskvagen.png';

  const authColors = [
    "#000",
    "#fff",
    "#e60000",
    "#ff7300",
    "#f0f000",
    "#00e600",
    "#00cdff",
    "#0000e6",
    "#be3ca5",
  ];
  let list = [];
  let select = 0;
  let selectTime = -1;
  let sordId = -1;
  let colorId = 0;

  let isDonateAutoroom = false;

  window.authShop = {
    data: (value, isDonate = false) => {
      let returnList = [];
      let modelInfo;
      JSON.parse(value).forEach((value) => {
        modelInfo = authInfo[value.modelname] || false;

        returnList = [
          ...returnList,
          {
            ...value,
            speed:
              !modelInfo || (modelInfo && !modelInfo.maxSpeed)
                ? value.speed
                : modelInfo.maxSpeed,
            boost:
              !modelInfo || (modelInfo && !modelInfo.acceleration)
                ? value.boost
                : modelInfo.acceleration,
            seat:
              !modelInfo || (modelInfo && !modelInfo.seats)
                ? value.seat
                : modelInfo.seats,
            invslots: value.invslots !== undefined ? value.invslots : 25,
            desc: !modelInfo ? false : modelInfo.desc,
            //modelmark: !modelInfo ? false : modelInfo.modelmark,
            //odel: !modelInfo ? false : modelInfo.model,
          },
        ];
      });
      list = returnList;
      isDonateAutoroom = isDonate;
      return;
    },
  };

  const sort = (value) => {
    if (sordId === value) return;
    let sortList = list;
    let sortSelect = -1;
    if (select !== -1 && list[select]) sortSelect = list[select].index;
    sordId = value;
    sortList.sort((a, b) => b[value] - a[value]);
    if (sortSelect !== -1) {
      sortList.forEach((value, index) => {
        if (sortSelect === value.index) {
          select = index;
        }
      });
    }
    list = sortList;
  };

  const setItem = async (index) => {
    if (!list[index]) return;
    else if (index === select) return;
    select = index;
    await executeClient("auto", "model", list[index].index);
    await executeClient("auto", "model", list[index].index);
};


  const setColor = (index) => {
    if (index === colorId) return;
    colorId = index;
    executeClient("auto", "color", index);
  };

  const startTestDrive = (type) => {
    if (select === -1 || !list[select]) return;
    executeClient("testDrive", type);
  };

  const HandleKeyDown = (event) => {
    const { keyCode } = event;
    if (keyCode !== 27) return;

    executeClient("closeAuto");
  };

  const scrollContent = (direction) => {
    const slots = document.querySelector(".slotsAutoShop");
    const content = document.querySelector(".slotsAutoShop .boxAutoShop");

    if (direction === "left") {
      // Прокрутка влево
      slots.scrollLeft -= 1000; // Регулируйте значение по вашему усмотрению
    } else if (direction === "right") {
      // Прокрутка вправо
      slots.scrollLeft += 1000; // Регулируйте значение по вашему усмотрению
    }
  };
</script>

<svelte:window on:keyup={HandleKeyDown} />

<link rel="preconnect" href="https://fonts.googleapis.com" />
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
<link
  href="https://fonts.googleapis.com/css2?family=Montserrat:ital,wght@0,100..900;1,100..900&family=Ubuntu:ital,wght@0,300;0,400;0,500;0,700;1,300;1,400;1,500;1,700&display=swap"
  rel="stylesheet"
/>

<div class="autoroom">
  <div class="autoHeader">
    <div class="autoTitle">АВТО<span>САЛОН</span></div>
    <div class="autoSubtitle">Машины на любой вкус и цвет.</div>
  </div>
  <div class="marksAutoShop">
    <div class="lineAutoMarket"></div>
    <button>
      <div class="markAutoShop" style="background-image: url({mb});" on:click={() => sort("price")}></div>
    </button>
    <button>
      <div class="markAutoShop" style="background-image: url({bmw});" on:click={() => sort("speed")}></div>
    </button>
    <button>
      <div class="markAutoShop" style="background-image: url({porsche});" on:click={() => sort("seat")}></div>
    </button>
    <button>
      <div class="markAutoShop" style="background-image: url({audi});" on:click={() => sort("boost")}></div>
    </button>
    <button>
      <div class="markAutoShop" style="background-image: url({wolskvagen});" on:click={() => sort("boost")}></div>
    </button>
    <div class="secondline"></div>
  </div>
  <div class="carsAutoShop">
    <div class="autoHeader">
      {#if select !== -1 && list[select]}
        <div class="carname">
          <div class="logo mbcarnamelogo"></div>
          <div class="textAutoShop">{list[select].modelName}</div>
        </div>
      {/if}
      <div class="lineAutoMarket"></div>
      <div class="btnsAutoShop">
        <button on:click={() => scrollContent('left')}>
          <div class="leftAutoShop"></div>
        </button>
        <button on:click={() => scrollContent('right')}>
          <div class="rightAutoShop"></div>
        </button>
      </div>
    </div>
    <div class="slotsAutoShop">
      {#each list as value, index}
        <div class="boxAutoShop" on:click={() => setItem(index)}>
          <div class="contentAutoShop">
            <!-- <img src="" alt="No image" /> -->
            <div class="imgAutoShop" style="background-image: url('{document.cloud}inventoryItems/vehicle/{value.modelName}.png')"></div>
            <div class="autoTitle">{@html value.modelName}</div>
            <div class="hintAutoShop">
              {format("money", value.price)}{isDonateAutoroom === true ? "" : "$"}
            </div>
          </div>
        </div>
      {/each}
    </div>
  </div>
    <div class="autodetails">
        {#if select !== -1 && list[select]}
          <div class="autoTitle">{list[select].modelName}</div>
          <div class="autoSubtitle">{list[select].modelName}</div>
        {/if}
        <div class="colorsAutoShop">
            <div class="autoTitle">Выберите цвет</div>
              <div class="boxesAutoShop">
                {#each authColors as value, index}
                  <div key={index} class={`boxAutoShop ${colorId !== index}`} on:click={() => setColor(index)} style={`background: ${value}`}></div>
                {/each}
              </div>
        </div>
        <div class="price">
          {#if select !== -1 && list[select]}
            <div class="autoTitle">Гос. цена</div>
            <div class="autoSubtitle">
              {format("money", list [select].gosPrice)}
            </div>
          {/if}
        </div>
        <div class="btnsAutoShop">
          {#if select !== -1 && list[select]}
            <button class="buyAutoShop" on:click={() => executeClient("buyAuto", 1)}>
              <div class="textAutoShop norm">
                Приобрести
              </div>
              <div class="price1 normprice">
                {format("money", list [select].price)}
              </div>
            </button>
            <button class="buyAutoShop" on:click={() => executeClient("buyAuto", 2)}>
              <div class="textAutoShop norm">
                Для семьи
              </div>
              <div class="price1 famprice">
                {format("money", list [select].price)}
              </div>
            </button>
          {/if}
          <button class="testdrive" on:click={() => startTestDrive(1)}>
            <div class="textAutoShop norm">Тест драйв</div>
            <div class="price1 normprice">1.500$</div>
          </button>
          <button class="testdriveft" on:click={() => startTestDrive(2)}>
            <div class="textAutoShop norm">
              Тест драйв FT
            </div>
            <div class="price1 normprice">2.500$</div>
          </button>
        </div>
    </div> 
</div>
