<script>
    import { executeClient } from '@api/rage';
    import { onDestroy } from 'svelte';

    import './main.css';

    let uuiduser;
    let user;
    let genderuser;
    let numberuser;
    let cyduser = 0; // Начальное значение

    // Переменные для сбора данных с инпутов
    let jailtime = 0;
    let reason = '';
    let zalog = false; // Переменная для хранения состояния чекбокса

    window.jailmenu = function (uuid, name, gender, number, cyd) {
        uuiduser = uuid;
        user = name;
        genderuser = gender;
        numberuser = number;
        cyduser = cyd !== undefined ? cyd : 0; // Проверка на undefined
        jailtime = cyduser * 10 * 60 / 60; // Обновляем jailtime при загрузке меню
    };

    const jail = () => {
        executeClient('client.info.jailmenu.user', uuiduser, jailtime, reason, zalog);
    };

    const no = () => {
        executeClient('client.info.jailmenu.exit');
    };

</script>

<div class="jailmenuaqua">
    <div class="jailhead">
        <img src="https://imgur.com/bZLbktP.png" alt=""/>
        <div class="jhname">
            <h1>Произвести арест</h1>
            <p>Los Santos Police Department</p>
        </div>
        <div class="closed" on:click={no}>
            <p>X</p>
        </div>                 
    </div>
    <div class="bginfouser">
        <img src="https://imgur.com/JKvErgG.png" alt=""/>
        <div class="iuser">
            <h1>{user}</h1>
            <div class="dopinfo">
                <p>Static ID: <b>#{uuiduser}</b></p>
                <p>Пол: <b>{genderuser ? "Мужской" : "Женский"}</b></p>
                <p>Телефон: <b>{numberuser}</b></p>
                <p>Судимости: <b>{cyduser}</b></p>
            </div>
        </div>
    </div>
    <h1>Срок заключения</h1>
    <div class="bginput">
        <input type="number" bind:value={jailtime} placeholder="0" min="0">
        <p>Минут</p>
    </div>

        <div class="jhname">
                      <h1>Возможность выйти под залог</h1>
       <div class="switch-container">
        <label class="switch">
            <input type="checkbox" bind:checked={zalog}>
            <span class="slider"></span>
        </label>
    </div>
  </div>

    <h1>Причина заключения</h1>
    <div class="bginput1">
        <input type="text" bind:value={reason} placeholder="Перечислите номера статей через запятую">
    </div>
    <div class="btns">
        <div class="btnj" on:click={jail}>
            <p>Арестовать</p>
        </div>
        <div class="btnj" on:click={no}>
            <p>Отмена</p>
        </div>
    </div>
</div>

<style>
.switch-container {
    display: flex;
    align-items: center;
    justify-content: space-between; /* Располагает текст и слайдер по краям контейнера */
    margin-top: 10px;
    margin-bottom: 10px;
    width: 100%;
}

.label-text {
    font-size: 18px;
    margin-right: 10px; /* Расстояние между текстом и слайдером */
    white-space: nowrap; /* Не переносить текст на новую строку */
}

.switch {
    position: relative;
    display: inline-block;
    width: 60px; /* Ширина переключателя */
    height: 30px; /* Высота переключателя */
}

.switch input {
    opacity: 0;
    width: 0;
    height: 0;
}

.slider {
    position: absolute;
    cursor: pointer;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background-color: #ccc;
    transition: .4s;
    border-radius: 15px; /* Скругленные углы */
}

.slider:before {
    position: absolute;
    content: "";
    height: 26px; /* Высота кнопки */
    width: 26px; /* Ширина кнопки */
    left: 2px; /* Отступ слева от контейнера */
    bottom: 2px; /* Отступ снизу от контейнера */
    background-color: white;
    transition: .4s;
    border-radius: 50%;
}

input:checked + .slider {
    background-color: #2196F3;
}

input:checked + .slider:before {
    transform: translateX(30px); /* Двигаем кнопку вправо */
}

</style>