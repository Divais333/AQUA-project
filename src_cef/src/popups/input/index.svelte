<script>
	//    import { translateText } from 'lang'
	import { Loc } from '@api/localization_cef'
	import { executeClient } from '@api/rage'
	// import './main.sass'
	// import './main.css'
	import './style.css'
	import { fly } from 'svelte/transition'
	import exologo from './assets/logotype1.svg'

	export let popupData

	let title = popupData.title,
		plholder = popupData.plholder,
		input = '',
		len = popupData.length

	const closeInput = () => {
		executeClient('closeInput')
	}

	const onSend = () => {
		executeClient('input', input)
		input = ''
	}

	const HandleKeyDown = (event) => {
		const { keyCode } = event
		if (keyCode == 13) onSend()
	}
</script>

<svelte:window on:keyup={HandleKeyDown} />

<div class="exo-input-aqua">
	<div class="exo-input-aqua-container">
		<img src={exologo} alt="" />
		<h1>{$Loc(title)}</h1>
		<h2>{plholder}</h2>
		<input placeholder="0" maxLength={len} bind:value={input} />
		<div class="exo-input-btn-set">
			<div class="exo-confirm-btn" on:keypress on:click={onSend}>Ок</div>
			<div class="exo-confirm-c-btn" in:fly={{ y: 50, duration: 750 }} on:keypress on:click={closeInput}>Отмена</div>
		</div>
	</div>
</div>
<!-- <div class="gta5devinput" on:keypress={() => {}} on:click={() => input ()}>
    <span>X</span>
    <h1>{$Loc(title)}</h1>
    <p>{plholder}</p>
    <input placeholder="0" maxLength={len} bind:value={input} />
    <div class="btns">
        <div class="btninput" on:keypress on:click={onSend}>Ок</div>
        <div class="btninput" in:fly={{ y: 50, duration: 750 }} on:keypress on:click={closeInput}>Отмена</div>
    </div>
</div> -->
