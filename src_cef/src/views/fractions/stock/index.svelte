<script>
	import { executeClient } from '@api/rage'
	import { otherStatsData } from '@store/account'
    import { charData } from '@store/chars';
	import './assets/sass/stock.sass'
	export let viewData
	export let visible;

	let title = '',
		style = '',
		index = 0,
		count = []

	$: {
		if (count !== JSON.parse(viewData)) {
			count = JSON.parse(viewData)
			onChange()
		}
	}
    
	let selectCharData = $charData;   

let useVisible = -1;

$: {
	if (useVisible != visible) {
		if (visible && $otherStatsData.Name/* && $otherStatsData.UUID !== selectCharData.UUID*/) {
			selectCharData = $otherStatsData;
		} else if (visible && !$otherStatsData.Name && selectCharData !== $charData) {
			selectCharData = $charData;
		} else if (!visible && $otherStatsData.Name) {
			selectCharData = $charData;
			window.accountStore.otherStatsData ('{}');
		}
		useVisible = visible;
	}
}

	const leftHandle = () => {
		index--
		if (index < 0) index = 5
		onChange()
	}

	const rightHandle = () => {
		index++
		if (index > 5) index = 0
		onChange()
	}

	const onChange = () => {
	switch (index) {
		case 0:
			style = 'cash'
			title = 'Деньги'
			break
		case 1:
			style = 'healkit'
			title = 'Аптечка'
			break
		case 2:
			style = 'weed'
			title = 'Наркотики'
			break
		case 3:
			style = 'weapons'
			title = 'Оружейные материалы'
			break
		case 4:
			style = 'cash'
			title = 'Донат'
			break
		case 5:
			style = 'weaponsstock'
			title = 'Оружейный склад'
			break
	}
}




	const takeHandle = () => {
		executeClient('stockTake', index)
	}

	const putHandle = () => {
		executeClient('stockPut', index)
	}

	const exitHandle = () => {
		executeClient('stockExit')
	}
</script>

<div id="stock">
	<div class="stock module_stock">
		<div class="mod">
			<div class="arrows left icon-arrow" on:click={leftHandle} />
			<div class="contain">
				<div class="icon-block">
					<div class={'ic ' + style} />
				</div>
				<div class="title">{title}</div>
			</div>
			<div class="arrows icon-arrow" on:click={rightHandle} />
		</div>
		<div class="button">
			<div id="take" class="btn green" on:click={takeHandle}>
				{'Взять'}
			</div>
			<div id="put" class="btn red" on:click={putHandle}>
				{'Положить'}
			</div>
		</div>
		<div class="count">
			<div class="gray">{'Всего'}:</div>
			<div class="white">{count[index]}</div>
		</div>
		<div class="button bottom">
			<div id="exit" class="exit btn red" on:click={exitHandle}>
				{'Выход'}
			</div>
		</div>
	</div>
</div>
