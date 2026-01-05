<script>
	import './css/main.sass'
	import { executeClient } from '@api/rage'
	import { format } from '@api/formatter'
	import { serverDateTime } from '@store/server'
	import { TimeFormat } from '@api/moment'

	import { charMoney } from '@store/chars'
	export let viewData
	let bet = viewData,
		betWin = 0,
		time = 0

	window.events.addEvent('cef.roullete.time', (value) => {
		time = value
	})
	window.events.addEvent('cef.roullete.bet', (value) => {
		bet = value
	})
	window.events.addEvent('cef.roullete.betWin', (value) => {
		betWin = value
	})
	import { onDestroy } from 'svelte'
	onDestroy(() => {
		window.events.removeEvent('cef.roullete.time', (value) => {
			time = value
		})
		window.events.removeEvent('cef.roullete.bet', (value) => {
			bet = value
		})
		window.events.removeEvent('cef.roullete.betWin', (value) => {
			betWin = value
		})
	})
</script>

<div id="roulette">
	<div class="header">
		<div class="item balance">
			<span>БАЛАНС</span>
			<span>${format('money', $charMoney)}</span>
		</div>
		<div class="item timer">
			<span>Осталось до начала</span>
			<span>00:{time < 10 ? '0' + time : time}</span>
		</div>
		<div class="item balance">
			<span>Ставка</span>
			<span>${format('money', bet)}</span>
		</div>
	</div>
	<div class="hints">
		<div class="hint clickable">
			<div class="icon close" />
			<div class="text">Закрыть</div>
		</div>
		<div class="hint">
			<div class="icon">ЛКМ</div>
			<div class="text">Поставить</div>
		</div>
		<div class="hint">
			<div class="icon">ПКМ</div>
			<div class="text">Убрать</div>
		</div>
		<div class="hint">
			<div class="icon">⟵</div>
			<div class="text">Уменьшить ставку</div>
		</div>
		<div class="hint">
			<div class="icon">⟶</div>
			<div class="text">Увеличить ставку</div>
		</div>
		<div class="hint">
			<div class="icon">H</div>
			<div class="text">Камера</div>
		</div>
	</div>
</div>
