<script>
	import './main.sass'

	let CarStats = {
		name: 'Elegy Super FT',
		descr: 'Нестареющая классика',
		owner: 'Articum Dev',
		number: 2281337,
		gosprice: 50000,
		tune: ['Двигатель 4 уровень', 'Тормоза 4 уровень', 'Колеса 4 уровень', 'Стёкла 4 уровень', 'Труба 4 уровень'],
		price: 100000
	}
</script>

<div id="carmarket">
	<div class="carmarket__panel">
		<div class="carmarket__header">{'Покупка транспорта'}</div>
		<div class="carmarket__mainmenu">
			<div class="carmarket__mainmenu_center left">
				<div class="carmarket__rielt_info left">
					<div class="carmarket__rielt_header">{CarStats.name}</div>
					<div class="carmarket__gray">{CarStats.descr}</div>
					<div class="carmarket__rielt_stat">
						<div class="carmarket__rielt_element">
							<div class="carmarket__gray">
								{'Владелец'}:
							</div>
							<div>{CarStats.owner}</div>
						</div>
						<div class="carmarket__rielt_element">
							<div class="carmarket__gray">
								{'Номер телефона'}:
							</div>
							<div>{CarStats.number}</div>
						</div>
						<div class="carmarket__rielt_element">
							<div class="carmarket__gray">
								{'Гос. цена'}:
							</div>
							<div>{CarStats.gosprice}$</div>
						</div>
						<div class="carmarket__rielt_element">
							<div class="carmarket__gray">{'Тюнинг'}:</div>
							<div class="box-column">
								{#each CarStats.tune as detail, index}
									<div>{detail}</div>
								{/each}
							</div>
						</div>
					</div>
					<div class="box-column">
						<div class="carmarket__rielt_price">${CarStats.price}</div>
						<div class="carmarket__gray">
							{'Примерная цена с тюнингом'}:
						</div>
					</div>
				</div>
			</div>
			<div class="carmarket__mainmenu_block"></div>
		</div>
		<div class="box-between">
			<div class="house_bottom_buttons back">
				<div>{'Купить'}</div>
				<div class="house_bottom_button">Enter</div>
			</div>
			<div class="house_bottom_buttons esc">
				<div>{'Выйти'}</div>
				<div class="house_bottom_button">ESC</div>
			</div>
		</div>
	</div>
</div>
