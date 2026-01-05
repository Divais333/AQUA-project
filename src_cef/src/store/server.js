import { writable } from 'svelte/store'
import { GetTime } from '@api/moment'
import { executeClient } from '@api/rage'

window.serverStore = {}

export const serverId = writable(0)
window.serverStore.serverId = (value) => serverId.set(value)

export const serverDonatMultiplier = writable(1)
window.serverStore.serverDonatMultiplier = (value) => serverDonatMultiplier.set(value)

export const serverDonateDoubleConvert = writable(1.5)
window.serverStore.serverDonateDoubleConvert = (value) => serverDonateDoubleConvert.set(value)

export const serverDateTime = writable(new Date().getTime())
export const serverTime = writable(new Date());

setInterval(() => {
    var date = new Date(localDateTime);
    date.setSeconds(new Date().getSeconds());

    serverTime.set(date);
}, 1000);

let localDateTime = '2021-08-17T00:44:10.8644836+01:00'
window.serverStore.serverDateTime = (dateTime) => {
	// Subtract 2 hours from server time to get correct display time
	const correctedMoment = GetTime(dateTime).subtract(2, 'hours')
	const correctedDateTime = correctedMoment.format()
	
	serverDateTime.set(correctedDateTime)
	localDateTime = correctedDateTime

	executeClient('SetTime', correctedMoment.hours(), correctedMoment.minutes(), correctedMoment.unix())
}

window.serverStore.getDateTime = () => {
	return localDateTime
}

export const isEvent = writable(false)
window.serverStore.isEvent = (value) => isEvent.set(value)

export const serverPlayerId = writable(0)
window.serverStore.serverPlayerId = (value) => {
	console.log('[serverStore] serverPlayerId set to:', value)
	serverPlayerId.set(value)
}

export const serverOnline = writable(0)
window.serverStore.serverOnline = (value) => {
	console.log('[serverStore] serverOnline set to:', value)
	serverOnline.set(value)
}
