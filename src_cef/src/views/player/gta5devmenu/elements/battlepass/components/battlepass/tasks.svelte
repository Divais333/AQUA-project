<script>
    import { setGroup, executeClientAsyncToGroup } from '@api/rage'
    setGroup (".battlepass.");

    let tasksDay = [];
    executeClientAsyncToGroup("getTasksDay").then((result) => {
        if (result && typeof result === "string")
            tasksDay = JSON.parse(result);
    });

    let tasksWeek = [];
    executeClientAsyncToGroup("getTasksWeek").then((result) => {
        if (result && typeof result === "string")
            tasksWeek = JSON.parse(result);
    });
</script>

<div class="battlepass2">
    {#each tasksDay as item}
        <div class="blockmisson">
            <div class="headmis">
                <h1>{item.name}</h1>
                <p>Награда: <b>{item.exp}</b></p>
                <svg width="16" height="16" viewBox="0 0 16 16" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <path d="M5.33075 12.622L2.66016 7.99996L5.33075 3.37793H10.6683L13.3389 7.99996L10.6683 12.622H5.33075Z" fill="#73E7FF"/>
                    <path d="M8 3.37793V12.622H10.6688L13.3394 7.99996L10.6688 3.37793H8Z" fill="#66CCFF"/>
                    <path d="M12.0222 1.03418L12.0129 3.6123L10.1285 4.31543H5.87223L3.98786 3.6123L3.97852 1.03418H12.0222Z" fill="#66CCFF"/>
                    <path d="M16 8L12.0219 14.9656L10.0807 14.1641L10.1282 11.6844L12.2563 8L13.9545 7.0625L16 8ZM5.87187 11.6844L5.8625 13.325L3.97816 14.9656L0 8L1.98053 7.0625L3.74378 8L5.87187 11.6844Z" fill="#59ABFF"/>
                    <path d="M5.87188 4.31543L3.74378 7.9998H0L3.97816 1.03418L5.87188 4.31543Z" fill="#4D87FF"/>
                    <path d="M12.0222 14.9653H3.97852L5.87223 11.6841H10.1285L12.0222 14.9653Z" fill="#66CCFF"/>
                    <path d="M8 14.9653H12.0219L10.1282 11.6841H8V14.9653Z" fill="#4D87FF"/>
                    <path d="M8 4.31543H10.1282L12.0125 3.6123L12.0219 1.03418H8V4.31543Z" fill="#59ABFF"/>
                    <path d="M16.0007 7.9998H12.257L10.1289 4.31543L12.0226 1.03418L16.0007 7.9998Z" fill="#4D87FF"/>
                </svg>                                    
            </div>
            <div class="descmis">
                <p>{item.desc}</p>
            </div>
            <div class="bottommis">
                <p>Прогресс:  <b>{item.count}</b> / {item.maxCount}</p>
                <span>Ежедневное</span>
            </div>
            <div class="missbar">
                <div class="progbar" style="width: {100 / item.maxCount * item.count}%;"></div>
            </div>
        </div>
    {/each}
    {#each tasksWeek as item}
        <div class="blockmisson">
            <div class="headmis">
                <h1>{item.name}</h1>
                <p>Награда: <b>{item.exp}</b></p>
                <svg width="16" height="16" viewBox="0 0 16 16" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <path d="M5.33075 12.622L2.66016 7.99996L5.33075 3.37793H10.6683L13.3389 7.99996L10.6683 12.622H5.33075Z" fill="#73E7FF"/>
                    <path d="M8 3.37793V12.622H10.6688L13.3394 7.99996L10.6688 3.37793H8Z" fill="#66CCFF"/>
                    <path d="M12.0222 1.03418L12.0129 3.6123L10.1285 4.31543H5.87223L3.98786 3.6123L3.97852 1.03418H12.0222Z" fill="#66CCFF"/>
                    <path d="M16 8L12.0219 14.9656L10.0807 14.1641L10.1282 11.6844L12.2563 8L13.9545 7.0625L16 8ZM5.87187 11.6844L5.8625 13.325L3.97816 14.9656L0 8L1.98053 7.0625L3.74378 8L5.87187 11.6844Z" fill="#59ABFF"/>
                    <path d="M5.87188 4.31543L3.74378 7.9998H0L3.97816 1.03418L5.87188 4.31543Z" fill="#4D87FF"/>
                    <path d="M12.0222 14.9653H3.97852L5.87223 11.6841H10.1285L12.0222 14.9653Z" fill="#66CCFF"/>
                    <path d="M8 14.9653H12.0219L10.1282 11.6841H8V14.9653Z" fill="#4D87FF"/>
                    <path d="M8 4.31543H10.1282L12.0125 3.6123L12.0219 1.03418H8V4.31543Z" fill="#59ABFF"/>
                    <path d="M16.0007 7.9998H12.257L10.1289 4.31543L12.0226 1.03418L16.0007 7.9998Z" fill="#4D87FF"/>
                </svg>                                    
            </div>
            <div class="descmis">
                <p>{item.desc}</p>
            </div>
            <div class="bottommis">
                <p>Прогресс:  <b>{item.count}</b> / {item.maxCount}</p>
                <span>Еженедельное</span>
            </div>
            <div class="missbar">
                <div class="progbar" style="width: {100 / item.maxCount * item.count}%;"></div>
            </div>
        </div>
    {/each}
</div>