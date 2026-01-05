<script>
	import { gender, updateGender, updateIndex, initCustom } from '@store/customization'
	import { selectIndex as creatorSelectIndex } from '@views/player/newauthentication/chars/store.js'
	import Create from '@views/player/newauthentication/chars/create/index.svelte'
	import CreateNewCustomization from '@store/random/index.js'
	import { executeClient } from '@api/rage'

	const defaultSlot = 0

	creatorSelectIndex.set(defaultSlot)
	updateIndex(defaultSlot)
	CreateNewCustomization(false)
	CreateNewCustomization(true)
	updateGender(true)

	setTimeout(() => {
		initCustom(defaultSlot)
	}, 50);
	
	window.customization = {};
	window.customization.selectedSlot = defaultSlot;
	
	window.customization.setSlot = (slot) => {
		window.customization.selectedSlot = slot;
		creatorSelectIndex.set(slot);
		updateIndex(slot);
	};

	const MouseUse = (toggled) => {
		executeClient('client.camera.toggled', toggled)
	}
</script>

<div id="newauthentication">
	<div class="newauthentification__characters">
		<div class="box-flex">
			<div class="main__scroll big"></div>
			<div class="auth__characters" on:mouseenter={() => MouseUse(false)} on:mouseleave={() => MouseUse(true)}>
				<div class="auth__characters_block" class:active={true}>
					<div class="auth__characters_character">
						<div class="box-column">
							<b>{'Создать'}</b>
							<div>{'Персонажа'}</div>
						</div>
						<div class="auth__characters_circle orange">
							<div class="auth__characters_circle_text">
								<b class="auth-plus"></b>
							</div>
						</div>
					</div>
					<div class="auth__characters_hover column">
						<div class="box-between w-100">
							<div class="auth__characters_button" class:active={$gender} on:click={() => updateGender(true)}>
								<div class="box red box-center">
									<span class="auth-man"></span>
								</div>
								<div>{'Мужчина'}</div>
							</div>
							<div class="auth__characters_button" class:active={!$gender} on:click={() => updateGender(false)}>
								<div class="box box-center">
									<span class="auth-female"></span>
								</div>
								<div>{'Женщина'}</div>
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>
		<Create isSendCreator={true} />
	</div>
</div>
