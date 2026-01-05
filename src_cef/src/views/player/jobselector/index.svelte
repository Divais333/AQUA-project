<script>
	import { executeClient } from '@api/rage'
	import { charLVL, charWorkID } from '@store/chars'

	import './styles/main.sass'
	import { hasJsonStructure } from '@api/functions'

	export let viewData

	if (hasJsonStructure(viewData)) viewData = JSON.parse(viewData)

	let list = [
		{ class: 'electrician', name: 'Электрик', level: 0, jobid: 1 },
		{ class: 'deliveryman', name: 'Почтальон', level: 0, jobid: 2 },
		{ class: 'taxi', name: 'Таксист', level: 0, jobid: 3 },
		{ class: 'bus', name: 'Водитель автобуса', level: 0, jobid: 4 },
		{ class: 'lawnmower', name: 'Газонокосильщик',level: 0, jobid: 5},
		{ class: 'trucker', name: 'Развозчик продуктов', level: 1, jobid: 6 },
		{ class: 'collector', name: 'Инкассатор', level: 1, jobid: 7 },
		{ class: 'automechanic', name: 'Автомеханик', level: 0, jobid: 8 },
		{ class: 'truckertrailer', name: 'Дальнобольщик', level: 0, jobid: 9 },
		{ class: 'driver', name: 'Дайвер', level: 0, jobid: 10 },
	]

	const selectJob = (selectedjob) => {
		if (selectedjob == -1) executeClient('selectJob', selectedjob)
		if (viewData[selectedjob] <= $charLVL) executeClient('selectJob', selectedjob)
	}

	const closeJobMenu = () => {
		executeClient('closeJobMenu')
	}

	const onKeyUp = (event) => {
		const { keyCode } = event

		if (keyCode == 27) closeJobMenu()
	}
</script>

<svelte:window on:keyup={onKeyUp} />

<div id="jobselector">
	<div class="jobselector">
		<div class="jobselector__title">
			Агенство <span class="jobselector__subtext">трудоустройства</span>
		</div>
		<div class="jobselector__subtitle">Выберите нужную вам проффесию и начинайте зарабатывать!</div>

		<div class="jobselector__select">
			{#each list as job, index}
				<div key={index} class="jobselector__select_items">
					<div class={'jobselector__select_item ' + job.class}>
						{#if viewData[job.jobid] <= $charLVL}
							<div class={'jobselector__select_item_available ' + job.class + '_title_available'}>Доступно</div>
						{:else}
							<div class={'jobselector__select_item_available ' + job.class + '_title_unavailable'}>Не доступно</div>
						{/if}

						<div class={'jobselector__select_item_image ' + job.class + '_image'} />

						<div class="jobselector__select_item_title">
							{job.name}
						</div>
					</div>

					{#if job.jobid == $charWorkID}
						<div class:disable={viewData[job.jobid] > $charLVL} class="jobselector__select_button" on:keypress={() => {}} on:click={() => selectJob(-1)}>Уволится</div>
					{:else}
						<div class:disable={viewData[job.jobid] > $charLVL} class="jobselector__select_button" on:keypress={() => {}} on:click={() => selectJob(job.jobid)}>
							Устроиться
						</div>
					{/if}
				</div>
			{/each}
		</div>

		<div class="jobselector__exit" on:keypress={() => {}} on:click={closeJobMenu}>
			<div class="jobselector__exit_button">ESC</div>
			<div class="jobselector__exit_text">{'Закрыть'}</div>
		</div>
	</div>
</div>
