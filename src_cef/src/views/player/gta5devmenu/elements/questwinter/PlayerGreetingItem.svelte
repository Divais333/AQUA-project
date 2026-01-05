<script>
    export let imageUrl;
    export let isHighlighted;
  </script>
  
  <div class={`greeting-item ${isHighlighted ? 'highlighted' : 'normal'}`}>
    <img
      loading="lazy"
      src={imageUrl}
      alt="Player avatar"
      class="avatar"
    />
    <div class="content">
      <div class="title">Приветсвие игроков</div>
      <div class="subtitle">
        <span class="player-name">Otis Knight</span>
        <span class="quest-text">Квестовое задание</span>
      </div>
    </div>
  </div>
  
  <style>
    .greeting-item {
      border-radius: 8px;
      display: flex;
      gap: 9px;
      flex-wrap: wrap;
      padding: 9px 80px 9px 14px;
    }
  
    .highlighted {
      background-color: rgba(255, 255, 255, 0.14);
    }
  
    .normal {
      background-color: rgba(255, 255, 255, 0.04);
      margin: 10px 0 -148px;
      padding: 14px 80px 14px 14px;
    }
  
    .avatar {
      aspect-ratio: 1;
      object-fit: contain;
      object-position: center;
      width: 55px;
    }
  
    .content {
      display: flex;
      flex-direction: column;
      margin: auto 0;
    }
  
    .title {
      font-size: 15px;
      letter-spacing: 0.4px;
      align-self: start;
    }
  
    .subtitle {
      font-size: 14px;
      margin-top: 12px;
    }
  
    .player-name {
      color: #fff;
    }
  
    .quest-text {
      font-weight: 400;
    }
  
    @media (max-width: 991px) {
      .normal {
        margin-bottom: 10px;
        padding-right: 20px;
      }
  
      .highlighted {
        padding-right: 20px;
      }
    }
  </style>