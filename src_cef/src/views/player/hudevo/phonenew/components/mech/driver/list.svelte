<script>
	import { format } from '@api/formatter'
	import { Loc } from '@api/localization_cef'
	import { executeClientToGroup, executeClientAsyncToGroup } from '@api/rage'
	export let closeMenu
	export let onSelectItem

	let listData = []
	const updateData = () => {
		executeClientAsyncToGroup('mechjob.getList').then((result) => {
			if (result && typeof result === 'string') listData = JSON.parse(result)
		})
	}
	updateData()
	import { addListernEvent } from '@api/functions'
	addListernEvent('phone.mechjob.update', updateData)

	const onTakeOrder = (id) => {
		if (!window.loaderData.delay('mechjob.onTakeOrder', 2)) return

		executeClientToGroup('mechjob.take', id)
	}
	import { fade } from 'svelte/transition'
</script>

<div in:fade class="box-100">
	<div class="box-between newphone__project_padding20">
		<div class="newphone__maps_header">{$Loc('PHONE-MECH-ACTIVE-ORDERS')}</div>
		<div class="phoneicons-add1" on:click={closeMenu}></div>
	</div>

	<div class="newphone__maps_list newphone__maps_clients">
		{#if listData && typeof listData === 'object' && listData.length > 0}
			{#each listData as order}
				<div class="newphone__maps_client">
					<div class="box-between">
						<div class="box-column">
							<div class="box-flex">
								<div class="newmphone__client_circle mech"></div>
								<div>{order.area}</div>
							</div>
							<div class="gray">
								{$Loc('PHONE-MECH-DISTANCE')}
								{order.dist}
								{$Loc('PHONE-MECH-METERS')}.
							</div>
							<div>
								{$Loc('PHONE-MECH-CLIENT')}:
								<span class="violet">{order.name}</span>
							</div>
							<!--<div>Вы получите: <span class="green">${format("money", order.price)}</span></div>-->
						</div>
						<div class="phoneicons-Button newphone__chevron-back"></div>
					</div>
					<div class="newphone__client_button" on:click={() => onTakeOrder(order.id)}>
						{$Loc('PHONE-MECH-TAKE-ORDER')}
					</div>
				</div>
			{/each}
		{:else}
			<div class="newphone__forbes_anon newphone__project_padding20">
				<div class="newphone__forbes_hidden noneelements"></div>
				<div class="gray">
					{$Loc('PHONE-MECH-NO-ORDERS')}
				</div>
			</div>
		{/if}
	</div>
</div>
