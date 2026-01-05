<section class="list-container">
	{#each Array(4) as _, i}
	  <article class="user-card">
		<div class="user-info">
		  <img src={`http://b.io/ext_${i+4}-`} alt="User avatar" class="user-avatar" />
		  <span class="status-indicator"></span>
		  <h3 class="user-name">Leo Derentino</h3>
		</div>
		<div class="user-details">
		  <p class="detail-item">Cherif</p>
		  <p class="detail-item">{i === 1 ? 'Женщина' : i === 0 ? 'Мужчина' : 'Нет'}</p>
		  <p class="detail-item">0%</p>
		  <p class="online-status">
			В сети <span class="white-text">ID 1</span>
		  </p>
		</div>
	  </article>
	{/each}
  </section>
  
  <style>
  .list-container {
	display: flex;
	margin-top: 13px;
	width: 100%;
	flex-direction: column;
	text-align: center;
	padding: 0 1px 0 65px;
  }
  
  .user-card {
	border-radius: 4px;
	background-color: #101010;
	display: flex;
	width: 100%;
	gap: 20px;
	flex-wrap: wrap;
	justify-content: space-between;
	padding: 10px 80px 10px 17px;
	border: 1px solid #252525;
	margin-bottom: 10px;
  }
  
  .user-info {
	display: flex;
	align-items: center;
	gap: 16px;
	color: #fff;
  }
  
  .user-avatar {
	aspect-ratio: 1;
	object-fit: contain;
	width: 32px;
  }
  
  .status-indicator {
	border-radius: 14px;
	background-color: #e8931c;
	box-shadow: 0 0 4px 2px rgba(143, 181, 69, 0.25);
	width: 9px;
	height: 8px;
  }
  
  .user-details {
	display: flex;
	gap: 40px 100px;
	color: rgba(255, 255, 255, 0.5);
	margin: auto 0;
  }
  
  .detail-item {
	line-height: 1;
	margin: 0;
  }
  
  .online-status {
	color: #fff;
	margin: 0;
  }
  
  .white-text {
	color: #fff;
  }
  
  .user-name {
	font: inherit;
	margin: 0;
  }
  
  @media (max-width: 991px) {
	.list-container {
	  max-width: 100%;
	  padding-left: 20px;
	}
  
	.user-card {
	  max-width: 100%;
	  padding-right: 20px;
	}
  
	.user-details {
	  max-width: 100%;
	}
  }
  </style>
  