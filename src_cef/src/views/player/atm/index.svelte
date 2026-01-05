<script>
 //   import { translateText } from 'lang'
    import { Loc } from '@api/localization_cef'
    import { executeClient } from '@api/rage'
    import { format } from '@api/formatter'    
    import { charMoney, charBankMoney } from '@store/chars';

    import './css/main.css'
    import './fonts/Gilroy/stylesheet.css';
    import './fonts/SFPro/stylesheet.css';

    import Business from './elements/business.svelte'
    import Input from './elements/input.svelte'
    import Menu from './elements/menu.svelte'
    import { escape } from 'svelte/internal';

    export let viewData;

    let SelectViews = "Menu";

    const Views = {
        Menu,
        Input,
        Business
    }

    const menuItem = [
        {
            "title": $Loc('ATM-0'),
            "icon":"ic-user-shared-fill"
        },
        {
            "title":$Loc('ATM-1'),
            "icon":"ic-user-received-fill"
        },
        {
            "title":$Loc('ATM-2'),
            "icon":"ic-home-fill"
        },
        {
            "title":$Loc('ATM-3'),
            "icon":"ic-store-fill"
        },
        {
            "title":$Loc('ATM-4'),
            "icon":"ic-article-fill"
        }
    ];

    let userData = {
        targetMoney: 0,
        changeMoney: 0,
        timerIdMoney: 0,
        Money: 0,
        targetBank: 0,
        changeBank: 0,
        timerIdBank: 0,
        Bank: 0,
    };

    import { onMount } from 'svelte';
    onMount(async () => {
        //bar.animate(1.0);

        charMoney.subscribe(value => {
            if (userData.Money !== value) {
                CounterUpdate ("Money", value);
            }
        });
        charBankMoney.subscribe(value => {
            if (userData.Bank !== value) {
                CounterUpdate ("Bank", value);
            }
        });
    });

    const CounterUpdate = (args, value) => {
        if (userData["timerId" + args])
            clearTimeout (userData["timerId" + args]);
        userData["change" + args] = userData[args] > value ? (0 - (userData[args] - value)) : (value - userData[args]);
        userData[args] = value;
        userData["timerId" + args] = setTimeout (() => {
            userData["timerId" + args] = 0;
            userData["change" + args] = 0;
            if (!userData["target" + args]) {
                userData["target" + args] = new CountUp("target" + args, value);
                //userData["target" + args].start();
                //userData["target" + args].update(value);
            }
            else
                userData["target" + args].update(value);
        }, !userData["target" + args] ? 0 : 5000)
    }

    let
        type = 1,
        subdata = '',   
        number = viewData.number,
        activeMain = 0,
        holder = viewData.holder,
        placeholder = "";


    window.atm = {
        open: (data) => {
            window.atm.reset();
            placeholder = data[2];
            subdata = data[1];
            type = data[0];            

            if(type === 1) SelectViews = "Menu";
            else if(type === 2) SelectViews = "Input";
            else if(type === 3) SelectViews = "Business";
        },
        reset: () => {
            subdata = [];
            type = 1;
            SelectViews = "Menu";
        }
    }

    let str = number.toString();

    let formatted = [
        'XXXX',
        'XXXX',
        'XX' + str.slice(0, 2),
        str.slice(2)
    ].join('-');

    const onSelectMain = (index) => {
        if (activeMain === index) {
            activeMain = index;
            executeClient("atmCB", type, index);
        } else {
            activeMain = index;
            executeClient("atmCB", type, index)
            setTimeout(() => {
                activeMain = index;
                executeClient("atmCB", type, index)
            }, 70);
        }
    }
</script>

<div class="atmaqua">
    <div class="headmenu">
        <img src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/bankomat/headmenubank.png" alt="">
        <div class="infouser">
            <div class="info">
                <div class="name">
                    <p>{holder}</p>
                </div>
                <div class="moneynal">
                    <span>$</span>
                    <p>{format("money", $charMoney)}</p>
                </div>
            </div>
            <img src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/bankomat/avatarbank.png" alt="">
        </div>
    </div>
    <div class="headline"></div>
    <div class="menuatm">
        <div class="leftmenu">
            {#if SelectViews == "Menu"}
                <div class="imgatm">
                    <svg width="300" height="300" viewBox="0 0 300 300" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M188.773 39.6226H99.8489C98.3992 39.6067 96.9609 39.8805 95.6183 40.4277C94.2758 40.975 93.0561 41.7849 92.0306 42.8098C91.0052 43.8347 90.1947 45.054 89.6467 46.3963C89.0988 47.7385 88.8243 49.1767 88.8395 50.6264V125.423C88.8395 126.173 89.1376 126.893 89.6684 127.424C90.1992 127.955 90.919 128.253 91.6697 128.253C92.4203 128.253 93.1401 127.955 93.6709 127.424C94.2017 126.893 94.4998 126.173 94.4998 125.423V50.6264C94.4998 47.6264 96.8489 45.2774 99.8489 45.2774H188.773C191.773 45.2774 194.122 47.6264 194.122 50.6264V179.926C194.122 180.677 194.421 181.397 194.951 181.928C195.482 182.458 196.202 182.757 196.953 182.757C197.703 182.757 198.423 182.458 198.954 181.928C199.485 181.397 199.783 180.677 199.783 179.926V50.6264C199.798 49.1767 199.524 47.7385 198.976 46.3963C198.428 45.054 197.617 43.8347 196.592 42.8098C195.566 41.7849 194.347 40.975 193.004 40.4277C191.661 39.8805 190.223 39.6067 188.773 39.6226ZM88.8395 171.611C88.8395 177.759 93.781 182.757 99.8489 182.757H154.562C155.313 182.757 156.033 182.458 156.563 181.928C157.094 181.397 157.392 180.677 157.392 179.926C157.392 179.176 157.094 178.456 156.563 177.925C156.033 177.394 155.313 177.096 154.562 177.096H99.8489C98.4117 177.077 97.0409 176.488 96.0379 175.458C95.0349 174.429 94.4817 173.043 94.4998 171.606V143.451C94.4998 142.7 94.2017 141.98 93.6709 141.45C93.1401 140.919 92.4203 140.621 91.6697 140.621C90.919 140.621 90.1992 140.919 89.6684 141.45C89.1376 141.98 88.8395 142.7 88.8395 143.451V171.611Z" fill="#18B3D8"></path>
                        <path d="M249.679 35.2302C249.679 23.9094 240.464 14.7057 229.149 14.7057H196.817C196.066 14.7057 195.347 15.0038 194.816 15.5346C194.285 16.0654 193.987 16.7852 193.987 17.5358C193.987 18.2865 194.285 19.0063 194.816 19.5371C195.347 20.0679 196.066 20.366 196.817 20.366H229.149C233.09 20.3705 236.868 21.938 239.655 24.7246C242.441 27.5112 244.009 31.2893 244.013 35.2302V63.0792C244.009 67.0206 242.441 70.7993 239.655 73.5868C236.869 76.3743 233.09 77.9431 229.149 77.9491H196.959C196.208 77.9491 195.488 78.2472 194.957 78.778C194.427 79.3088 194.128 80.0286 194.128 80.7792C194.128 81.5299 194.427 82.2497 194.957 82.7805C195.488 83.3113 196.208 83.6094 196.959 83.6094H229.149C234.592 83.6034 239.81 81.4383 243.658 77.5893C247.505 73.7403 249.669 68.5218 249.674 63.0792L249.679 35.2302ZM178.692 17.5358C178.692 16.7852 178.394 16.0654 177.864 15.5346C177.333 15.0038 176.613 14.7057 175.862 14.7057H70.8566C65.4131 14.7087 60.1932 16.8717 56.3429 20.7198C52.4927 24.5679 50.3268 29.7866 50.3208 35.2302V63.0792C50.3253 68.5228 52.4897 73.7421 56.3389 77.5913C60.1881 81.4405 65.4074 83.6049 70.851 83.6094H91.6642C92.4148 83.6094 93.1347 83.3113 93.6654 82.7805C94.1962 82.2497 94.4944 81.5299 94.4944 80.7792C94.4944 80.0286 94.1962 79.3088 93.6654 78.778C93.1347 78.2472 92.4148 77.9491 91.6642 77.9491H70.851C66.9096 77.9446 63.1309 76.3773 60.3434 73.5908C57.5559 70.8044 55.9872 67.0263 55.9812 63.0849V35.2302C55.9872 31.2888 57.5559 27.5107 60.3434 24.7243C63.1309 21.9378 66.9096 20.3705 70.851 20.366H175.857C176.607 20.366 177.327 20.0679 177.858 19.5371C178.389 19.0063 178.692 18.2865 178.692 17.5358ZM175.245 282.119C176.248 283.128 177.44 283.928 178.754 284.473C180.067 285.018 181.476 285.297 182.898 285.294H234.192C237.061 285.29 239.812 284.148 241.84 282.119C243.869 280.091 245.011 277.341 245.015 274.472V217.426C245.015 216.676 244.717 215.956 244.186 215.425C243.655 214.894 242.936 214.596 242.185 214.596C241.434 214.596 240.714 214.894 240.184 215.425C239.653 215.956 239.355 216.676 239.355 217.426V274.472C239.352 275.84 238.807 277.151 237.839 278.119C236.872 279.086 235.561 279.631 234.192 279.634H182.898C182.22 279.636 181.549 279.503 180.923 279.243C180.297 278.983 179.729 278.6 179.253 278.117C178.77 277.64 178.387 277.071 178.128 276.444C177.868 275.817 177.737 275.145 177.742 274.466L177.781 242.1C177.782 241.682 177.69 241.269 177.513 240.891C177.336 240.512 177.078 240.177 176.757 239.909C151.664 219.204 165.442 191.343 166.042 190.166C166.31 189.633 166.405 189.03 166.311 188.44C166.218 187.851 165.941 187.306 165.521 186.883L133.426 154.789C132.441 153.807 131.66 152.64 131.127 151.354C130.595 150.069 130.322 148.691 130.325 147.3C130.321 145.249 130.913 143.241 132.029 141.52C133.145 139.799 134.737 138.44 136.611 137.607C138.486 136.774 140.562 136.503 142.587 136.829C144.612 137.154 146.499 138.06 148.019 139.438L204.391 190.387C204.948 190.89 205.682 191.152 206.432 191.115C207.182 191.077 207.886 190.743 208.39 190.186C208.893 189.629 209.155 188.895 209.117 188.145C209.08 187.395 208.746 186.69 208.189 186.187L151.817 135.243C149.485 133.131 146.59 131.741 143.484 131.242C140.377 130.744 137.192 131.158 134.317 132.435C131.441 133.712 128.998 135.796 127.285 138.435C125.571 141.074 124.661 144.154 124.664 147.3C124.664 151.636 126.357 155.717 129.425 158.791L160.149 189.515C157.189 196.783 148.755 223.172 172.121 243.408L172.081 274.46C172.075 277.353 173.202 280.07 175.245 282.119ZM229.54 158.791L198.957 128.208C198.423 127.692 197.708 127.407 196.966 127.413C196.224 127.42 195.514 127.717 194.989 128.242C194.464 128.767 194.167 129.477 194.16 130.219C194.154 130.961 194.439 131.676 194.955 132.209L225.538 162.792C229.931 167.163 233.413 172.362 235.784 178.088C238.155 183.813 239.367 189.952 239.349 196.149C239.349 196.9 239.647 197.62 240.178 198.15C240.709 198.681 241.429 198.979 242.179 198.979C242.93 198.979 243.65 198.681 244.181 198.15C244.711 197.62 245.009 196.9 245.009 196.149C245.03 189.208 243.673 182.333 241.018 175.92C238.362 169.507 234.461 163.685 229.54 158.791ZM113.428 69.9226V111.187C113.428 111.937 113.727 112.657 114.257 113.188C114.788 113.719 115.508 114.017 116.259 114.017C117.009 114.017 117.729 113.719 118.26 113.188C118.791 112.657 119.089 111.937 119.089 111.187V69.9226C119.089 69.172 118.791 68.4522 118.26 67.9214C117.729 67.3906 117.009 67.0924 116.259 67.0924C115.508 67.0924 114.788 67.3906 114.257 67.9214C113.727 68.4522 113.428 69.172 113.428 69.9226ZM147.628 70.7774C146.878 70.7774 146.158 71.0755 145.627 71.6063C145.096 72.1371 144.798 72.8569 144.798 73.6075V106.585C144.798 107.336 145.096 108.055 145.627 108.586C146.158 109.117 146.878 109.415 147.628 109.415H171.368C172.119 109.415 172.838 109.117 173.369 108.586C173.9 108.055 174.198 107.336 174.198 106.585V73.6075C174.198 72.8569 173.9 72.1371 173.369 71.6063C172.838 71.0755 172.119 70.7774 171.368 70.7774H147.628ZM168.538 103.755H150.459V76.4377H168.538V103.755Z" fill="white" fill-opacity="0.15"></path>
                    </svg>                        
                </div>
                {:else}
                <svelte:component this={Views[SelectViews]} {menuItem} {type} {subdata} {activeMain} {placeholder} />
            {/if}
        </div>
        <div class="rightmenu">
            <h1>{$Loc('ATM-5')}</h1>
            <div class="carduser">
                <div class="headcard">
                    <div class="logocard">
                        <p>FL<b>EE</b>CA</p>
                    </div>
                    <div class="typecard">
                        <p>debit</p>
                        <svg width="29" height="19" viewBox="0 0 29 19" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <ellipse cx="9.08607" cy="9.65479" rx="8.40541" ry="8.78747" fill="#FF0000"></ellipse>
                            <circle cx="19.4017" cy="9.65479" r="8.78747" fill="#FFD059"></circle>
                        </svg>                                
                    </div>
                </div>
                <div class="balanccard">
                    <span>$</span>
                    <p>{format("money", $charBankMoney)}</p>
                </div>
                <div class="infocard">
                    <div class="usercard">
                        <p>{holder}</p>
                        <span>{formatted}</span>
                    </div>
                    <div class="codecard">
                        <p>CCV: ***</p>
                    </div>
                </div>
            </div>
            <h1>{$Loc('ATM-6')}</h1>
            <div class="atmlistbtn">
                {#each menuItem as item, index}
                    <div class="blockbtn" on:keypress={() => {}} on:click={() => onSelectMain (index)}>
                        <p>{item.title}</p>
                    </div>
                {/each}
            </div>
        </div>
    </div>
</div>