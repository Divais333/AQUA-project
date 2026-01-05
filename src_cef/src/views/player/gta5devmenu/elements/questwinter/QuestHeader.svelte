<div class="header-container">
    <div class="header-content">
      <img
        loading="lazy"
        src="https://cdn.builder.io/api/v1/image/assets/TEMP/1a4f8998a175d60e5a5d73b4d027204b7c6eea5301cbf1728b95a573bc62bc61?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
        class="avatar-image"
        alt="Quest giver avatar"
      />
      <div class="header-text">
        <h1 class="quest-title">Приветсвие игроков</h1>
        <p class="quest-subtitle">
          <span class="quest-giver">Otis Knight</span> -
          <span class="quest-type">Квестовое задание</span>
        </p>
      </div>
    </div>
    <p class="reward-label">Награда:
      <svg width="25" height="10" viewBox="0 0 24 21" fill="none" xmlns="http://www.w3.org/2000/svg">
        <path d="M7.99679 17.3817L3.99091 10.4486L7.99679 3.51562H16.0031L20.0089 10.4486L16.0031 17.3817H7.99679Z" fill="#73E7FF"/>
        <path d="M11.9999 3.51562V17.3817H16.0031L20.009 10.4486L16.0031 3.51562H11.9999Z" fill="#66CCFF"/>
        <path d="M18.0325 0L18.0184 3.86717L15.1919 4.92186H8.80749L5.98093 3.86717L5.96692 0H18.0325Z" fill="#66CCFF"/>
        <path d="M23.9999 10.4491L18.0327 20.8975L15.121 19.6952L15.1922 15.9756L18.3843 10.4491L20.9317 9.04285L23.9999 10.4491ZM8.80778 15.9756L8.79372 18.4366L5.96721 20.8975L0 10.4491L2.97079 9.04285L5.61565 10.4491L8.80778 15.9756Z" fill="#59ABFF"/>
        <path d="M8.80779 4.92186L5.61566 10.4484H0L5.96722 0L8.80779 4.92186Z" fill="#4D87FF"/>
        <path d="M18.0325 20.8979H5.96692L8.80749 15.9761H15.1919L18.0325 20.8979Z" fill="#66CCFF"/>
        <path d="M11.9999 20.8979H18.0327L15.1922 15.9761H11.9999V20.8979Z" fill="#4D87FF"/>
        <path d="M11.9999 4.92186H15.1922L18.0187 3.86717L18.0327 0H11.9999V4.92186Z" fill="#59ABFF"/>
        <path d="M24 10.4484H18.3844L15.1923 4.92186L18.0328 0L24 10.4484Z" fill="#4D87FF"/>
        </svg>
    </p>
  </div>
  
  <style>

    .header-container {
      display: flex;
      width: 100%;
      max-width: 833px;
      gap: 20px;
      font-family: SF Pro Display, sans-serif;
      font-weight: 600;
      flex-wrap: wrap;
      justify-content: space-between;
    }
  
    .header-content {
      display: flex;
      gap: 14px;
      color: rgba(255, 255, 255, 1);
    }
  
    .avatar-image {
      aspect-ratio: 0.82;
      object-fit: contain;
      object-position: center;
      width: 54px;
    }
  
    .header-text {
      align-self: start;
      display: flex;
      margin-top: 4px;
      flex-direction: column;
    }
  
    .quest-title {
      font-size: 17px;
      letter-spacing: 0.4px;
      align-self: start;
    }
  
    .quest-subtitle {
      font-size: 14px;
      margin-top: 11px;
    }
  
    .quest-giver {
      color: rgba(74,132,241,1);
    }
  
    .quest-type {
      font-weight: 400;
    }
  
    .reward-label {
      color: rgba(255, 255, 255, 0.4);
      font-size: 14px;
      text-align: right;
      align-self: start;
      margin-top: 11px;
    }
  
    @media (max-width: 991px) {
      .header-container {
        max-width: 100%;
      }
    }
  </style>