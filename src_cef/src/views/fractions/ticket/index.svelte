<script>
	import { Loc } from '@api/localization_cef'
	import './main.sass'
	import './fonts/style.css'
	import InputCustom from '@components/input/oneInput.svelte'
	import { isInput } from '@views/player/newauthentication/store.js'
	import { executeClient } from '@api/rage'
	import router from '@router'

	export let viewData

	if (!viewData)
		viewData = {
			number: '228XUI',
			model: 'Bugatti',
			holder: 'Vitaliy_Zdobich'
		}

	if (viewData && typeof viewData === 'string') viewData = JSON.parse(viewData)

	let ticketText
	let ticketPrice
	let isEvac = false

	const onKeyUp = (event) => {
		if (!$router.opacity) return
		if ($isInput) return
		const { keyCode } = event

		const isCamera = $router.popup === 'PopupCamera'

		if (keyCode == 27 && !isCamera) {
			onExit()
		}

		if (keyCode == 89 && !isCamera) updateCameraToggled()

		if (keyCode == 13 && !isCamera) onEnter()
	}

	let cameraMode = false
	const onCameraMode = () => {
		cameraMode = !cameraMode
		executeClient('camera.freemode', cameraMode)
	}

	const onEnter = () => {
		let price = Number(ticketPrice)
		if (typeof price !== 'number' || price < 100000 || price > 1000000) {
			return window.notificationAdd(4, 9, 'Вы указали неверное значение. Нужна сумма от 100.000$ до 10.000.00$', 5000)
		}
		if (typeof ticketText !== 'string' || ticketText.length < 1 || ticketText.length >= 45) {
			return window.notificationAdd(4, 9, 'Вы ошиблись в описании нарушения. Минимум 1 символ, максимум 45 символов.', 3000)
		}
		if (typeof cameraLink !== 'string' || !cameraLink) {
			return window.notificationAdd(4, 9, 'Вы не сделали фотографию', 3000)
		}

		executeClient('client.ticket.end', ticketText, price, cameraLink, isEvac)
		onExit()
	}

	const updateCameraToggled = () => {
		if (cameraLink == true) {
			return window.notificationAdd(4, 9, 'Фотография загружается', 3000)
		}
		//return window.notificationAdd(4, 9, "Временно не работает", 3000);
		window.router.setPopUp('PopupCamera', updateCameraLink)
		executeClient('camera.open', false)
	}

	const onExit = () => {
		executeClient('client.ticket.close')
	}

	let cameraLink = false
	const updateCameraLink = (link) => {
		cameraLink = link
	}

	import { addListernEvent } from '@api/functions'
	addListernEvent('cameraLink', updateCameraLink)
</script>

<svelte:window on:keyup={onKeyUp} />

{#if $router.opacity}
	{#if !($router.popup === 'PopupCamera')}
		<div id="ticket">
			<div class="ticket__title">{$Loc('TICKET-1')}</div>
			<div class="ticket__number">{viewData.number}</div>
			<div class="ticket__line"></div>
			<div class="ticket__title">{$Loc('TICKET-2')}</div>
			<div class="box-between">
				<div class="gray">{$Loc('TICKET-3')}:</div>
				<div class="ticket__line"></div>
				<div class="ticket__name">{viewData.holder}</div>
			</div>
			<div class="box-between">
				<div class="gray">{$Loc('TICKET-4')}:</div>
				<div class="ticket__line"></div>
				<div class="ticket__name">{viewData.model}</div>
			</div>
			<div class="ticket__subtitle">{$Loc('TICKET-5')}</div>
			<InputCustom cl="ticket__input" setValue={(value) => (ticketText = value)} value={ticketText} placeholder={$Loc('TICKET-6')} type="text" />
			<div class="ticket__subtitle">{$Loc('TICKET-7')}</div>
			<InputCustom cl="ticket__input" setValue={(value) => (ticketPrice = value)} value={ticketPrice} placeholder={$Loc('TICKET-8')} type="number" />
			<div class="sound__input-block switch-box" on:click={() => (isEvac = !isEvac)}>
				<label class="switch">
					<input type="checkbox" checked={isEvac} disabled />
					<span class="slider round"></span>
				</label>
				{$Loc('TICKET-9')}
			</div>
			<div class="box-flex">
				{#if cameraLink && typeof cameraLink === 'string'}
					<div class="ticket__small_image" style="background-image: url({cameraLink})"></div>
					<div class="box-column">
						<div class="ticket__subtitle">
							{$Loc('TICKET-10')}
						</div>
						<div class="gray">
							{$Loc('TICKET-11')}
						</div>
					</div>
				{:else}
					<div class="ticket__small_image" on:click={updateCameraToggled} />
					<div class="box-column">
						<div class="ticket__subtitle">
							{$Loc('TICKET-12')}
						</div>
						<div class="gray">
							{cameraLink == true ? $Loc('TICKET-13') : $Loc('TICKET-14')}
						</div>
					</div>
				{/if}
			</div>
			<div class="ticket__buttons">
				<div class="ticket_bottom_buttons center" on:click={updateCameraToggled}>
					<div class="ticket_bottom_button">Y</div>
					<div>{$Loc('TICKET-16')}</div>
				</div>
				<div class="ticket_bottom_buttons center" on:click={onEnter}>
					<div class="ticket_bottom_button">ENTER</div>
					<div>{$Loc('TICKET-15')}</div>
				</div>
				<div class="ticket_bottom_buttons esc" on:click={onExit}>
					<div>{$Loc('TICKET-17')}</div>
					<div class="ticket_bottom_button">ESC</div>
				</div>
			</div>
		</div>
	{/if}
{/if}
