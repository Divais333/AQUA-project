<script>
//    //import { translateText } from 'lang'
    import PlayerGreetingItem from './PlayerGreetingItem.svelte';


    import QuestHeader from './QuestHeader.svelte';
    import QuestDescription from './QuestDescription.svelte';
    import QuestObjectives from './QuestObjectives.svelte';
    import QuestRewards from './QuestRewards.svelte';
</script>


<div class="container">
  <div class="greeting-container">
    <div class="greeting-wrapper">
      <PlayerGreetingItem 
        imageUrl="https://cdn.builder.io/api/v1/image/assets/TEMP/6ce6cc4a278ff824eab1b1c7ab7e69f03582fa44e59c332e56a9776e620467da?placeholderIfAbsent=true&apiKey=1c043183f3604382aa4735a3c18772e1"
        isHighlighted={true} 
      />
      <!-- <PlayerGreetingItem 
        imageUrl="https://imgur.com/GcWd0aH.png"
        isHighlighted={false} 
      /> -->
    </div>
  </div>

  <div class="quest-container">
    <div class="quest-wrapper">
      <QuestHeader />
      <QuestDescription />
      <QuestObjectives />
      <QuestRewards />
    </div>
  </div>
</div>

<style>
.container {
  display: flex;
  justify-content: space-between;
  width: 100%;
  flex-wrap: wrap; /* Разрешаем перенос элементов */
}

.greeting-container {
  justify-content: flex-start;
  display: flex;
  flex-direction: column;
  max-width: 579px;
  width: 100%;
  font-family: SF Pro Display, sans-serif;
  color: #fff;
  font-weight: 600;
}

.greeting-wrapper {
  border-radius: 10px;
  background-color: rgb(17, 17, 17);
  display: flex;
  flex-direction: column;
  padding: 30px;
  width: 100%;
  min-height: 120px;
  margin-top: 30px;
  margin-left: 20px;
}

.quest-container {
  display: flex;
  flex-direction: column;
  max-width: 975px;
  width: 100%;
  margin-left: 50px; /* На больших экранах отступ слева -30px */
}

.quest-wrapper {
  border-radius: 10px;
  background-color: rgba(17, 17, 17, 1);
  display: flex;
  flex-direction: column;
  align-items: start;
  padding: 39px 29px;
  min-height: 650px;
  width: 100%;
  margin-top: 30px;
  margin-left: -30px;
}

/* Для экранов более 1620px */
@media (min-width: 1620px) {
  .greeting-container {
    max-width: 579px;
    flex-grow: 0;
  }

  .quest-container {
    max-width: 975px;
    flex-grow: 0;
  }
}

/* Для экранов среднего размера (до 991px) */
@media (max-width: 991px) {
  .greeting-wrapper, .quest-wrapper {
    padding: 20px;
  }

  .greeting-container, .quest-container {
    max-width: 100%;
    width: 100%;
  }
}

/* Для маленьких экранов (например, мобильных устройств) */
@media (max-width: 576px) {
  .container {
    flex-direction: column;
    align-items: center;
    flex-wrap: wrap; /* Разрешаем перенос элементов */
  }

  .greeting-container, .quest-container {
    width: 100%; /* Убедитесь, что они занимают всю ширину */
    max-width: 100%;
  }

  .greeting-wrapper, .quest-wrapper {
    padding: 15px;
  }

  /* Порядок блоков на маленьких экранах */
  .greeting-container {
    order: 2; /* greeting-wrapper перемещается после quest-wrapper */
  }

  .quest-container {
    order: 1; /* quest-wrapper остается первым */
  }

  /* Сдвигаем greeting-wrapper вправо на маленьких экранах */
  .greeting-wrapper {
    margin-left: 30px; /* Увеличиваем отступ слева, чтобы сдвиг был заметным */
    margin-top: 20px;  /* Сдвиг вверх для выравнивания */
  }

  /* Для маленьких экранов изменяем стили quest-wrapper */
  .quest-wrapper {
    margin-left: 0; /* Убираем сдвиг слева для quest-wrapper */
  }
}

/* Для больших экранов (например, от 577px и выше) */
@media (min-width: 577px) {
  .quest-wrapper {
    margin-left: -30px; /* На больших экранах отступ слева -30px */
  }
}


/* Для маленьких экранов (например, мобильных устройств) */
@media (max-width: 576px) {
  .container {
    flex-direction: column;
    align-items: center;
    /* Убедитесь, что элементы могут переноситься */
    flex-wrap: wrap; /* Разрешаем перенос элементов */
  }

  .greeting-container, .quest-container {
    max-width: 100%;
  }

  .greeting-wrapper, .quest-wrapper {
    padding: 15px;
  }

  /* Порядок блоков на маленьких экранах */
  .greeting-container {
    order: 2; /* greeting-wrapper перемещается после quest-wrapper */
  }

  .quest-container {
    order: 1; /* quest-wrapper остается первым */
  }

  /* Для маленьких экранов изменяем стили quest-wrapper */
  .quest-wrapper {
    margin-left: 20px; /* На маленьких экранах отступ слева 20px */
  }
}

/* Для больших экранов (например, от 576px и выше) */
@media (min-width: 577px) {
  .quest-wrapper {
    margin-left: -30px; /* На больших экранах отступ слева -30px */
  }
}


</style>