<script>
    import { onMount } from 'svelte';

    export let path;
    export let className;
    export let type = "default";

    let loaderComponent;

    onMount(() => {
        const img = new Image();
        img.src = path; 
        img.className = className;

        img.onload = () => {
            img.style.opacity = "0";
            loaderComponent.appendChild(img);

            requestAnimationFrame(() => {
                img.style.transition = 'opacity .2s ease-in-out';
                img.style.opacity = "1"; 
                img.style.zIndex = "1";
            });
        };

        img.onerror = () => {
            console.error(`[ETERNAL]: Не получилось загрузить фото ${path}`);
        };

        img.style.opacity = "0";
    });
</script>
<style>
    .image-preloader {
        position: relative;

        width: 100%;
        height: 100%;

        overflow: hidden;
    }

    .image-preloader.circle-loader::before {
        content: '';

        position: absolute;
        left: 50%;
        top: 50%;
        transform: translate(-50%, -50%);

        width: 4.6296296296vh;
        height: 4.6296296296vh;
        border-radius: 50%;
        border: .462962963vh solid #fff;
        border-top-color: transparent;
        animation: e-dev__preloader-image-circle 2s linear infinite;

        transition: opacity .2s ease;
    }

    @keyframes e-dev__preloader-image-circle{
        0% {
            transform: translate(-50%, -50%) rotate(0)
        }
    
        to {
            transform: translate(-50%, -50%) rotate(1turn)
        }
    }

    .image-preloader.default::before {
        content: '';
        
        position: absolute;
        width: 30px;
        height: 100%;

        left: 0;
        top: 0;

        background: rgba(255, 255, 255, .1);
        filter: blur(15px);

        transition: opacity .2s;
        animation: e-dev__preloader-image-defailt 1s infinite;
    }

    @keyframes e-dev__preloader-image-defailt {
        from {
            left: -50px;
        }

        to {
            left: calc(100% + 50px);
        }
    }

    .image-preloader:has(img)::before {
        opacity: 0;
    }
</style>
    
<div bind:this={loaderComponent} class="image-preloader {type}"></div>