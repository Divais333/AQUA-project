<section class="stats-container">
	<img src="https://cdn.builder.io/api/v1/image/assets/TEMP/4a9b7a490f71946878a376b677e888029d5c191f5153712083e8a36e3e896248?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1" alt="Stats icon" class="stats-icon" />
	<div class="stats-header">
	  <div class="header-left">
		<h2 class="header-item">№</h2>
		<h2 class="header-item">Имя Фамилия</h2>
	  </div>
	  <div class="header-right">
		<h2 class="header-item">Фракция</h2>
		<h2 class="header-item">Пол</h2>
		<h2 class="header-item">Пройден ивент</h2>
		<h2 class="header-item">Дата входа</h2>
	  </div>
	</div>
  </section>
  
  <style>
  .stats-container {
	display: flex;
	margin-top: 27px;
	gap: 11px;
	color: #fff;
	text-align: center;
	flex-wrap: wrap;
  }
  
  .stats-icon {
	aspect-ratio: 0.96;
	object-fit: contain;
	width: 54px;
  }
  
  .stats-header {
	border-radius: 4px;
	background-color: #101010;
	align-self: start;
	display: flex;
	margin-top: 7px;
	gap: 40px 100px;
	flex-wrap: wrap;
	flex-grow: 1;
	padding: 18px 80px 18px 25px;
	border: 1px solid #252525;
  }
  
  .header-left {
	align-self: start;
	display: flex;
	gap: 40px 60px;
  }
  
  .header-right {
	display: flex;
	gap: 40px 100px;
  }
  
  .header-item {
	font: inherit;
	margin: 0;
  }
  
  @media (max-width: 991px) {
	.stats-header {
	  max-width: 100%;
	  padding: 0 20px;
	}
	
	.header-right {
	  max-width: 100%;
	}
  }
  </style>
  