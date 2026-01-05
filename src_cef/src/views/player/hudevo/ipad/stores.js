import { writable } from 'svelte/store';
import {executeClientToGroup} from "@api/rage";

export const isMapLoad = writable(false);

export const isSim = writable(false);

export const selectedImage = writable(false);
export const selectedImageFunc = writable(false);
export const radioState = writable(false);
export const radioStation = writable(0);


let pageArray = [];

export const currentPage = writable("mainmenu");

currentPage.subscribe(page => {
    if (page === "mainmenu") {
        pageArray = [];
        executeClientToGroup ("finger", 1)
    } else if (page !== "callView") {
        pageArray.push(page)
        executeClientToGroup ("finger", 5)
    }
});


export const pageBack = () => {

    let page = "mainmenu";
    const lastIndex = pageArray.length - 1;

    if (typeof pageArray [lastIndex] === "string") {
        page = pageArray [lastIndex];
        pageArray.splice(lastIndex, 1);
    }

    if (page !== "call")
        selectNumber.set(null);

    currentPage.set (page);
}


export const selectNumber = writable(null);




export const currentWeather = writable("thunder");


export const categoriesList = writable([
    {
        name: "Staatliche Strukturen",
        icon: "gos",
        content: [
            "City Hall",
            "LSPD",
            "EMS",
            "FIB",
            "NEWS",
            "Центр управления",
            "SHERIFF 1",
            "SHERIFF 2",
        ]
    },
    {
        name: "Gangs",
        icon: "weapons",
        content: [
            "Marabunta Grande",
            "Vagos",
            "Ballas",
            "The Families",
            "Bloods Street",
        ]
    },
    {
        name: "Mafias",
        icon: "mafia",
        content: [
            "La Cosa Nostra",
            "Russische Mafia",
            "Yakuza",
            "Armenische Mafia",
        ]
    },
    {
        name: "Jobs",
        icon: "licenses",
        content: [
            "Kraftwerk",
            "Postamt",
            "Taxipark",
            "Busbahnhof",
            "Rasenmäher-Parkplatz",
            "LKW-Fahrer-Parkplatz",
            "Geldtransporter-Parkplatz",
            "Automechaniker-Parkplatz",
        ]
    },
    {
        name: "Nebenjobs",
        icon: "jobs",
        content: [
            "Zivilmine 1",
            "Zivilmine 2",
            "Zivilmine 3",
            "Zivilmine 4",
            "Staatliche Mine",
            "Holzfäller 1",
            "Holzfäller 2",
            "Holzfäller 3",
            "Holzfäller 4",
            "Holzfäller 5",
        ]
    },
    {
        name: "Nächstgelegene Orte",
        icon: "recent",
        content: [

            "Nächste Motorradverleih",
            "Nächste Fahrradverleih",
            "Nächste Bootverleih",
           /* "Ближайшая аренда самолета",
            "Ближайшая аренда вертолета",*/
        ]
    },
    {
        name: "Sonstiges",
        icon: "clubs",
        content: [
            "Fahrschule",
            "Kasino",
            "Familien",
            "Arena",
            "Amphitheater",
            "Humane Labs",
            "Leuchtturm",
            "Jagdladen",
            "Hauptmarkt",
            "Schwarzmarkt",
            "Kirche",
            "Haustierverkäufer",
            "Gericht",
        ]
    }
])