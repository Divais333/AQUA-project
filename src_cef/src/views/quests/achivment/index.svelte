<script>
	import './styles/main.sass'
	import { getQuest, getActors } from '@json/quests/quests.js'

	import { fade, fly } from 'svelte/transition'
	import { format } from '@api/formatter'
	export let questData
	export let onEnter
</script>

<div id="questsprise">
	<div class="questsprise_upperblackout" />
	<div class="questsprise">
		<div class="questsprise-wrapper">
			<div class="questsprise-header" in:fly={{ y: -200, duration: 1000 }}>
				<div>{'Квест завершен'}</div>
			</div>
			<div class="questsprise-questname-text" in:fly={{ x: 200, duration: 1000 }}>
				{getActors(questData.actorName).name}
			</div>
			<div class="questprise-description">{questData.Desc}</div>
			<div class="questprise-prise">
				<div class="box-column" in:fly={{ x: -200, duration: 1000 }}>
					<div class="questprise-center-maintext">
						{'Основная награда'}
					</div>
					<div class="box-money">
						{#if questData.Reward && questData.Reward.Money}
							+ ${format('money', questData.Reward.Money)}
						{:else}
							+ $0
						{/if}
					</div>
					<div class="box-exp">
						{#if questData.Reward && questData.Reward.Exp}
							+ {questData.Reward.Exp} <span class="questprise-prise-exp" />
						{:else}
							+ 0 <span class="questprise-prise-exp" />
						{/if}
					</div>
				</div>
				<div class="box-column" in:fly={{ x: 200, duration: 1000 }}>
					<div class="questprise-center-maintext">
						{'Предметы'}
					</div>
					<div class="questprise-grid">
						{#each new Array(4) as _, index}
							{#if questData.Reward && questData.Reward.Items && questData.Reward.Items[index] && window.getItem(questData.Reward.Items[index])}
								<div class="questprise-grid__item">
									<span class="{window.getItem(questData.Reward.Items[index]).Icon} questprise-grid__item_icon" />
								</div>
							{:else}
								<div class="questprise-grid__item" />
							{/if}
						{/each}
					</div>
				</div>
			</div>
			<div class="questprise_button" in:fly={{ y: 200, duration: 1000 }} on:keypress={() => {}} on:click={onEnter}>
				{'Забрать награду'}
			</div>
		</div>
	</div>
</div>
