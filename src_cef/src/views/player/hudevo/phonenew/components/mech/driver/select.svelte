<script>
	import { executeClient, executeClientToGroup } from '@api/rage'
	import { Loc } from '@api/localization_cef'
	export let closeMenu

	export let selectMech

	const onStartPoint = () => {
		executeClient('createWaypoint', selectMech.pos.x, selectMech.pos.y)
		executeClientToGroup('close')
	}

	const onCancelOrder = () => {
		if (!window.loaderData.delay('mechjob.onCancelOrder', 2)) return

		executeClientToGroup('mechjob.cancel')
	}
	import { fade } from 'svelte/transition'
</script>

<div in:fade class="box-100">
	<div class="box-between newphone__project_padding20">
		<div class="newphone__maps_header">{$Loc('PHONE-MECH-ACTIVE-ORDERS')}</div>
		<div class="phoneicons-add1" on:click={closeMenu}></div>
	</div>

	<div class="newphone__maps_list">
		<div class="box-flex" style="width: 100%">
			<div class="newmphone__maps_circle"><div class="newmphone__maps_circle2"></div></div>
			<div class="newphone__maps_column">
				<div class="newphone__column_title">{selectMech.aStreet}</div>
				<div class="newphone__column_subtitle">{selectMech.aArea}</div>
			</div>
		</div>
		<div class="newphone__maps_title">{$Loc('PHONE-MECH-ROUTE-BUILT')}</div>
		<div class="newphone__maps_subtitle">
			{$Loc('PHONE-MECH-ROUTE-DESC')}
		</div>
		<div class="newphone__project_button mt-0" on:click={onStartPoint}>
			{$Loc('PHONE-MECH-SHOW-MAP')}
		</div>
		<div class="newphone__project_button mt-0" on:click={onCancelOrder}>
			{$Loc('PHONE-MECH-CANCEL-ORDER')}
		</div>
	</div>
</div>
