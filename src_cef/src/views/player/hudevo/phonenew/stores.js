import { writable } from 'svelte/store'
import { executeClientToGroup } from '@api/rage'

export const isMapLoad = writable(false)

export const isSim = writable(false)

export const selectedImage = writable(false)
export const selectedImageFunc = writable(false)
export const radioState = writable(false)
export const radioStation = writable(0)

let pageArray = []

export const currentPage = writable('mainmenu')

currentPage.subscribe((page) => {
	if (page === 'mainmenu') {
		pageArray = []
		executeClientToGroup('finger', 1)
	} else if (page !== 'callView') {
		pageArray.push(page)
		executeClientToGroup('finger', 5)
	}
})

export const pageBack = () => {
	let page = 'mainmenu'
	const lastIndex = pageArray.length - 1

	if (typeof pageArray[lastIndex] === 'string') {
		page = pageArray[lastIndex]
		pageArray.splice(lastIndex, 1)
	}

	if (page !== 'call') selectNumber.set(null)

	currentPage.set(page)
}

export const selectNumber = writable(null)

export const currentWeather = writable('thunder')

export const categoriesList = writable([
	{
		name: 'Behörden',
		icon: 'gos',
		content: ['Rathaus', 'LSPD', 'Rettungsdienst (EMS)', 'FIB', 'Nachrichten', 'Leitstelle', 'SHERIFF 1', 'SHERIFF 2']
	},
	{
		name: 'Banden',
		icon: 'weapons',
		content: ['Marabunta Grande', 'Vagos', 'Ballas', 'The Families', 'Bloods Street']
	},
	{
		name: 'Mafia',
		icon: 'mafia',
		content: ['La Cosa Nostra', 'Russische Mafia', 'Yakuza', 'Armenische Mafia']
	},
	{
		name: 'Berufe',
		icon: 'licenses',
		content: [
			'Kraftwerk',
			'Postamt',
			'Taxizentrale',
			'Busdepot',
			'Rasenmäher-Abstellplatz',
			'Lkw-Parkplatz',
			'Geldtransporter-Parkplatz',
			'Mechaniker-Parkplatz'
		]
	},
	{
		name: 'Nebenjobs',
		icon: 'jobs',
		content: [
			'Zivile Mine 1',
			'Zivile Mine 2',
			'Zivile Mine 3',
			'Zivile Mine 4',
			'Staatsmine',
			'Holzfäller 1',
			'Holzfäller 2',
			'Holzfäller 3',
			'Holzfäller 4',
			'Holzfäller 5'
		]
	},
	{
		name: 'Nahegelegene Orte',
		icon: 'recent',
		content: [
			'Motorradverleih in der Nähe',
			'Fahrradverleih in der Nähe',
			'Bootsverleih in der Nähe'
			/* "Nächster Flugzeugverleih",
			"Nächster Hubschrauberverleih",*/
		]
	},
	{
		name: 'Sonstiges',
		icon: 'clubs',
		content: [
			'Fahrschule',
			'Casino',
			'Familien',
			'Arena',
			'Amphitheater',
			'Humane Labs',
			'Leuchtturm',
			'Jagdgeschäft',
			'Hauptmarkt',
			'Schwarzmarkt',
			'Kirche',
			'Tierhändler',
			'Gericht'
		]
	}
])
