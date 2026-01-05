<script>
	import { executeClient } from '@api/rage'
	import './css/main.scss'
	import { selected, reportsData, text } from './index'
	import { onDestroy } from 'svelte'

	let reports = [],
		answer = $text

	onDestroy(() => {
		text.set(answer)
	})

	reportsData.subscribe((value) => {
		reports = value
	})

	const func = (funcName) => {
		const report = $selected
		if (!report) return
		executeClient('funcreport', report.id, funcName)
	}

	let antiSpam = new Date().getTime()
	const onSelectReport = (report, index) => {
		if (report.blocked) return
		else if ($selected) return
		else if (new Date().getTime() - antiSpam < 500) return
		antiSpam = new Date().getTime()

		selected.set(report)
		//if (index != undefined && reports[index]) {
		//    reports[index].blocked = true;
		//    reports[index].blockedBy = $charName;
		//}
		executeClient('takereport', report.id)
	}

	const onSendAnswer = (report) => {
		if (!report) return
		else if (!answer) return

		executeClient('sendreport', report.id, answer)
		selected.set(false)
		answer = ''
	}

	const onReturnReport = (report) => {
		if (!report) return

		//const index = reports.findIndex(r => r.id == report.id);
		//if (index != undefined && reports[index]) {
		//    reports[index].blocked = false;
		//    reports[index].blockedBy = "";
		//}
		executeClient('takereport', report.id)
		selected.set(false)
		answer = ''
	}

	const exitReport = () => {
		executeClient('exitreport')
	}

	const onKeyBan = (e) => {
		if (event.key === 'Enter') {
			event.preventDefault()
		}
	}
</script>

<div class="reports-wrapper">
	<div class="content">
		<div class="reports">
			<div class="title">Репорты</div>
			<div class="reports-list">
				<div class="wrap">
					{#each reports as report, index}
						<div class="report {report.id === $selected?.id ? 'active' : ''}" on:keypress={() => {}} on:click={(e) => onSelectReport(report, index)}>
							<div class="id">Задача #{report.id}</div>
							<div class="author">{report.author}</div>
							<div class="text">{report.text}</div>
						</div>
					{/each}
				</div>
			</div>
		</div>
		{#if $selected}
			<div class="answers-templates">
				<div class="answers">
					<div class="title">Ответы</div>
					<div class="report active">
						<div class="id">Задача #{$selected.id}</div>
						<div class="author">{$selected.author}</div>
						<div class="text">{$selected.text}</div>
					</div>
					<div class="answer">
						<textarea ref="answerBox" bind:value={answer} onKeyPress={(e) => onKeyBan(e)} rows="14" cols="30" wrap="soft" placeholder="ОТВЕТИТЬ" />
						<div class="buttons">
							<div class="button reply" on:keypress={() => {}} on:click={(e) => onSendAnswer($selected)}>Ответить</div>
							<div class="button back" on:keypress={() => {}} on:click={(e) => onReturnReport($selected)}>Вернуть</div>
						</div>
						<div class="commands">
							<button class="buttonone min" on:keypress={() => {}} on:click={(e) => func('tp')}>tp</button>
							<button class="buttonone min" on:keypress={() => {}} on:click={(e) => func('metp')}>metp</button>
							<button class="buttonone min" on:keypress={() => {}} on:click={(e) => func('sp')}>sp</button>
							<button class="buttonone min" on:keypress={() => {}} on:click={(e) => func('stats')}>stats</button>
							<button class="buttonone min" on:keypress={() => {}} on:click={(e) => func('kill')}>kill</button>
							<button class="buttonone sr" on:keypress={() => {}} on:click={(e) => func('ptime')}>ptime</button>
							<button class="buttonone sr" on:keypress={() => {}} on:click={(e) => func('checkdim')}>checkdim</button>
							<button class="buttonone sr" on:keypress={() => {}} on:click={(e) => func('nhistory')}>nhistory</button>
						</div>
					</div>
				</div>
				<div class="templates">
					<div class="title">Шаблоны</div>
				</div>
			</div>
		{/if}
	</div>
	<div class="close absolute" on:keypress={() => {}} on:click={exitReport}>
		<div class="square" />
		<div class="text">{'Закрыть'}</div>
	</div>
</div>
