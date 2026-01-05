<script>
    import { Loc } from '@api/localization_cef'
    import { executeClient, executeClientToGroup } from '@api/rage'
    import { format } from "@api/formatter";
    executeClientToGroup('missionsLoad')

    import pngMission0 from './images/0.png'
    import pngMission1 from './images/1.png'
    import pngMission2 from './images/2.png'
    import pngMission3 from './images/3.png'
    import pngMission4 from './images/4.png'
    import pngMission5 from './images/5.png'
    import pngMission6 from './images/6.png'

    let missions = [
        {
            id: 0,
            title: $Loc('IPADORGANIZATION::MISSION_GROUND_PATROL_TITLE'),
            desc: $Loc('IPADORGANIZATION::MISSION_GROUND_PATROL_DESC'),
            bonus: "",
            gps: [],
            colorId: 0,
            isTake: false,
            isShow: false,
            img: pngMission0
        },
        {
            id: 1,
            title: $Loc('IPADORGANIZATION::MISSION_AIR_PATROL_TITLE'),
            desc: $Loc('IPADORGANIZATION::MISSION_AIR_PATROL_DESC'),
            bonus: "",
            gps: [],
            colorId: 0,
            isTake: false,
            isShow: false,
            img: pngMission1
        },
        {
            id: 2,
            title: $Loc('IPADORGANIZATION::MISSION_ILLEGAL_CARGO_TITLE'),
            desc: $Loc('IPADORGANIZATION::MISSION_ILLEGAL_CARGO_DESC'),
            bonus: "",
            gps: [],
            colorId: 0,
            isTake: false,
            isShow: false,
            img: pngMission2
        },
        {
            id: 3,
            title: $Loc('IPADORGANIZATION::MISSION_MEDICAL_SUPPLIES_TITLE'),
            desc: $Loc('IPADORGANIZATION::MISSION_MEDICAL_SUPPLIES_DESC'),
            bonus: "",
            gps: [],
            colorId: 0,
            isTake: false,
            isShow: false,
            img: pngMission3
        },
        {
            id: 4,
            title: $Loc('IPADORGANIZATION::MISSION_MATERIALS_TRANSPORT_TITLE'),
            desc: $Loc('IPADORGANIZATION::MISSION_MATERIALS_TRANSPORT_DESC'),
            bonus: "",
            gps: [],
            colorId: 0,
            isTake: false,
            isShow: false,
            img: pngMission4
        },
        {
            id: 5,
            title: $Loc('IPADORGANIZATION::MISSION_AIRDROP_TITLE'),
            desc: $Loc('IPADORGANIZATION::MISSION_AIRDROP_DESC'),
            bonus: "",
            gps: [],
            colorId: 0,
            isTake: false,
            isShow: false,
            img: pngMission5
        },
        {
            id: 6,
            title: $Loc('IPADORGANIZATION::MISSION_HELICOPTER_CRASH_TITLE'),
            desc: $Loc('IPADORGANIZATION::MISSION_HELICOPTER_CRASH_DESC'),
            bonus: "",
            gps: [],
            colorId: 0,
            isTake: false,
            isShow: false,
            img: pngMission6
        },
    ];
    let selectMission = false;

    const onSelectMission = (item) => {
        selectMission = item;
    }

    const colors = [
        "green",
        "blue",
        "orange",
        "red",
    ]

    export let onSetLoad;

    onSetLoad(true);
    const updateLoad = (json) => {
        onSetLoad(false);

        json = JSON.parse(json);

        json.forEach((item) => {
            const index = missions.findIndex(m => m.id === item.id);

            if (missions[index]) {
                missions[index] = {
                    ...missions[index],
                    ...item
                }

                if (!selectMission && missions[index].isShow) {
                    selectMission = missions[index];
                }
                else if (selectMission && selectMission.id === missions[index].id) {
                    selectMission = missions[index];
                }
            }
        })
    }

    import { addListernEvent } from '@api/functions';
    addListernEvent("table.missions", updateLoad);

    const onUse = () => {
        executeClientToGroup('missionUse', selectMission.id);
    }

    const onGps = () => {
        executeClient('createWaypoint', selectMission.gps.x, selectMission.gps.y);
        executeClient('client.inventory.Close');
        window.notificationAdd(4, 9, $Loc('IPADORGANIZATION::GPS_MARKED_NOTIFICATION'), 3000);
    }
</script>

<div class="appmenufrac task">
    {#if selectMission}
        <div class="lefttask">
            <h1>{selectMission.title}</h1>
            <img src="{selectMission.img}" alt=""/>
            <div class="info">
                <h1>{$Loc('IPADORGANIZATION::REWARD_LABEL')}:</h1>
                <div class="dop">
                    <p>{$Loc('IPADORGANIZATION::MONEY_LABEL')}:</p>
                    <span>{format("money", selectMission.bonus)}$</span>
                </div>
            </div>
            <div class="info">
                <h1>{$Loc('IPADORGANIZATION::DESCRIPTION_LABEL')}:</h1>
                <div class="dop1">
                    <p>{selectMission.desc}</p>
                </div>
            </div>
            {#if selectMission.gps}
                <div class="btnappf" on:keypress={() => {}} on:click={onGps}>
                    <p>{$Loc('IPADORGANIZATION::GPS_MARK_BUTTON')}</p>
                </div>
            {/if}
            {#if selectMission.isTake}
                <div class="btnappf" on:keypress={() => {}} on:click={onUse}>
                    <p>{$Loc('IPADORGANIZATION::JOIN_MISSION_BUTTON')}</p>
                </div>
            {/if}
        </div>
    {/if}
    <div class="righttask">
        <h1>{$Loc('IPADORGANIZATION::AVAILABLE_LABEL')}:</h1>
        <div class="listtask">
            {#each missions as mission}
                {#if mission.isShow}
                    <div class="blocktask" on:keypress={() => {}} on:click={() => onSelectMission(mission)}>
                        <p>{mission.title}</p>
                        <img src="{mission.img}" alt="">
                    </div>
                {/if}
            {/each}
        </div>
    </div>
</div>