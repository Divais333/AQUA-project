<script>
	import { fly, fade, scale } from 'svelte/transition'
	import { addListernEvent } from '@api/functions'
	import './exo-style.css'

	let visible = false,
		subTitle,
		title,
		desc,
		image
	// let visible = true,
	// 	subTitle = 'Admin ',
	// 	title = 'Halloween Event',
	// 	desc = 'The event will start at 19:00 to enter type /mp in the chat!',
	// 	image

	addListernEvent('hud.event', (_visible, _subTitle, _title, _desc, _image) => {
		if (_visible) {
			subTitle = _subTitle
			title = _title
			desc = _desc
			image = _image
		}
		visible = _visible
	})
</script>

{#if visible}
	<div class="containerano">
		<div class="contentareaano" in:fly={{ y: -50, duration: 500 }} out:fly={{ y: -50, duration: 250 }}>
			<h6>{subTitle}</h6>
			<h3>{title}</h3>
			<h1>{desc}</h1>
		</div>
	</div>
{/if}
