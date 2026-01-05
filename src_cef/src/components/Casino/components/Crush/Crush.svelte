<script>
	import './style.sass'
	import { onMount } from 'svelte'
	import { executeClient } from '@api/rage'

	import balance from '../../assets/svg/balance.svg'
	import sound from '../../assets/svg/sound.svg'
	import music from '../../assets/svg/music.svg'
	import howToPlay from '../../assets/svg/howToPlay.svg'
	import switchIcon from '../../assets/svg/switchIcon.svg'
	import avatar from '../../assets/img/avatar.png'
	import nightBackground from '../../assets/img/nightBackground.png'
	import player from '../../assets/img/player.png'
	import chatIcon from '../../assets/img/chatIcon.png'
	import chatImage from '../../assets/img/chatImage.png'
	import chatImage1 from '../../assets/img/chatImage1.png'
	import clock from '../../assets/svg/clock.svg'
	import send from '../../assets/svg/send.svg'
	import { accountAquacoins } from '../../../../store/account'


	let images = {
		balance: balance,
		sound: sound,
		music: music,
		howToPlay: howToPlay,
		switch: switchIcon,
		avatar: avatar,
		nightBackground: nightBackground,
		player: player,
		chatIcon: chatIcon,
		chatImage: chatImage,
		chatImage1: chatImage1,
		clock: clock,
		send: send
	}

	const getImageSrc = (imageName) => images[imageName] || ''

	let isChatVisible = false

	function toggleChat() {
		isChatVisible = !isChatVisible
	}

	let canvas;
	let ctx;
	let isAnimating = false;
	let animationStartTime;
	const ANIMATION_DURATION = 2000;
	
	let currentRatio = "0.00";
	let gameInfo = {
		ratio: "5.00"
	};

	let isFlying = false;
	const FLYING_DURATION = 500;
	let flyingStartTime = null;
	let startFlyingX = 0;

	function animateRatio() {
		const targetRatio = parseFloat(gameInfo.ratio);
		let current = parseFloat(currentRatio);
		
		const interval = setInterval(() => {
			if (currentRatio === gameInfo.ratio) {
				clearInterval(interval);
				isAnimating = false;
				return;
			}
			
			current += 0.01;
			currentRatio = current.toFixed(2);
		}, 10);
	}

	function getHoverOffset(time) {
		const hoverRadius = 10;
		return {
			x: Math.sin(time * 0.003) * hoverRadius,
			y: Math.cos(time * 0.002) * hoverRadius
		};
	}

	function drawTrajectory(progress, timestamp) {
		if (!canvas || !ctx) return { x: 0, y: 0 };

		const width = canvas.width;
		const height = canvas.height;
		
		ctx.clearRect(0, 0, width, height);
		
		const player = document.querySelector('.playerCharacter');
		const playerWidth = player ? player.offsetWidth : 0;
		const playerHeight = player ? player.offsetHeight : 0;
		
		let endX = width * 0.7 * Math.min(progress, 1) + (playerWidth / 2);
		let endY = height - (height * 0.4 * Math.min(progress, 1) + (playerHeight / 2));
		
		if (currentRatio === gameInfo.ratio && isFlying) {
			const flyProgress = (timestamp - flyingStartTime) / FLYING_DURATION;
			if (flyProgress <= 1) {
				endX = startFlyingX + ((width * 1.2 - startFlyingX) * flyProgress);
			} else if (flyProgress > 1 && flyProgress < 1.1) {
				endX = width * 1.2;
			} else {
				isAnimating = false;
				return { x: 0, y: 0 };
			}
		} else if (progress >= 1 && !isFlying) {
			const hover = getHoverOffset(timestamp);
			endX += hover.x;
			endY += hover.y;
			startFlyingX = endX;
		}
		
		const gradient = ctx.createLinearGradient(0, height, 0, endY);
		gradient.addColorStop(0, 'rgba(82, 73, 158, 0)');
		gradient.addColorStop(1, 'rgba(108, 62, 173, 0.2)');
		
		ctx.beginPath();
		ctx.moveTo(0, height);
		ctx.quadraticCurveTo(
			width * 0.4,
			height * 0.9,
			endX,
			endY
		);
		
		ctx.lineTo(endX, height);
		ctx.lineTo(0, height);
		ctx.closePath();
		
		ctx.fillStyle = gradient;
		ctx.fill();
		
		ctx.beginPath();
		ctx.moveTo(0, height);
		ctx.quadraticCurveTo(
			width * 0.4,
			height * 0.9,
			endX,
			endY
		);
		ctx.strokeStyle = 'rgb(81, 75, 163)';
		ctx.lineWidth = 2;
		ctx.stroke();
		
		const baseX = width * 0.7 * Math.min(progress, 1);
		const baseY = height * 0.4 * Math.min(progress, 1);
		
		return {
			x: endX - (playerWidth / 2),
			y: baseY
		};
	}

	function animate(timestamp) {
		if (!animationStartTime) animationStartTime = timestamp;
		
		if (currentRatio === gameInfo.ratio && !isFlying && !flyingStartTime) {
			isFlying = true;
			flyingStartTime = timestamp;
		}
		
		const progress = (timestamp - animationStartTime) / ANIMATION_DURATION;
		const position = drawTrajectory(progress, timestamp);
		
		const player = document.querySelector('.playerCharacter');
		if (player) {
			player.style.transform = `translate(${position.x}px, ${-position.y}px)`;
		}
		
		requestAnimationFrame(animate);
	}

	function startAnimation() {
		if (!canvas || !ctx) return;
		
		isAnimating = true;
		animationStartTime = null;
		requestAnimationFrame(animate);
	}

	onMount(() => {
		canvas = document.querySelector('.trajectoryCanvas');
		if (canvas) {
			ctx = canvas.getContext('2d');
			
			const resizeCanvas = () => {
				const container = canvas.parentElement;
				if (container) {
					canvas.width = container.clientWidth;
					canvas.height = container.clientHeight;
				}
			};
			
			resizeCanvas();
			window.addEventListener('resize', resizeCanvas);
			
			return () => {
				window.removeEventListener('resize', resizeCanvas);
			};
		}
	});

	function getRatioColor(ratio) {
		if (ratio === null) return 'transparent';
		const value = parseFloat(ratio);
		if (value < 2.99) return 'rgb(76, 188, 132)';
		if (value < 9.99) return 'rgb(0, 180, 234)';
		if (value < 29.99) return 'rgb(188, 80, 76)';
		return 'rgb(255, 178, 3)';
	}

	function getResultColor(result) {
		return parseFloat(result) < 0 ? 'rgb(255, 107, 107)' : 'rgb(255, 203, 107)';
	}

	let balanceInfo = {
		balance: 434,
		totalSum: 9456
	}

	window.updateBalanceInfo = function (_balance, _totalSum) {
		balanceInfo.balance = _balance
		balanceInfo.totalSum = _totalSum
	}

	let bets = [
		{
			id: 1,
            avatar: 'https://i.imgur.com/Bm1aXnq.jpeg',
			name: 'Ezeqel Benzii',
			bet: 35400,
			ratio: '3.45',
			result: 34678
		},
		{
			id: 2,
      avatar: 'https://i.imgur.com/Bm1aXnq.jpeg',
			name: 'Ezeqel Benzii',
			bet: 35400,
			ratio: '100.58',
			result: -34678
		},
		{
			id: 3,
      avatar: 'https://i.imgur.com/Bm1aXnq.jpeg',
			name: 'Ezeqel Benzii',
			bet: 35400,
			ratio: null,
			result: null
		},
	]

  window.updateBets = function (bet) {
    if (Array.isArray(bet)) {
        bet.forEach(b => {
            const existingBetIndex = bets.findIndex((bItem) => bItem.id === b.id);
            
            if (existingBetIndex !== -1) {
                bets[existingBetIndex] = { ...bets[existingBetIndex], ...b };
            } else {
                bets.push(b);
            }
        });
    } else {
        const existingBetIndex = bets.findIndex((bItem) => bItem.id === bet.id);
        
        if (existingBetIndex !== -1) {
            bets[existingBetIndex] = { ...bets[existingBetIndex], ...bet };
        } else {
            bets.push(bet);
        }
    }
	};

	let crushRatios = [
		{
			id: 1,
			ratio: '3.45',
		},
		{
			id: 2,
			ratio: '100.58',
		},
		{
			id: 3,
			ratio: '1.79',
		},
		{
			id: 4,
			ratio: '21.31',
		},
	]

  window.updateCrushRatios = function (ratio) {
    if (Array.isArray(ratio)) {
        ratio.forEach(r => {
            const existingRatioIndex = crushRatios.findIndex((rItem) => rItem.id === r.id);
            
            if (existingRatioIndex !== -1) {
                crushRatios[existingRatioIndex] = { ...crushRatios[existingRatioIndex], ...r };
            } else {
                crushRatios.push(r);
            }
        });
    } else {
        const existingRatioIndex = crushRatios.findIndex((rItem) => rItem.id === ratio.id);
        
        if (existingRatioIndex !== -1) {
            crushRatios[existingRatioIndex] = { ...crushRatios[existingRatioIndex], ...ratio };
        } else {
            crushRatios.push(ratio);
        }
    }
	};

	let crushChat = [
		{
			id: 1,
      userPic: 'https://i.imgur.com/Bm1aXnq.jpeg',
			sender: 'Ezeqel Benzii',
			message: 'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate',
			time: '12:45',
			isOnline: true,
			isOwn: true
		},
		{
			id: 2,
      userPic: 'https://i.imgur.com/Bm1aXnq.jpeg',
			sender: 'Stas Benzii',
			message: 'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate',
			time: '12:45',	
			isOnline: false,
			isOwn: false
		}
	]

  window.updateCrushChat = function (chat) {
    if (Array.isArray(chat)) {
        chat.forEach(c => {
            const existingChatIndex = crushChat.findIndex((cItem) => cItem.id === c.id);
            
            if (existingChatIndex !== -1) {
                crushChat[existingChatIndex] = { ...crushChat[existingChatIndex], ...c };
            } else {
                crushChat.push(c);
            }
        });
    } else {
        const existingChatIndex = crushChat.findIndex((cItem) => cItem.id === chat.id);
        
        if (existingChatIndex !== -1) {
            crushChat[existingChatIndex] = { ...crushChat[existingChatIndex], ...chat };
        } else {
            crushChat.push(chat);
        }
    }
	};

	let message = ''

	const handleKeydown = (event) => {
		if (event.key === 'Enter' && message.trim()) {
				sendMessage();
		}
	};

	const sendMessage = () => {
		if (message != '') {
			executeClient("cef:client:sendMessage", message)
			message = ''
		}
  };

	let firstBetSum = null
	let secondBetSum = null

	const changeBetSum = (BetSum, sum) => {
		if (BetSum == 'firstBetSum') {
			firstBetSum += sum
		} else {
			secondBetSum += sum
		}
  };

	const sendBet = (BetSum) => {
		if (BetSum == 'firstBetSum') {
			if (firstBetSum == BetSum && firstBetSum != null) {
				executeClient("cef:client:sendFirstBet", firstBetSum, firstAutoBet, firstAutoOutput)
			}
		} else {
			if (secondBetSum == BetSum && secondBetSum != null) {
				executeClient("cef:client:sendSecondBet", secondBetSum, secondAutoBet, secondAutoOutput)
			}
		}
  };

	let firstAutoBet = false
	let firstAutoOutput = false
	let secondAutoBet = false
	let secondAutoOutput = false

	const toggleFirstAutoBet = () => {
		firstAutoBet = !firstAutoBet
	}

	const toggleFirstAutoOutput = () => {
		firstAutoOutput = !firstAutoOutput
	}

	const toggleSecondAutoBet = () => {
		secondAutoBet = !secondAutoBet
		if (!secondAutoBet) {
			executeClient("cef:client:disableSecondAutoBet")
		}
	}

	const toggleSecondAutoOutput = () => {
		secondAutoOutput = !secondAutoOutput
	}

	let firstAutoRatio = null
	let secondAutoRatio = null

	window.updateGameInfo = function(info) {
		gameInfo = info;
		isAnimating = true;
		animateRatio();
		startAnimation();
		if (firstAutoRatio) {
			sendBet('firstBetSum')
		}
		if (secondAutoRatio) {
			sendBet('secondBetSum')
		}
		if (firstAutoBet) {
			executeClient("cef:client:enableFirstAutoBet", firstAutoRatio)
		}
		if (secondAutoBet) {
			executeClient("cef:client:enableSecondAutoBet", secondAutoRatio)
		}
	};
</script>

<div class="Crush">
	<div class="wrapperCrush">
		<div class="header">
			<div class="title">
				<span id="purple">AQUA</span>
				<span id="white">Jet</span>
			</div>
			<div class="blocks">
				<div class="sounds">
					<div class="block">
						<img src={getImageSrc('sound')} alt="" id="sound"/>
					</div>
					<div class="separator"></div>
					<div class="block">
						<img src={getImageSrc('music')} alt="" id="music"/>
					</div>
				</div>
				<div class="info">
					<div class="block">
						<img id="howToPlay" src={getImageSrc('howToPlay')} alt="" />
						<span>Как играть?</span>
					</div>
					<div class="separator"></div>
					<div class="block">
						<img id="balance" src={getImageSrc('balance')} alt="" />
						<span>{balanceInfo.balance} Coins1</span>
					</div>
				</div>
				<div class="switch" on:click={toggleChat} style="background-color: {isChatVisible ? 'rgb(71, 58, 137)' : 'rgb(36, 29, 71)'}">
					<img src={getImageSrc('switch')} alt=""  />
				</div>
			</div>
		</div>
		<div class="body">
			<div class="leftBlock">
				{#if isChatVisible}
				<div class="chat">
					<div class="chatBlock">
						<div class="chatHeader">
							<div class="chatIcon">
								<img id="main" src={getImageSrc('chatIcon')} alt="" />
								<img id="blur" src={getImageSrc('chatIcon')} alt="" />
							</div>
							<div class="chatInfo">
								<span>CHAT</span>
								<div class="blockInfo">
									<div class="avatarsBLock">
										<div class="avatarBlock">
											<img src={getImageSrc('avatar')} alt="" />
										</div>
										<div class="avatarBlock">
											<img src={getImageSrc('avatar')} alt="" />
										</div>
										<div class="avatarBlock">
											<img src={getImageSrc('avatar')} alt="" />
										</div>
									</div>
									<div class="onlineBlock">
										<span id="text">Active:</span>
										<div class="onlineMark">
											<div class="onlideInsideMark"></div>
										</div>
										<span id="value">530</span>
									</div>
								</div>
							</div>
							<div class="chatImage">
								<img id="main" src={getImageSrc('chatImage1')} alt="" />
							</div>
						</div>
						<div class="chatMessages">
							{#each crushChat as c}
							<div class="chatMessage" style="align-self: {c.isOwn ? 'flex-end' : 'flex-start'}">
								<div class="profileBlock">
									<div class="avatarCell">
                    <img src={c.userPic} alt="">
                  </div>
									<div class="onlineCell" class:isOnline={c.isOnline}></div>
								</div>
								<div class="messageBlock">
									<span id="sender">{c.sender}</span>
									<span id="message">{c.message}</span>
									<div class="clockBlock">
										<img src={getImageSrc('clock')} alt="" />
										<span>{c.time}</span>
									</div>
								</div>
							</div>
							{/each}
						</div>
						<div class="chatSend">
							<div class="sendInput">
								<input type="text" placeholder="Написать сообщение..." bind:value={message} on:keydown={handleKeydown} />
							</div>
							<div class="sendButton" on:click={sendMessage}>
								<img src={getImageSrc('send')} alt="" />
							</div>
						</div>
					</div>
				</div>
				{/if}
				{#if !isChatVisible}
				<div class="bets">
					<div class="headerBets">
						<span id="text">Общая сумма:</span>
						<span id="value">{balanceInfo.totalSum} Coins</span>
					</div>
					<div class="rosterBets">
						{#each bets as bet}
						<div class="rosterCell" class:inGame={bet.ratio !== null}>
							<div class="imgCell">
								<img src={getImageSrc('avatar')} alt="" />
							</div>
							<div class="nameCell">
								<span>{bet.name}</span>
							</div>
							<div class="betCell">
								<span>{bet.bet} Coins</span>
							</div>
							<div class="ratioCell" style="background-color: {getRatioColor(bet.ratio)}">
								{#if bet.ratio}
									<span>x{bet.ratio}</span>
								{:else}
									<div class="rect"></div>
								{/if}
							</div>
							<div class="resultCell">
								{#if bet.result}
									<span style="color: {getResultColor(bet.result)}">{bet.result} Coins</span>
								{:else}
									<div class="rect"></div>
								{/if}
							</div>
						</div>
						{/each}
					</div>
				</div>
				{/if}
			</div>
			<div class="rightBlock">
				<div class="lastRatio">
					{#each crushRatios as ratio}
					<div class="cellRatio" style="background-color: {getRatioColor(ratio.ratio)}">
						<span>x{ratio.ratio}</span>
					</div>
					{/each}
					<div class="shadow"></div>
				</div>
				<div class="game">
					<img src={getImageSrc('nightBackground')} alt="" />
					<div class="gameWindow">
						<div class="currentRatio">
							<div class="xBlock">
								<span>x</span>
							</div>
							<span>{currentRatio}</span>
						</div>
						<div class="gameProcess">
							<canvas class="trajectoryCanvas"></canvas>
							<img class="playerCharacter" src={getImageSrc('player')} alt="" />
						</div>
					</div>
				</div>
				<div class="makingBets">
					<div class="makingBet">
						<div class="autoStroke">
							<div class="autoStrokeBlock">
								<div class="autoStrokeCell" class:active={firstAutoBet}>
									<div class="autoStrokeMarkBlock" on:click={toggleFirstAutoBet}>
										<div class="autoStrokeMark"></div>
									</div>
									<span>Автоставка</span>
								</div>
								<div class="autoStrokeCell" class:active={firstAutoOutput}>
									<div class="autoStrokeMarkBlock" on:click={toggleFirstAutoOutput}>
										<div class="autoStrokeMark"></div>
									</div>
									<span>Автовывод</span>
								</div>
							</div>
							<div class="inputRatio">
								<input type="number" placeholder="0.00" bind:value={firstAutoRatio} />
							</div>
						</div>
						<div class="betBlock">
							<div class="betRegular">
								<div class="topRegular">
									<div class="changeBlock" on:click={() => changeBetSum('firstBetSum', -1)}>
										<span>-</span>
									</div>
									<div class="valueBlock">
										<input type="number" placeholder="0" bind:value={firstBetSum} />
										<div class="coinsBlock">
											<span>coins</span>
										</div>
									</div>
									<div class="changeBlock" on:click={() => changeBetSum('firstBetSum', 1)}>
										<span>+</span>
									</div>
								</div>
								<div class="bottomRegular">
									<div class="plusCell" on:click={() => changeBetSum('firstBetSum', 50)}>
										<span>+50</span>
									</div>
									<div class="plusCell" on:click={() => changeBetSum('firstBetSum', 100)}	>
										<span>+100</span>
									</div>
									<div class="plusCell" on:click={() => changeBetSum('firstBetSum', 200)}>
										<span>+200</span>
									</div>
									<div class="plusCell" on:click={() => changeBetSum('firstBetSum', 500)}>
										<span>+500</span>
									</div>
								</div>
							</div>
							<div class="betButtonBlock">
								<div class="betButton">
									<div class="betButtonWrapper" on:click={() => sendBet('firstBetSum')}>
										<span>СТАВКА</span>
									</div>
								</div>
								<div class="rect"></div>
							</div>
						</div>
					</div>
					<div class="makingBet">
						<div class="autoStroke">
							<div class="autoStrokeBlock">
								<div class="autoStrokeCell" class:active={secondAutoBet}>
									<div class="autoStrokeMarkBlock" on:click={toggleSecondAutoBet}>
										<div class="autoStrokeMark"></div>
									</div>
									<span>Автоставка</span>
								</div>
								<div class="autoStrokeCell" class:active={secondAutoOutput}>
									<div class="autoStrokeMarkBlock" on:click={toggleSecondAutoOutput}>
										<div class="autoStrokeMark"></div>
									</div>
									<span>Автовывод</span>
								</div>
							</div>
							<div class="inputRatio">
								<input type="number" placeholder="0.00" bind:value={secondAutoRatio} />
							</div>
						</div>
						<div class="betBlock">
							<div class="betRegular">
								<div class="topRegular">
									<div class="changeBlock" on:click={() => changeBetSum('secondBetSum', -1)}>
										<span>-</span>
									</div>
									<div class="valueBlock">
										<input type="number" placeholder="0" bind:value={secondBetSum} />
										<div class="coinsBlock">
											<span>coins</span>
										</div>
									</div>
									<div class="changeBlock" on:click={() => changeBetSum('secondBetSum', 1)}>
										<span>+</span>
									</div>
								</div>
								<div class="bottomRegular">
									<div class="plusCell" on:click={() => changeBetSum('secondBetSum', 50)}>
										<span>+50</span>
									</div>
									<div class="plusCell" on:click={() => changeBetSum('secondBetSum', 100)}>
										<span>+100</span>
									</div>
									<div class="plusCell" on:click={() => changeBetSum('secondBetSum', 200)}>
										<span>+200</span>
									</div>
									<div class="plusCell" on:click={() => changeBetSum('secondBetSum', 500)}>
										<span>+500</span>
									</div>
								</div>
							</div>
							<div class="betButtonBlock">
								<div class="betButton">
									<div class="betButtonWrapper" on:click={() => sendBet('secondBetSum')}>
										<span>СТАВКА</span>
									</div>
								</div>
								<div class="rect"></div>
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>
	</div>
</div>
