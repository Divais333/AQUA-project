<script>
	import { executeClient } from '@api/rage'
	import { format } from '@api/formatter'
	import { charMoney } from '@store/chars'
	import './css/main.sass'
	import { serverDateTime } from '@store/server'
	import { TimeFormat } from '@api/moment'
	export let viewData

	let value = '50',
		bet = 0,
		betWin = 0,
		isBet = viewData.isBet,
		isBtn = viewData.isBtn,
		btnDouble = viewData.btnDouble,
		btnSplit = viewData.btnSplit,
		time = 0,
		btnExit = 1,
		betMax = viewData.betMax

	const onBet = (type) => {
		if (!isBet) return
		switch (type) {
			case 0:
				value = value * 2
				break
			case 1:
				value = value * 5
				break
			case 2:
				value = Math.round(value / 2)
				break
			case 3:
				value = Math.round(value / 4)
				break
			case 4:
				value = betMax
				break
		}
		if (Number(value) > Number($charMoney)) value = $charMoney
		if (Number(value) > Number(betMax)) value = betMax
	}

	const onSetBet = () => {
		if (!isBet) return
		else if (Number(value) > Number($charMoney)) {
			value = $charMoney
			window.notificationAdd(4, 9, `У Вас нет столько денег!`, 3000)
			return
		} else if (Number(value) < 250000) {
			value = 250000
			window.notificationAdd(4, 9, `Минимальная ставка составляет $${format('money', 50)}`, 3000)
			return
		} else if (Number(value) > Number(betMax)) {
			value = betMax
			window.notificationAdd(4, 9, `Максимальная ставка на данном столе составляет $${format('money', betMax)}`, 3000)
			return
		}
		executeClient('client.blackjack.setBet', Number(value))
		isBet = false
		time = 0
		bet = Number(value)
	}

	const onExit = () => {
		if (!btnExit) return
		executeClient('client.blackjack.exit')
		isBtn = false
		time = 0
	}

	const onBtn = (text) => {
		if (!isBtn) return
		executeClient('client.blackjack.btn', text)
		isBtn = false
		time = 0
	}

	const BtnInfo = (_isBet, _isBtn, _btnDouble, _btnSplit) => {
		isBet = _isBet
		isBtn = _isBtn
		btnDouble = _btnDouble
		btnSplit = _btnSplit
	}

	const Time = (Time) => {
		time = Time
	}

	window.events.addEvent('cef.blackjack.btn', BtnInfo)
	window.events.addEvent('cef.blackjack.time', Time)
	window.events.addEvent('cef.blackjack.btnExit', (type, debug) => {
		btnExit = type
	})
	window.events.addEvent('cef.blackjack.bet', (value) => {
		bet = value
	})
	window.events.addEvent('cef.blackjack.betWin', (value) => {
		betWin = value
	})

	import { onDestroy } from 'svelte'
	onDestroy(() => {
		window.events.removeEvent('cef.blackjack.btn', BtnInfo)
		window.events.removeEvent('cef.blackjack.time', Time)
		window.events.removeEvent('cef.blackjack.btnExit', (type, debug) => {
			btnExit = type
		})
		window.events.removeEvent('cef.blackjack.bet', (value) => {
			bet = value
		})
		window.events.removeEvent('cef.blackjack.betWin', (value) => {
			betWin = value
		})
	})
	const onHandleInput = (text) => {
		text = Math.round(text.replace(/\D+/g, ''))
		if (text < 1) text = 1
		else if (text > 250000000) text = 250000000

		value = text
	}
</script>

<div id="blackjack">
	<div class="header">
		<div class="item bet">
			<span>Ставка</span>
			<span>${format('money', value)}</span>
		</div>
		<div class="item jackpot">
			<span>Blackjack</span>
			<span>{time} {'секунд'}.</span>
		</div>
		<div class="item balance">
			<span>Баланс</span>
			<span>${format('money', $charMoney)}</span>
		</div>
	</div>
	<div class="bet">
		<input type="number" bind:value on:input={(event) => onHandleInput(event.target.value)} placeholder="Кол-во для ставки" maxLength="5" disabled={!isBet} />
		<button on:keypress={() => {}} on:click={onSetBet} style="opacity: {isBet ? 1 : '0.65'}">Сделать ставку</button>
	</div>
	{#if isBtn === 1}
		<div class="controls">
			<div class="row">
				<div class="control blue" on:keypress={() => {}} on:click={() => onBtn('hit')}>
					{'Взять'}
				</div>
				<div class="control orange" on:keypress={() => {}} on:click={() => onBtn('stand')}>
					{'Оставить'}
				</div>
			</div>
			<div class="row">
				{#if btnDouble != 0 && bet <= $charMoney}<div class="control turquoise" on:keypress={() => {}} on:click={() => onBtn('double')}>
						{'Удвоить'}
					</div>{/if}
				{#if btnSplit != 0 && bet <= $charMoney}<div class="control grey" on:keypress={() => {}} on:click={() => onBtn('split')}>
						{'Разделить'}
					</div>{/if}
			</div>
		</div>
	{/if}
	<div class="close">
		<div class="square" />
		<div class="text" on:keypress={() => {}} on:click={onExit}>{'Закрыть'}</div>
	</div>
</div>
