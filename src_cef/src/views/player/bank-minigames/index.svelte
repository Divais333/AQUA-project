<script>
    import { onMount } from 'svelte';
    import { executeClient } from '@api/rage'

    let idbank = 0;

    window.BankId = (id) => {
        idbank = id;
    }


    
    const needStep = 9;
    const moneyNominals = [5, 20, 100];
    
    const getRandomOrder = () => {
        const arr = [0, 0, 0, 1, 1, 1, 2, 2, 2];
        for (let i = arr.length - 1; i > 0; i--) {
            const j = Math.floor(Math.random() * (i + 1));
            [arr[i], arr[j]] = [arr[j], arr[i]];
        }
        return arr;
    };
    
    let show = true;
    let shuffleMoney = getRandomOrder();
    let firstState = 0;
    let secondState = 0;
    let thirdState = 0;
    let curStep = 0;
    let moneyX = 0;
    let moneyY = 0;
    let moneyScale = 1;
    let isDragging = false;
    let dragOffset = { x: 0, y: 0 };
    let isAnimate = false;
    let sectionsHover = [0, 0, 0];
    let moneyRef;
    let showNotification = false;
    let notificationMessage = '';
    let notificationType = 'success';
    
    const resetGame = () => {
        shuffleMoney = getRandomOrder();
        firstState = 0;
        secondState = 0;
        thirdState = 0;
        curStep = 0;
        isDragging = false;
        isAnimate = false;
        sectionsHover = [0, 0, 0];
    };
    
    const showGameNotification = (message, type = 'success') => {
        notificationMessage = message;
        notificationType = type;
        showNotification = true;
        setTimeout(() => {
            showNotification = false;
            if (type === 'success' && message.includes('завершена')) {
                resetGame();
            }
        }, 3000);
    };
    
    $: curMoney = shuffleMoney[curStep];
    $: if (curStep >= needStep) {
        if (window.mp) {
            executeClient('client.collector.completed', idbank);
        }
        showGameNotification('🎮 Вы успешно разложили все купюры по секциям.', 'success');
    }
    
    onMount(() => {
        showGameNotification('🎮 Разложите купюры по соответствующим секциям', 'info');
    });
    
    const onMouseDown = (event) => {
        if (isAnimate) return;
        isDragging = true;
        dragOffset = {
            x: event.clientX - moneyX,
            y: event.clientY - moneyY,
        };
    };
    
    const onMouseMove = (event) => {
        if (!isDragging) return;
        moneyX = event.clientX - dragOffset.x;
        moneyY = event.clientY - dragOffset.y;
    
        const sections = document.querySelectorAll('.section');
        sections.forEach((section) => {
            const rect = section.getBoundingClientRect();
            const index = parseInt(section.getAttribute('index'));
            if (
                event.clientX >= rect.left &&
                event.clientX <= rect.right &&
                event.clientY >= rect.top &&
                event.clientY <= rect.bottom
            ) {
                sectionsHover[index] = 1;
            } else {
                sectionsHover[index] = 0;
            }
        });
        sectionsHover = [...sectionsHover];
    };
    
    const startAnimation = () => {
        isAnimate = true;
        const element = moneyRef;
        element.style.transition = '1s';
        setTimeout(() => {
            if (!element) return;
            moneyScale = 0.5;
            element.style.opacity = '0';
        }, 30);
        setTimeout(() => {
            if (!element) return;
            element.style.transition = '';
            element.style.display = 'none';
            setTimeout(() => {
                if (!element) return;
                curStep++;
                moneyScale = 1;
                element.style.opacity = '';
                moneyX = 0;
                moneyY = 0;
                isAnimate = false;
                element.style.display = '';
                sectionsHover = [0, 0, 0];
            }, 20);
        }, 1100);
    };
    
    const startReturnAnimation = () => {
        isAnimate = true;
        const element = moneyRef;
        element.style.transition = '0.5s';
    
        setTimeout(() => {
            if (!element) return;
            moneyX = 0;
            moneyY = 0;
        }, 30);
    
        setTimeout(() => {
            if (!element) return;
            element.style.transition = '';
            isAnimate = false;
        }, 550);
    };
    
    const onMouseUp = (event) => {
        if (!isDragging) return;
        isDragging = false;
    
        let isSuccess = false;
        const sections = document.querySelectorAll('.section');
        sections.forEach((section) => {
            const rect = section.getBoundingClientRect();
            if (
                event.clientX >= rect.left &&
                event.clientX <= rect.right &&
                event.clientY >= rect.top &&
                event.clientY <= rect.bottom
            ) {
                const index = parseInt(section.getAttribute('index'));
                if (index === curMoney) {
                    isSuccess = true;
                    sectionsHover[index] = 1;
    
                    if (index === 0) firstState++;
                    else if (index === 1) secondState++;
                    else if (index === 2) thirdState++;
    
                    if (firstState >= 3 && secondState >= 3 && thirdState >= 3) {
                        setTimeout(() => {
                            if (window.mp) {
                              executeClient('client.collector.completed', idbank);
                              executeClient('client.close.collector');
                            }
                           // showGameNotification('🏆 Чудово! Всі секції заповнені правильно! 🏆', 'success');
                        }, 500);
                    }
                } else {
                    sectionsHover[index] = 2;
                    showGameNotification('❌ Упс! Неверная секция. Попробуйте еще раз!', 'error');
                }
            }
        });
        sectionsHover = [...sectionsHover];
    
        if (isSuccess) startAnimation();
        else startReturnAnimation();
    };
    
    const keyDownHandler = (e) => {
        if (e.keyCode === 27 && window.mp) {
            executeClient('client.close.collector');
        }
    };
    
    onMount(() => {
        window.addEventListener('keydown', keyDownHandler);
        return () => {
            window.removeEventListener('keydown', keyDownHandler);
        };
    });
    </script>
    
    <div class="vue-atm-minigame" on:mousemove={onMouseMove} on:mouseup={onMouseUp}>
        {#if showNotification}
            <div class="notification" class:success={notificationType === 'success'} class:error={notificationType === 'error'} class:info={notificationType === 'info'}>
                {notificationMessage}
            </div>
        {/if}
        

        <div class="atm">
            <div class="section-container">
                {#each [0, 1, 2] as index}
                    <div 
                        class="section" 
                        index={index} 
                        class:active={sectionsHover[index] === 1} 
                        class:red={sectionsHover[index] === 2}
                    >
                        <div class="nominal">{moneyNominals[index]}$</div>
                        <div class="progress">
                            {#each Array(3) as _, n}
                                <div class:active={n < (index === 0 ? firstState : index === 1 ? secondState : thirdState)}></div>
                            {/each}
                            
                        </div>
                    </div>
                {/each}
                
            </div>
        </div>
    
        <div class="money-text">
            <div class="title">Деньги {moneyNominals[curMoney] || 100}$</div>
            <div class="descr">Перенесите купюру в соответствующее поле, чтобы она соответствовала тому же значению.</div>
            <div class="dot-container">
                {#each Array(needStep) as _, n}
                    <div class:active={n < curStep}></div>
                {/each}
                
            </div>
        </div>
    
        <div
            bind:this={moneyRef}
            class="money"
            style="transform: translate({moneyX}px, {moneyY}px) scale({moneyScale}); 
                   background: url('https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/minigames/bank/{moneyNominals[curMoney] || 100}.png') 0 0/100% 100%;"
            on:mousedown={onMouseDown}
        ></div>
    </div>
    
    <style>
    .vue-atm-minigame {
        width: 100%;
        height: 100%;
        position: absolute;
        top: 0;
        left: 0;
    }
    
    .notification {
        position: fixed;
        top: 20px;
        left: 50%;
        transform: translateX(-50%);
        padding: 15px 30px;
        border-radius: 10px;
        z-index: 1000;
        animation: fadeInOut 3s ease-in-out;
        font-weight: bold;
        box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
        min-width: 300px;
        text-align: center;
    }
    
    .notification.success {
        background-color: #4CAF50;
        color: white;
        border-left: 5px solid #45a049;
    }
    
    .notification.error {
        background-color: #f44336;
        color: white;
        border-left: 5px solid #da190b;
    }
    
    .notification.info {
        background-color: #2196F3;
        color: white;
        border-left: 5px solid #0b7dda;
    }
    
    @keyframes fadeInOut {
        0% { opacity: 0; transform: translate(-50%, -20px); }
        10% { opacity: 1; transform: translate(-50%, 0); }
        90% { opacity: 1; transform: translate(-50%, 0); }
        100% { opacity: 0; transform: translate(-50%, -20px); }
    }
    
    .atm {
        width: 64vh;
        height: 58vh;
        position: absolute;
        top: 40%;
        left: 50%;
        transform: translate(-50%, -50%);
        background: url('https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/minigames/bank/atm.png') 0 0/ 100% 100%;
    }
    
    .section-container {
        width: 70%;
        height: 48%;
        position: absolute;
        top: 53%;
        left: 51%;
        transform: translate(-50%, -50%);
        display: flex;
        justify-content: space-between;
    }
    
    .section {
        padding: 4.5% 5%;
        width: 31%;
        height: 100%;
        position: relative;
    }
    
    .section:before {
        content: '';
        width: 100%;
        height: 100%;
        position: absolute;
        top: 0;
        left: 0;
        border-radius: 0.3vh;
        transition: background-color 0.2s;
        z-index: 2;
    }
    
    .section.active:before {
        background-color: rgba(0, 128, 0, 0.158);
    }
    
    .section.red:before {
        background-color: rgba(255, 0, 0, 0.164);
    }
    
    .nominal {
        display: flex;
        align-items: center;
        font-size: 85%;
        line-height: 85%;
        color: #ffffff75;
    }
    
    .progress {
        width: 28%;
        height: 9%;
        position: absolute;
        bottom: 0.9%;
        right: 3.5%;
        display: flex;
        justify-content: space-around;
        align-items: center;
        border-radius: 0.2vh;
        background-color: #4c4b47;
    }
    
    .progress div {
        border-radius: 0.1vh;
        width: 23%;
        height: 80%;
        background-color: #0d0e0c;
        transition: background-color 0.2s;
    }
    
    .progress div.active {
        background-color: green;
    }
    
    .money {
        width: 27.7vh;
        height: 11.6vh;
        position: absolute;
        bottom: 3.5vh;
        left: calc(50% - 27.7vh / 2);
        animation: AnimateATMMoney ease-out 0.4s;
    }
    
    .money-text {
        width: 47.5vh;
        height: 47.5vh;
        position: absolute;
        bottom: 0;
        left: 50%;
        transform: translate(-50%, 50%);
        background: url('https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/minigames/bank/background.svg') 0 0/100% auto;
        text-shadow:
            -0 -1px 0 #8888885e,
            0 -1px 0 #8888885e,
            -0 1px 0 #8888885e,
            0 1px 0 #8888885e,
            -1px -0 0 #8888885e,
            1px -0 0 #8888885e,
            -1px 0 0 #8888885e,
            1px 0 0 #8888885e,
            -1px -1px 0 #8888885e,
            1px -1px 0 #8888885e,
            -1px 1px 0 #8888885e,
            1px 1px 0 #8888885e,
            -1px -1px 0 #8888885e,
            1px -1px 0 #8888885e,
            -1px 1px 0 #8888885e,
            1px 1px 0 #8888885e,
            0 0 1vh rgba(0, 0, 0, 0.2);
    }
    
    .title {
        color: #fff;
        text-align: center;
        font-size: 1.6vh;
        font-style: normal;
        font-weight: 700;
    }
    
    .descr {
        padding: 1vh 10vh;
        color: rgba(255, 255, 255, 0.7);
        font-size: 1.2vh;
        font-weight: 400;
        text-align: center;
    }
    
    .dot-container {
        padding-bottom: 1vh;
        width: 100%;
        display: flex;
        justify-content: center;
        gap: 0.7vh;
        position: absolute;
        bottom: 50%;
    }
    
    .dot-container div {
        width: 0.7vh;
        height: 0.7vh;
        border-radius: 50%;
        background-color: rgba(255, 255, 255, 0.15);
        transition: background-color 0.2s;
    }
    
    .dot-container div.active {
        background-color: #fff;
    }
    
    @keyframes AnimateATMMoney {
        0% {
            bottom: -10vh;
        }
        100% {
            bottom: 3.5vh;
        }
    }
    </style>