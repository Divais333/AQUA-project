// var carInterfaceUI = new Vue({
//   el: "#carInterface",
//   data: {
//       opened: false, // Interface visibility
//       name: "",
//       items: []
//   },
//   methods: {
//     openInterface() {
//         this.opened = true;
//         RAGE.Client("client.check");
//     },
//     closeInterface() {
//         this.opened = false;
//         console.logInfo("Interface closed");
//     }
//   }
// });




const keyholeLockOpenMpEvent = "Client:LockBreak:KeyholeLockOpened";
    const lockpickBreakMpEvent = "Client:LockBreak:LockpickBroken";
    const lockbreakCancelMpEvent = "Client:LockBreak:Canceled";

    let pressedKey = null;
    let cooldown = null;
    let controlsFreeze = !false;
    let m_lockpick = null;

    // We block the control until the elements are displayed
    freezeControls();

    // Subscribe keyhole events
    Keyhole.wrongRotateEvent.on = disablePressedKey;
    Keyhole.lockOpenEvent.on = stopAnimate;
    Keyhole.lockOpenEvent.on = freezeControls;
    Keyhole.lockOpenEvent.on = (keyhole) => {
        RAGE.Client(keyholeLockOpenMpEvent);
    }

    // Subscribe lockpick events
    Lockpick.breakEvent.on = freezeControls;
    Lockpick.breakEvent.on = (lockpick) => {
        RAGE.Client(lockpickBreakMpEvent);
    }
    Lockpick.createdEvent.on = (lockpick) => {
      console.debug("lock pick created:", lockpick)
      m_lockpick = lockpick;
    }
    
    const m_latch = new Latch();
    const m_keyhole = new Keyhole(keyhole_img, m_latch);
    createLockpick();

    const fps = new FpsControl(30, (e) => {
      m_keyhole?.rotate();
      m_keyhole?.animate();
      m_lockpick?.animate();
    });

    Lockpick.createdEvent.on = () => fps.start();

    // When all the resources are loaded and ready to work
    function startMinigame_Lockpick() {
        unFreezeControls();
        fps.start();

        document.querySelector("#lockPickMinigame").style.display = "block";
        createLockpick();
    }

  function startTaynikInterface(scale, x, y, rotationX, rotationY, rotationZ) {
      const carInterface = document.getElementById("TaynikInterface");

      // Проверка: если интерфейс уже видим, не выполнять повторный показ
      document.querySelector("#TaynikInterface").style.display = "block"; 
  
      // Применяем трансформации для интерфейса
      carInterface.style.transform = `
          translate(-50%, -50%) 
          scale(${scale}) 
          rotateX(${rotationX}deg) 
          rotateY(${rotationY}deg) 
          rotateZ(${rotationZ}deg)
      `;
      carInterface.style.left = `${x}vw`;
      carInterface.style.top = `${y}vh`;
  
  }
  
  function hideTaynikInterface() {
    document.querySelector("#TaynikInterface").style.display = "none";
}
  

  // Функция для скрытия интерфейса и сброса флага
  function hideCarInterface() {
      document.querySelector("#carInterface").style.display = "none";
  }


    function startCarInterface(scale, x, y, rotationX, rotationY, rotationZ, isLocked, hp, fuel, isEngineOn) {
        const carInterface = document.getElementById("carInterface");

        // Проверка: если интерфейс уже видим, не выполнять повторный показ
        document.querySelector("#carInterface").style.display = "block"; 
    
        // Применяем трансформации для интерфейса
        carInterface.style.transform = `
            translate(-50%, -50%) 
            scale(${scale}) 
            rotateX(${rotationX}deg) 
            rotateY(${rotationY}deg) 
            rotateZ(${rotationZ}deg)
        `;
        carInterface.style.left = `${x}vw`;
        carInterface.style.top = `${y}vh`;
        
        // Используем функцию переключателя состояния замка для отображения
        if (isLocked) {
            setLockPaths(openLockPaths); // Устанавливаем пути для открытого замка
            mainPathElement.setAttribute('fill', '#699447'); // Зеленый цвет для фона
        } else {
            setLockPaths(closedLockPaths); // Устанавливаем пути для закрытого замка
            mainPathElement.setAttribute('fill', '#B22E30'); // Красный цвет для фона
        }

        const mainPath1Element = document.getElementById("main-path1"); // Path within the second SVG
        if (mainPath1Element) {
            mainPath1Element.setAttribute('fill', isEngineOn ? '#699447' : '#B22E30'); // Green if engine on, red if off
        }

        // Обновляем значение HP автомобиля в элементе
        const horsepowerValueElement = document.querySelector(".horsepower-value");
        if (horsepowerValueElement) {
            horsepowerValueElement.textContent = `${hp}%`; // Устанавливаем значение HP
        }

        // Обновляем значение топлива в элементе
        const fuelValueElement = document.querySelector(".consumption-value");
        if (fuelValueElement) {
            fuelValueElement.textContent = `${fuel}`; // Устанавливаем значение топлива
        }
    }

        // Данные путей для открытого и закрытого замка
        const openLockPaths = [
          { d: "M10.993 5.61329C10.873 5.67467 10.7754 5.83926 10.7754 5.97874C10.7754 6.02895 10.8033 6.12101 10.8396 6.18239C10.8981 6.28839 10.9539 6.32187 11.8299 6.75985C12.4994 7.0974 12.7867 7.22852 12.8565 7.22852C13.0043 7.22852 13.1661 7.13367 13.2303 7.00534C13.3028 6.86307 13.3 6.74032 13.2219 6.60084C13.1634 6.49483 13.1076 6.46135 12.2316 6.02059C11.2273 5.51844 11.1938 5.50728 10.993 5.61329Z", fill: "white" },
          { d: "M4.9817 0.0254383C3.75145 0.153763 2.58537 0.798179 1.82937 1.7662C1.43881 2.26834 1.171 2.79559 1.00641 3.387C0.869717 3.88077 0.861348 3.9812 0.847399 5.42068L0.833451 6.79041L0.654912 6.88247C0.353627 7.03869 0.108135 7.37066 0.0328136 7.71658C-0.00903161 7.91186 -0.0118213 13.0309 0.0300239 13.2485C0.124873 13.7507 0.529376 14.1552 1.03152 14.25C1.23795 14.2891 9.67394 14.2891 9.88038 14.25C10.3825 14.1552 10.787 13.7507 10.8819 13.2485C10.9209 13.0449 10.9209 7.95091 10.8819 7.74727C10.787 7.24512 10.3825 6.84062 9.88038 6.74577C9.78274 6.72903 8.59154 6.71788 6.53834 6.71788H3.34695L3.35811 5.4681C3.36927 4.06489 3.36369 4.10116 3.58965 3.6576C4.08064 2.68121 5.26625 2.24881 6.2789 2.67284C6.75594 2.8737 7.19113 3.30889 7.39477 3.78871C7.52589 4.10395 7.53984 4.19322 7.55378 4.87669C7.57052 5.62711 7.58726 5.69685 7.78533 5.79728C7.88855 5.85029 7.94713 5.85308 8.81751 5.85308C9.68789 5.85308 9.74647 5.85029 9.84969 5.79728C10.0478 5.69685 10.0729 5.60758 10.0729 4.97712C10.0729 4.15974 10.0171 3.71339 9.8469 3.19451C9.61257 2.47757 9.24712 1.88057 8.71708 1.35054C7.72674 0.3602 6.37375 -0.119625 4.9817 0.0254383ZM5.97204 0.8735C6.79778 0.985087 7.5231 1.34775 8.12288 1.94474C8.86214 2.68679 9.23317 3.60459 9.23596 4.70094V5.01617H8.39906V4.70652C8.39906 3.83893 8.10893 3.10524 7.53426 2.53336C6.37096 1.36727 4.49909 1.38959 3.34695 2.58078C2.97871 2.96018 2.74159 3.37863 2.60211 3.89472L2.52958 4.16532L2.51842 5.4402L2.51005 6.71788H1.67035L1.6843 5.41231C1.69546 4.20159 1.69825 4.09 1.75683 3.83893C2.19202 1.88336 4.00531 0.605691 5.97204 0.8735ZM9.84969 7.61057C9.92222 7.64684 9.9808 7.70542 10.0171 7.77795C10.0729 7.88396 10.0729 7.93696 10.0729 10.4979C10.0729 13.0588 10.0729 13.1118 10.0171 13.2178C9.9808 13.2904 9.92222 13.3489 9.84969 13.3852C9.74089 13.441 9.69347 13.441 5.45595 13.441C1.21843 13.441 1.171 13.441 1.0622 13.3852C0.989673 13.3489 0.93109 13.2904 0.894824 13.2178C0.83903 13.1118 0.83903 13.0588 0.83903 10.4979C0.83903 7.93696 0.83903 7.88396 0.894824 7.77795C0.9283 7.711 0.992463 7.64684 1.05663 7.61336C1.15705 7.55757 1.23238 7.55757 5.45037 7.55478C9.69626 7.55478 9.74089 7.55478 9.84969 7.61057Z", fill: "white" },
          { d: "M5.00087 8.02335C4.36203 8.14889 3.90732 8.80725 4.01611 9.44888C4.08307 9.82827 4.32577 10.1742 4.64937 10.3388L4.8307 10.4336V11.1534C4.8307 11.8201 4.83349 11.8815 4.88649 11.9819C4.95066 12.1074 5.10967 12.2051 5.24915 12.2051C5.38863 12.2051 5.54765 12.1074 5.61181 11.9819C5.66481 11.8815 5.6676 11.8201 5.6676 11.1534V10.4336L5.84893 10.3388C6.29528 10.11 6.56588 9.56604 6.48219 9.06948C6.36502 8.35253 5.70108 7.88666 5.00087 8.02335ZM5.44443 8.88536C5.56996 8.94952 5.6676 9.10854 5.6676 9.24802C5.6676 9.46004 5.46117 9.66647 5.24915 9.66647C5.10967 9.66647 4.95066 9.56883 4.88649 9.4433C4.81675 9.30381 4.81675 9.19223 4.88649 9.05274C4.98971 8.8491 5.23241 8.77656 5.44443 8.88536Z", fill: "white" },
          { d: "M11.8284 1.83699C10.9525 2.27776 10.8967 2.31124 10.8381 2.41724C10.76 2.55673 10.7572 2.67947 10.8297 2.82175C10.8939 2.95007 11.0557 3.04492 11.2035 3.04492C11.2733 3.04492 11.5606 2.91381 12.2301 2.57626C13.1061 2.13828 13.1619 2.1048 13.2205 1.99879C13.2986 1.85931 13.3014 1.73656 13.2289 1.59429C13.1647 1.46596 13.0029 1.37112 12.855 1.37112C12.7853 1.37112 12.498 1.50223 11.8284 1.83699Z", fill: "white" },
          { d: "M10.993 3.94043C10.873 4.0018 10.7754 4.16639 10.7754 4.3003C10.7754 4.43978 10.873 4.59879 10.9986 4.66296C11.1018 4.71596 11.1604 4.71875 12.0307 4.71875C12.9011 4.71875 12.9597 4.71596 13.0629 4.66296C13.1885 4.59879 13.2861 4.43978 13.2861 4.3003C13.2861 4.16081 13.1885 4.0018 13.0629 3.93764C12.9597 3.88464 12.9011 3.88185 12.0252 3.88185C11.1548 3.88464 11.0906 3.88743 10.993 3.94043Z", fill: "white" }
          // Добавьте остальные пути для открытого замка здесь
      ];

      const closedLockPaths = [
          { d: "M5.41788 0.0315378C4.4835 0.153413 3.521 0.628413 2.846 1.30341C2.22725 1.92529 1.83038 2.63779 1.61475 3.52841C1.55538 3.76904 1.54913 3.91279 1.53663 5.09716L1.521 6.40341H1.26163C0.702254 6.40341 0.321004 6.63466 0.0960042 7.11279L0.0116292 7.29404L0.00225425 11.0753C-0.00399575 13.8159 0.00225425 14.9065 0.0272542 15.044C0.0991292 15.419 0.346004 15.7284 0.699129 15.894L0.886629 15.9815H5.996H11.1054L11.2991 15.8909C11.5148 15.794 11.7616 15.5565 11.8648 15.3534C11.9991 15.094 11.9991 15.0284 11.9898 11.0753L11.9804 7.29404L11.896 7.11591C11.7866 6.87841 11.6679 6.73466 11.4804 6.60654C11.2741 6.46591 11.0398 6.40341 10.7273 6.40341H10.471L10.4554 5.09716C10.4429 3.65966 10.4366 3.60966 10.2148 2.98154C9.58038 1.18466 7.85225 -0.0215872 5.94913 0.000287818C5.77725 0.00341282 5.53975 0.0190378 5.41788 0.0315378ZM6.7835 0.622163C7.5585 0.781538 8.19913 1.12841 8.76475 1.69716C9.12413 2.05654 9.346 2.36904 9.56163 2.82216C9.88038 3.49091 9.9335 3.84716 9.9335 5.30029V6.40341H9.45225H8.96788L8.9585 5.17529C8.946 4.14404 8.93663 3.92216 8.89288 3.77216C8.61475 2.82216 8.071 2.16904 7.23038 1.77529C6.82413 1.58466 6.496 1.51591 5.996 1.51591C5.496 1.51591 5.16788 1.58466 4.76163 1.77529C3.91788 2.16904 3.37725 2.82216 3.09913 3.77216C3.05538 3.92216 3.046 4.14404 3.0335 5.17529L3.02413 6.40341H2.53975H2.0585V5.30029C2.0585 3.80966 2.11163 3.48154 2.46163 2.76279C2.6835 2.30966 2.92725 1.97529 3.28975 1.62841C4.21788 0.737788 5.51163 0.365913 6.7835 0.622163ZM6.27725 2.06279C7.27413 2.18466 8.06788 2.87529 8.3585 3.85654C8.40538 4.01591 8.41475 4.21904 8.42413 5.22216L8.43663 6.40341H5.996H3.55538L3.56788 5.22216C3.57725 4.21904 3.58663 4.01591 3.6335 3.85654C3.946 2.79716 4.82413 2.10341 5.94913 2.03154C5.9835 2.03154 6.1335 2.04404 6.27725 2.06279ZM11.0054 6.96904C11.1523 7.00966 11.3148 7.15029 11.3898 7.30341C11.446 7.41279 11.4491 7.57529 11.4491 11.2003V14.9815L11.3804 15.1128C11.296 15.269 11.1523 15.3847 10.9804 15.4315C10.8054 15.4784 1.18663 15.4784 1.01163 15.4315C0.839754 15.3847 0.696004 15.269 0.611629 15.1128L0.542879 14.9815V11.2003C0.542879 7.62529 0.546004 7.41279 0.599129 7.30654C0.674129 7.15341 0.808504 7.03154 0.952254 6.98154C1.05538 6.94404 1.896 6.93779 5.98038 6.93466C9.31163 6.93466 10.9241 6.94404 11.0054 6.96904Z", fill: "white" }
          // Добавьте остальные пути для закрытого замка здесь
      ];
      
      // const closedLockPath = "M5.41788 0.0315378C4.4835 0.153413 3.521 0.628413 2.846 1.30341C2.22725 1.92529 1.83038 2.63779 1.61475 3.52841C1.55538 3.76904 1.54913 3.91279 1.53663 5.09716L1.521 6.40341H1.26163C0.702254 6.40341 0.321004 6.63466 0.0960042 7.11279L0.0116292 7.29404L0.00225425 11.0753C-0.00399575 13.8159 0.00225425 14.9065 0.0272542 15.044C0.0991292 15.419 0.346004 15.7284 0.699129 15.894L0.886629 15.9815H5.996H11.1054L11.2991 15.8909C11.5148 15.794 11.7616 15.5565 11.8648 15.3534C11.9991 15.094 11.9991 15.0284 11.9898 11.0753L11.9804 7.29404L11.896 7.11591C11.7866 6.87841 11.6679 6.73466 11.4804 6.60654C11.2741 6.46591 11.0398 6.40341 10.7273 6.40341H10.471L10.4554 5.09716C10.4429 3.65966 10.4366 3.60966 10.2148 2.98154C9.58038 1.18466 7.85225 -0.0215872 5.94913 0.000287818C5.77725 0.00341282 5.53975 0.0190378 5.41788 0.0315378ZM6.7835 0.622163C7.5585 0.781538 8.19913 1.12841 8.76475 1.69716C9.12413 2.05654 9.346 2.36904 9.56163 2.82216C9.88038 3.49091 9.9335 3.84716 9.9335 5.30029V6.40341H9.45225H8.96788L8.9585 5.17529C8.946 4.14404 8.93663 3.92216 8.89288 3.77216C8.61475 2.82216 8.071 2.16904 7.23038 1.77529C6.82413 1.58466 6.496 1.51591 5.996 1.51591C5.496 1.51591 5.16788 1.58466 4.76163 1.77529C3.91788 2.16904 3.37725 2.82216 3.09913 3.77216C3.05538 3.92216 3.046 4.14404 3.0335 5.17529L3.02413 6.40341H2.53975H2.0585V5.30029C2.0585 3.80966 2.11163 3.48154 2.46163 2.76279C2.6835 2.30966 2.92725 1.97529 3.28975 1.62841C4.21788 0.737788 5.51163 0.365913 6.7835 0.622163ZM6.27725 2.06279C7.27413 2.18466 8.06788 2.87529 8.3585 3.85654C8.40538 4.01591 8.41475 4.21904 8.42413 5.22216L8.43663 6.40341H5.996H3.55538L3.56788 5.22216C3.57725 4.21904 3.58663 4.01591 3.6335 3.85654C3.946 2.79716 4.82413 2.10341 5.94913 2.03154C5.9835 2.03154 6.1335 2.04404 6.27725 2.06279ZM11.0054 6.96904C11.1523 7.00966 11.3148 7.15029 11.3898 7.30341C11.446 7.41279 11.4491 7.57529 11.4491 11.2003V14.9815L11.3804 15.1128C11.296 15.269 11.1523 15.3847 10.9804 15.4315C10.8054 15.4784 1.18663 15.4784 1.01163 15.4315C0.839754 15.3847 0.696004 15.269 0.611629 15.1128L0.542879 14.9815V11.2003C0.542879 7.62529 0.546004 7.41279 0.599129 7.30654C0.674129 7.15341 0.808504 7.03154 0.952254 6.98154C1.05538 6.94404 1.896 6.93779 5.98038 6.93466C9.31163 6.93466 10.9241 6.94404 11.0054 6.96904Z";
      const lockGroup = document.getElementById('lock-group');
      const mainPathElement = document.getElementById('main-path');
      let isLocked = true; // Начальное состояние замка

      // Функция для добавления путей в контейнер замка
      function setLockPaths(paths) {
          // Очищаем все <path> элементы внутри контейнера
          lockGroup.innerHTML = '';
          // Добавляем новые <path> элементы из переданного массива paths
          paths.forEach(pathData => {
              const pathElement = document.createElementNS("http://www.w3.org/2000/svg", "path");
              pathElement.setAttribute("d", pathData.d);
              pathElement.setAttribute("fill", pathData.fill);
              lockGroup.appendChild(pathElement);
          });
      }

      // Функция переключения состояния замка и цвета
      function toggleLock() {
          if (isLocked) {
              setLockPaths(openLockPaths); // Устанавливаем пути для открытого замка
              mainPathElement.setAttribute('fill', '#699447'); // Зеленый цвет для фона
          } else {
              setLockPaths(closedLockPaths); // Устанавливаем пути для закрытого замка
              mainPathElement.setAttribute('fill', '#B22E30'); // Красный цвет для фона
          }
          isLocked = !isLocked; // Переключение состояния
      }

      // Устанавливаем начальное состояние как закрытый замок 


    function closeMinigame_Lockpick() {
      freezeControls();
      fps.pause();

      document.querySelector("#lockPickMinigame").style.display = "none";
    }

    window.addEventListener("keydown", (evt) => {
      if (controlsFreeze) {
        return;
      }

      if ([68, 65].includes(evt.keyCode) && !cooldown) {
        pressedKey = evt.keyCode;
      } else {
        pressedKey = null;
      }
    })

    window.addEventListener("keyup", (evt) => {
      if (controlsFreeze) {
        return;
      }

      if (evt.keyCode == 27) {// ESC
        RAGE.Client(lockbreakCancelMpEvent);
        return;
      }

      pressedKey = null;
    })

    window.addEventListener("mousemove", (evt) => {
      if (controlsFreeze) {
        return;
      }

      m_lockpick?.rotate(evt);
    })

    function stopAnimate() {
      fps.pause();
    }

    function disablePressedKey() {
      pressedKey = null;
      startCooldown();
    }

    function freezeControls() {
      controlsFreeze = true;
    }

    function unFreezeControls() {
      controlsFreeze = false;
    }

    function startCooldown() {
      if (cooldown) {
        return;
      }

      cooldown = setTimeout(() => {
        clearTimeout(cooldown);
        cooldown = null;
      }, 100);
    }

    function createLockpick() {
      if (!lockpick_img || !(lockpick_img instanceof HTMLImageElement)) {
        throw "LockpickDom is null"
      }

      if (!m_keyhole || !(m_keyhole instanceof Keyhole)) {
        throw "Keyhole is null";
      }

      if (m_lockpick && m_lockpick instanceof Lockpick) {
        m_lockpick.dispose();
        console.debug("lockpick disposed")
      }

      new Lockpick(lockpick_img, m_keyhole);
    }