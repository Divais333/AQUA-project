<script>
	export let OnSelectViews

	import { executeClient } from '@api/rage'
	import InputCustom from '@components/input/index.svelte'
	import { accountLogin } from '@store/account'
	import { onMount } from 'svelte'

	let restoretype = false,
		placeholder = 'Логин',
		restorelength = 50,
		restoreInput = ''

	const SetStep = (step) => {
		if (step == 0) {
			restoretype = false
			placeholder = 'Логин'
			restorelength = 50
			restoreInput = ''
		} else if (step == 1) {
			restoretype = true
			restorelength = 6
			placeholder = 'Код из письма'
			restoreInput = ''
		} else if (step == 2) {
		}
	}
	window.events.addEvent('cef.authentication.restoreStep', SetStep)

	import { onDestroy } from 'svelte'

	onDestroy(() => {
		window.events.removeEvent('cef.authentication.restoreStep', SetStep)
	})

	const onSubmitRestore = (event) => {
		if (restoreInput) {
			if (restoretype == false) {
				if (restoreInput.length != 0) {
					executeClient('restorepass', 0, restoreInput)
					restorelength = 0
					placeholder = 'Отправка сообщения...'
					restoreInput = ''
				}
			} else {
				if (restoreInput.length == 6) {
					executeClient('restorepass', 1, restoreInput)
					restorelength = 0
					placeholder = 'Происходит авторизация'
					restoreInput = ''
				} else restoreInput = ''
			}
			return false
		}
	}
</script>

<svelte />
<div id="auth">
	<span class="auth-title">Востановление</span>
	<span class="auth-opis">Сейчас будем вспоминать</span>
	<div class="inputs">
		<InputCustom setValue={(value) => (restoreInput = value)} value={restoreInput} type="text" />
		<svg class="email-icon" style="margin-top: -8.25vh;" viewBox="0 0 24 20" fill="none" xmlns="http://www.w3.org/2000/svg">
			<path
				d="M0.00199414 3.9655V15.9899C-0.0299857 17.1092 0.321793 18.0366 1.12129 18.8042C1.92079 19.5717 2.8482 19.9554 3.9675 19.9554H19.9574C21.0767 19.9554 22.0041 19.5717 22.8036 18.8042C23.6031 18.0366 23.9549 17.1092 23.9229 15.9899V3.9655C23.9549 2.84621 23.6031 1.91879 22.8036 1.15127C22.0041 0.383757 21.0767 0 19.9574 0H3.9675C2.8482 0 1.92079 0.383757 1.15327 1.15127C0.385752 1.91879 0.00199414 2.84621 0.00199414 3.9655ZM3.9675 1.98275H19.9574C20.5011 1.98275 20.9808 2.17463 21.3645 2.55839C21.7483 2.94215 21.9402 3.42184 21.9402 3.9655V5.43658L11.9625 10.8092L1.98475 5.43658V3.9655C1.98475 3.42184 2.17662 2.94215 2.56038 2.55839C2.94414 2.17463 3.42384 1.98275 3.9675 1.98275ZM1.98475 7.73913L11.5147 12.8559C11.8026 13.0158 12.1224 13.0158 12.4102 12.8559L21.9402 7.73913V15.9899C21.9402 16.5336 21.7483 17.0133 21.3645 17.397C20.9808 17.7808 20.5011 17.9727 19.9574 17.9727H3.9675C3.42384 17.9727 2.94414 17.7808 2.56038 17.397C2.17662 17.0133 1.98475 16.5336 1.98475 15.9899V7.73913Z"
				fill="#FCFCFC"
				fill-opacity="0.9"
			/>
		</svg>
		<span class="res-text" style="text-align: left;text-decoration-line: none;margin-top: -19vh;width: 40vh;"
			>Введите сюда электронную почту, которую Вы указывали при регистрации</span
		>
		<div class="auth-btn" style="margin-top: -2vh;">ОТПРАВИТЬ КОД</div>
		<div class="res-pass" on:click={() => OnSelectViews('Authentication')} style="margin-top: -3.2vh;text-decoration-line: none;" on:click={() => OnSelectViews('Restore')}>
			Вспомнили? Войти
		</div>
	</div>
</div>
