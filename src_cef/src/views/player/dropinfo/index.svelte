<script>
	import './main.sass'

	export let viewData

	if (!viewData) viewData = false

	let isUpdateType = viewData

	import { executeClient } from '@api/rage'

	const HandleKeyUp = (event) => {
		const { keyCode } = event

		switch (keyCode) {
			case 9:
				UpdateType()
				break
			case 13:
				onEnter()
				break
			case 27:
				onClose()
				break
		}
	}

	const UpdateType = () => {
		if (isUpdateType) return
		viewData = !viewData
		executeClient('client.dropinfo.updateType', viewData)
	}
	const onEnter = () => {
		executeClient('client.dropinfo.enter')
	}
	const onClose = () => {
		executeClient('client.dropinfo.close')
	}
</script>

<svelte:window on:keyup={HandleKeyUp} />

<div id="dropinfo">
	<div class="dropinfo">
		{#if !viewData}
			<div class="dropinfo__exit" on:keypress={() => {}} on:click={onEnter}>
				<div class="dropinfo__exit_button">{'ЛКМ'}</div>
				<div class="dropinfo__exit_text">{'Поставить'}</div>
			</div>
			<div class="dropinfo__exit">
				<div class="dropinfo__exit_button">{'ПКМ'}</div>
				<div class="dropinfo__exit_text">{'Отменить'}</div>
			</div>
		{:else}
			<div class="dropinfo__exit" on:keypress={() => {}} on:click={onEnter}>
				<div class="dropinfo__exit_button">ENTER</div>
				<div class="dropinfo__exit_text">{'Поставить'}</div>
			</div>
			<div class="dropinfo__exit">
				<div class="dropinfo__exit_button">{'Пробел'}</div>
				<div class="dropinfo__exit_text">{'Свободный режим'}</div>
			</div>
			<div class="dropinfo__exit" on:keypress={() => {}} on:click={onClose}>
				<div class="dropinfo__exit_button">ESC</div>
				<div class="dropinfo__exit_text">{'Отменить'}</div>
			</div>
			<div class="dropinfo__exit">
				<div class="dropinfo__exit_button">{'ПКМ'}</div>
				<div class="dropinfo__exit_text">{'Сменить режим'}</div>
			</div>
		{/if}
		{#if !isUpdateType}
			<div class="dropinfo__exit" on:keypress={() => {}} on:click={UpdateType}>
				<div class="dropinfo__exit_button">TAB</div>
				<div class="dropinfo__exit_text">
					{'Сменить режим редактирования'}
				</div>
			</div>
		{/if}
		<div class="dropinfo__exit">
			<div class="dropinfo__exit_button">V</div>
			<div class="dropinfo__exit_text">{'Позиция камеры'}</div>
		</div>
	</div>
</div>
