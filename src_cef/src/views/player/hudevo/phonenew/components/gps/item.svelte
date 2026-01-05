<script>
	import { executeClientAsyncToGroup, executeClientToGroup, executeClient } from '@api/rage'
	export let updateHeightMap

	export let selectedCategory
	export let selectedList
	export let setPosition

	export let closeMenu
	import { Loc } from '@api/localization_cef'

	let data = {}

	executeClientAsyncToGroup('gps.getItem', {
		index: selectedCategory,
		id: selectedList
	}).then((result) => {
		if (result && typeof result === 'string') {
			data = JSON.parse(result)

			setPosition(data.pos)

			updateHeightMap()
		}
	})

	const onStartPoint = () => {
		let point = {}

		point.name = data.name
		point.x = data.pos.x
		point.y = data.pos.y

		//executeClient ("gps.setPoint", JSON.stringify(point));

		executeClient('createWaypoint', data.pos.x, data.pos.y)
		executeClientToGroup('close')
	}
	import { fade } from 'svelte/transition'
</script>

<div class="box-between newphone__project_padding20" in:fade>
	<div class="newphone__maps_header">{$Loc('PHONE-GPS-CATEGORIES')}</div>
	<div class="phoneicons-add1" on:click={closeMenu}></div>
</div>

<div class="newphone__maps_list" in:fade>
	<div class="newphone__maps_selected">
		<div class="newphone__maps_square">
			<div class="phoneicons-{data.icon} newphone__maps_elementicon"></div>
		</div>
		<div class="box-column" on:click={onStartPoint}>
			<div class="newphone__maps_headertitle">{data.name}</div>
			<div class="newphone__maps_headersubtitle">{data.dist} м.</div>
		</div>
		<div class="phoneicons-Button newphone__chevron-back"></div>
	</div>
	<div class="newphone__maps_title">{$Loc('PHONE-GPS-ROUTE-BUILT')}</div>
	<div class="newphone__maps_subtitle">
		{$Loc('PHONE-GPS-ROUTE-DESC')}
	</div>
	<div class="newphone__project_button" on:click={onStartPoint}>
		{$Loc('PHONE-GPS-FORWARD')}!
	</div>
</div>
