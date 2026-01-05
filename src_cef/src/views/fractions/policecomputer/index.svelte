<script>
	import './css/main.css'
	import { executeClient } from '@api/rage'
	let vehicleData = { model: '', owner: '' },
		userData = {
			fname: '',
			lname: '',
			pass: '',
			phonenumber: '',
			gender: '',
			lvl: '',
			lic: '',
			houseInfo: ''
		},
		wantedData = []

	window.policecomputer = {
		openCar: (model, owner) => {
			vehicleData = { model: model, owner: owner }
		},
		openPerson: (name, lastname, uuid, fractionname, pnumber, gender, wantedlvl, lic, houseInfo) => {
			userData = {
				fname: name,
				lname: lastname,
				pass: uuid,
				fraction_name: fractionname,
				phonenumber: pnumber,
				gender: gender,
				lvl: wantedlvl,
				lic: lic,
				houseInfo: houseInfo
			}
		},
		openWanted: (data) => {
			wantedData = JSON.parse(data)
		}
	}

	import ClearWanted from './elements/clearwanted.svelte'
	import OpenNumber from './elements/opennumber.svelte'
	import OpenPersone from './elements/openpersone.svelte'
	import WantedList from './elements/wantedlist.svelte'
	let SelectViews = ''

	const Views = {
		ClearWanted,
		OpenNumber,
		OpenPersone,
		WantedList
	}
</script>

<div class="pc">
	<div class="screen">
		<div class="left">
			<menu>
				<li on:click={() => (SelectViews = 'ClearWanted')}>
					{'Очистить розыск'}
				</li>
				<li on:click={() => (SelectViews = 'OpenNumber')}>
					{'Пробить номера'}
				</li>
				<li on:click={() => (SelectViews = 'OpenPersone')}>
					{'Пробить по базе'}
				</li>
				<li
					on:click={() => {
						executeClient('client:wantedListRequest')
						SelectViews = 'WantedList'
					}}
				>
					{'Список разыскиваемых'}
				</li>
				<li on:click={() => executeClient('client:pcMenuExit')}>
					{'Выход'}
				</li>
			</menu>
		</div>
		<div class="right">
			<svelte:component this={Views[SelectViews]} {...vehicleData} {...userData} {wantedData} />
		</div>
		<div class="bottom"></div>
	</div>
</div>
