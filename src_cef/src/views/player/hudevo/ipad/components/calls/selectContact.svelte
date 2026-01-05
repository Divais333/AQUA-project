<script>
    //import { translateText } from 'lang'
    import { addListernEvent } from '@api/functions'

    export let updateListContacts;

    import { validate } from 'api/validation';
    import { selectedImage, selectedImageFunc, selectNumber } from './../../stores'
    import { executeClientToGroup, executeClientAsyncToGroup } from '@api/rage'
    import { onCall, onMessage } from "@/views/player/hudevo/phonenew/data";

    let contactData = {};

    const getContact = () => {
        executeClientAsyncToGroup("getContact", $selectNumber).then((result) => {
            if (result && typeof result === "string") {
                contactData = JSON.parse(result);
            }
        });
    }

    getContact ();
    let isEdit = false;


    const onClose = () => {
        selectNumber.set(null);
    }

    let nameValue;
    let avatarValue;
    const updateEditStatus = () => {
        nameValue = contactData.Name;
        avatarValue = contactData.Avatar;
        isEdit = !isEdit;
    }


    const sendImage = (link) => {
        if (link && typeof link === "string") {
            avatarValue = link;
        }
    }

    const getAvatar = (avatar) => {
        if (typeof avatar === "string" && avatar.length > 6)
            return `background-image: url(${avatar})`;

        return "";
    }

    addListernEvent ("cameraLink", sendImage)

    const onPopupImage = () => {
        selectedImage.set(true)
        selectedImageFunc.set(sendImage)
    }

    const onUpdateContact = () => {

        let check;

        check = validate("phonename", nameValue);
        if(!check.valid) {
            window.notificationAdd(4, 9, check.text, 3000);
            return;
        }

        executeClientToGroup ("updateContact", $selectNumber, nameValue, avatarValue);
        updateEditStatus ();

        //
        getContact ();
        updateListContacts ();

    }

    //

    const onAddBlackList = () => {
        executeClientAsyncToGroup("addBlackList", $selectNumber).then((result) => {
            if (result)
                contactData.IsBlackList = true;
        });
    }

    const onDellBlackList = () => {
        executeClientAsyncToGroup("dellBlackList", $selectNumber).then((result) => {
            if (result)
                contactData.IsBlackList = false;
        });
    }

    //

    const onDellContact = () => {
        executeClientAsyncToGroup("dellContact", $selectNumber).then((result) => {
            if (result) {
                onClose ();
                //
                updateListContacts ();
            }
        });
    }

    import { fade } from 'svelte/transition'
    import { onInputFocus, onInputBlur } from "@/views/player/hudevo/phonenew/data";

    import { onDestroy } from 'svelte'
    onDestroy(() => {
        onInputBlur ();
    });
</script>


{#if !isEdit}
    <div class="box-between w-1 blue newphone__project_padding16" in:fade>
        <div class="box-flex" on:keypress={() => {}} on:click={onClose}>
            <div class="phoneicons-Vector-Stroke"></div>
            <div>{(Контакты')}</div>
        </div>
        {#if !contactData.IsSystem && contactData.IsAdded}
        <div class="box-flex" on:keypress={() => {}} on:click={updateEditStatus}>
            <div>{(Изменить')}</div>
        </div>
        {/if}
    </div>
    <div class="newphone__contacts_bigicon" class:phoneicons-contacts={!getAvatar(contactData.Avatar).length} style={getAvatar(contactData.Avatar)}></div>
    <div class="newphone__contacts_name newphone__project_padding16">{contactData.Name}</div>
    <div class="box-between box-center w-1 newphone__project_padding16">
        <div class="newphone__contacts_box" on:keypress={() => {}} on:click={() => onMessage (contactData.Number)}>
            <div class="phoneicons-chat newphone__contacts_but"></div>
            <div>{(Написать')}</div>
        </div>
        {#if !contactData.IsSystem}
        <div class="newphone__contacts_box" on:keypress={() => {}} on:click={() => onCall (contactData.Number)}>
            <div class="phoneicons-call newphone__contacts_but"></div>
            <div>{(Позвонить')}</div>
        </div>
        {/if}
    </div>
    <div class="newphone__contacts_number">
        <div class="newphone__project_padding16">{(Номер телефона')}</div>
        <div class="newphone__project_padding16 blue">{contactData.Number}</div>
    </div>
    {#if !contactData.IsSystem}
        {#if !contactData.IsAdded}
            <div class="newphone__contacts_button blue" on:keypress={() => {}} on:click>{(Добавить контакт')}</div>
        {/if}
        {#if contactData.IsBlackList}
            <div class="newphone__contacts_button blue" on:keypress={() => {}} on:click={onDellBlackList}>
                {(Разблокировать контакт')}
            </div>
        {:else}
            <div class="newphone__contacts_button blue" on:keypress={() => {}} on:click={onAddBlackList}>
                {(Заблокировать контакт')}
            </div>
        {/if}
        {#if contactData.IsAdded}
        <div class="newphone__contacts_button red" on:keypress={() => {}} on:click={onDellContact}>{(Удалить контакт')}</div>
        {/if}
    {/if}
{:else}
    <div class="w-1 box-between newphone__project_padding16" in:fade>
        <div></div>
        <div class="phoneicons-add1" on:keypress={() => {}} on:click={updateEditStatus}></div>
    </div>
    <div class="newphone__contacts_bigicon hover" class:phoneicons-contacts={!getAvatar(avatarValue).length} style={getAvatar(avatarValue)} on:keypress={() => {}} on:click={onPopupImage}></div>
    <div class="newphone__addcontact_element edit">
        <div class="gray">{(Имя')}</div>
        <input type="text" class="newphone__addcontact_input" placeholder={(Eingeben..')} bind:value={nameValue} on:focus={onInputFocus} on:blur={onInputBlur}>
    </div>
    <div class="newphone__addcontact_element edit">
        <div class="gray">{(Номер')}</div>
        <input type="text" class="newphone__addcontact_input" placeholder={(Eingeben.. ')} value={$selectNumber} disabled>
    </div>
    <div class="newphone__addcontact_button" on:keypress={() => {}} on:click={onUpdateContact}>
        {(Изменить контакт')}
    </div>
{/if}