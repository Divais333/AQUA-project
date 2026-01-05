<script>
    import { fly } from 'svelte/transition';
    import { charLVL, charEXP } from '@store/chars'
    let visible = false;

    let level = -1;
    let maxExp = 0;
    let progress = 0;

    const GetMaxExp = (lvl) => {
        maxExp = 3 + lvl * 3;
    }

    const GetProgress = (exp) => {
        progress = exp * 100 / maxExp;
        
        if (progress > 100) progress = 100;
        else if (level != $charLVL) progress = 100;
    }

    window.updateLevel = async () => {
        onInit ();
        visible = true;
        await window.wait(500);
        GetProgress ($charEXP);
        await window.wait(5000);
        visible = false;
        if (level != $charLVL) {
            level = $charLVL;
            progress = 0;
            GetMaxExp (level);
            await window.wait(250);
            window.NewLvl ()
        }
    }

	const onInit = () => {
        if (level === -1) {
            level = $charLVL;
            GetMaxExp (level);
            GetProgress ($charEXP);
        }
    }
</script>
{#if visible}
<div class="gta5dev_level" style="position: absolute; top: 5%; left: 50%; transform: translate(-100%, -50%);">
        <div class="lvl_info">
            <div class="leftlvl">
                <svg width="50" height="50" viewBox="0 0 50 50" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <rect width="50" height="50" rx="25" fill="#010002"/>
                    <mask id="mask0_1097_429" style="mask-type:luminance" maskUnits="userSpaceOnUse" x="2" y="2" width="46" height="46">
                    <path d="M46.75 46.75V3.25H3.25V46.75H46.75Z" fill="white" stroke="white" stroke-width="2.5"/>
                    </mask>
                    <g mask="url(#mask0_1097_429)">
                    <path d="M3.34766 24.9961C3.34766 13.0378 13.0417 3.34375 25 3.34375C36.9583 3.34375 46.6523 13.0378 46.6523 24.9961C46.6523 36.9544 36.9583 46.6484 25 46.6484C13.0417 46.6484 3.34766 36.9544 3.34766 24.9961Z" stroke="#224B79" stroke-width="2.5" stroke-miterlimit="10"/>
                    <path d="M24 46C18.4772 46 14 36.598 14 25C14 13.402 18.4772 4 24 4" stroke="#224B79" stroke-width="2.5" stroke-miterlimit="10"/>
                    <path d="M25.5 4.02344C31.0228 4.02344 35.5 13.4254 35.5 25.0234C35.5 36.6215 31.0228 46.0234 25.5 46.0234" stroke="#224B79" stroke-width="2.5" stroke-miterlimit="10"/>
                    <path d="M3.34766 18.2891H46.6523" stroke="#224B79" stroke-width="2.5" stroke-miterlimit="10"/>
                    <path d="M3.34766 31.7031H46.6523" stroke="#224B79" stroke-width="2.5" stroke-miterlimit="10"/>
                    <path d="M23 45.6016H26.5" stroke="#224B79" stroke-width="2"/>
                    <path d="M23 4.30078H26.5" stroke="#224B79" stroke-width="2"/>
                    </g>
                </svg>
                <p>{level}</p>                
            </div>
            <div class="barlvl">
                <div class="proglvl" style="width: {100/maxExp*$charEXP}%;"></div>
            </div>
            <div class="rightlvl">
                <svg width="50" height="50" viewBox="0 0 50 50" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <rect width="50" height="50" rx="25" fill="#010002"/>
                    <mask id="mask0_1097_429" style="mask-type:luminance" maskUnits="userSpaceOnUse" x="2" y="2" width="46" height="46">
                    <path d="M46.75 46.75V3.25H3.25V46.75H46.75Z" fill="white" stroke="white" stroke-width="2.5"/>
                    </mask>
                    <g mask="url(#mask0_1097_429)">
                    <path d="M3.34766 24.9961C3.34766 13.0378 13.0417 3.34375 25 3.34375C36.9583 3.34375 46.6523 13.0378 46.6523 24.9961C46.6523 36.9544 36.9583 46.6484 25 46.6484C13.0417 46.6484 3.34766 36.9544 3.34766 24.9961Z" stroke="#224B79" stroke-width="2.5" stroke-miterlimit="10"/>
                    <path d="M24 46C18.4772 46 14 36.598 14 25C14 13.402 18.4772 4 24 4" stroke="#224B79" stroke-width="2.5" stroke-miterlimit="10"/>
                    <path d="M25.5 4.02344C31.0228 4.02344 35.5 13.4254 35.5 25.0234C35.5 36.6215 31.0228 46.0234 25.5 46.0234" stroke="#224B79" stroke-width="2.5" stroke-miterlimit="10"/>
                    <path d="M3.34766 18.2891H46.6523" stroke="#224B79" stroke-width="2.5" stroke-miterlimit="10"/>
                    <path d="M3.34766 31.7031H46.6523" stroke="#224B79" stroke-width="2.5" stroke-miterlimit="10"/>
                    <path d="M23 45.6016H26.5" stroke="#224B79" stroke-width="2"/>
                    <path d="M23 4.30078H26.5" stroke="#224B79" stroke-width="2"/>
                    </g>
                </svg>
                <p>{level + 1}</p>
            </div>
        </div>
        <p>{$charEXP}/{maxExp}</p>
    </div>
{/if}