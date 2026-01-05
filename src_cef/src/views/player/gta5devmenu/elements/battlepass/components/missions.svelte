<script>
    import ProgressBar from 'progressbar.js';

    import { setGroup, executeClientToGroup, executeClientAsyncToGroup } from '@api/rage'
    setGroup (".battlepass.");


    let missionsArray = [];


    const getMissions = (index) => {

        executeClientAsyncToGroup("getMissions", index).then((result) => {
            if (result && typeof result === "string")
                missionsArray = JSON.parse(result)
        });
    }

    getMissions(0);

    //

    const statusData = {
        closed: 0,
        selected: 1,
        done: 2,
        active: 3
    }

    const lineData = [
        "battlepassicons-bottom-top-right1",
        "",
        "battlepassicons-top-bottom",
        "",
        "",
        "",
        "",
        "",
        "",
        "",
        "",
        "battlepassicons-bottom-top-right1",
        "battlepassicons-top-bottom-right",
        "",
        "",
        "",
        "",
        "",
        ""
    ];

    let hoverMission = false;
    import { spring } from 'svelte/motion';

    let coords = spring({ x: 0, y: 0 }, {
        stiffness: 1.0,
        damping: 1.0
    });

    let offsetInElementX = 0;
    let offsetInElementY = 0;
    const handleFavoriteSlotMouseEnter = (event, index) => {
        const target = event.target.getBoundingClientRect();

        offsetInElementX = 15 * (target.height / 100);
        offsetInElementY = 125 * (target.height / 100);

        coords.set({ x: event.clientX, y: event.clientY });

        hoverMission = missionsArray [index];
        hoverMission.i = index;
    }

    const handleFavoriteSlotMouseLeave = () => {
        hoverMission = false;
    }

    // Глобальные эвенты
    const handleGlobalMouseMove = (event) => {
        if (hoverMission !== false) {
            coords.set({ x: event.clientX, y: event.clientY });
        }
    }

    //

    const isStatusActive = (status) => status === statusData.done;

    const isActiveLine = (index, missions) => {

        if ((index === 0 || index === 2) && isStatusActive (missions [0].status))
            return true;

        if ((index === 1) && isStatusActive (missions [1].status))
            return true;

        if ((index === 3) && isStatusActive (missions [3].status))
            return true;

        if ((index === 4) && isStatusActive (missions [4].status))
            return true;

        //


        if ((index === 5) && isStatusActive (missions [2].status))
            return true;

        if ((index === 6 || index === 9) && isStatusActive (missions [6].status))
            return true;

        if ((index === 7) && isStatusActive (missions [7].status))
            return true;

        if ((index === 8) && isStatusActive (missions [8].status))
            return true;

        if ((index === 10) && isStatusActive (missions [10].status))
            return true;

        if ((index === 11 || index === 12) && isStatusActive (missions [11].status))
            return true;

        if ((index === 13) && isStatusActive (missions [12].status))
            return true;

        if ((index === 14) && isStatusActive (missions [13].status))
            return true;

        if ((index === 15) && isStatusActive (missions [15].status))
            return true;

        if ((index === 16) && isStatusActive (missions [16].status))
            return true;

        if ((index === 17) && isStatusActive (missions [17].status))
            return true;

        if ((index === 18) && isStatusActive (missions [18].status))
            return true;

        return false;
    }


    const isActiveBox = (index) => {

        if ((index === 1 || index === 2) && isStatusActive (missionsArray [0].status))
            return true;

        if ((index === 3) && isStatusActive (missionsArray [1].status))
            return true;

        if ((index === 4) && isStatusActive (missionsArray [3].status))
            return true;

        if ((index === 5) && isStatusActive (missionsArray [4].status))
            return true;

        //

        if ((index === 6) && isStatusActive (missionsArray [2].status))
            return true;

        if ((index === 7 || index === 10) && isStatusActive (missionsArray [6].status))
            return true;

        if ((index === 8) && isStatusActive (missionsArray [7].status))
            return true;

        if ((index === 9) && isStatusActive (missionsArray [8].status))
            return true;

        if ((index === 11) && isStatusActive (missionsArray [10].status))
            return true;

        if ((index === 12 || index === 13) && isStatusActive (missionsArray [11].status))
            return true;

        if ((index === 14) && isStatusActive (missionsArray [12].status))
            return true;

        if ((index === 15) && isStatusActive (missionsArray [13].status))
            return true;

        if ((index === 16) && isStatusActive (missionsArray [15].status))
            return true;

        if ((index === 17) && isStatusActive (missionsArray [16].status))
            return true;

        if ((index === 18) && isStatusActive (missionsArray [17].status))
            return true;

        if ((index === 19) && isStatusActive (missionsArray [18].status))
            return true

        if ((index === 20) && isStatusActive (missionsArray [19].status))
            return true;

        return false;
    }

    let progressBarId = null;

    const CreateProgressBar = (index, id) => {
        if (!window.loaderData.delay ("battlePass.CreateProgressBar", 1))
            return;

        if (progressBarId !== null)
            progressBarId.destroy();

        progressBarId = new ProgressBar.Circle("#progressBarKey" + index, {
            color: '#6495ED',
            strokeWidth: 6,
            trailWidth: 8,
            easing: 'easeInOut',
            duration: 900,
            trailColor: 'rgba(140, 149, 237, 0)', //цвет фонового кружка
            text: {
                autoStyleContainer: false
            },
            from: { width: 4 },
            to: { width: 6 },
            // Set default step function for all animate calls
            step: function(state, circle) {
                circle.path.setAttribute('stroke-width', state.width);
            }
        });

        StartTimer (id);
    };

    let intervalId = null;

    const StartTimer = (index) => {
        let progress = 0;
        intervalId = setInterval (() => {
            progress += 10;

            if (progress < 1000) {
                progressBarId.set(progress / 1000);
            } else {
                Clear (index);
                //Конец
            }
        }, 8);
    }

    const Clear = (id = -1) => {

        if (typeof id === "number")
            executeClientToGroup ("setMissions", id)

        if (intervalId !== null)
            clearInterval (intervalId);

        intervalId = null;

        if (progressBarId !== null)
            progressBarId.destroy();

        progressBarId = null;
    };

    import { addListernEvent } from '@api/functions'
    addListernEvent ("updateMissions", () => {
        getMissions(0);
    })

    let boxPopup;
    const fixOutToX = (coordsX, offset, element) => {
        if (!element) return coordsX;
        else if (document.querySelector('#battlepass1')) {
            let mainWidth = document.querySelector('#battlepass1').getBoundingClientRect().width;
            let elementWidth = element.getBoundingClientRect().width;
            if ((elementWidth + coordsX + offset) >= mainWidth) return coordsX - offset - elementWidth;
            return coordsX + offset;
        }
        return coordsX + offset;
    }

    const onSkip = () => {
        if (!window.loaderData.delay ("battlePass.onSkip", 1))
            return;

        executeClientToGroup ("skip")

    };
</script>

<svelte:window on:mousemove={handleGlobalMouseMove} on:mouseup={Clear} />

{#if hoverMission !== false}
    <div bind:this={boxPopup} class="hovermisson" style={`top:${$coords.y - offsetInElementY}px;left:${fixOutToX ($coords.x, offsetInElementX, boxPopup)}px;`}>
        <div class="headmis">
            <h1>{hoverMission.name} ({#if hoverMission.title == "Лёгкое задание"}<b style="color: rgb(50, 166, 134);">Легко</b>{/if}{#if hoverMission.title == "Необычное задание"}<b style="color: rgb(248, 201, 65);">Нормально</b>{/if}{#if hoverMission.title == "Сложное задание"}<b style="color: rgb(253, 33, 61);">Сложно</b>{/if})</h1>
            <div class="rewradmis">
                <p>Награда:</p>
                <div class="rewradmislist">
                    <span>2 <svg class="exp" width="12" height="13" viewBox="0 0 12 13" fill="none" xmlns="http://www.w3.org/2000/svg"><g clip-path="url(#clip0_1_3772)"><path d="M3.70247 9.74564L1.84778 6.36L3.70247 2.97437H7.40932L9.26401 6.36L7.40932 9.74564H3.70247Z" fill="#73E7FF"></path><path d="M5.55591 2.97437V9.74564H7.40934L9.26403 6.36L7.40934 2.97437H5.55591Z" fill="#66CCFF"></path><path d="M8.34901 1.25757L8.3425 3.14604L7.03385 3.66108H4.07792L2.76925 3.14604L2.76276 1.25757H8.34901Z" fill="#66CCFF"></path><path d="M11.1118 6.35981L8.34903 11.4621L7.00092 10.875L7.03387 9.05862L8.5118 6.35981L9.69123 5.6731L11.1118 6.35981ZM4.07794 9.05862L4.07143 10.2604L2.76278 11.4621L0 6.35981L1.37545 5.6731L2.60001 6.35981L4.07794 9.05862Z" fill="#59ABFF"></path><path d="M4.07794 3.66108L2.60001 6.35989H0L2.76278 1.25757L4.07794 3.66108Z" fill="#4D87FF"></path><path d="M8.34901 11.4621H2.76276L4.07792 9.05859H7.03385L8.34901 11.4621Z" fill="#66CCFF"></path><path d="M5.55591 11.4621H8.34905L7.03388 9.05859H5.55591V11.4621Z" fill="#4D87FF"></path><path d="M5.55591 3.66108H7.03388L8.34256 3.14604L8.34905 1.25757H5.55591V3.66108Z" fill="#59ABFF"></path><path d="M11.1118 6.35989H8.51181L7.03387 3.66108L8.34904 1.25757L11.1118 6.35989Z" fill="#4D87FF"></path></g><defs><clipPath id="clip0_1_3772"><rect width="11.1118" height="11.72" fill="white" transform="translate(0 0.5)"></rect></clipPath></defs></svg></span>
                    <span>{hoverMission.money} <svg class="money" width="16" height="16" viewBox="0 0 16 16" fill="none" xmlns="http://www.w3.org/2000/svg"><g clip-path="url(#clip0_1_4840)"><path d="M6.85405 15.4348L1.80848 11.496C1.56935 11.3093 1.5274 10.9641 1.71476 10.7252L9.9622 0.210653C10.1493 -0.0278984 10.4944 -0.0701358 10.7331 0.116263L15.7787 4.05513C16.0179 4.24178 16.0598 4.58699 15.8724 4.8259L7.62501 15.3404C7.43787 15.579 7.09286 15.6212 6.85405 15.4348Z" fill="#57AD7B"></path><path d="M3.66841 15.7569L0.103824 10.4452C-0.0651903 10.1934 0.00235097 9.85213 0.254617 9.68321L11.3656 2.24437C11.6175 2.07568 11.9585 2.1428 12.1273 2.39436L15.6919 7.70601C15.8609 7.95785 15.7934 8.2991 15.5411 8.46802L4.43013 15.9069C4.17816 16.0756 3.83723 16.0084 3.66841 15.7569Z" fill="#81CDA1"></path><path d="M15.6918 7.70601L12.1272 2.39436C11.9584 2.1428 11.6175 2.07568 11.3655 2.24437L10.9331 2.53385L14.4041 7.70601C14.5731 7.95785 14.5056 8.2991 14.2533 8.46802L3.57471 15.6174L3.66832 15.7569C3.83715 16.0084 4.17807 16.0756 4.43005 15.9069L15.541 8.46802C15.7933 8.2991 15.8608 7.95785 15.6918 7.70601Z" fill="#60BF88"></path><path d="M10.8248 9.25356C10.9187 7.63959 9.685 6.255 8.0692 6.16098C6.4534 6.06697 5.06741 7.29913 4.9735 8.9131C4.87959 10.5271 6.11333 11.9117 7.72913 12.0057C9.34492 12.0997 10.7309 10.8675 10.8248 9.25356Z" fill="#29795D"></path><path d="M1.77511 8.66541C2.50722 9.75634 2.21542 11.2335 1.12336 11.9646L0.103356 10.4447C-0.0654323 10.1932 0.00226992 9.85234 0.2546 9.68342L1.77511 8.66541ZM2.65119 14.2413C3.74556 13.5086 5.225 13.7971 5.95556 14.8857L4.43083 15.9066C4.17853 16.0755 3.83715 16.0085 3.66836 15.757L2.65119 14.2413ZM14.0213 9.48721C13.2892 8.39628 13.581 6.91916 14.673 6.18802L15.6931 7.70792C15.8618 7.95945 15.7941 8.30028 15.5418 8.46919L14.0213 9.48721ZM13.1452 3.91135C12.0508 4.64407 10.5714 4.35552 9.84085 3.26688L11.3656 2.24606C11.6179 2.07714 11.9593 2.14411 12.128 2.3956L13.1452 3.91135Z" fill="#29795D"></path><path d="M11.575 6.85551C11.5232 6.85557 11.4727 6.83897 11.4311 6.80814C11.3894 6.77732 11.3588 6.73392 11.3437 6.68435C11.3286 6.63478 11.3299 6.58167 11.3473 6.53287C11.3647 6.48407 11.3974 6.44217 11.4405 6.41337L12.5771 5.65239C12.6035 5.63475 12.633 5.62247 12.6641 5.61625C12.6952 5.61004 12.7272 5.61001 12.7583 5.61617C12.7894 5.62233 12.819 5.63455 12.8454 5.65215C12.8718 5.66974 12.8944 5.69235 12.9121 5.7187C12.9297 5.74505 12.942 5.77462 12.9482 5.80571C12.9544 5.8368 12.9544 5.86882 12.9483 5.89992C12.9421 5.93103 12.9299 5.96062 12.9123 5.987C12.8947 6.01338 12.8721 6.03603 12.8458 6.05367L11.7091 6.81465C11.6695 6.8413 11.6228 6.85552 11.575 6.85551ZM3.08447 12.54C3.03266 12.54 2.98222 12.5234 2.94058 12.4926C2.89894 12.4618 2.86831 12.4184 2.85323 12.3688C2.83815 12.3193 2.83941 12.2662 2.85682 12.2174C2.87424 12.1686 2.90688 12.1267 2.94994 12.0979L4.08655 11.3369C4.13976 11.3018 4.20471 11.2891 4.26722 11.3017C4.32972 11.3143 4.38472 11.3511 4.42019 11.4041C4.45566 11.4571 4.46874 11.5219 4.45656 11.5845C4.44439 11.6471 4.40795 11.7023 4.3552 11.7381L3.21859 12.4991C3.17893 12.5258 3.13224 12.54 3.08447 12.54Z" fill="#29795D"></path><path d="M9.0262 10.3591C9.37434 10.0003 9.38567 9.50388 9.22728 9.15278C9.02041 8.69435 8.56446 8.48078 8.06553 8.60878C8.00552 8.62417 7.944 8.63949 7.88206 8.65407L7.33429 7.83785C7.47189 7.79316 7.57912 7.80482 7.58971 7.8061C7.65267 7.81523 7.71669 7.79911 7.76782 7.76126C7.81896 7.7234 7.85306 7.66688 7.86271 7.604C7.86756 7.57266 7.86618 7.54067 7.85866 7.50987C7.85115 7.47906 7.83763 7.45004 7.8189 7.42445C7.80016 7.39887 7.77657 7.37723 7.74947 7.36076C7.72237 7.34429 7.69229 7.33333 7.66096 7.32849C7.64425 7.32594 7.37048 7.28705 7.05901 7.42767L6.95277 7.26938C6.93511 7.24303 6.91243 7.22042 6.88603 7.20284C6.85963 7.18525 6.83002 7.17305 6.7989 7.16691C6.76778 7.16078 6.73575 7.16084 6.70465 7.16708C6.67355 7.17333 6.64399 7.18564 6.61765 7.20332C6.59131 7.221 6.56871 7.24369 6.55115 7.2701C6.53358 7.29652 6.5214 7.32613 6.51528 7.35726C6.50917 7.38838 6.50925 7.42041 6.51551 7.4515C6.52178 7.4826 6.53411 7.51216 6.55181 7.53848L6.66767 7.71117C6.64829 7.7318 6.62956 7.75303 6.61149 7.77481C6.39869 8.03329 6.35202 8.39389 6.48977 8.71585C6.61568 9.01026 6.86926 9.20606 7.1516 9.22685C7.29482 9.23738 7.45624 9.22698 7.6615 9.19208L8.36637 10.2425C8.22669 10.3183 8.1143 10.342 7.90337 10.3445C7.87167 10.3449 7.84035 10.3515 7.8112 10.364C7.78205 10.3765 7.75565 10.3946 7.73351 10.4173C7.71136 10.44 7.6939 10.4668 7.68213 10.4962C7.67035 10.5257 7.66449 10.5571 7.66488 10.5888C7.66565 10.6524 7.69141 10.713 7.73658 10.7577C7.78176 10.8023 7.84272 10.8274 7.90624 10.8274H7.90923C8.23824 10.8234 8.42825 10.7648 8.63625 10.6446L8.75527 10.822C8.77734 10.8549 8.80721 10.8819 8.84221 10.9006C8.87722 10.9192 8.91629 10.929 8.95596 10.9289C8.99971 10.9289 9.04263 10.9169 9.08013 10.8944C9.11763 10.8719 9.1483 10.8396 9.16887 10.801C9.18943 10.7623 9.19912 10.7189 9.1969 10.6752C9.19467 10.6315 9.18062 10.5892 9.15623 10.5529L9.0262 10.3591ZM7.18714 8.74531C7.08708 8.73794 6.98764 8.65185 6.93381 8.52598C6.88761 8.418 6.87152 8.26383 6.94978 8.13142L7.36066 8.74367C7.29875 8.74821 7.24026 8.74924 7.18714 8.74531ZM8.18551 9.07654C8.5829 8.97468 8.74641 9.26117 8.78714 9.35141C8.86353 9.52068 8.86923 9.75041 8.74467 9.93948L8.16848 9.08086L8.18551 9.07654Z" fill="#81CDA1"></path></g><defs><clipPath id="clip0_1_4840"><rect width="16" height="16" fill="white"></rect></clipPath></defs></svg></span>
                </div>
            </div>
        </div>
        <div class="descmis">
            <p>{hoverMission.descr}</p>
        </div>
        <div class="bottommis">
            <p>Прогресс:  <b>{hoverMission.count}</b> /{hoverMission.maxCount}</p>
            {#if hoverMission.status == statusData.selected && hoverMission.isDone}
            <span>Зажмите <b>ЛКМ</b>, чтобы выбрать награды</span>
            {:else if hoverMission.status == statusData.selected && !hoverMission.isDone}
            <span>В процессе выполнения</span>
            {:else if hoverMission.status == statusData.closed && isActiveBox (hoverMission.i)}
            <span>Зажмите <b>ЛКМ</b>, чтобы выбрать задание</span>
            {:else if hoverMission.status == statusData.closed && !isActiveBox (hoverMission.i)}
            <span>Пройдите прошлые задания</span>
            {:else if hoverMission.status == statusData.done}
            <span>Вы выполнили это занаие</span>
            {/if}
        </div>
        <div class="bar">
            <div class="barprog" style="width: {hoverMission.count / hoverMission.maxCount * 100}%"></div>
        </div>
    </div>
{/if}


<div id="battlepass1" class="battlepass3">
    <div class="questline1"></div>
    <div class="questline2"></div>
    <div class="questline3"></div>
    <div class="questline4"></div>
    <div class="questline5"></div>
    <div class="questline6"></div>
    <div class="questline7"></div>
    <div class="questline8"></div>
    <div class="questline9"></div>
    <div class="questline10"></div>
    <div class="questline11"></div>
    <div class="questline12"></div>
    <div class="questline13"></div>
    <div class="questline14"></div>
    <div class="questline15"></div>
    <div class="questline16"></div>
    <div class="questline17"></div>
    {#each missionsArray as mission, index}
        <div class="questblock pos{index+1}" class:closed={mission.status === statusData.closed && !isActiveBox (index)} class:active={mission.status === statusData.closed && isActiveBox (index)} class:done={mission.status === statusData.done} class:selected={mission.status === statusData.selected}>
            <svg class="done" width="17" height="15" viewBox="0 0 17 15" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M5.07483 15C4.62438 14.9999 4.19241 14.8247 3.87394 14.513L0.476808 11.1887C0.1674 10.8752 -0.00380584 10.4553 6.42103e-05 10.0195C0.00393426 9.58372 0.182572 9.16683 0.4975 8.85866C0.812429 8.55048 1.23845 8.37568 1.68381 8.37189C2.12917 8.3681 2.55823 8.53564 2.87859 8.83841L4.97886 10.8936L13.9762 0.622458C14.1186 0.448636 14.2953 0.304602 14.4957 0.198918C14.6961 0.0932342 14.9162 0.028057 15.1429 0.00725867C15.3695 -0.0135396 15.5982 0.0104682 15.8152 0.0778513C16.0322 0.145234 16.2331 0.254618 16.4061 0.399505C16.579 0.544391 16.7204 0.721821 16.8219 0.92125C16.9234 1.12068 16.9829 1.33804 16.9968 1.5604C17.0107 1.78277 16.9789 2.00561 16.903 2.21568C16.8272 2.42575 16.709 2.61876 16.5555 2.78324L6.36405 14.4182C6.20604 14.6019 6.0086 14.7493 5.78577 14.8498C5.56294 14.9504 5.32021 15.0016 5.07483 15Z" fill="white"/>
            </svg>
            <svg class="active" width="3" height="15" viewBox="0 0 3 15" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M0.434938 8.48396L0.12364 3.74156C0.0627849 2.78736 -0.256705 1.24513 0.458344 0.469837C1.00253 -0.12654 2.29102 -0.229116 2.6819 0.597463C3.01428 1.56876 3.08778 2.61257 2.89489 3.62229L2.47827 8.50423C2.46036 8.96372 2.36166 9.41619 2.18687 9.84012C2.11806 9.9773 2.01375 10.0927 1.88522 10.1738C1.75669 10.2549 1.60885 10.2986 1.45769 10.3002C1.30654 10.3018 1.15784 10.2612 1.02769 10.1828C0.897537 10.1045 0.790898 9.99132 0.719319 9.85563C0.554615 9.41641 0.458651 8.95354 0.434938 8.48396ZM1.51278 15C1.14373 14.9979 0.78934 14.8525 0.521713 14.5935C0.254085 14.3345 0.0933298 13.9814 0.0721566 13.6058C0.0509834 13.2303 0.170983 12.8607 0.407739 12.5722C0.644495 12.2836 0.980217 12.0979 1.3466 12.0527C1.54343 12.0284 1.74305 12.0455 1.93315 12.1029C2.12325 12.1603 2.2998 12.2568 2.45189 12.3864C2.60398 12.5161 2.72839 12.6761 2.81745 12.8566C2.90651 13.0372 2.95833 13.2344 2.9697 13.4361C2.98108 13.6379 2.95177 13.8398 2.88359 14.0296C2.81541 14.2193 2.7098 14.3928 2.57328 14.5394C2.43676 14.6859 2.27223 14.8024 2.08983 14.8816C1.90743 14.9608 1.71104 15.0011 1.51278 15Z" fill="white"/>
            </svg>
            <svg class="selected" width="3" height="15" viewBox="0 0 3 15" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M0.434938 8.48396L0.12364 3.74156C0.0627849 2.78736 -0.256705 1.24513 0.458344 0.469837C1.00253 -0.12654 2.29102 -0.229116 2.6819 0.597463C3.01428 1.56876 3.08778 2.61257 2.89489 3.62229L2.47827 8.50423C2.46036 8.96372 2.36166 9.41619 2.18687 9.84012C2.11806 9.9773 2.01375 10.0927 1.88522 10.1738C1.75669 10.2549 1.60885 10.2986 1.45769 10.3002C1.30654 10.3018 1.15784 10.2612 1.02769 10.1828C0.897537 10.1045 0.790898 9.99132 0.719319 9.85563C0.554615 9.41641 0.458651 8.95354 0.434938 8.48396ZM1.51278 15C1.14373 14.9979 0.78934 14.8525 0.521713 14.5935C0.254085 14.3345 0.0933298 13.9814 0.0721566 13.6058C0.0509834 13.2303 0.170983 12.8607 0.407739 12.5722C0.644495 12.2836 0.980217 12.0979 1.3466 12.0527C1.54343 12.0284 1.74305 12.0455 1.93315 12.1029C2.12325 12.1603 2.2998 12.2568 2.45189 12.3864C2.60398 12.5161 2.72839 12.6761 2.81745 12.8566C2.90651 13.0372 2.95833 13.2344 2.9697 13.4361C2.98108 13.6379 2.95177 13.8398 2.88359 14.0296C2.81541 14.2193 2.7098 14.3928 2.57328 14.5394C2.43676 14.6859 2.27223 14.8024 2.08983 14.8816C1.90743 14.9608 1.71104 15.0011 1.51278 15Z" fill="white"/>
            </svg>
            <svg class="closed" width="17" height="17" viewBox="0 0 17 17" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M1 1L8.5 8.5M16 16L8.5 8.5M8.5 8.5L16 1L1 16" stroke="white" stroke-opacity="0.25" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/>
            </svg>      
            {#if (mission.status === statusData.closed && isActiveBox (index)) || (hoverMission.status == statusData.selected && hoverMission.isDone)}
                <div class="battlepass__missions_element_progress" id="progressBarKey{index}" />
                <div class="battlepass__missions_element_info"
                     on:mousedown={() => CreateProgressBar (index, mission.id)}
                     on:mouseenter={(e) => handleFavoriteSlotMouseEnter (e, index)}
                     on:mouseleave={handleFavoriteSlotMouseLeave} />
            {:else}
                <div class="battlepass__missions_element_info"
                     on:mouseenter={(e) => handleFavoriteSlotMouseEnter (e, index)}
                     on:mouseleave={handleFavoriteSlotMouseLeave} />
            {/if}
        </div>
    {/each}
</div>