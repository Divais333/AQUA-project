<script>
	import { format } from '@api/formatter'
	import { executeClient, executeClientAsync } from '@api/rage'
	import { accountRedbucks, accountSubscribe } from '@store/account'
	import { GetTime } from '@api/moment'
	import moment from 'moment'

	export let SetPopup

	const Bool = (text) => {
		return String(text).toLowerCase() === 'false'
	}
	const showPopup = (item, index) => {
		if ($accountRedbucks < item.price) return window.notificationAdd(4, 9, `Недостаточно Redbucks Coins!`, 3000)
		SetPopup('PopupPremium', vipLists[index])
	}

	const onReward = () => {
		executeClient('client.donate.reward')
	}

	import { onMount, onDestroy } from 'svelte'

	let unixTime = 0
	let unixInterval = null

	accountSubscribe.subscribe((value) => {
		if (Bool(value)) return
		unixTime = value !== false ? GetTime(value).diff(GetTime()) : 0
		if (unixTime > 86500 - 1000 * 60) unixTime -= 1000 * 60
	})

	onMount(() => {
		unixInterval = setInterval(() => {
			if (unixTime > 0) {
				unixTime = GetTime($accountSubscribe).diff(GetTime())
				if (unixTime > 86500 - 1000 * 60) unixTime -= 1000 * 60
			}
		}, 1000)
	})

	onDestroy(() => {
		clearInterval(unixInterval)
		unixInterval = null
	})

	let isLoad = false
	let vipLists = []
	executeClientAsync('donate.vipLists').then((result) => {
		if (result && typeof result === 'string') {
			vipLists = JSON.parse(result)

			isLoad = true
		}
	})
</script>

{#if isLoad}
	<div id="newdonate__premium">
		{#each vipLists as item, index}
			<div class="newdonate__premium-element {item.class}">
				<div class="star-img" style="background-image: url({document.cloud + `donate/status/${item.img}.svg`})" />
				<div class="newdonate__premium-title {item.class}">{item.name}</div>
				<div class="newdonate__premium-text">
					{#each item.list as text, index}
						<b>- </b>{text}<br />
					{/each}
				</div>

				<div class="newdonate__premium-button" on:keypress={() => {}} on:click={() => showPopup(item, index)}>
					{'Купить за'}
					{format('money', item.price)} RB
				</div>
			</div>
		{/each}
	</div>
{/if}
