<script>
    import { onMount, onDestroy } from 'svelte';
  
    export let styles = {};
    export let enableScrollBar = false;
    export let scrollbarRatio = 0.95;
  
    let container;
    let scrollArea;
    let scrollY = 0;
    let caretHeight = 0;
    let caretPosition = 0;
    let heightObserver;
    let disableScrollBar = false;
  
    function calculateCaretParams() {
      const containerHeight = container.offsetHeight;
      const scrollAreaHeight = scrollArea.offsetHeight;
      const maxScrollY = scrollAreaHeight - containerHeight;
  
      if (maxScrollY <= 0) {
        disableScrollBar = true;
        scrollY = 0;
        caretPosition = 0;
        return;
      } else {
        disableScrollBar = false;
      }
  
      const availableHeight = containerHeight * scrollbarRatio;
      caretHeight = Math.max(
        (containerHeight / scrollAreaHeight) * availableHeight,
        30
      );
    }
  
    function updateCaretPosition() {
      const containerHeight = container.offsetHeight;
      const maxCaretPos = containerHeight * scrollbarRatio - caretHeight;
      const maxScrollY = scrollArea.offsetHeight - containerHeight;
      caretPosition = (scrollY / maxScrollY) * maxCaretPos;
    }
  
    function mouseWheelHandler(e) {
      const containerHeight = container.offsetHeight;
      const scrollAreaHeight = scrollArea.offsetHeight;
      const maxScrollY = scrollAreaHeight - containerHeight;
  
      if (maxScrollY <= 0) return;
      e.stopPropagation();
  
      scrollY += e.deltaY;
      if (scrollY > maxScrollY) scrollY = maxScrollY;
      else if (scrollY < 0) scrollY = 0;
  
      updateCaretPosition();
    }
  
    function onCaretDrag(e) {
      const containerHeight = container.offsetHeight;
      const maxCaretPos = containerHeight * scrollbarRatio - caretHeight;
  
      let startY = e.clientY;
      
      function onMouseMove(moveEvent) {
        const deltaY = moveEvent.clientY - startY;
        startY = moveEvent.clientY;
  
        caretPosition += deltaY;
        if (caretPosition < 0) caretPosition = 0;
        else if (caretPosition > maxCaretPos) caretPosition = maxCaretPos;
  
        const maxScrollY = scrollArea.offsetHeight - container.offsetHeight;
        scrollY = (caretPosition / maxCaretPos) * maxScrollY;
      }
  
      function onMouseUp() {
        window.removeEventListener('mousemove', onMouseMove);
        window.removeEventListener('mouseup', onMouseUp);
      }
  
      window.addEventListener('mousemove', onMouseMove);
      window.addEventListener('mouseup', onMouseUp);
    }
  
    $: styleString = Object.entries(styles)
      .map(([key, value]) => `${key}: ${value}`)
      .join(';');
  
    onMount(() => {
      setTimeout(calculateCaretParams, 100);
      heightObserver = new ResizeObserver(calculateCaretParams);
      heightObserver.observe(scrollArea);
      container.addEventListener('wheel', mouseWheelHandler);
    });
  
    onDestroy(() => {
      if (heightObserver) heightObserver.unobserve(scrollArea);
      if (container) container.removeEventListener('wheel', mouseWheelHandler);
    });
  
    $: if (!enableScrollBar) {
      scrollY = 0;
      caretPosition = 0;
    }
  </script>
  
  <div class="vue-smooth-scroll-container" bind:this={container} style={styleString}>
    {#if enableScrollBar && !disableScrollBar}
      <div class="scrollbar" style="height: {100 * scrollbarRatio}%">
        <div
          class="caret"
          style="height: {caretHeight}px; transform: translateY({caretPosition}px)"
          on:mousedown={onCaretDrag}
        />
      </div>
    {/if}
    <div
      class="vue-smooth-scroll-area"
      bind:this={scrollArea}
      style="transform: translateY(-{scrollY}px)"
    >
      <slot />
    </div>
  </div>
  
  <style lang="scss">
  .vue-smooth-scroll-container {
    overflow: hidden;
    position: relative;
    
    .scrollbar {
      height: 90%;
      width: 0.2vh;
      position: absolute;
      top: 50%;
      transform: translateY(-50%);
      right: 0.85vh;
      background-color: rgba(16, 16, 16, 0.05);
      border-radius: 0.2vh;
    }
    
    .caret {
      height: 5vh;
      width: 100%;
      position: absolute;
      top: 0;
      left: 0;
      background-color: rgba(16, 16, 16, 0.1);
      border-radius: 0.2vh;
      transition: background-color 0.2s;
      
      &:hover {
        background-color: rgba(16, 16, 16, 0.15);
      }
      
      &:active {
        background-color: rgba(16, 16, 16, 0.2);
      }
    }
  }
  
  .vue-smooth-scroll-area {
    height: max-content;
    transition: transform ease-out 0.15s;
  }
  </style>