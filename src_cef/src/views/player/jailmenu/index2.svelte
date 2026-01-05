<script>
    import { executeClient } from '@api/rage'
    import { onDestroy } from 'svelte'

    import './main.css'
    let uuiduser;
    let user;
    let genderuser;
    let numberuser;
    let cyduser;
    let timejail;
    let reason;
    let zalog = "false";

    window.jailmenu = function (uuid, name, gender, number, cyd) {
        uuiduser = uuid;
        user = name;
        genderuser = gender;
        numberuser = number;
        cyduser = cyd;
    };

    const jail = (id) => {
        executeClient ('client.info.jailmenu.user', id, timejail, reason, zalog);
    };

    const no = () => {
        executeClient ('client.info.jailmenu.exit');
    };

    const selectzalog1 = () => {
        zalog = "true";
    };

    const selectzalog2 = () => {
        zalog = "false";
    };

</script>

<div class="jailmenuaqua">
    <div class="jailhead">
        <img src="https://imgur.com/bZLbktP.png" alt=""/>
        <div class="jhname">
            <h1>Произвести арест</h1>
            <p>Los Santos Police Department</p>
        </div>
        <div class="closed" on:keypress on:click={no}>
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
        <input placeholder="0" min="0" bind:value={timejail}>
        <p>Минут</p>
        <input class="range" type="range" min="0" max="100" bind:value={timejail}>
    </div>
    <div class="rangeusejail">
        <p>Возможность выйти под залог</p>
        {#if zalog == "false"}
            <svg width="37" height="20" viewBox="0 0 37 20" fill="none" xmlns="http://www.w3.org/2000/svg" on:keypress={() => {}} on:click={() => selectzalog1}>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M11.4802 0.0594527C12.7399 -0.00506307 13.9982 9.81929e-05 15.2579 9.81929e-05C15.2666 9.81929e-05 21.6413 9.81929e-05 21.6413 9.81929e-05C22.9256 9.81929e-05 24.1839 -0.00506307 25.4429 0.0594527C26.5875 0.117517 27.7024 0.241387 28.8123 0.51816C31.1486 1.10009 33.1888 2.31557 34.6635 4.03879C36.1296 5.75104 36.9231 7.84716 36.9231 9.9994C36.9231 12.1542 36.1296 14.2491 34.6635 15.9613C33.1888 17.6839 31.1486 18.9 28.8123 19.4819C27.7024 19.7587 26.5875 19.8819 25.4429 19.9406C24.1839 20.0052 22.9256 19.9994 21.6659 19.9994C21.6572 19.9994 15.2811 20 15.2811 20C13.9982 19.9994 12.7399 20.0052 11.4802 19.9406C10.3363 19.8819 9.22136 19.7587 8.11149 19.4819C5.7752 18.9 3.73502 17.6839 2.26027 15.9613C0.794208 14.2491 0 12.1542 0 10C0 7.84716 0.794208 5.75104 2.26027 4.03879C3.73502 2.31557 5.7752 1.10009 8.11149 0.51816C9.22136 0.241387 10.3363 0.117517 11.4802 0.0594527Z" fill="#272727" fill-opacity="0.15"/>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M10.7701 18.4617C15.4433 18.4617 19.2317 14.6733 19.2317 10.0001C19.2317 5.32693 15.4433 1.53857 10.7701 1.53857C6.09695 1.53857 2.30859 5.32693 2.30859 10.0001C2.30859 14.6733 6.09695 18.4617 10.7701 18.4617Z" fill="white" fill-opacity="0.6"/>
            </svg>
            {:else}
            <svg width="37" height="20" viewBox="0 0 37 20" fill="none" xmlns="http://www.w3.org/2000/svg" on:keypress={() => {}} on:click={() => selectzalog2}>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M11.4802 0.0594527C12.7399 -0.00506307 13.9982 9.81929e-05 15.2579 9.81929e-05C15.2666 9.81929e-05 21.6413 9.81929e-05 21.6413 9.81929e-05C22.9256 9.81929e-05 24.1839 -0.00506307 25.4429 0.0594527C26.5875 0.117517 27.7024 0.241387 28.8123 0.51816C31.1486 1.10009 33.1888 2.31557 34.6635 4.03879C36.1296 5.75104 36.9231 7.84716 36.9231 9.9994C36.9231 12.1542 36.1296 14.2491 34.6635 15.9613C33.1888 17.6839 31.1486 18.9 28.8123 19.4819C27.7024 19.7587 26.5875 19.8819 25.4429 19.9406C24.1839 20.0052 22.9256 19.9994 21.6659 19.9994C21.6572 19.9994 15.2811 20 15.2811 20C13.9982 19.9994 12.7399 20.0052 11.4802 19.9406C10.3363 19.8819 9.22136 19.7587 8.11149 19.4819C5.7752 18.9 3.73502 17.6839 2.26027 15.9613C0.794208 14.2491 0 12.1542 0 10C0 7.84716 0.794208 5.75104 2.26027 4.03879C3.73502 2.31557 5.7752 1.10009 8.11149 0.51816C9.22136 0.241387 10.3363 0.117517 11.4802 0.0594527Z" fill="#1772D9"/>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M26.1515 18.4617C30.8247 18.4617 34.613 14.6733 34.613 10.0001C34.613 5.32693 30.8247 1.53857 26.1515 1.53857C21.4783 1.53857 17.6899 5.32693 17.6899 10.0001C17.6899 14.6733 21.4783 18.4617 26.1515 18.4617Z" fill="white"/>
            </svg> 
        {/if}                    
    </div>
    <h1>Причина заключения</h1>
    <div class="bginput1">
        <input placeholder="Перечислите номера статей через запятую" bind:value={reason}>
    </div>
    <div class="btns">
        <div class="btnj" on:keypress on:click={jail}>
            <p>Арестовать</p>
        </div>
        <div class="btnj" on:keypress on:click={no}>
            <p>Отмена</p>
        </div>
    </div>
</div>