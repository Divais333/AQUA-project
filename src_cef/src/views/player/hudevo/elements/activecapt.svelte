<script>
	import { fly } from 'svelte/transition'

	import { addListernEvent } from '@api/functions'

	// let
	//     visible = false,
	//     warType,
	//     warGripType,
	//     weaponType,
	//     title,
	//     time,
	//     attackName,
	//     protectingName,
	//     attackingCount,
	//     protectingCount,
	//     attackingPlayersInZone,
	//     protectingPlayersInZone;
	let //
		visible = true, // show UI
		warType = 'Territory War',
		warGripType = 'Capture Point',
		weaponType = 'Assault Rifles Only',
		title = 'Zone A - Grove Street',
		time = '12:45 PM',
		attackName = 'Los Santos Vagos',
		protectingName = 'Grove Street Families',
		attackingCount = 12,
		protectingCount = 10,
		attackingPlayersInZone = 8,
		protectingPlayersInZone = 7

	addListernEvent('hud.war.open', (_warType, _warGripType, _weaponType, _title, _attackName, _protectingName) => {
		weaponType = _weaponType
		warType = _warType
		warGripType = _warGripType
		title = _title
		attackName = _attackName
		protectingName = _protectingName
		visible = true
	})

	addListernEvent('hud.war.update', (type, value1, value2) => {
		if (type === 'count') {
			attackingCount = value1
			protectingCount = value2
		}

		if (type === 'playersCount') {
			attackingPlayersInZone = value1
			protectingPlayersInZone = value2
		}

		if (type === 'time') {
			time = value1
		}
	})

	addListernEvent('hud.war.close', () => {
		visible = false
		attackingPlayersInZone = 0
		protectingPlayersInZone = 0
		attackingCount = 0
		protectingCount = 0
	})

	import { typeBattle, weaponsCategory } from '@popups/war/data'

	const getProgress = (value, max) => {
		if (!max) return 50

		return (100 / max) * value
	}
</script>

{#if visible}
	<div class="capt">
		<div class="leftnameband">
			<p>{protectingName}</p>
		</div>
		<div class="infoband">
			<div class="team1">
				<span>{protectingPlayersInZone}</span>
				<p>TEAM1</p>
			</div>
			<div class="killplayer">
				<p>{protectingCount}</p>
			</div>
			<div class="timecapt">
				<p>{time}</p>
			</div>
			<div class="killplayer">
				<p>{attackingCount}</p>
			</div>
			<div class="team2">
				<span>{attackingPlayersInZone}</span>
				<p>TEAM2</p>
			</div>
		</div>
		<div class="rightnameband">
			<p>{attackName}</p>
		</div>
	</div>
{/if}
