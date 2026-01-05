const files = ["clothes_donate"];

function init() {
    files.forEach(jsonName => {
        fetch(`./json/${jsonName}.json`)
            .then(response => response.json())
            .then(data => {
                storeJson[jsonName] = data;
            })
            .catch(error => console.error('Error reading JSON file:', error));
    });
}

const storeJson = {
    clothes_donate: {
        
    }
};

init();