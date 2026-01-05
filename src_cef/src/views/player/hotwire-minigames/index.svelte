<script>
  import { onMount, onDestroy } from 'svelte';
  import { writable, derived } from 'svelte/store';
  import { executeClient } from '@api/rage'
  
  let shapeId = 0;

    window.shapeId1 = (id) => {
        shapeId = id;
        console.log(`${shapeId}`);
    }

  const Side = {
      Left: 'left',
      Right: 'right'
  };
  
  const result = writable({});
  const leftLine = writable([]);
  const rightLine = writable([]);
  const selectedPin = writable(null);
  const drawing = writable(false);
  const drawingPoints = writable({ start: null, end: null, curveX: 0.5, curveY: 0.3, color: '#808080' });
  const curveFactorX = writable(0.5);
  const curveFactorY = writable(0.3);
  const lineWidth = writable(5);
  const canvasSize = writable({ width: 0, height: 0 });
  const prevCanvasSize = writable({ width: 0, height: 0 });
  
  let drawingCanvasRef;
  let resultCanvasRef;
  let gamefieldRef;
  let resizeTimeoutRef = null;
  
  const colors = {
      1: { id: 1, color: ['#7E9570', '#2C6907'] },
      2: { id: 2, color: ['#1FFF1B', '#138511'] },
      3: { id: 3, color: ['#FFF732', '#A6A00A'] },
      4: { id: 4, color: ['#FF440A', '#A03C1D'] },
      5: { id: 5, color: ['#002343', '#6CB9FF'] },
      6: { id: 6, color: ['#18005B', '#7747FF'] },
      7: { id: 7, color: ['#FF3636', '#881616'] },
  };
  
  const shuffleArray = (colors) => {
      return Object.keys(colors).sort(() => Math.random() - 0.5);
  };
  
  const checkResult = () => {
      let currentResult;
      result.subscribe(value => {
          currentResult = value;
      })();
  
      return Object.entries(currentResult).reduce((count, [key, { connectedPinId }]) => {
          if (+key === connectedPinId) {
              return count + 1;
          }
          return count;
      }, 0);
  };
  
  const calculateControlPoints = (start, end, curveX, curveY) => {
      const controlPoints = [];
      const midX = (start.x + end.x) / 2;
      const midY = (start.y + end.y) / 2;
  
      if (end.y > start.y) {
          controlPoints.push({
              x: midX + (end.y - start.y) * curveX,
              y: midY - (end.x - start.x) * curveY,
          });
          controlPoints.push({
              x: midX - (end.y - start.y) * curveX,
              y: midY + (end.x - start.x) * curveY,
          });
      } else {
          controlPoints.push({
              x: midX - (end.y - start.y) * curveX,
              y: midY + (end.x - start.x) * curveY,
          });
          controlPoints.push({
              x: midX + (end.y - start.y) * curveX,
              y: midY - (end.x - start.x) * curveY,
          });
      }
  
      return controlPoints;
  };
  
  const drawLine = (ctx, start, end, color) => {
      if (!ctx || !start || !end) return;
      
      ctx.clearRect(0, 0, ctx.canvas.width, ctx.canvas.height);
      const controlPoints = calculateControlPoints(start, end, $curveFactorX, $curveFactorY);
  
      ctx.beginPath();
      ctx.moveTo(start.x, start.y);
      ctx.lineWidth = $lineWidth;
      ctx.strokeStyle = color;
  
      for (let i = 0; i < controlPoints.length; i += 2) {
          ctx.bezierCurveTo(
              controlPoints[i].x,
              controlPoints[i].y,
              controlPoints[i + 1].x,
              controlPoints[i + 1].y,
              end.x,
              end.y
          );
      }
      ctx.stroke();
      ctx.closePath();
  };
  
  const drawLines = (ctx, lines) => {
      if (!ctx) return;
      
      ctx.clearRect(0, 0, ctx.canvas.width, ctx.canvas.height);
      for (const key in lines) {
          const line = lines[key];
          if (!line?.start || !line?.end) continue;
  
          const controlPoints = calculateControlPoints(line.start, line.end, line.curveX, line.curveY);
  
          ctx.beginPath();
          ctx.moveTo(line.start.x, line.start.y);
          ctx.lineWidth = $lineWidth;
          ctx.strokeStyle = line.color;
  
          for (let i = 0; i < controlPoints.length; i += 2) {
              ctx.bezierCurveTo(
                  controlPoints[i].x,
                  controlPoints[i].y,
                  controlPoints[i + 1].x,
                  controlPoints[i + 1].y,
                  line.end.x,
                  line.end.y
              );
          }
          ctx.stroke();
          ctx.closePath();
      }
  };
  
  const clearDrawingCanvas = () => {
      if (drawingCanvasRef) {
          const ctx = drawingCanvasRef.getContext('2d');
          if (ctx) {
              ctx.clearRect(0, 0, drawingCanvasRef.width, drawingCanvasRef.height);
          }
      }
  };
  
  const handlePinClick = (event, pinId, side) => {
      if (!event?.target) return;
  
      if (side === Side.Left) {
          let currentSelectedPin, currentDrawing, currentResult;
          selectedPin.subscribe(value => currentSelectedPin = value)();
          drawing.subscribe(value => currentDrawing = value)();
          result.subscribe(value => currentResult = value)();
  
          if (currentSelectedPin === pinId || currentDrawing) return;
  
          selectedPin.set(pinId);
          drawing.set(true);
  
          const isPinConnected = Object.keys(currentResult).some((item) => +item === pinId);
  
          if (isPinConnected) {
              const updatedResult = { ...currentResult };
              delete updatedResult[pinId];
              result.set(updatedResult);
  
              if (resultCanvasRef) {
                  const ctx = resultCanvasRef.getContext('2d');
                  if (ctx) {
                      drawLines(ctx, updatedResult);
                  }
              }
          }
  
          const newCurveX = Math.random() * (0.85 - 0.15) + 0.15;
          const newCurveY = Math.random() * (0.55 - 0.05) + 0.05;
          const rect = event.target.getBoundingClientRect();
          const gamefieldRect = gamefieldRef?.getBoundingClientRect();
          
          if (!gamefieldRect) return;
  
          const position = {
              x: rect.left - gamefieldRect.left + rect.width - 1,
              y: rect.top - gamefieldRect.top + (rect.height / 2),
          };
  
          curveFactorX.set(newCurveX);
          curveFactorY.set(newCurveY);
  
          const wireColor = colors[pinId].color[1];
          
          drawingPoints.set({
              start: { x: position.x, y: position.y },
              end: null,
              curveX: newCurveX,
              curveY: newCurveY,
              color: wireColor,
          });
  
          result.set({
              ...currentResult,
              [pinId]: {
                  start: { x: position.x, y: position.y },
                  end: null,
                  curveX: newCurveX,
                  curveY: newCurveY,
                  color: wireColor,
                  connectedPinId: -1,
              },
          });
  
          clearDrawingCanvas();
      } else if (side === Side.Right) {
          let currentSelectedPin, currentDrawing, currentResult, currentDrawingPoints;
          selectedPin.subscribe(value => currentSelectedPin = value)();
          drawing.subscribe(value => currentDrawing = value)();
          result.subscribe(value => currentResult = value)();
          drawingPoints.subscribe(value => currentDrawingPoints = value)();
  
          const isPinConnected = Object.values(currentResult).some((item) => item.connectedPinId === pinId);
  
          if (isPinConnected || side !== Side.Right || currentSelectedPin === null) return;
  
          drawing.set(false);
  
          const rect = event.target.parentElement.getBoundingClientRect();
          const gamefieldRect = gamefieldRef?.getBoundingClientRect();
          
          if (!gamefieldRect) return;
  
          const position = {
              x: rect.left - gamefieldRect.left + 1,
              y: rect.top - gamefieldRect.top + (rect.height / 2),
          };
  
          const newResult = { ...currentResult };
          newResult[currentSelectedPin] = {
              ...currentDrawingPoints,
              end: { x: position.x, y: position.y },
              connectedPinId: pinId,
          };
  
          result.set(newResult);
          selectedPin.set(null);
          drawingPoints.set({ start: null, end: null, curveX: 0.5, curveY: 0.3, color: '#808080' });
  
          clearDrawingCanvas();
  
          if (resultCanvasRef) {
              const ctx = resultCanvasRef.getContext('2d');
              if (ctx) {
                  drawLines(ctx, newResult);
              }
          }
      }
  };
  
  const handleMouseMove = (event) => {
      let currentDrawing, currentSelectedPin, currentResult;
      drawing.subscribe(value => currentDrawing = value)();
      selectedPin.subscribe(value => currentSelectedPin = value)();
      result.subscribe(value => currentResult = value)();
  
      if (!currentDrawing || !drawingCanvasRef || !currentSelectedPin) return;
  
      const ctx = drawingCanvasRef.getContext('2d');
      if (!ctx) return;
  
      const rect = drawingCanvasRef.getBoundingClientRect();
      const mouseX = event.clientX - rect.left;
      const mouseY = event.clientY - rect.top;
  
      const lastLine = currentResult[currentSelectedPin];
      if (lastLine?.start) {
          drawLine(
              ctx,
              lastLine.start,
              { x: mouseX, y: mouseY },
              lastLine.color
          );
      }
  };
  
  const resetWire = (event) => {
      event.preventDefault();
  
      let currentSelectedPin, currentDrawing, currentResult;
      selectedPin.subscribe(value => currentSelectedPin = value)();
      drawing.subscribe(value => currentDrawing = value)();
      result.subscribe(value => currentResult = value)();
  
      if (currentSelectedPin && currentDrawing) {
          const updatedResult = { ...currentResult };
          delete updatedResult[currentSelectedPin];
  
          drawing.set(false);
          selectedPin.set(null);
          result.set(updatedResult);
  
          clearDrawingCanvas();
  
          if (resultCanvasRef) {
              const ctx = resultCanvasRef.getContext('2d');
              if (ctx) {
                  drawLines(ctx, updatedResult);
              }
          }
      }
  };
  
  const refreshGame = () => {
      result.set({});
      selectedPin.set(null);
      drawing.set(false);
      leftLine.set(shuffleArray(colors));
      rightLine.set(shuffleArray(colors));
  
      clearDrawingCanvas();
  
      if (resultCanvasRef) {
          const ctx = resultCanvasRef.getContext('2d');
          if (ctx) {
              ctx.clearRect(0, 0, resultCanvasRef.width, resultCanvasRef.height);
          }
      }
  };
  
  const resizeCanvas = () => {
      if (!drawingCanvasRef || !resultCanvasRef) return;
  
      if (resizeTimeoutRef) {
          clearTimeout(resizeTimeoutRef);
      }
  
      if (window.innerWidth < 1030) {
          lineWidth.set(3);
      } else if (window.innerWidth > 3500) {
          lineWidth.set(10);
      } else {
          lineWidth.set(5);
      }
  
      let currentPrevCanvasSize, currentCanvasSize, currentResult;
      prevCanvasSize.subscribe(value => currentPrevCanvasSize = value)();
      canvasSize.subscribe(value => currentCanvasSize = value)();
      result.subscribe(value => currentResult = value)();
  
      const oldSize = {
          width: drawingCanvasRef.width,
          height: drawingCanvasRef.height,
      };
  
      const newWidth = (387 * window.innerHeight) / 1080;
      const newHeight = (417 * window.innerHeight) / 1080;
  
      drawingCanvasRef.width = newWidth;
      drawingCanvasRef.height = newHeight;
      resultCanvasRef.width = newWidth;
      resultCanvasRef.height = newHeight;
  
      prevCanvasSize.set(oldSize);
      canvasSize.set({ width: newWidth, height: newHeight });
  
      const scaledResult = {};
      for (const key in currentResult) {
          const point = currentResult[key];
          scaledResult[key] = {
              start: point.start ? scaleCoordinates(point.start, oldSize, { width: newWidth, height: newHeight }) : null,
              end: point.end ? scaleCoordinates(point.end, oldSize, { width: newWidth, height: newHeight }) : null,
              curveX: point.curveX,
              curveY: point.curveY,
              color: point.color,
              connectedPinId: point.connectedPinId,
          };
      }
      result.set(scaledResult);
  
      if (resultCanvasRef) {
          const ctx = resultCanvasRef.getContext('2d');
          if (ctx) {
              drawLines(ctx, scaledResult);
          }
      }
  };
  
  const handleKeyUp = (e) => {
      if (e.keyCode === 27) {
        executeClient('client.close.electrician');
        executeClient('client.electrician.cancel', shapeId);
      }
  };
  
  const scaleCoordinates = (coordinates, originalResolution, targetResolution) => {
      const scaleX = targetResolution.width / originalResolution.width;
      const scaleY = targetResolution.height / originalResolution.height;
  
      const scaledX = coordinates.x * scaleX;
      const scaledY = coordinates.y * scaleY;
  
      return { x: Math.round(scaledX), y: Math.round(scaledY) };
  };
  
  const isGameFinished = derived(result, $result => checkResult() === 7);
  
  $: if ($isGameFinished) {
      executeClient('client.electrician.completed', shapeId);
      executeClient('client.close.electrician');
  }
  
  onMount(() => {
      window.addEventListener('resize', resizeCanvas);
      document.addEventListener('keyup', handleKeyUp);
      leftLine.set(shuffleArray(colors));
      rightLine.set(shuffleArray(colors));
      resizeCanvas();
  });
  
  onDestroy(() => {
      window.removeEventListener('resize', resizeCanvas);
      document.removeEventListener('keyup', handleKeyUp);
  });
  </script>
  
  <div class="main">
      <div class="game">
          <div class="gamefield"
              bind:this={gamefieldRef}
              on:mousemove={handleMouseMove}
              on:contextmenu={resetWire}
          >
              <canvas
                  bind:this={resultCanvasRef}
                  class="canvas"
              ></canvas>
              <canvas
                  bind:this={drawingCanvasRef}
                  class="canvas"
              ></canvas>
              <div class="line left">
                  {#each $leftLine as el, idx}
                      <div class="box">
                          <div class="pin"></div>
                          <div
                              class="wire"
                              style="--color1: {colors[+el].color[0]}; --color2: {colors[+el].color[1]}"
                              on:mousedown={(e) => handlePinClick(e, +el, Side.Left)}
                          ></div>
                      </div>
                  {/each}
              </div>
              <div class="line right">
                  {#each $rightLine as el, idx}
                      <div class="box">
                          <div class="pin"></div>
                          <div
                              class="wire"
                              style="--color1: {colors[+el].color[0]}; --color2: {colors[+el].color[1]}"
                              on:mousedown={(e) => handlePinClick(e, +el, Side.Right)}
                          ></div>
                      </div>
                  {/each}
              </div>
          </div>
      </div>
      <div class="help">
          <div class="box">
              <div class="btn">ЛКМ</div>
              <span>Перетащить провод</span>
          </div>
          <div class="box">
              <div class="btn">ПКМ</div>
              <span>Отменить</span>
          </div>
          <div class="box">
              <div class="btn">Esc</div>
              <span>Выйти из игры</span>
          </div>
          {#if $isGameFinished}
              <div class="box hover" on:click={refreshGame}>
                  <span>Начать заново</span>
              </div>
          {/if}
      </div>
  </div>
  
  <style>
.main {
    width: 100vw;
    height: 100vh;
    display: flex;
    align-items: center;
    justify-content: center;
    background-image: url('https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/minigames/HotWire/bg3.png');
    background-repeat: no-repeat;
    background-size: cover;
    background-position: center;
    animation: show 0.6s ease forwards;
    position: relative;
}

@media (min-width: 2048px) {
    .main {
        background-size: 2048px auto;
    }
}
  .main::before {
      content: '';
      position: absolute;
      width: 100%;
      height: 100%;
      background: #000000c2;
      z-index: 0;
  }
  
  .help {
      position: absolute;
      bottom: 6.851851851851851vh;
      display: flex;
      gap: 1.4814814814814814vh;
      z-index: 2;
  }
  
  .help .box {
      padding: 1.2037037037037037vh 3.333333333333333vh;
      display: flex;
      align-items: center;
      background: #fff;
      border-radius: 4.62962962962963vh;
      font-family: 'Inter Semibold';
      font-size: 1.6666666666666665vh;
      color: #000;
      transition: opacity 0.3s;
  }
  
  .help .btn {
      padding: 1.111111111111111vh;
      font-family: 'Inter Bold';
      font-size: 1.4814814814814814vh;
      color: #fff;
      border-radius: 0.9259259259259258vh;
      background: #000;
  }
  
  .help span {
      margin-left: 0.9259259259259258vh;
  }
  
  .help .hover:hover {
      opacity: 0.7;
      cursor: pointer;
  }
  
  .game {
    position: relative;
    width: 106vh;
    height: 58vh;
    background: url('https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/minigames/HotWire/background3.png') no-repeat;
    background-size: cover;
    filter: drop-shadow(0.3vh 0.5vh 1.85vh #2B2B2B);
    z-index: 1;
}

  .gamefield {
      position: absolute;
      left: 35.092592592592592vh;
      top: 7vh;
      width: 35.83333333333333vh;
      height: 38.61111111111111vh;
      background: url('') no-repeat;
      background-size: cover;
      display: flex;
      align-items: center;
      justify-content: space-between;
  }
  
  .canvas {
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      pointer-events: none;
  }
  
  .line {
      display: flex;
      flex-direction: column;
      position: relative;
      z-index: 2;
  }
  
  .line.left {
      padding-right: 1vh;
  }
  
  .line.right {
      padding-left: 1vh;
  }
  
  .line.right .box {
      transform: rotate(180deg);
  }
  
  .box {
      margin: 0.5555555555555555vh 0;
      display: flex;
      align-items: center;
      position: relative;
  }
  
  .pin {
      width: 3.4259259259259256vh;
      height: 3.2407407407407405vh;
      background: url('https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/minigames/HotWire/pin1.svg') no-repeat;
      background-size: contain;
      background-position: center;
  }
  
  .wire {
      position: relative;
      width: 2.314814814814815vh;
      height: 1.3888888888888888vh;
      border-radius: 0.18518518518518517vh;
      background: linear-gradient(180deg, var(--color1) 0%, var(--color2) 100%);
      box-shadow: 0vh 0.09259259259259259vh 0.37037037037037035vh 0vh rgba(0, 0, 0, 0.04) inset;
      transition: opacity 0.3s;
      cursor: pointer;
      z-index: 3;
  }
  
  .wire:hover {
      opacity: 0.7;
  }
  
  .wire::after {
      content: '';
      position: absolute;
      width: 100%;
      height: 100%;
      background: url('https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/minigames/HotWire/pineffect.svg') no-repeat;
      background-size: contain;
      background-position: center;
      pointer-events: none;
  }
  
  @keyframes show {
      0% {
          opacity: 0;
      }
      100% {
          opacity: 1;
      }
  }
  </style>