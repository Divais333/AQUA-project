<script>
    import { houseType } from '@json/realEstate.js'
    import { format } from '@api/formatter'
    export let houseData;
    export let onSelectData;

    let sortType = [
        0
    ]

    const addSort = (index) => {        
        const i = sortType.findIndex(a => a == index);

        if (i != -1)        
            sortType.splice(i, 1); 
        else 
            sortType.push (index);
        
        sortType = sortType;
    }

    const filterCheck = (type, data) => {
        return data.includes (type);
    }

    let sortData = [];
    $: if (sortType || houseData)
        sortData = houseData.filter(el => filterCheck(el[1], sortType))
</script>
        
