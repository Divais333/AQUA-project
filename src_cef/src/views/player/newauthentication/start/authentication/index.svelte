<script>
	import { accountIsSession } from '@store/account'
	import { executeClient } from '@api/rage'
	import InputCustom from '@components/input/index.svelte'
	import { accountLogin } from '@store/account'
	import { onMount } from 'svelte'
	export let OnSelectViews
	let loginInput
	let loginIsFocus = false
	let passwordInput
	let passwordIsFocus = false

	import info from '../../images/info.svg'

	onMount(() => {
		accountLogin.subscribe((value) => {
			if (value == -99) return
			if (value == -1 || value == '-1') loginIsFocus = true
			else {
				passwordIsFocus = true
				loginInput = value
			}
		})
	})

	const onLogin = () => {
		if (loginInput && passwordInput && !$accountIsSession && loginInput.length && passwordInput.length && $accountLogin !== -99)
			executeClient('client:OnSignInv2', loginInput, passwordInput)
	}

	let language = '?'

	const onKeyUp = (event) => {
		const { keyCode } = event
		if (keyCode === 13) onLogin()
	}
</script>

<svelte:window on:keyup={onKeyUp} />

<div id="auth">
	<div class="element-up">
		<svg class="up-btn" on:click={() => OnSelectViews('Authentication')} viewBox="0 0 158 118" fill="none" xmlns="http://www.w3.org/2000/svg">
			<rect width="157.692" height="117.77" fill="url(#paint0_linear_31_874)" fill-opacity="0.26" />
			<rect width="157.692" height="4.52962" transform="matrix(1 0 0 -1 0 4.52954)" fill="url(#paint1_linear_31_874)" fill-opacity="0.5" />
			<defs>
				<linearGradient id="paint0_linear_31_874" x1="78.4615" y1="-119.582" x2="78.4615" y2="114.599" gradientUnits="userSpaceOnUse">
					<stop stop-color="white" />
					<stop offset="1" stop-color="white" stop-opacity="0" />
				</linearGradient>
				<linearGradient id="paint1_linear_31_874" x1="-72.5384" y1="0.000181817" x2="272.122" y2="-14.6326" gradientUnits="userSpaceOnUse">
					<stop stop-color="#C8C8C8" />
					<stop offset="1" stop-color="#C5C5C5" />
				</linearGradient>
			</defs>
		</svg>
		<span class="auth-btn-text" on:click={() => OnSelectViews('Authentication')}>АВТОРИЗАЦИЯ</span>
		<svg class="up-btn" on:click={() => OnSelectViews('Registration')} viewBox="0 0 158 118" fill="none" xmlns="http://www.w3.org/2000/svg">
			<rect width="157.692" height="117.77" fill="url(#paint0_linear_31_874)" fill-opacity="0.26" />
			<rect width="157.692" height="4.52962" transform="matrix(1 0 0 -1 0 4.52954)" fill="url(#paint1_linear_31_874)" fill-opacity="0.5" />
			<defs>
				<linearGradient id="paint0_linear_31_874" x1="78.4615" y1="-119.582" x2="78.4615" y2="114.599" gradientUnits="userSpaceOnUse">
					<stop stop-color="white" />
					<stop offset="1" stop-color="white" stop-opacity="0" />
				</linearGradient>
				<linearGradient id="paint1_linear_31_874" x1="-72.5384" y1="0.000181817" x2="272.122" y2="-14.6326" gradientUnits="userSpaceOnUse">
					<stop stop-color="#C8C8C8" />
					<stop offset="1" stop-color="#C5C5C5" />
				</linearGradient>
			</defs>
		</svg>
		<span class="reg-btn-text" on:click={() => OnSelectViews('Registration')}>РЕГИСТРАЦИЯ</span>
	</div>
	<span class="auth-title">АВТОРИЗАЦИЯ</span>
	<span class="auth-opis">С возвращением!</span>
	<div class="inputs">
		<InputCustom updateLang={(lang) => (language = lang)} setValue={(value) => (loginInput = value)} value={loginInput} isFocus={loginIsFocus} type="text" />
		<InputCustom updateLang={(lang) => (language = lang)} setValue={(value) => (passwordInput = value)} value={passwordInput} isFocus={passwordIsFocus} type="password" />
		<svg class="user-icon1" viewBox="0 0 25 25" fill="none" xmlns="http://www.w3.org/2000/svg">
			<path
				d="M19.2308 13.0128C20.0962 13.0128 20.8013 13.3013 21.3783 13.8782C21.9552 14.4551 22.2437 15.1603 22.2437 16.0256V16.9872C22.2437 18.3654 21.827 19.6474 21.0257 20.8974C20.2244 22.1474 19.0706 23.109 17.6283 23.8462C16.0578 24.6154 14.2629 25 12.2437 25C10.2244 25 8.42955 24.6154 6.85904 23.8462C5.41673 23.109 4.26288 22.1474 3.4616 20.8974C2.66032 19.6474 2.24365 18.3654 2.24365 16.9872V16.0256C2.24365 15.1603 2.53211 14.4551 3.10904 13.8782C3.68596 13.3013 4.39109 13.0128 5.25647 13.0128H19.2308ZM19.2308 15H5.25647C4.96801 15 4.7116 15.0962 4.51929 15.2885C4.32699 15.4808 4.23083 15.7372 4.23083 16.0256V16.9872C4.23083 18.0128 4.55134 18.9744 5.19237 19.9038C5.8334 20.8333 6.73083 21.5705 7.88468 22.1154C9.16673 22.7244 10.609 23.0128 12.2437 23.0128C13.8783 23.0128 15.3206 22.7244 16.6026 22.1154C17.7565 21.5705 18.6539 20.8333 19.2949 19.9038C19.936 18.9744 20.2565 18.0128 20.2565 16.9872V16.0256C20.2565 15.7372 20.1603 15.4808 19.968 15.2885C19.7757 15.0962 19.5193 15 19.2308 15ZM12.2437 0C13.7821 0 15.0962 0.544872 16.1539 1.60256C17.2116 2.66026 17.7565 3.97436 17.7565 5.48077C17.7565 6.98718 17.2116 8.30128 16.1539 9.39103C15.0962 10.4808 13.7821 11.0256 12.2437 11.0256C10.7052 11.0256 9.39109 10.4808 8.3334 9.39103C7.2757 8.30128 6.73083 6.98718 6.73083 5.48077C6.73083 3.97436 7.2757 2.66026 8.3334 1.60256C9.39109 0.544872 10.7052 0 12.2437 0ZM12.2437 1.98718C11.2501 1.98718 10.4167 2.33974 9.74365 3.01282C9.07058 3.6859 8.71801 4.51923 8.71801 5.48077C8.71801 6.44231 9.07058 7.27564 9.74365 7.94872C10.4167 8.6218 11.2501 8.97436 12.2437 8.97436C13.2372 8.97436 14.0706 8.6218 14.7437 7.94872C15.4167 7.27564 15.7693 6.44231 15.7693 5.48077C15.7693 4.51923 15.4167 3.6859 14.7437 3.01282C14.0706 2.33974 13.2372 1.98718 12.2437 1.98718Z"
				fill="white"
				fill-opacity="0.9"
			/>
		</svg>
		<svg class="password-icon" viewBox="0 0 25 25" fill="none" xmlns="http://www.w3.org/2000/svg">
			<path
				d="M17.9785 7.9679C18.5222 7.9679 19.0019 7.77602 19.3857 7.39227C19.7694 7.00851 19.9613 6.52881 19.9613 5.98515C19.9613 5.44149 19.7694 4.9618 19.3857 4.57804C19.0019 4.19428 18.5222 4.0024 17.9785 4.0024C17.4349 4.0024 16.9552 4.19428 16.5714 4.57804C16.1877 4.9618 15.9958 5.44149 15.9958 5.98515C15.9958 6.52881 16.1877 7.00851 16.5714 7.39227C16.9552 7.77602 17.4349 7.9679 17.9785 7.9679ZM10.943 19.9923V18.969H12.9897C13.2455 18.969 13.4694 18.873 13.6613 18.6812C13.8531 18.4893 13.9491 18.2654 13.9491 18.0096V15.9629H15.9958C17.6907 15.9629 19.2577 15.4512 20.6329 14.4598C22.008 13.4684 22.9994 12.1573 23.543 10.5263C24.0867 8.89532 24.1187 7.26435 23.607 5.63337C23.0953 4.0024 22.1359 2.65925 20.7608 1.60391C19.3857 0.548575 17.8186 0.0368969 16.0917 0.00491702C14.3648 -0.0270628 12.7978 0.452636 11.3907 1.44401C9.98358 2.43539 8.99221 3.71458 8.41657 5.34555C7.84093 6.97653 7.80895 8.6075 8.32063 10.2705L0.581505 18.0096C0.165767 18.3933 -0.026112 18.873 0.00586782 19.4167V21.9751C0.00586782 22.5187 0.197747 22.9984 0.581505 23.3822C0.965263 23.766 1.44496 23.9578 1.98862 23.9578H5.95412C6.49778 23.9578 6.97748 23.766 7.36124 23.3822C7.74499 22.9984 7.93687 22.5187 7.93687 21.9751V21.0157H9.98358C10.2394 21.0157 10.4633 20.9197 10.6552 20.6959C10.847 20.472 10.943 20.2482 10.943 19.9923ZM9.98358 7.9679C9.98358 6.33693 10.5592 4.96179 11.7425 3.77854C12.9257 2.59528 14.3328 2.01965 15.9638 2.01965C17.5948 2.01965 19.0019 2.59528 20.1852 3.77854C21.3684 4.96179 21.944 6.36891 21.944 7.99988C21.944 9.63085 21.3684 11.038 20.1852 12.2212C19.0019 13.4045 17.6268 13.9801 15.9958 13.9801H12.9897C12.7019 13.9801 12.446 14.0761 12.2542 14.2679C12.0623 14.4598 11.9663 14.7157 11.9663 15.0035V16.9862H9.98358C9.69577 16.9862 9.43993 17.0822 9.24805 17.274C9.05617 17.4659 8.96023 17.7218 8.96023 18.0096V18.969H6.97748C6.68966 18.969 6.43382 19.0649 6.24194 19.2888C6.05006 19.5126 5.95412 19.7365 5.95412 19.9923V21.9751H1.98862V19.4167L10.1755 11.2298C10.4633 10.942 10.5272 10.5583 10.3673 10.1425C10.1115 9.47095 9.98358 8.73542 9.98358 7.9679Z"
				fill="white"
				fill-opacity="0.9"
			/>
		</svg>
		<span class="login-text">Логин</span>
		<span class="password-text">Пароль</span>
		<div class="auth-btn" on:click={onLogin}>ВОЙТИ</div>
		<span class="res-pass" on:click={() => OnSelectViews('Restore')}>Забыли пароль?</span>
	</div>
	<img src={info} alt="info" class="info-news" />
	<a class="info-news-btn-up" href="https://discord.com/channels/1096798739563282497/1153071850927177848"></a>
	<a class="info-news-btn-down" href="https://discord.gg/8SjumdwWEV"></a>
</div>
