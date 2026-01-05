<section class="header-container">
	<div class="user-info">
	  <div class="avatar-section">
		<img src="https://cdn.builder.io/api/v1/image/assets/TEMP/65f76e61bb17fae303ecbc17866d592b848acef655b775e19026828a1b580767?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1" alt="User avatar" class="avatar" />
		<p class="name-label">
		  Имя:<br />
		  <span class="white-text">Leo Derentino</span>
		</p>
	  </div>
	  <div class="stats-section">
		<p class="stat-item">
		  Ранг:<br />
		  <span class="white-text">Cherif</span>
		</p>
		<p class="stat-item">
		  UID:<br />
		  <span class="white-text">1</span>
		</p>
		<p class="stat-item">
		  Отряд:<br />
		  <span class="white-text">Нет</span>
		</p>
	  </div>
	</div>
	<div class="join-date">
	  <img src="https://cdn.builder.io/api/v1/image/assets/TEMP/c17b3af4aee885c645a9e229ba5100b173bb63133e5528edd115f1e637ac1192?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1" alt="Join date icon" class="date-icon" />
	  <p class="date-text">
		Дата вступления:<br />
		<span class="white-text">25.04.2024 17:20</span>
	  </p>
	</div>
  </section>
  
  <style>
  .header-container {
	display: flex;
	width: 100%;
	gap: 20px;
	color: #fff;
	line-height: 20px;
	flex-wrap: wrap;
	justify-content: space-between;
  }
  
  .user-info {
	align-self: end;
	display: flex;
	margin-top: 91px;
	gap: 40px 100px;
	flex-wrap: wrap;
  }
  
  .avatar-section {
	display: flex;
	gap: 36px;
  }
  
  .avatar {
	aspect-ratio: 1.69;
	object-fit: contain;
	width: 44px;
	align-self: start;
	margin-top: 4px;
  }
  
  .stats-section {
	display: flex;
	gap: 40px 100px;
	text-align: center;
  }
  
  .join-date {
	display: flex;
	flex-direction: column;
	text-align: right;
  }
  
  .date-icon {
	aspect-ratio: 1;
	object-fit: contain;
	width: 72px;
	border-radius: 36px;
	align-self: center;
  }
  
  .date-text {
	margin-top: 19px;
  }
  
  .white-text {
	color: #fff;
  }
  
  @media (max-width: 991px) {
	.user-info {
	  max-width: 100%;
	  margin-top: 40px;
	}
  }
  </style>
  