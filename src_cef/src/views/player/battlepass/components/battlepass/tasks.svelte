<script>
    import { executeClientAsyncToGroup } from '@api/rage'
    // import { translateText } from 'lang'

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

<div class="missionbp">
    <div class="headmisbp">Задания Уровня</div>
    <div class="listmisbp">
        {#each tasksDay as item}
            <div class="misbp">
                <div class="headmis">
                    <h1>{item.name}</h1>
                    <div class="rewradmis">
                        <p>Награда:</p>
                        <div class="rewradmislist">
                            <span>{item.exp} <svg class="exp" width="12" height="13" viewBox="0 0 12 13" fill="none" xmlns="http://www.w3.org/2000/svg"><g clip-path="url(#clip0_1_3772)"><path d="M3.70247 9.74564L1.84778 6.36L3.70247 2.97437H7.40932L9.26401 6.36L7.40932 9.74564H3.70247Z" fill="#73E7FF"></path><path d="M5.55591 2.97437V9.74564H7.40934L9.26403 6.36L7.40934 2.97437H5.55591Z" fill="#66CCFF"></path><path d="M8.34901 1.25757L8.3425 3.14604L7.03385 3.66108H4.07792L2.76925 3.14604L2.76276 1.25757H8.34901Z" fill="#66CCFF"></path><path d="M11.1118 6.35981L8.34903 11.4621L7.00092 10.875L7.03387 9.05862L8.5118 6.35981L9.69123 5.6731L11.1118 6.35981ZM4.07794 9.05862L4.07143 10.2604L2.76278 11.4621L0 6.35981L1.37545 5.6731L2.60001 6.35981L4.07794 9.05862Z" fill="#59ABFF"></path><path d="M4.07794 3.66108L2.60001 6.35989H0L2.76278 1.25757L4.07794 3.66108Z" fill="#4D87FF"></path><path d="M8.34901 11.4621H2.76276L4.07792 9.05859H7.03385L8.34901 11.4621Z" fill="#66CCFF"></path><path d="M5.55591 11.4621H8.34905L7.03388 9.05859H5.55591V11.4621Z" fill="#4D87FF"></path><path d="M5.55591 3.66108H7.03388L8.34256 3.14604L8.34905 1.25757H5.55591V3.66108Z" fill="#59ABFF"></path><path d="M11.1118 6.35989H8.51181L7.03387 3.66108L8.34904 1.25757L11.1118 6.35989Z" fill="#4D87FF"></path></g><defs><clipPath id="clip0_1_3772"><rect width="11.1118" height="11.72" fill="white" transform="translate(0 0.5)"></rect></clipPath></defs></svg></span>
                        </div>
                    </div>
                </div>
                <div class="descmis">
                    <p>{item.desc}</p>
                </div>
                <div class="bottommis">
                    <p>Прогресс:  <b>{item.count}</b> /{item.maxCount}</p>
                    <span>Ежедневное</span>
                </div>
            </div>
        {/each}
        {#each tasksWeek as item}
            <div class="misbp">
                <div class="headmis">
                    <h1>{item.name}</h1>
                    <div class="rewradmis">
                        <p>Награда:</p>
                        <div class="rewradmislist">
                            <span>{item.exp} <svg class="exp" width="12" height="13" viewBox="0 0 12 13" fill="none" xmlns="http://www.w3.org/2000/svg"><g clip-path="url(#clip0_1_3772)"><path d="M3.70247 9.74564L1.84778 6.36L3.70247 2.97437H7.40932L9.26401 6.36L7.40932 9.74564H3.70247Z" fill="#73E7FF"></path><path d="M5.55591 2.97437V9.74564H7.40934L9.26403 6.36L7.40934 2.97437H5.55591Z" fill="#66CCFF"></path><path d="M8.34901 1.25757L8.3425 3.14604L7.03385 3.66108H4.07792L2.76925 3.14604L2.76276 1.25757H8.34901Z" fill="#66CCFF"></path><path d="M11.1118 6.35981L8.34903 11.4621L7.00092 10.875L7.03387 9.05862L8.5118 6.35981L9.69123 5.6731L11.1118 6.35981ZM4.07794 9.05862L4.07143 10.2604L2.76278 11.4621L0 6.35981L1.37545 5.6731L2.60001 6.35981L4.07794 9.05862Z" fill="#59ABFF"></path><path d="M4.07794 3.66108L2.60001 6.35989H0L2.76278 1.25757L4.07794 3.66108Z" fill="#4D87FF"></path><path d="M8.34901 11.4621H2.76276L4.07792 9.05859H7.03385L8.34901 11.4621Z" fill="#66CCFF"></path><path d="M5.55591 11.4621H8.34905L7.03388 9.05859H5.55591V11.4621Z" fill="#4D87FF"></path><path d="M5.55591 3.66108H7.03388L8.34256 3.14604L8.34905 1.25757H5.55591V3.66108Z" fill="#59ABFF"></path><path d="M11.1118 6.35989H8.51181L7.03387 3.66108L8.34904 1.25757L11.1118 6.35989Z" fill="#4D87FF"></path></g><defs><clipPath id="clip0_1_3772"><rect width="11.1118" height="11.72" fill="white" transform="translate(0 0.5)"></rect></clipPath></defs></svg></span>
                        </div>
                    </div>
                </div>
                <div class="descmis">
                    <p>{item.desc}</p>
                </div>
                <div class="bottommis">
                    <p>Прогресс:  <b>{item.count}</b> /{item.maxCount}</p>
                    <span>Еженедельное</span>
                </div>
            </div>
        {/each}
    </div>
</div>