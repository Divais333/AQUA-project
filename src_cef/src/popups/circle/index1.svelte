<script>
	import './assets/css/iconscircle.css'
	import './assets/css/circle.sass'
	import { executeClient } from '@api/rage'
	import keys from '@store/keys'
	import { Loc } from '@api/localization_cef'
	export let popupData

	$: if (popupData && typeof popupData === 'string') popupData = JSON.parse(popupData)

	const updateCategory = (json) => {
		popupData = JSON.parse(json)
	}
	window.events.addEvent('cef.circle.updateCategory', updateCategory)
//    executeClient('sounds.playInterface', 'inventory/popin', 0.05)
	import { onDestroy } from 'svelte'

	onDestroy(() => {
		window.events.removeEvent('cef.circle.updateCategory', updateCategory)
//		executeClient('sounds.playInterface', 'inventory/popout', 0.05)
	})

	const prefix = 'circle-'

	let hovered = false
	const OnHovered = () => {
		hovered = true
	}

	const OnLeaved = () => {
		hovered = false
		executeClient('sounds.playInterface', 'inventory/popout', 0.05)
	}

	const onCircleClick = (func, index = 0) => {
		if (func === 'back' && hovered) return
		executeClient('client.circle.select', func, index)
		executeClient('sounds.playInterface', 'inventory/popclick', 0.05)
	}

	const ontest = (index, max) => {
		switch (max) {
			case 1:
				return 1
			case 2:
				switch (index) {
					case 0:
						return 1
					case 1:
						return 5
				}
				return
			case 3:
				switch (index) {
					case 0:
						return 1
					case 1:
						return 3
					case 2:
						return 5
				}
				return
			case 4:
				switch (index) {
					case 0:
						return 1
					case 1:
						return 3
					case 2:
						return 5
					case 3:
						return 7
				}
				return
			case 5:
				switch (index) {
					case 0:
						return 1
					case 1:
						return 2
					case 2:
						return 4
					case 3:
						return 6
					case 4:
						return 8
				}
				return
			case 6:
				switch (index) {
					case 0:
						return 1
					case 1:
						return 2
					case 2:
						return 4
					case 3:
						return 5
					case 4:
						return 6
					case 5:
						return 8
				}
				return
		}
		return index + 1
	}

	const defaultCircle__closeWidth = 280
	const defaultCircle__closeHeight = 280

	const initCircle = (node) => {
		node = node.getBoundingClientRect()
		if (node) {
			const percentWidth = (node.width * 100) / defaultCircle__closeWidth / 100
			const percentHeight = (node.height * 100) / defaultCircle__closeHeight / 100
			executeClient('client.circle.initCircle', percentWidth, percentHeight)
			executeClient('sounds.playInterface', 'inventory/popin', 0.05)
		}
	}

	const handleKeyUp = (event) => {
		const { keyCode } = event

		for (let i = 0; i < 8; i++) {
			if (49 + i == keyCode) {
				onCircleClick(popupData[i].func, popupData[i].index)
				return
			}
		}
	}

	const handleKeyDown = (event) => {
		const { keyCode } = event

		if (keyCode === $keys[31]) return onCircleClick('back')
	}
</script>

<svelte:window on:keydown={handleKeyDown} on:keyup={handleKeyUp} on:click={() => onCircleClick('back')} />

<div class="blackout-1" />
<div class="blackout-2" />

<div class="circle">
	<div class="circle__close" class:active={hovered} use:initCircle>
		<div class="circle__image"></div>
	</div>
	<div class="center">
		{#each popupData as data, index}
			<li
				on:keypress={() => {}}
				on:click={() => onCircleClick(data.func, data.index)}
				on:mouseenter={() => OnHovered()}
				on:mouseleave={() => OnLeaved()}
				class="contents child{ontest(index, popupData.length)}"
			>
				<span class="icons-circle {prefix}{data.func}" />
				<div>{ $Loc(data.name) }</div>
				<div class="contents__index">{index + 1}</div>
			</li>
		{/each}
	</div>
</div>
