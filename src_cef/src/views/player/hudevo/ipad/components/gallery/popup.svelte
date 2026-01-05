<script>
    //import { translateText } from 'lang'
    import { loadImage } from '@api/functions'

    import {executeClient, executeClientAsyncToGroup} from "@api/rage";
    import { selectedImage, selectedImageFunc } from './../../stores'

    let data = []

    executeClientAsyncToGroup("getGallery").then((result) => {
        if (result && typeof result === "string")
            data = JSON.parse(result);
    });

    let useImage = false;

    const onCancel = () => {
        selectedImage.set(false);
        selectedImageFunc.set(false);
    }

    const selectImage = (link) => {
        if (typeof $selectedImageFunc === "function")
            $selectedImageFunc (link);

        onCancel ();
    }

    const onCamera = () => {
        const phoneClass = document.querySelector('.newphone__image');
        phoneClass.classList.add('phone__camera');

        setTimeout(() => {

            window.router.setPopUp("PopupCamera", $selectedImageFunc)
            executeClient ("camera.open");
            phoneClass.classList.remove('phone__camera');

            onCancel ();
        }, 150)
    }
    import { fade } from 'svelte/transition'
</script>
<div class="newphone__popup b-2" in:fade>
    {#if !useImage}
        <div class="newphone__popup">
            <div class="newphone__popup_element" on:keypress={() => {}} on:click={onCamera}>{(Сделать фото')}</div>
            <div class="newphone__popup_element" on:keypress={() => {}} on:click={() => useImage = true}>{(Выбрать из галереи')}</div>
            <div class="newphone__popup_element red" on:keypress={() => {}} on:click={onCancel}>{(Отмена')}</div>
        </div>
    {:else}
        <div class="newphone__gallery newphone__popup_border">
            <div class="box-between w-1 newphone__project_padding20 pt-20">
                <div class="newphone__maps_header">{(Последние фото')}</div>
                <div class="phoneicons-add1" on:keypress={() => {}} on:click={() => useImage = false}></div>
            </div>
            {#if data.length}
            <div class="newphone__gallery_grid">
                {#each data as item}
                    <div class="newphone__gallery_item" use:loadImage={item[0]} on:keypress={() => {}} on:click={() => selectImage (item[0])} />
                {/each}
            </div>
            {:else}
                <div class="newphone__gallery_nophoto">{(У вас нет сохраненных фото')}</div>
            {/if}
        </div>
    {/if}
</div>