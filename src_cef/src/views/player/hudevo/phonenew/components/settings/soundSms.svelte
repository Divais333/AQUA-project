<script>
	import { fade } from 'svelte/transition'
	import { executeClient, executeClientAsyncToGroup, executeClientToGroup } from '@api/rage'
	import { Loc } from '@api/localization_cef'
	export let onSelectedView

	const soundList = [
		{
			name: 'Аврора',
			url: 'cloud/sound/iphone/notify/aurora.ogg'
		},
		{
			name: 'Аккорд',
			url: 'cloud/sound/iphone/notify/chord.ogg'
		},
		{
			name: 'Бамбук',
			url: 'cloud/sound/iphone/notify/bamboo.ogg'
		},
		{
			name: 'Кружочки',
			url: 'cloud/sound/iphone/notify/circles.ogg'
		},
		{
			name: 'Успешно',
			url: 'cloud/sound/iphone/notify/complete.ogg'
		},
		{
			name: 'Приветствие',
			url: 'cloud/sound/iphone/notify/hello.ogg'
		},
		{
			name: 'Ввод',
			url: 'cloud/sound/iphone/notify/input.ogg'
		},
		{
			name: 'Ключи',
			url: 'cloud/sound/iphone/notify/keys.ogg'
		},
		{
			name: 'Нота',
			url: 'cloud/sound/iphone/notify/note.ogg'
		},
		{
			name: 'Попкорн',
			url: 'cloud/sound/iphone/notify/popcorn.ogg'
		},
		{
			name: 'Синтезатор',
			url: 'cloud/sound/iphone/notify/synth.ogg'
		},
		{
			name: 'На цыпочках',
			url: 'cloud/sound/iphone/notify/t1.ogg'
		},
		{
			name: 'Колокольчик',
			url: 'cloud/sound/iphone/notify/t2.ogg'
		}
	]
	let data = []

	soundList.forEach((ute) => {
		data.push(ute.url)
	})

	let selectIndex = 0
	let defaultIndex = 0
	const onSelectItem = (url, index) => {
		selectIndex = index

		executeClientToGroup('settings.play', url)
	}

	executeClientAsyncToGroup('settings.smsId').then((result) => {
		selectIndex = result
		defaultIndex = selectIndex
	})

	import { onDestroy } from 'svelte'
	onDestroy(() => {
		executeClient('sounds.stop', 'phoneSound')
		if (defaultIndex !== selectIndex) executeClientToGroup('settings.smsId', selectIndex)
	})
</script>

<div class="newphone__settings_flex newphone__project_padding16" in:fade>
	<div class="box-flex" on:click={() => onSelectedView(null)}>
		<div class="phoneicons-Vector-Stroke"></div>
		<div>{$Loc('PHONE-BTN-BACK')}</div>
	</div>
	<div style="margin-left: 16px">{$Loc('PHONE-SETTINGS-NOTIFICATIONS')}</div>
	<div class="box-flex"></div>
</div>
<div class="newphone__contacts_list n-p big">
	{#each soundList as item, index}
		<div class="newphone__settings_element" on:click={() => onSelectItem(item.url, index)}>
			<div class="newphone__settings_icon">
				{#if selectIndex === index}
					<div class="phoneicons-asdasd"></div>
				{/if}
			</div>
			<div class="box-between w-1">
				<div>{item.name}</div>
				<div></div>
			</div>
		</div>
	{/each}
</div>
