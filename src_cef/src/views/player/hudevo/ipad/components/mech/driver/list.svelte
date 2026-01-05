<script>
    //import { translateText } from 'lang'
    import { format } from "@api/formatter";
    import { executeClientToGroup , executeClientAsyncToGroup } from "@api/rage";
    export let closeMenu;

    let listData = [];
    const updateData = () => {
        executeClientAsyncToGroup("mechjob.getList").then((result) => {
            if (result && typeof result === "string")
                listData = JSON.parse(result);
        });
    }
    updateData ();
    import { addListernEvent } from '@api/functions';
    addListernEvent ("phone.mechjob.update", updateData);

    const onTakeOrder = (id) => {
        if (!window.loaderData.delay ("mechjob.onTakeOrder", 2))
            return;

        executeClientToGroup ("mechjob.take", id);
    }
    import { fade } from 'svelte/transition'
</script>

<div in:fade class="box-100">
    <div class="box-between newphone__project_padding20">
        <div class="newphone__maps_header">{(Активные заказы')}</div>
        <div class="phoneicons-add1" on:keypress={() => {}} on:click={closeMenu}></div>
    </div>
    
    <div class="newphone__maps_list newphone__maps_clients">
        {#if listData && typeof listData === "object" && listData.length > 0}
            {#each listData as order}
                <div class="newphone__maps_client">
                    <div class="box-between">
                        <div class="box-column">
                            <div class="box-flex">
                                <div class="newmphone__client_circle mech"></div>
                                <div>{order.area}</div>
                            </div>
                            <div class="gray">{(Дистанция')} {order.dist} {(м')}.</div>
                            <div>{(Клиент')}: <span class="violet">{order.name}</span></div>
                            <!--<div>Вы получите: <span class="green">${format("money", order.price)}</span></div>-->
                        </div>
                        <div class="phoneicons-Button newphone__chevron-back"></div>
                    </div>
                    <div class="newphone__client_button" on:keypress={() => {}} on:click={() => onTakeOrder (order.id)}>{(Взять заказ')}</div>
                </div>
            {/each}
        {:else}
            <div class="newphone__forbes_anon newphone__project_padding20">
                <div class="newphone__forbes_hidden noneelements"></div>
                <div class="gray">{(Активных заказов нет. Но скоро что-то появится..')}</div>
            </div>
        {/if}
    </div>
</div>