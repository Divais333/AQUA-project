<script>
	import { currentPage } from '../../../stores'
	import { Loc } from '@api/localization_cef'

	export let onSelectedViewHouse

	import { addListernEvent, hasJsonStructure } from '@api/functions'
	import { executeClient, executeClientAsyncToGroup, executeClientToGroup } from '@api/rage'

	let houseFurnitures = []
	const updateData = () => {
		executeClientAsyncToGroup('house.houseFurnitures').then((result) => {
			if (hasJsonStructure(result)) houseFurnitures = JSON.parse(result)
		})
	}

	updateData()
	addListernEvent('phoneHouseUpdate', updateData)
	let selectedFurniture = null
	const onSelectedFurniture = (item) => (selectedFurniture = item)

	const onFurnitureBuy = (type) => {
		if (!window.loaderData.delay('onFurnitureBuy', 1)) return

		const index = selectedFurniture
		selectedFurniture = null

		executeClientToGroup('house.fUse', houseFurnitures[index].Id, type)

		if (type == 0) {
			houseFurnitures.splice(index, 1)
			houseFurnitures = houseFurnitures
		}
	}

	const setPoint = () => {
		executeClient('gps.name', 'Мебельный магазин')
		executeClientToGroup('close')
	}
</script>

{#if selectedFurniture === null}
	<div class="newphone__rent_list">
		{#if houseFurnitures && typeof houseFurnitures === 'object' && houseFurnitures.length > 0}
			{#each houseFurnitures as furniture, index}
				<div class="newphone__rent_none hover" on:click={() => onSelectedFurniture(index)}>
					<div class="box-column">
						<div class="box-flex">
							<div class="violet">{$Loc('IPAD-HOUSE-FURNITURE')}</div>
						</div>
						<div class="gray">{furniture.Name}</div>
					</div>
					<div class="newphone__rent_noneimage heal" style="background-image: url({document.cloud + `inventoryItems/furniture/${furniture.Model}.png`});"></div>
				</div>
			{/each}
		{:else}
			<div class="newphone__rent_none">
				<div class="box-column">
					<div class="violet mb-4">{$Loc('IPAD-HOUSE-NO-FURNITURE')}</div>
					<div class="gray">
						{$Loc('IPAD-HOUSE-FURNITURE-HINT')}
					</div>
				</div>
				<div class="newphone__rent_noneimage"></div>
			</div>
			<div class="newphone__project_button property" on:click={setPoint}>
				{$Loc('IPAD-HOUSE-HOW-TO-GET')}?
			</div>
			<div class="newphone__project_button property" on:click={() => currentPage.set('taxi')}>
				{$Loc('IPAD-HOUSE-CALL-TAXI')}
			</div>
		{/if}
		<div class="violet box-center m-top10" on:click={() => onSelectedViewHouse('Menu')}>
			{$Loc('IPAD-HOUSE-BACK')}
		</div>
	</div>
{:else}
	<div class="newphone__rent_list">
		<div class="newphone__rent_none hover">
			<div class="box-column">
				<div class="box-flex">
					<div class="violet">{$Loc('IPAD-HOUSE-FURNITURE')}</div>
				</div>
				<div class="gray">{houseFurnitures[selectedFurniture].Name}</div>
			</div>
			<div
				class="newphone__rent_noneimage heal"
				style="background-image: url({document.cloud + `inventoryItems/furniture/${houseFurnitures[selectedFurniture].Model}.png`});"
			></div>
		</div>

		<div
			class="newphone__project_button"
			on:click={() => onFurnitureBuy(1)}
			class:auction={!houseFurnitures[selectedFurniture].IsSet}
			class:property={houseFurnitures[selectedFurniture].IsSet}
		>
			{!houseFurnitures[selectedFurniture].IsSet ? $Loc('IPAD-HOUSE-INSTALL') : $Loc('IPAD-HOUSE-REMOVE')}
		</div>
		<div class="newphone__project_button" on:click={() => onFurnitureBuy(0)}>
			{$Loc('IPAD-HOUSE-SELL')}
		</div>
		<div class="violet box-center m-top10" on:click={() => onSelectedFurniture(null)}>
			{$Loc('IPAD-HOUSE-BACK')}
		</div>
	</div>
{/if}
