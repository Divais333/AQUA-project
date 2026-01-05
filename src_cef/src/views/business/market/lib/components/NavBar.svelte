<script>
  import { onMount } from 'svelte';

  export let selectedItem;
  export let setSelectedItem;
  export let itemsData;

  let deltaY = 0;
  let containerTransform = 0;

  let caret;
  let container;
  let wrapper;
  let menuItemRefs = [];

  function setMenuItem(i) {
    setSelectedItem(i);
    
    if (!caret || !menuItemRefs[i]) return;
    
    caret.style.opacity = '';

    const itemParams = menuItemRefs[i].getBoundingClientRect();
    const containerParams = container.getBoundingClientRect();
    const wrapperParams = wrapper.getBoundingClientRect();

    const leftItemDistance = itemParams.left - containerParams.left;

    caret.style.transform = `translateX(${leftItemDistance}px)`;
    caret.style.width = itemParams.width + 'px';

    if (leftItemDistance + itemParams.width > wrapperParams.width + containerTransform) {
      const newTransform = leftItemDistance + itemParams.width - wrapperParams.width;
      container.style.transform = `translateX(-${newTransform}px)`;
      containerTransform = newTransform;
    } else if (leftItemDistance < containerTransform) {
      const newTransform = containerTransform - (containerTransform - leftItemDistance);
      container.style.transform = `translateX(-${newTransform}px)`;
      containerTransform = newTransform;
    }
  }

  function nextItem() {
    if (selectedItem >= itemsData.length - 1) return;
    setMenuItem(selectedItem + 1);
  }

  function prevItem() {
    if (selectedItem === 0) return;
    setMenuItem(selectedItem - 1);
  }

  function wheelHandler(e) {
    e.preventDefault();
    const delta = e.deltaY;

    if (deltaY * delta < 0) deltaY = 0;

    deltaY += delta;

    if (deltaY > 150) {
      deltaY = 0;
      nextItem();
    } else if (deltaY < -150) {
      deltaY = 0;
      prevItem();
    }
  }

  onMount(() => {
    setTimeout(() => {
      setMenuItem(selectedItem);
    }, 20);
  });
</script>

<div class="nav-bar" bind:this={wrapper} on:wheel={wheelHandler}>
  <div class="items-container" bind:this={container}>
      <div class="carret" bind:this={caret}>
          <span></span>
          <span></span>
      </div>
      <div
          class="item"
          bind:this={menuItemRefs[0]}
          on:click={() => setMenuItem(0)}
          class:active={selectedItem === 0}
      >
          <div class="svg-cont">
              <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24">
                  <path d="M3 13h8V3H3v10zm0 8h8v-6H3v6zm10 0h8V11h-8v10zm0-18v6h8V3h-8z"/>
              </svg>
          </div>
          <span>Все</span>
      </div>
      {#each itemsData as item, index}
          <div
              class="item"
              bind:this={menuItemRefs[index + 1]}
              on:click={() => setMenuItem(index + 1)}
              class:active={selectedItem === index + 1}
          >
              <div class="svg-cont">{@html item.svg}</div>
              <span>{item.name}</span>
          </div>
      {/each}
  </div>
</div>

<style lang="scss">
.nav-bar {
  width: calc(100% - 16vh);
  overflow: hidden;
  position: relative;
  
  .items-container {
      display: flex;
      transition: transform 0.3s;
  }
  
  .item {
      width: max-content;
      height: 9vh;
      padding: 0 1.6vh;
      display: flex;
      justify-content: center;
      align-items: center;
      color: #7b8292;
      font-weight: 600;
      font-size: 1.4vh;
      position: relative;
      z-index: 2;
      white-space: nowrap;
      transition: color 0.3s;
      cursor: pointer;
      
      :global(svg) {
          width: 1.8vh;
          height: 1.8vh;
          margin-right: 0.6vh;
          fill: #b1b8c8;
          transition: fill 0.15s;
      }
      
      &:hover {
          color: #01ac77;
          :global(svg) {
              fill: #01ac77;
          }
      }
      
      &.active {
          pointer-events: none;
          color: #01ac77;
          :global(svg) {
              fill: #01ac77;
          }
      }
  }
  
  .carret {
      pointer-events: none;
      position: absolute;
      height: 100%;
      left: 0;
      border-radius: 0;
      transition: all 0.2s;
      background: linear-gradient(0deg, #01ac761e, #01ac7600);
      border-bottom: 0.4vh solid #01ac76;
      &:before {
          display: none;
      }
  }
}
</style>