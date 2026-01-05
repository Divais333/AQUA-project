<script>
	export let title

	import { accountRedbucks } from '@store/account'
	import { accountAquacoins } from '@store/account'
</script>

<div class="donate-header">
	<div class="donate-header-logo-wrapper">
		<div class="donate-header-logo" />
	</div>

	<div class="donate-header-text">
		{title}
	</div>

	<div class="donate-header-coins">
		<div class="donate-header-coins-wrapper">
			<div class="donate-header-coins-wrapper-title">Ваш баланс</div>
			<div class="donate-header-coins-wrapper-subtitle">
				{$accountRedbucks} RB
			</div>		
		</div>
		<div class="donate-header-coins-image" />
	</div>		
		<div class="donate-header-coins">
		<div class="donate-header-coins-wrapper">
			<div class="donate-header-coins-wrapper-title">Ваш баланс</div>
			<div class="donate-header-coins-wrapper-subtitle">
				{$accountAquacoins} AC
			</div>		
		</div>
		<div class="donate-header-coins-acimage" />
	</div>
</div>
