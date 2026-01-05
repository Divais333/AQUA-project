<script>
    export let itemstovar;
    import { executeClient } from "../../../../../../../api/rage";
    import { itemsInfo } from '../../../../../../../json/itemsInfo.js'
    import { getPng } from './getPng.js'
    import { format } from '@api/formatter'
    import { fade } from 'svelte/transition'
    export let selectitem;
    export let selecttypecat;
    export let selectgender;
    export let pricefilter;

    let sortedItems = [];

    $: {
        if (pricefilter) {
            sortedItems = itemstovar.sort((a, b) => a.Price - b.Price);
        }
        else {
            sortedItems = itemstovar.sort((a, b) => b.Price - a.Price);
        }
    }
</script>

{#if itemstovar}
    {#each sortedItems as item}
            {#if item.IsActive}
                {#if selectgender === item.Gender}
                    {#if item.Type === "Business" || item.Type === "Car" || item.Type === "House"}
                    <div style="display: none;"></div>
                    {:else}
                    {#if selecttypecat}
                        {#if itemsInfo [item.ItemID].Name === selecttypecat}
                            <div class="blockads animate" on:keypress={() => {}} on:click={()=> selectitem (item.ID)} >
                                <div class="headblock" style="background-image: url({getPng(item, itemsInfo[item.ItemID])});">
                                    <div class="infoh">
                                        <svg width="7" height="7" viewBox="0 0 7 7" fill="none" xmlns="http://www.w3.org/2000/svg">
                                            <g clip-path="url(#clip0_125_2)">
                                            <path d="M3.50121 3.31927L6.37579 1.65963L3.50121 0L0.626643 1.65963L3.50121 3.31927ZM3.70981 3.68058V7L6.58445 5.34033V2.02091L3.70981 3.68058ZM3.2926 3.68058L0.417969 2.02091V5.34033L3.2926 7V3.68058Z"/>
                                            </g>
                                            <defs>
                                            <clipPath id="clip0_125_2">
                                            <rect width="7" height="7" fill="white"/>
                                            </clipPath>
                                            </defs>
                                        </svg>                                                       
                                        <p>{item.Count}шт.</p>
                                    </div>
                                    <div class="likebtn" class:true={item.Likeme} on:keypress={() => {}} on:click={(e) => {e.stopPropagation();item.Likeme = !item.Likeme;item.Like += item.Likeme ? 1 : -1;}}>
                                        <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                            <g clip-path="url(#clip0_145_3)">
                                            <path d="M6 11.3313C1.4028 7.70476 0 6.02935 0 4.10277C0 2.21577 1.34534 0.668823 3.1875 0.668823C4.4659 0.668823 5.41446 1.45391 6 2.56761C6.58552 1.45396 7.53408 0.668823 8.8125 0.668823C10.6549 0.668823 12 2.21603 12 4.10277C12 5.86346 10.9323 7.44067 6 11.3313Z"></path>
                                            </g>
                                            <defs>
                                            <clipPath id="clip0_145_3">
                                            <rect width="12" height="12" fill="white"></rect>
                                            </clipPath>
                                            </defs>
                                        </svg>
                                    </div>
                                </div>
                                <div class="bottomblock">
                                    <h2>{itemsInfo [item.ItemID].Name}</h2>
                                    <p>{itemsInfo [item.ItemID].Type}</p>
                                    <h2>${item.Price} 
                                        <div class="dopi">
                                            <span>
                                                <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                    <g clip-path="url(#clip0_145_3)">
                                                    <path d="M6 11.3313C1.4028 7.70476 0 6.02935 0 4.10277C0 2.21577 1.34534 0.668823 3.1875 0.668823C4.4659 0.668823 5.41446 1.45391 6 2.56761C6.58552 1.45396 7.53408 0.668823 8.8125 0.668823C10.6549 0.668823 12 2.21603 12 4.10277C12 5.86346 10.9323 7.44067 6 11.3313Z"></path>
                                                    </g>
                                                    <defs>
                                                    <clipPath id="clip0_145_3">
                                                    <rect width="12" height="12" fill="white"></rect>
                                                    </clipPath>
                                                    </defs>
                                                </svg>
                                                <p>{item.Like}</p>
                                            </span>
                                            <span>
                                                <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                    <g clip-path="url(#clip0_148_8)">
                                                    <path d="M6 2.42346C3.70727 2.42346 1.62811 3.67783 0.0938938 5.71527C-0.0312979 5.88219 -0.0312979 6.11539 0.0938938 6.28231C1.62811 8.3222 3.70727 9.57658 6 9.57658C8.29273 9.57658 10.3719 8.3222 11.9061 6.28477C12.0313 6.11785 12.0313 5.88465 11.9061 5.71772C10.3719 3.67783 8.29273 2.42346 6 2.42346ZM6.16447 8.51858C4.64253 8.61432 3.3857 7.35995 3.48144 5.83555C3.55999 4.57872 4.57871 3.56001 5.83553 3.48146C7.35747 3.38572 8.6143 4.64009 8.51856 6.16449C8.43756 7.41886 7.41884 8.43758 6.16447 8.51858ZM6.08837 7.35504C5.26849 7.40659 4.59098 6.73153 4.64498 5.91165C4.68671 5.23414 5.23658 4.68673 5.91408 4.64255C6.73397 4.591 7.41148 5.26605 7.35747 6.08594C7.31329 6.7659 6.76342 7.3133 6.08837 7.35504Z"/>
                                                    </g>
                                                    <defs>
                                                    <clipPath id="clip0_148_8">
                                                    <rect width="12" height="12" fill="white"/>
                                                    </clipPath>
                                                    </defs>
                                                </svg>                                    
                                                <p>{item.View}</p>
                                            </span>
                                        </div>
                                    </h2>
                                </div>
                            </div>
                        {/if}
                        {:else}
                        <div class="blockads animate" on:keypress={() => {}} on:click={()=> selectitem (item.ID)} >
                            <div class="headblock" style="background-image: url({getPng(item, itemsInfo[item.ItemID])});">
                                <div class="infoh">
                                    <svg width="7" height="7" viewBox="0 0 7 7" fill="none" xmlns="http://www.w3.org/2000/svg">
                                        <g clip-path="url(#clip0_125_2)">
                                        <path d="M3.50121 3.31927L6.37579 1.65963L3.50121 0L0.626643 1.65963L3.50121 3.31927ZM3.70981 3.68058V7L6.58445 5.34033V2.02091L3.70981 3.68058ZM3.2926 3.68058L0.417969 2.02091V5.34033L3.2926 7V3.68058Z"/>
                                        </g>
                                        <defs>
                                        <clipPath id="clip0_125_2">
                                        <rect width="7" height="7" fill="white"/>
                                        </clipPath>
                                        </defs>
                                    </svg>                                                       
                                    <p>{item.Count}шт.</p>
                                </div>
                                <div class="likebtn" class:true={item.Likeme} on:keypress={() => {}} on:click={(e) => {e.stopPropagation();item.Likeme = !item.Likeme;item.Like += item.Likeme ? 1 : -1;}}>
                                    <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                        <g clip-path="url(#clip0_145_3)">
                                        <path d="M6 11.3313C1.4028 7.70476 0 6.02935 0 4.10277C0 2.21577 1.34534 0.668823 3.1875 0.668823C4.4659 0.668823 5.41446 1.45391 6 2.56761C6.58552 1.45396 7.53408 0.668823 8.8125 0.668823C10.6549 0.668823 12 2.21603 12 4.10277C12 5.86346 10.9323 7.44067 6 11.3313Z"></path>
                                        </g>
                                        <defs>
                                        <clipPath id="clip0_145_3">
                                        <rect width="12" height="12" fill="white"></rect>
                                        </clipPath>
                                        </defs>
                                    </svg>
                                </div>
                            </div>
                            <div class="bottomblock">
                                <h2>{itemsInfo [item.ItemID].Name}</h2>
                                <p>{itemsInfo [item.ItemID].Type}</p>
                                <h2>${item.Price} 
                                    <div class="dopi">
                                        <span>
                                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                <g clip-path="url(#clip0_145_3)">
                                                <path d="M6 11.3313C1.4028 7.70476 0 6.02935 0 4.10277C0 2.21577 1.34534 0.668823 3.1875 0.668823C4.4659 0.668823 5.41446 1.45391 6 2.56761C6.58552 1.45396 7.53408 0.668823 8.8125 0.668823C10.6549 0.668823 12 2.21603 12 4.10277C12 5.86346 10.9323 7.44067 6 11.3313Z"></path>
                                                </g>
                                                <defs>
                                                <clipPath id="clip0_145_3">
                                                <rect width="12" height="12" fill="white"></rect>
                                                </clipPath>
                                                </defs>
                                            </svg>
                                            <p>{item.Like}</p>
                                        </span>
                                        <span>
                                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                <g clip-path="url(#clip0_148_8)">
                                                <path d="M6 2.42346C3.70727 2.42346 1.62811 3.67783 0.0938938 5.71527C-0.0312979 5.88219 -0.0312979 6.11539 0.0938938 6.28231C1.62811 8.3222 3.70727 9.57658 6 9.57658C8.29273 9.57658 10.3719 8.3222 11.9061 6.28477C12.0313 6.11785 12.0313 5.88465 11.9061 5.71772C10.3719 3.67783 8.29273 2.42346 6 2.42346ZM6.16447 8.51858C4.64253 8.61432 3.3857 7.35995 3.48144 5.83555C3.55999 4.57872 4.57871 3.56001 5.83553 3.48146C7.35747 3.38572 8.6143 4.64009 8.51856 6.16449C8.43756 7.41886 7.41884 8.43758 6.16447 8.51858ZM6.08837 7.35504C5.26849 7.40659 4.59098 6.73153 4.64498 5.91165C4.68671 5.23414 5.23658 4.68673 5.91408 4.64255C6.73397 4.591 7.41148 5.26605 7.35747 6.08594C7.31329 6.7659 6.76342 7.3133 6.08837 7.35504Z"/>
                                                </g>
                                                <defs>
                                                <clipPath id="clip0_148_8">
                                                <rect width="12" height="12" fill="white"/>
                                                </clipPath>
                                                </defs>
                                            </svg>                                    
                                            <p>{item.View}</p>
                                        </span>
                                    </div>
                                </h2>
                            </div>
                        </div>
                    {/if}
                    {/if}
                {/if}
            {/if}
    {/each}
{/if}