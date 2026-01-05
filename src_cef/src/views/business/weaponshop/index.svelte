<script>
    import { onMount } from 'svelte';
    import { Loc } from '@api/localization_cef';
    import { format } from '@api/formatter';
    import { executeClient } from '@api/rage';
    import { charMoney, charBankMoney } from '@store/chars';
    import weaponsinfo from './assets/js/weaponsinfo';
    import './assets/sass/main.css';

    const weaponCategoryKeys = ['GUNSHOP-10', 'GUNSHOP-11', 'GUNSHOP-12', 'GUNSHOP-13'];

    const componentTypeConfig = {
        1: { label: 'GUNSHOP-1', image: 'varmod' },
        2: { label: 'GUNSHOP-2', image: 'magazine' },
        3: { label: 'GUNSHOP-3', image: 'suppressor' },
        4: { label: 'GUNSHOP-4', image: 'scope' },
        5: { label: 'GUNSHOP-5', image: 'muzzle' },
        6: { label: 'GUNSHOP-6', image: 'barrel' },
        7: { label: 'GUNSHOP-7', image: 'flashlight' },
        8: { label: 'GUNSHOP-8', image: 'grip' },
        9: { label: 'GUNSHOP-9', image: 'camo' }
    };

    const toNumeric = (value) => {
        if (typeof value === 'number' && Number.isFinite(value)) return value;
        const numeric = Number(value);
        return Number.isFinite(numeric) ? numeric : value;
    };

    const isTypeMatch = (current, target) => toNumeric(current) === toNumeric(target);

    const debug = (...args) => {
        if (import.meta?.env?.MODE !== 'production') {
            // eslint-disable-next-line no-console
            console.debug('[weaponshop]', ...args);
        }
    };

    const buildCandidateVariations = (value) => {
        if (value === null || value === undefined) return [];
        const base = value.toString().trim();
        if (!base) return [];
        const variations = new Set([base]);
        variations.add(base.replace(/_/g, ' '));
        variations.add(base.replace(/([a-z])([A-Z])/g, '$1 $2'));
        return Array.from(variations).filter(Boolean);
    };

    const resolveWeaponInfoKey = (name, armorInfo, icon) => {
        const candidates = [name, armorInfo, icon];
        for (const candidate of candidates) {
            for (const variation of buildCandidateVariations(candidate)) {
                if (variation && weaponsinfo[variation]) {
                    return variation;
                }
            }
        }
        return null;
    };

    const normalizeWeaponItem = (item) => {
        if (!item || typeof item !== 'object') return null;

        const rawName = item.Name ?? item.name ?? '';
        const armorInfo = item.ArmorInfo ?? item.armorInfo ?? '';
        const matsValue = item.Mats ?? item.mats ?? 0;
        const icon = item.Icon ?? item.icon ?? armorInfo ?? name;
        const desc = item.Desc ?? item.desc ?? '';
        const weaponKey = (armorInfo || icon || rawName || '').toString().trim();
        let mats = Number(matsValue);
        if (!Number.isFinite(mats)) mats = 0;
        const displayName = rawName || armorInfo || icon || weaponKey;

        return {
            ...item,
            Name: displayName,
            rawName,
            ArmorInfo: armorInfo,
            Icon: icon,
            Desc: desc,
            Mats: mats,
            weaponKey,
            infoKey: resolveWeaponInfoKey(rawName, armorInfo, icon)
        };
    };

    const normalizeWeaponsData = (list) => {
        if (!Array.isArray(list)) return [];
        return list.map((category) => {
            if (!Array.isArray(category)) return [];
            return category.map((item) => (item ? normalizeWeaponItem(item) : null));
        });
    };

    const normalizeComponentItem = (item) => {
        if (!item || typeof item !== 'object') return null;

        const name = item.Name ?? item.name ?? '';
        const desc = item.Desc ?? item.desc ?? '';
        let mats = Number(item.Mats ?? item.mats ?? 0);
        if (!Number.isFinite(mats)) mats = 0;
        const type = toNumeric(item.type ?? item.Type ?? item.componentType ?? 0);
        const hash = (item.hash ?? item.Hash ?? item.id ?? '').toString();

        return {
            ...item,
            Name: name,
            Desc: desc,
            Mats: mats,
            type,
            hash
        };
    };

    const normalizeComponentsData = (list) => {
        if (!Array.isArray(list)) return [];
        return list.map((component) => (component ? normalizeComponentItem(component) : null));
    };

    const normalizeTypeList = (types) => {
        if (!Array.isArray(types)) return [];
        return types.map((value) => toNumeric(value));
    };

    const getWeaponKey = (weapon) => {
        if (!weapon) return '';
        const key = weapon.weaponKey || weapon.ArmorInfo || weapon.armorInfo || weapon.Icon || weapon.icon || weapon.Name || weapon.name;
        return key ? key.toString().trim() : '';
    };

    const getWeaponInfo = (weapon) => {
        if (!weapon) return null;
        if (weapon.infoKey && weaponsinfo[weapon.infoKey]) return weaponsinfo[weapon.infoKey];

        const fallbackKey = resolveWeaponInfoKey(weapon.rawName ?? weapon.Name ?? weapon.name, weapon.ArmorInfo ?? weapon.armorInfo, weapon.Icon ?? weapon.icon);
        return fallbackKey ? weaponsinfo[fallbackKey] ?? null : null;
    };

    const maxAmmo = [100, 50, 300, 250, 48];

    let weapons = [];
    let ammo = [];
    let components = [];
    let ctypes = [];

    let activeWeaponCategory = 0;
    let activeWeaponId = 0;
    let selectedWeapon = null;
    let activeWeaponInfo = null;

    let activeComponentCategory = 0;
    let activeComponentId = 0;
    let activeComponentInfo = null;

    let isComponentView = false;

    let ammoInput = '';
    let cntAmmo = 0;
    let sumAmmo = 0;
    let activeAmmoPrice = 0;

    let userData = {
        targetMoney: null,
        changeMoney: 0,
        timerIdMoney: 0,
        Money: 0,
        targetBank: null,
        changeBank: 0,
        timerIdBank: 0,
        Bank: 0
    };

    let moneyUnsub;
    let bankUnsub;

    const CounterUpdate = (key, value) => {
        const timerKey = `timerId${key}`;
        const changeKey = `change${key}`;
        const targetKey = `target${key}`;

        if (userData[timerKey]) {
            clearTimeout(userData[timerKey]);
        }

        userData[changeKey] = userData[key] > value ? -(userData[key] - value) : value - userData[key];
        userData[key] = value;

        userData[timerKey] = setTimeout(() => {
            userData[timerKey] = 0;
            userData[changeKey] = 0;

            if (!userData[targetKey]) {
                // eslint-disable-next-line no-undef
                userData[targetKey] = new CountUp(`target${key}`, value);
            } else {
                userData[targetKey].update(value);
            }
        }, !userData[targetKey] ? 0 : 5000);
    };

    const sanitizeAmmoValue = (value, categoryIndex) => {
        const cleaned = (value ?? '').toString().replace(/\D+/g, '');
        let numeric = cleaned ? Number(cleaned) : 0;
        const max = maxAmmo[categoryIndex] ?? 0;
        if (max > 0 && numeric > max) numeric = max;
        return {
            number: numeric,
            text: numeric > 0 ? String(numeric) : ''
        };
    };

    const resetAmmo = () => {
        ammoInput = '';
        cntAmmo = 0;
        sumAmmo = 0;
    };

    const resetComponents = () => {
        isComponentView = false;
        components = [];
        ctypes = [];
        activeComponentCategory = 0;
        activeComponentId = 0;
        activeComponentInfo = null;
    };

    const initializeWeapons = () => {
        if (!Array.isArray(weapons)) {
            weapons = [];
        }
        const categoryIndex = weapons.findIndex((list) => Array.isArray(list) && list.some((item) => item));
        if (categoryIndex === -1) {
            activeWeaponCategory = 0;
            activeWeaponId = 0;
            selectedWeapon = null;
            activeWeaponInfo = null;
            resetAmmo();
            return;
        }
        setActiveWeapon(categoryIndex, 0);
    };

    const setActiveWeapon = (categoryIndex, weaponIndex = 0) => {
        if (!Array.isArray(weapons[categoryIndex]) || !weapons[categoryIndex].length) {
            activeWeaponCategory = categoryIndex;
            activeWeaponId = 0;
            selectedWeapon = null;
            activeWeaponInfo = null;
            resetAmmo();
            return;
        }

        const items = weapons[categoryIndex];
        let nextIndex = weaponIndex;

        if (!items[nextIndex]) {
            nextIndex = items.findIndex((item) => item);
        }

        if (nextIndex === -1 || !items[nextIndex]) {
            activeWeaponCategory = categoryIndex;
            activeWeaponId = 0;
            selectedWeapon = null;
            activeWeaponInfo = null;
            resetAmmo();
            return;
        }

        activeWeaponCategory = categoryIndex;
        activeWeaponId = nextIndex;
        selectedWeapon = items[nextIndex] ?? null;
        activeWeaponInfo = getWeaponInfo(selectedWeapon);
        resetAmmo();
    };

    const getGridSlots = (length) => {
        if (length <= 0) return 3;
        const rows = Math.ceil(length / 3);
        return rows * 3;
    };

    const padList = (items) => {
        const padded = [...items];
        const targetLength = getGridSlots(items.length);
        while (padded.length < targetLength) {
            padded.push(null);
        }
        return padded;
    };

    const getWeaponImageName = (weapon) => {
        if (!weapon) return '';
        if (weapon.ArmorInfo) return weapon.ArmorInfo;
        if (weapon.Icon) return weapon.Icon;
        if (weapon.weaponKey) return weapon.weaponKey;
        const fallbackName = weapon.Name ?? weapon.name ?? '';
        return fallbackName.replace(/\s+/g, '');
    };

    const getComponentImageName = (type) => {
        const config = componentTypeConfig[type];
        if (!config) return 'component';
        return config.image;
    };

    const Specifications = (num) => {
        let result = '';
        for (let step = 0; step < 5; step += 1) {
            result += `<svg class=${step >= num ? '' : 'active'} width="37" height="13" viewBox="0 0 37 13" fill="none" xmlns="http://www.w3.org/2000/svg"><path d="M8.5 0L0 13H28L36.5 0H8.5Z"></path></svg>`;
        }
        return result;
    };

    const onClickWeaponCategory = (index) => {
        setActiveWeapon(index, 0);
        resetComponents();
    };

    const onClickWeapon = (index) => {
        const items = weapons[activeWeaponCategory] ?? [];
        if (!items[index]) return;
        activeWeaponId = index;
        selectedWeapon = items[index];
        activeWeaponInfo = getWeaponInfo(selectedWeapon);
        resetAmmo();
    };

    const onSelectComponent = () => {
        if (!selectedWeapon) return;
        const weaponKey = getWeaponKey(selectedWeapon);
        if (!weaponKey) return;
        executeClient('client.weaponshop.components', weaponKey);
    };

    const onClickComponentCategory = (type) => {
        if (!ctypes.some((value) => isTypeMatch(value, type))) return;
        activeComponentCategory = ctypes.find((value) => isTypeMatch(value, type)) ?? type;
        const index = components.findIndex((item) => item && isTypeMatch(item.type, activeComponentCategory));
        activeComponentId = index >= 0 ? index : 0;
        activeComponentInfo = components[activeComponentId] ?? null;
    };

    const onClickComponent = (index) => {
        if (!components[index]) return;
        activeComponentId = index;
        activeComponentInfo = components[index];
    };

    const onBuyWeapon = () => {
        if (!selectedWeapon) return;
        const weaponKey = getWeaponKey(selectedWeapon);
        if (!weaponKey) return;
        debug('buy click', { weaponKey, category: activeWeaponCategory, index: activeWeaponId });
        executeClient('client.weaponshop.buy', weaponKey);
    };

    const onBuyAmmo = () => {
        if (!selectedWeapon || cntAmmo <= 0) return;
        executeClient('client.weaponshop.buyAmmo', activeWeaponCategory, cntAmmo);
    };

    const onBuyComponent = () => {
        if (!selectedWeapon || !activeComponentInfo) return;
        const weaponKey = getWeaponKey(selectedWeapon);
        if (!weaponKey) return;
        executeClient('client.weaponshop.buyComponent', weaponKey, activeComponentInfo.hash);
    };

    const onBack = () => {
        resetComponents();
    };

    const onExit = () => {
        executeClient('client.weaponshop.close');
    };

    const HandleKeyDown = (event) => {
        if (event.key === 'Escape' || event.keyCode === 27) {
            onExit();
        }
    };

    onMount(() => {
        moneyUnsub = charMoney.subscribe((value) => {
            if (userData.Money !== value) {
                CounterUpdate('Money', value);
            }
        });

        bankUnsub = charBankMoney.subscribe((value) => {
            if (userData.Bank !== value) {
                CounterUpdate('Bank', value);
            }
        });

        window.weaponshop = (weaponJson, ammoJson) => {
            try {
                const parsedWeapons = JSON.parse(weaponJson) ?? [];
                const parsedAmmo = JSON.parse(ammoJson) ?? [];

                weapons = normalizeWeaponsData(parsedWeapons);
                ammo = Array.isArray(parsedAmmo)
                    ? parsedAmmo.map((value) => {
                        const numeric = Number(value);
                        return Number.isFinite(numeric) ? numeric : 0;
                    })
                    : [];
                resetComponents();
                initializeWeapons();
            } catch (err) {
                console.error('weaponshop parse error', err);
                weapons = [];
                ammo = [];
                resetComponents();
                initializeWeapons();
            }
        };

        window.weaponshopcomponents = (componentsJson, ctypesJson) => {
            try {
                const parsedComponents = JSON.parse(componentsJson) ?? [];
                const parsedTypes = JSON.parse(ctypesJson) ?? [];

                components = normalizeComponentsData(parsedComponents);
                ctypes = normalizeTypeList(parsedTypes);

                if (!ctypes.length || !components.some((item) => item)) {
                    resetComponents();
                    return;
                }

                isComponentView = true;
                activeComponentCategory = ctypes[0];
                const firstIndex = components.findIndex((item) => item && isTypeMatch(item.type, activeComponentCategory));
                activeComponentId = firstIndex >= 0 ? firstIndex : 0;
                activeComponentInfo = components[activeComponentId] ?? null;
            } catch (err) {
                console.error('weaponshopcomponents parse error', err);
                resetComponents();
            }
        };

        return () => {
            if (typeof moneyUnsub === 'function') moneyUnsub();
            if (typeof bankUnsub === 'function') bankUnsub();

            if (userData.timerIdMoney) clearTimeout(userData.timerIdMoney);
            if (userData.timerIdBank) clearTimeout(userData.timerIdBank);

            delete window.weaponshop;
            delete window.weaponshopcomponents;
        };
    });

    $: {
        const sanitized = sanitizeAmmoValue(ammoInput, activeWeaponCategory);
        if (cntAmmo !== sanitized.number) {
            cntAmmo = sanitized.number;
        }
        if (ammoInput !== sanitized.text) {
            ammoInput = sanitized.text;
        }
    }

    $: activeAmmoPrice = ammo?.[activeWeaponCategory] ?? 0;
    $: sumAmmo = cntAmmo > 0 ? Math.round(cntAmmo * activeAmmoPrice) : 0;

    $: weaponDisplayItems = isComponentView ? [] : padList(Array.isArray(weapons[activeWeaponCategory]) ? [...weapons[activeWeaponCategory]] : []);
    $: componentDisplayItems = isComponentView
        ? padList(components.reduce((acc, item, index) => {
                if (item && isTypeMatch(item.type, activeComponentCategory)) {
                acc.push({ ...item, index });
            }
            return acc;
        }, []))
        : [];
</script>

<svelte:window on:keyup={HandleKeyDown} />

<div class="gta5devgun">
    <div class="headgun">
        <img class="logogun" src="https://gta5ghost.eu/cdn/cdn/cloud/cloud/business/gunshop/logo.png" alt="">
        <div class="categorgun">
            {#if isComponentView}
                {#each ctypes as type, index}
                    <div class={"blockgun" + (isTypeMatch(activeComponentCategory, type) ? ' active' : '')} on:click={() => onClickComponentCategory(type)}>
                        <p>{$Loc(componentTypeConfig[type]?.label ?? 'GUNSHOP-17')}</p>
                    </div>
                {/each}
            {:else}
                {#each weaponCategoryKeys as key, index}
                    <div class={"blockgun" + (activeWeaponCategory === index ? ' active' : '')} on:click={() => onClickWeaponCategory(index)}>
                        <p>{$Loc(key)}</p>
                    </div>
                {/each}
            {/if}
        </div>
        <div class="money">
            <div class="nal">
                <p id="targetMoney">${format('money', userData.Money)}</p>
                <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <path fill-rule="evenodd" clip-rule="evenodd" d="M14 5.6592C14 5.46714 13.9237 5.28296 13.7879 5.14715C13.6521 5.01135 13.4679 4.93506 13.2759 4.93506H0.724138C0.532085 4.93506 0.347897 5.01135 0.212095 5.14715C0.0762929 5.28296 0 5.46714 0 5.6592V11.9351C0 12.1271 0.0762929 12.3113 0.212095 12.4471C0.347897 12.5829 0.532085 12.6592 0.724138 12.6592H13.2759C13.4679 12.6592 13.6521 12.5829 13.7879 12.4471C13.9237 12.3113 14 12.1271 14 11.9351V5.6592ZM0.965517 10.4868C0.965517 10.5508 0.990948 10.6122 1.03622 10.6575C1.08148 10.7027 1.14288 10.7282 1.2069 10.7282C1.39895 10.7282 1.58314 10.8045 1.71894 10.9403C1.85474 11.0761 1.93103 11.2602 1.93103 11.4523C1.93103 11.5163 1.95647 11.5777 2.00173 11.623C2.047 11.6682 2.1084 11.6937 2.17241 11.6937H11.8276C11.8916 11.6937 11.953 11.6682 11.9983 11.623C12.0435 11.5777 12.069 11.5163 12.069 11.4523C12.069 11.2602 12.1453 11.0761 12.2811 10.9403C12.4169 10.8045 12.601 10.7282 12.7931 10.7282C12.8571 10.7282 12.9185 10.7027 12.9638 10.6575C13.0091 10.6122 13.0345 10.5508 13.0345 10.4868V7.10747C13.0345 7.04345 13.0091 6.98206 12.9638 6.93679C12.9185 6.89152 12.8571 6.86609 12.7931 6.86609C12.601 6.86609 12.4169 6.7898 12.2811 6.654C12.1453 6.5182 12.069 6.33401 12.069 6.14196C12.069 6.07794 12.0435 6.01654 11.9983 5.97127C11.953 5.92601 11.8916 5.90058 11.8276 5.90058H2.17241C2.1084 5.90058 2.047 5.92601 2.00173 5.97127C1.95647 6.01654 1.93103 6.07794 1.93103 6.14196C1.93103 6.33401 1.85474 6.5182 1.71894 6.654C1.58314 6.7898 1.39895 6.86609 1.2069 6.86609C1.14288 6.86609 1.08148 6.89152 1.03622 6.93679C0.990948 6.98206 0.965517 7.04345 0.965517 7.10747V10.4868Z" fill="#009EFF"></path>
                    <path fill-rule="evenodd" clip-rule="evenodd" d="M1.44824 10.2695V7.32468C1.68009 7.27717 1.89289 7.16264 2.06024 6.99529C2.22758 6.82795 2.34211 6.61515 2.38962 6.3833H11.6103C11.6578 6.61515 11.7723 6.82795 11.9397 6.99529C12.107 7.16264 12.3198 7.27717 12.5517 7.32468V10.2695C12.3198 10.317 12.107 10.4315 11.9397 10.5989C11.7723 10.7662 11.6578 10.979 11.6103 11.2109H2.38962C2.34211 10.979 2.22758 10.7662 2.06024 10.5989C1.89289 10.4315 1.68009 10.317 1.44824 10.2695ZM7.00045 6.86485C6.48823 6.86517 5.9971 7.06881 5.63493 7.43102C5.27276 7.79323 5.06919 8.2844 5.06893 8.79661C5.06919 9.3088 5.27277 9.79994 5.63494 10.1621C5.99712 10.5243 6.48826 10.7279 7.00045 10.7281C7.51266 10.7279 8.00383 10.5243 8.36604 10.1621C8.72825 9.79996 8.93189 9.30883 8.93221 8.79661C8.93195 8.28436 8.72835 7.79315 8.36613 7.43093C8.00391 7.06871 7.5127 6.86511 7.00045 6.86485Z" fill="#009EFF"></path>
                    <path d="M7.00052 10.2454C7.80064 10.2454 8.44928 9.59679 8.44928 8.79666C8.44928 7.99653 7.80064 7.3479 7.00052 7.3479C6.20039 7.3479 5.55176 7.99653 5.55176 8.79666C5.55176 9.59679 6.20039 10.2454 7.00052 10.2454Z" fill="#009EFF"></path>
                    <path fill-rule="evenodd" clip-rule="evenodd" d="M4.47122 4.45208L10.6102 2.80708C10.6408 2.79877 10.6728 2.79659 10.7043 2.80068C10.7357 2.80477 10.7661 2.81504 10.7936 2.8309C10.821 2.84676 10.8451 2.8679 10.8644 2.8931C10.8837 2.9183 10.8978 2.94706 10.9059 2.97773C10.9305 3.0696 10.973 3.15572 11.0308 3.23118C11.0887 3.30663 11.1609 3.36995 11.2432 3.41751C11.3256 3.46508 11.4165 3.49595 11.5108 3.50838C11.6051 3.52081 11.7009 3.51454 11.7927 3.48994C11.8546 3.47349 11.9204 3.48221 11.9758 3.51419C12.0313 3.54618 12.0717 3.59882 12.0884 3.6606L12.3006 4.45208H13.2318L12.5997 2.09236C12.575 2.00049 12.5326 1.91437 12.4747 1.83892C12.4168 1.76347 12.3446 1.70017 12.2622 1.65262C12.1798 1.60508 12.0889 1.57423 11.9946 1.56184C11.9003 1.54944 11.8045 1.55575 11.7126 1.58039L0.995117 4.45208H4.47122Z" fill="#009EFF"></path>
                    <path fill-rule="evenodd" clip-rule="evenodd" d="M6.33618 4.45249L10.5253 3.33008C10.6311 3.54176 10.7968 3.71768 11.0018 3.836C11.2067 3.95431 11.4419 4.0098 11.6781 3.99556L11.8005 4.45249H6.33618Z" fill="#009EFF"></path>
                </svg>
            </div>
            <div class="bank">
                <p>${format('money', userData.Bank)}</p>
                <svg width="14" height="14" viewBox="0 0 14 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <g clip-path="url(#clip0_21_344)">
                        <g clip-path="url(#clip1_21_344)">
                            <path d="M0 3.1501C0 2.87162 0.110625 2.60455 0.307538 2.40764C0.504451 2.21072 0.771523 2.1001 1.05 2.1001H12.95C13.2285 2.1001 13.4955 2.21072 13.6925 2.40764C13.8894 2.60455 14 2.87162 14 3.1501V4.2001H0V3.1501Z" fill="white" fill-opacity="0.3"></path>
                            <path fill-rule="evenodd" clip-rule="evenodd" d="M0 5.6001V10.8501C0 11.1286 0.110625 11.3956 0.307538 11.5926C0.504451 11.7895 0.771523 11.9001 1.05 11.9001H12.95C13.2285 11.9001 13.4955 11.7895 13.6925 11.5926C13.8894 11.3956 14 11.1286 14 10.8501V5.6001H0ZM4.9 8.4001H1.4V7.0001H4.9V8.4001Z" fill="white" fill-opacity="0.3"></path>
                        </g>
                    </g>
                    <defs>
                        <clipPath id="clip0_21_344">
                            <rect width="14" height="14" fill="white"></rect>
                        </clipPath>
                        <clipPath id="clip1_21_344">
                            <rect width="14" height="14" fill="white"></rect>
                        </clipPath>
                    </defs>
                </svg>
            </div>
        </div>
        <div class="closedgun">
            <p>{$Loc('GUNSHOP-15')}</p>
            <b>ESC</b>
        </div>
    </div>
    <div class="menugun">
        <div class="leftlistgun">
            {#if isComponentView}
                {#if componentDisplayItems.length}
                    {#each componentDisplayItems as item, index}
                        <div class="blockitem" class:active={item && item.index === activeComponentId} on:click={item ? () => onClickComponent(item.index) : null}>
                            {#if item}
                                <h1>{@html item.Name}</h1>
                                <img class="itemgun" src={`https://gta5ghost.eu/cdn/cdn/cloud/cloud/business/gunshop/gunimgg/${getComponentImageName(activeComponentCategory)}.png`} alt="">
                                <span>$ {format('money', item.Mats)}</span>
                            {:else}
                                <p>{$Loc('GUNSHOP-16')}</p>
                            {/if}
                        </div>
                    {/each}
                {:else}
                    <div class="emptygun">
                        <h1>{$Loc('GUNSHOP-16')}</h1>
                        <p>{$Loc('GUNSHOP-17')}</p>
                        <div class="buygun">
                            <div class="btnbuygun" on:click={onBack}>
                                <p>{$Loc('GUNSHOP-24')}</p>
                            </div>
                        </div>
                    </div>
                {/if}
            {:else}
                <ul class="items">
                    {#each weaponDisplayItems as item, index}
                        <div class="blockitem" class:active={item && index === activeWeaponId} on:click={item ? () => onClickWeapon(index) : null}>
                            {#if item}
                                <h1>{@html item.Name}</h1>
                                <img class="itemgun" src={`https://gta5ghost.eu/cdn/cdn/cloud/cloud/business/gunshop/gunimgg/${getWeaponImageName(item)}.png`} alt="">
                                <span>$ {format('money', item.Mats || 0)}</span>
                            {:else}
                                <p>{$Loc('GUNSHOP-16')}</p>
                            {/if}
                        </div>
                    {/each}
                </ul>
            {/if}
        </div>
        <div class="rightitemgun">
            {#if isComponentView}
                {#if activeComponentInfo && selectedWeapon}
                    <h1>{@html activeComponentInfo.Name}</h1>
                    <img class="itemgunselect" src={`https://gta5ghost.eu/cdn/cdn/cloud/cloud/business/gunshop/gunimgg/${getComponentImageName(activeComponentCategory)}.png`} alt="">
                    <p>{$Loc('GUNSHOP-17')}</p>
                    <span>{@html activeComponentInfo.Desc}</span>
                    <div class="price">
                        <p>{$Loc('GUNSHOP-18')}:</p>
                        <b>${format('money', activeComponentInfo.Mats)}</b>
                    </div>
                    <div class="infogun">
                        <div class="leftig">
                            <div class="blockstatgun">
                                <p>{$Loc('GUNSHOP-19')}</p>
                                <div class="statgunbar">{@html Specifications(activeWeaponInfo ? activeWeaponInfo.damage : 0)}</div>
                            </div>
                            <div class="blockstatgun">
                                <p>{$Loc('GUNSHOP-20')}</p>
                                <div class="statgunbar">{@html Specifications(activeWeaponInfo ? activeWeaponInfo.ratefire : 0)}</div>
                            </div>
                            <div class="blockstatgun">
                                <p>{$Loc('GUNSHOP-21')}</p>
                                <div class="statgunbar">{@html Specifications(activeWeaponInfo ? activeWeaponInfo.accuracy : 0)}</div>
                            </div>
                            <div class="blockstatgun">
                                <p>{$Loc('GUNSHOP-22')}</p>
                                <div class="statgunbar">{@html Specifications(activeWeaponInfo ? activeWeaponInfo.range : 0)}</div>
                            </div>
                        </div>
                        <div class="rightig">
                            <div class="buyammo" style="opacity: 0;">
                                <svg width="50" height="50" viewBox="0 0 50 50" fill="none" xmlns="http://www.w3.org/2000/svg">
                                    <path d="M29.1673 45.8327H20.834В43.7494H29.1673В45.8327ZM27.084 20.8327В14.5827H22.9173В20.8327L20.834 23.9577В41.666H29.1673В23.9577L27.084 20.8327ZM25.0007 4.16602C25.0007 4.16602 22.9173 6.24935 22.9173 10.416В12.4993H27.084В10.416C27.084 10.416 27.084 6.24935 25.0007 4.16602ZM16.6673 45.8327H8.33398В43.7494H16.6673В45.8327ZM14.584 20.8327В14.5827H10.4173В20.8327L8.33398 23.9577В41.666H16.6673В23.9577L14.584 20.8327ZM12.5007 4.16602C12.5007 4.16602 10.4173 6.24935 10.4173 10.416В12.4993H14.584В10.416C14.584 10.416 14.584 6.24935 12.5007 4.16602ZM41.6673 45.8327H33.334В43.7494H41.6673В45.8327ZM39.584 20.8327В14.5827H35.4173В20.8327L33.334 23.9577В41.666H41.6673В23.9577L39.584 20.8327ZM37.5007 4.16602C37.5007 4.16602 35.4173 6.24935 35.4173 10.416В12.4993H39.584В10.416C39.584 10.416 39.584 6.24935 37.5007 4.16602Z" fill="white"/>
                                </svg>
                                <input disabled placeholder="0">
                                <div class="btnbuy">
                                    <p>{$Loc('GUNSHOP-23')}</p>
                                </div>
                            </div>
                            <div class="buygun">
                                <div class="btnbuygun" on:click={onBack}>
                                    <p>{$Loc('GUNSHOP-24')}</p>
                                </div>
                                <div class="btnbuygun" on:click={onBuyComponent}>
                                    <p>{$Loc('GUNSHOP-25')}</p>
                                </div>
                            </div>
                        </div>
                    </div>
                {:else}
                    <div class="emptygun">
                        <h1>{$Loc('GUNSHOP-16')}</h1>
                        <p>{$Loc('GUNSHOP-17')}</p>
                        <div class="buygun">
                            <div class="btnbuygun" on:click={onBack}>
                                <p>{$Loc('GUNSHOP-24')}</p>
                            </div>
                        </div>
                    </div>
                {/if}
            {:else}
                {#if selectedWeapon}
                    <h1>{@html selectedWeapon.Name}</h1>
                    <img class="itemgunselect" src={`https://gta5ghost.eu/cdn/cdn/cloud/cloud/business/gunshop/gunimgg/${getWeaponImageName(selectedWeapon)}.png`} alt="">
                    <p>{$Loc('GUNSHOP-26')}</p>
                    <span>{activeWeaponInfo ? activeWeaponInfo.desc : $Loc('GUNSHOP-17')}</span>
                    <div class="price">
                        <p>{$Loc('GUNSHOP-27')}:</p>
                        <b>${format('money', selectedWeapon.Mats || 0)}</b>
                    </div>
                    <div class="infogun">
                        <div class="leftig">
                            <div class="blockstatgun">
                                <p>{$Loc('GUNSHOP-28')}</p>
                                <div class="statgunbar">{@html Specifications(activeWeaponInfo ? activeWeaponInfo.damage : 0)}</div>
                            </div>
                            <div class="blockstatgun">
                                <p>{$Loc('GUNSHOP-29')}</p>
                                <div class="statgunbar">{@html Specifications(activeWeaponInfo ? activeWeaponInfo.ratefire : 0)}</div>
                            </div>
                            <div class="blockstatgun">
                                <p>{$Loc('GUNSHOP-30')}</p>
                                <div class="statgunbar">{@html Specifications(activeWeaponInfo ? activeWeaponInfo.accuracy : 0)}</div>
                            </div>
                            <div class="blockstatgun">
                                <p>{$Loc('GUNSHOP-31')}</p>
                                <div class="statgunbar">{@html Specifications(activeWeaponInfo ? activeWeaponInfo.range : 0)}</div>
                            </div>
                        </div>
                        <div class="rightig">
                            <div class="buyammo">
                                <svg width="50" height="50" viewBox="0 0 50 50" fill="none" xmlns="http://www.w3.org/2000/svg">
                                    <path d="M29.1673 45.8327H20.834В43.7494H29.1673В45.8327ZM27.084 20.8327В14.5827H22.9173В20.8327L20.834 23.9577В41.666H29.1673В23.9577L27.084 20.8327ZM25.0007 4.16602C25.0007 4.16602 22.9173 6.24935 22.9173 10.416В12.4993H27.084В10.416C27.084 10.416 27.084 6.24935 25.0007 4.16602ZM16.6673 45.8327H8.33398В43.7494H16.6673В45.8327ZM14.584 20.8327В14.5827H10.4173В20.8327L8.33398 23.9577В41.666H16.6673В23.9577L14.584 20.8327ZM12.5007 4.16602C12.5007 4.16602 10.4173 6.24935 10.4173 10.416В12.4993H14.584В10.416C14.584 10.416 14.584 6.24935 12.5007 4.16602ZM41.6673 45.8327H33.334В43.7494H41.6673В45.8327ZM39.584 20.8327В14.5827H35.4173В20.8327L33.334 23.9577В41.666H41.6673В23.9577L39.584 20.8327ZM37.5007 4.16602C37.5007 4.16602 35.4173 6.24935 35.4173 10.416В12.4993H39.584В10.416C39.584 10.416 39.584 6.24935 37.5007 4.16602Z" fill="white"/>
                                </svg>
                                <input bind:value={ammoInput} placeholder="0" maxlength="6">
                                <div class="btnbuy" class:disabled={cntAmmo <= 0} on:click={onBuyAmmo}>
                                    <p>{$Loc('GUNSHOP-32')}</p>
                                </div>
                                <span class="ammo-total">$ {format('money', sumAmmo)}</span>
                                {#if activeAmmoPrice > 0}
                                    <small class="ammo-price">1 = {activeAmmoPrice}$</small>
                                {/if}
                            </div>
                            <div class="buygun">
                                <div class="btnbuygun" on:click={onSelectComponent}>
                                    <p>{$Loc('GUNSHOP-33')}</p>
                                </div>
                                <div class="btnbuygun" on:click={onBuyWeapon}>
                                    <p>{$Loc('GUNSHOP-34')}</p>
                                </div>
                            </div>
                        </div>
                    </div>
                {:else}
                    <div class="emptygun">
                        <h1>{$Loc('GUNSHOP-16')}</h1>
                        <p>{$Loc('GUNSHOP-26')}</p>
                    </div>
                {/if}
            {/if}
        </div>
    </div>
</div>
