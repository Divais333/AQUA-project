using NeptuneEvo.Core.Armor.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Core.Armor.Data
{
    public class Config
    {
        // ****************************************************
        // ИНСТРУКЦИЯ ПО ЗАПОЛНЕНИЮ
        // 
        // !!! ЗНАЧЕНИЕ КЛЮЧА (ПЕРВОЕ В СТРЧОКЕ) ДОЛЖНО БЫТЬ УНИКАЛЬНЫМ! ЕГО НУЖНО УСТАНОВИТЬ 1 РАЗ, ИНАЧЕ БУДУТ ПРОБЛЕМЫ!!!
        // 
        // параметр "Name" - название бронежилета
        // параметр "FractionId" - номер фракции, для которой этот бронежилет. Если не важно какая фракция, то ставим '0'
        // параметр "IsHeavy" - тяжелый бронежилет или нет. true - тяжелый, false - легкий
        // параметр "Drawable" - айди отображения в игре
        // параметр "Texture" - цвет бронежилета
        // параметр "Gender" - гендер. true - мужское, false - женский
        //
        // Если остались вопросы, писать в дискорд - @merumond
        // ****************************************************

        public static readonly Dictionary<string, ArmorData> ARMOR_TYPES = new Dictionary<string, ArmorData>()
        {
            // and...
            //lspd
            { "gos.police.armor1", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 57, texture: 2, gender: true) },
            { "gos.police.armor2", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 59, texture: 0, gender: true) },
            { "gos.police.armor3", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 60, texture: 0, gender: true) },
            { "gos.police.armor4", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 61, texture: 0, gender: true) },
            { "gos.police.armor5", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 62, texture: 0, gender: true) },
            { "gos.police.armor6", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 63, texture: 0, gender: true) },
            { "gos.police.armor7", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 64, texture: 0, gender: true) },
            { "gos.police.armor8", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 65, texture: 1, gender: true) },
            { "gos.police.armor9", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 66, texture: 0, gender: true) },
            { "gos.police.armor10", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 69, texture: 1, gender: true) },
            { "gos.police.armor11", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 70, texture: 0, gender: true) },
            { "gos.police.armor12", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 78, texture: 0, gender: true) },
            { "gos.police.armor13", new ArmorData(name: "Полицейский бронежилет", fractionId: 7, isHeavy: true, drawable: 113, texture: 15, gender: true) },
            // army
            { "gos.army.armor1", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 65, texture: 2, gender: true) }, // png -
            { "gos.army.armor2", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 66, texture: 2, gender: true) },/*
            { "gos.army.armor1", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 70, texture: 2, gender: true) },
            { "gos.army.armor1", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 71, texture: 2, gender: true) },
            { "gos.army.armor1", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 74, texture: 2, gender: true) },
            { "gos.army.armor1", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 75, texture: 2, gender: true) },
            { "gos.army.armor1", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 76, texture: 2, gender: true) },
            { "gos.army.armor1", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 77, texture: 2, gender: true) },
            { "gos.army.armor1", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 78, texture: 2, gender: true) },
            { "gos.army.armor1", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 79, texture: 2, gender: true) },
            { "gos.army.armor1", new ArmorData(name: "Армейский бронежилет", fractionId: 14, isHeavy: true, drawable: 80, texture: 2, gender: true) },*/
            //sheriff
            { "gos.sheriff.armor1", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 57, texture: 1, gender: true) }, // png -
            { "gos.sheriff.armor2", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 59, texture: 1, gender: true) },
            { "gos.sheriff.armor3", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 60, texture: 1, gender: true) },
            { "gos.sheriff.armor4", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 61, texture: 1, gender: true) },
            { "gos.sheriff.armor5", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 62, texture: 1, gender: true) },
            { "gos.sheriff.armor6", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 63, texture: 1, gender: true) },
            { "gos.sheriff.armor7", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 64, texture: 1, gender: true) },
            { "gos.sheriff.armor8", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 65, texture: 3, gender: true) },
            { "gos.sheriff.armor9", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 66, texture: 1, gender: true) },
            { "gos.sheriff.armor10", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 69, texture: 0, gender: true) },
            { "gos.sheriff.armor11", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 69, texture: 3, gender: true) },
            { "gos.sheriff.armor12", new ArmorData(name: "Шерифский бронежилет", fractionId: 18, isHeavy: true, drawable: 113, texture: 17, gender: true) },
            //fib
            { "gos.fib.armor1", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 57, texture: 3, gender: true) }, 
            { "gos.fib.armor2", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 59, texture: 2, gender: true) },
            { "gos.fib.armor3", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 60, texture: 2, gender: true) },
            { "gos.fib.armor4", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 61, texture: 2, gender: true) },
            { "gos.fib.armor5", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 62, texture: 2, gender: true) },
            { "gos.fib.armor6", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 63, texture: 2, gender: true) },
            { "gos.fib.armor7", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 63, texture: 5, gender: true) },
            { "gos.fib.armor8", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 64, texture: 2, gender: true) },
            { "gos.fib.armor9", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 65, texture: 0, gender: true) },
            { "gos.fib.armor10", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 66, texture: 3, gender: true) },
            { "gos.fib.armor11", new ArmorData(name: "FIB бронежилет", fractionId: 9, isHeavy: true, drawable: 113, texture: 16, gender: true) },

            //gov 
            /*
            { "gos.govrpc.armor", new ArmorData(name: "GOV бронежилет RPC", fractionId: 6, isHeavy: true, drawable: 68, texture: 5, gender: true) }, // png -
            { "gos.govtac.armor", new ArmorData(name: "GOV бронежилет М-Тас", fractionId: 6, isHeavy: true, drawable: 69, texture: 5, gender: true) },
            { "gos.govstandart2.armor", new ArmorData(name: "GOV бронежилет Standart 2.0", fractionId: 6, isHeavy: true, drawable: 70, texture: 5, gender: true) },
            { "gos.govbezet.armor", new ArmorData(name: "GOV бронежилет Bezet", fractionId: 6, isHeavy: true, drawable: 71, texture: 5, gender: true) },
            { "gos.govwarmorgen.armor", new ArmorData(name: "GOV бронежилет Warmor Gen", fractionId: 6, isHeavy: true, drawable: 74, texture: 5, gender: true) },
            { "gos.govbm7.armor", new ArmorData(name: "GOV бронежилет M7", fractionId: 6, isHeavy: true, drawable: 75, texture: 5, gender: true) },
            { "gos.govm8.armor", new ArmorData(name: "GOV бронежилет M8", fractionId: 6, isHeavy: true, drawable: 76, texture: 5, gender: true) },
            { "gos.goviba.armor", new ArmorData(name: "GOV бронежилет IBA", fractionId: 6, isHeavy: true, drawable: 77, texture: 5, gender: true) },
            { "gos.goviba2.armor", new ArmorData(name: "GOV бронежилет IBA 2", fractionId: 6, isHeavy: true, drawable: 78, texture: 5, gender: true) },
            { "gos.goviotv.armor", new ArmorData(name: "GOV бронежилет IOTV", fractionId: 6, isHeavy: true, drawable: 79, texture: 5, gender: true) },
            { "gos.govfras.armor", new ArmorData(name: "GOV бронежилет FRAS", fractionId: 6, isHeavy: true, drawable: 80, texture: 5, gender: true) },*/

            { "whiteoff", new ArmorData(name: "Бронежилет White-OFF", fractionId: 0, isHeavy: false, drawable: 87, texture: 0, gender: true) },
            { "whiteoffw+", new ArmorData(name: "Бронежилет White-OFF W+", fractionId: 0, isHeavy: false, drawable: 87, texture: 1, gender: true) },
            { "supermanr+", new ArmorData(name: "Бронежилет Superman R+", fractionId: 0, isHeavy: false, drawable: 87, texture: 2, gender: true) },
            { "fraincio", new ArmorData(name: "Бронежилет Fransua", fractionId: 0, isHeavy: false, drawable: 87, texture: 4, gender: true) },
            { "nicer+", new ArmorData(name: "Бронежилет Nice R+", fractionId: 0, isHeavy: false, drawable: 87, texture: 5, gender: true) },
            { "nicew+", new ArmorData(name: "Бронежилет Nice W+", fractionId: 0, isHeavy: false, drawable: 87, texture: 6, gender: true) },
            { "niceb+", new ArmorData(name: "Бронежилет Nice B+", fractionId: 0, isHeavy: false, drawable: 87, texture: 7, gender: true) },
            { "niceww+", new ArmorData(name: "Бронежилет Nice P+", fractionId: 0, isHeavy: false, drawable: 87, texture: 8, gender: true) },
            { "adibasb+", new ArmorData(name: "Бронежилет Adibas B+", fractionId: 0, isHeavy: false, drawable: 87, texture: 9, gender: true) },
            { "adibasw+", new ArmorData(name: "Бронежилет Adibas W+", fractionId: 0, isHeavy: false, drawable: 87, texture: 10, gender: true) },
            { "gettoclub", new ArmorData(name: "Бронежилет Тянем ревики 2х2", fractionId: 0, isHeavy: false, drawable: 89, texture: 0, gender: true) },
            { "yandexeda", new ArmorData(name: "Бронежилет Еда", fractionId: 0, isHeavy: false, drawable: 89, texture: 1, gender: true) },
            { "gopostal", new ArmorData(name: "Бронежилет GoPostal", fractionId: 0, isHeavy: false, drawable: 89, texture: 2, gender: true) },
            { "goems", new ArmorData(name: "Бронежилет GoEms", fractionId: 0, isHeavy: false, drawable: 89, texture: 3, gender: true) },
            { "megamall", new ArmorData(name: "Бронежилет Megamall-Express", fractionId: 0, isHeavy: false, drawable: 89, texture: 4, gender: true) },
            { "hellokitt", new ArmorData(name: "Бронежилет Hello-KITT", fractionId: 0, isHeavy: false, drawable: 89, texture: 5, gender: true) },
            { "ipausedmy", new ArmorData(name: "Бронежилет I PAUSED MY", fractionId: 0, isHeavy: false, drawable: 89, texture: 7, gender: true) },
            { "yourapproval", new ArmorData(name: "Бронежилет YOUR APPROVAL", fractionId: 0, isHeavy: false, drawable: 89, texture: 8, gender: true) },
            { "ancebalance", new ArmorData(name: "Бронежилет NCEBALANCE", fractionId: 0, isHeavy: false, drawable: 89, texture: 9, gender: true) },
            { "whileyoucan", new ArmorData(name: "Бронежилет WHILE YOU CAN", fractionId: 0, isHeavy: false, drawable: 89, texture: 10, gender: true) },
            { "halld", new ArmorData(name: "Бронежилет HALLD", fractionId: 0, isHeavy: false, drawable: 89, texture: 11, gender: true) },
            { "necydobro", new ArmorData(name: "Бронежилет НЕСУ ДОБРО", fractionId: 0, isHeavy: false, drawable: 89, texture: 12, gender: true) },
            { "meyou", new ArmorData(name: "Бронежилет ME YOU", fractionId: 0, isHeavy: false, drawable: 89, texture: 13, gender: true) },
            { "winerold1", new ArmorData(name: "Winter 2023 №1", fractionId: 0, isHeavy: false, drawable: 89, texture: 75, gender: true) },
            { "winerold2", new ArmorData(name: "Winter 2023 №2", fractionId: 0, isHeavy: false, drawable: 89, texture: 76, gender: true) },
            /* ANDD.... 87 .... */
            { "samyrai1", new ArmorData(name: "Бронежилет САМУРАЙ №1", fractionId: 0, isHeavy: false, drawable: 113, texture: 0, gender: true) },
            { "samyrai2", new ArmorData(name: "Бронежилет САМУРАЙ №2", fractionId: 0, isHeavy: false, drawable: 113, texture: 1, gender: true) },
            { "samyrai3", new ArmorData(name: "Бронежилет САМУРАЙ №3", fractionId: 0, isHeavy: false, drawable: 113, texture: 18, gender: true) },
            { "samyrai4", new ArmorData(name: "Бронежилет САМУРАЙ №4", fractionId: 0, isHeavy: false, drawable: 113, texture: 19, gender: true) },
            { "guchiw+", new ArmorData(name: "Бронежилет GUCHI W+", fractionId: 0, isHeavy: false, drawable: 113, texture: 3, gender: true) },
            { "guchig+", new ArmorData(name: "Бронежилет GUCHI G+", fractionId: 0, isHeavy: false, drawable: 113, texture: 4, gender: true) },
            { "guchib+", new ArmorData(name: "Бронежилет GUCHI B+", fractionId: 0, isHeavy: false, drawable: 113, texture: 5, gender: true) },
            { "louisvuittonb+", new ArmorData(name: "Бронежилет Louis Vuitton B+", fractionId: 0, isHeavy: false, drawable: 113, texture: 6, gender: true) },
            { "supermanrr+", new ArmorData(name: "Бронежилет Superman RR+", fractionId: 0, isHeavy: false, drawable: 113, texture: 7, gender: true) },
            { "louisvuittonw+", new ArmorData(name: "Бронежилет Louis Vuitton W+", fractionId: 0, isHeavy: false, drawable: 113, texture: 8, gender: true) },
            { "louisvuittonb++", new ArmorData(name: "Бронежилет Louis Vuitton B++", fractionId: 0, isHeavy: false, drawable: 113, texture: 9, gender: true) },
            { "marabunta", new ArmorData(name: "Бронежилет MARABUNTA", fractionId: 0, isHeavy: false, drawable: 113, texture: 10, gender: true) },
            { "ballas", new ArmorData(name: "Бронежилет BALLAS", fractionId: 0, isHeavy: false, drawable: 113, texture: 11, gender: true) },
            { "vagos", new ArmorData(name: "Бронежилет VAGOS", fractionId: 0, isHeavy: false, drawable: 113, texture: 12, gender: true) },
            { "bloods", new ArmorData(name: "Бронежилет BLOODS", fractionId: 0, isHeavy: false, drawable: 113, texture: 13, gender: true) },
            { "families", new ArmorData(name: "Бронежилет FAMILIES", fractionId: 0, isHeavy: false, drawable: 113, texture: 14, gender: true) },
            { "winter1", new ArmorData(name: "Бронежилет Winter №1", fractionId: 0, isHeavy: false, drawable: 113, texture: 20, gender: true) },
            { "winter2", new ArmorData(name: "Бронежилет Winter №2", fractionId: 0, isHeavy: false, drawable: 113, texture: 21, gender: true) },
            { "sladkoeamm", new ArmorData(name: "Бронежилет Сладкоежка", fractionId: 0, isHeavy: false, drawable: 113, texture: 22, gender: true) },
            { "game1", new ArmorData(name: "Бронежилет Game №1", fractionId: 0, isHeavy: false, drawable: 113, texture: 23, gender: true) },
            { "winter3", new ArmorData(name: "Бронежилет Winter №3", fractionId: 0, isHeavy: false, drawable: 113, texture: 24, gender: true) },
            { "winter4", new ArmorData(name: "Бронежилет Winter №4", fractionId: 0, isHeavy: false, drawable: 113, texture: 25, gender: true) },
            { "game2", new ArmorData(name: "Бронежилет Game №2", fractionId: 0, isHeavy: false, drawable: 113, texture: 26, gender: true) },

            //new 

            { "leto1", new ArmorData(name: "Летний скин №1", fractionId: 0, isHeavy: false, drawable: 124, texture: 0, gender: true) },
            { "leto2", new ArmorData(name: "Летний скин №2", fractionId: 0, isHeavy: false, drawable: 124, texture: 1, gender: true) },
            { "leto3", new ArmorData(name: "Летний скин №3", fractionId: 0, isHeavy: false, drawable: 124, texture: 2, gender: true) },
            { "leto4", new ArmorData(name: "Летний скин №4", fractionId: 0, isHeavy: false, drawable: 124, texture: 3, gender: true) },
            { "leto5", new ArmorData(name: "Летний скин №5", fractionId: 0, isHeavy: false, drawable: 124, texture: 4, gender: true) },
            { "leto6", new ArmorData(name: "Летний скин №6", fractionId: 0, isHeavy: false, drawable: 124, texture: 5, gender: true) },
            { "leto7", new ArmorData(name: "Летний скин №7", fractionId: 0, isHeavy: false, drawable: 124, texture: 6, gender: true) },
            { "leto8", new ArmorData(name: "Летний скин №8", fractionId: 0, isHeavy: false, drawable: 124, texture: 7, gender: true) },
            { "leto9", new ArmorData(name: "Летний скин №9", fractionId: 0, isHeavy: false, drawable: 124, texture: 8, gender: true) },
            { "leto10", new ArmorData(name: "Летний скин №10", fractionId: 0, isHeavy: false, drawable: 124, texture: 9, gender: true) },
            { "leto11", new ArmorData(name: "Летний скин №11", fractionId: 0, isHeavy: false, drawable: 124, texture: 10, gender: true) },
            { "leto12", new ArmorData(name: "Летний скин №12", fractionId: 0, isHeavy: false, drawable: 124, texture: 11, gender: true) },
            { "leto13", new ArmorData(name: "Летний скин №13", fractionId: 0, isHeavy: false, drawable: 124, texture: 12, gender: true) },
            { "leto14", new ArmorData(name: "Летний скин №14", fractionId: 0, isHeavy: false, drawable: 124, texture: 13, gender: true) },
            { "leto15", new ArmorData(name: "Летний скин №15", fractionId: 0, isHeavy: false, drawable: 124, texture: 14, gender: true) },
            { "leto16", new ArmorData(name: "Летний скин №16", fractionId: 0, isHeavy: false, drawable: 124, texture: 15, gender: true) },
            { "leto17", new ArmorData(name: "Летний скин №17", fractionId: 0, isHeavy: false, drawable: 124, texture: 16, gender: true) },

            { "leto18", new ArmorData(name: "Летний скин №18", fractionId: 0, isHeavy: false, drawable: 125, texture: 0, gender: true) },

            { "mility.1", new ArmorData(name: "Бронежилет Militry №1", fractionId: 0, isHeavy: false, drawable: 120, texture: 0, gender: true) },

            { "set.1", new ArmorData(name: "Бронежилет СЕТ №1", fractionId: 0, isHeavy: false, drawable: 146, texture: 0, gender: true) },

            { "army.armor.civ.1", new ArmorData(name: "Военный Бронежелет CIV", fractionId: 0, isHeavy: false, drawable: 117, texture: 0, gender: true) },
            { "army.armor.lspd", new ArmorData(name: "Военный Бронежелет LSPD", fractionId: 7, isHeavy: false, drawable: 117, texture: 0, gender: true) },
            { "army.armor.fib", new ArmorData(name: "Военный Бронежелет FIB", fractionId: 9, isHeavy: false, drawable: 117, texture: 0, gender: true) },
            { "army.armor.army", new ArmorData(name: "Военный Бронежелет ARMY", fractionId: 14, isHeavy: false, drawable: 117, texture: 0, gender: true) },
            { "army.armor.lssd", new ArmorData(name: "Военный Бронежелет LSSD", fractionId: 18, isHeavy: false, drawable: 117, texture: 0, gender: true) },
            { "army.armor.gov", new ArmorData(name: "Военный Бронежелет GOV", fractionId: 6, isHeavy: false, drawable: 117, texture: 0, gender: true) },


            { "army.armor.2", new ArmorData(name: "Военный Бронежелет №2", fractionId: 0, isHeavy: false, drawable: 114, texture: 0, gender: true) },
            { "army.armor.3", new ArmorData(name: "Военный Бронежелет №3", fractionId: 0, isHeavy: false, drawable: 115, texture: 0, gender: true) },
            { "army.armor.4", new ArmorData(name: "Военный Бронежелет №4", fractionId: 0, isHeavy: false, drawable: 116, texture: 0, gender: true) },
            { "army.armor.5", new ArmorData(name: "Военный Бронежелет №5", fractionId: 0, isHeavy: false, drawable: 117, texture: 0, gender: true) },
            { "army.armor.6", new ArmorData(name: "Военный Бронежелет №6", fractionId: 0, isHeavy: false, drawable: 118, texture: 0, gender: true) },
            { "army.armor.7", new ArmorData(name: "Военный Бронежелет №7", fractionId: 0, isHeavy: false, drawable: 119, texture: 0, gender: true) },
         
            { "aqua.1+", new ArmorData(name: "№1 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 0, gender: true) },
            { "aqua.2+", new ArmorData(name: "№2 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 1, gender: true) },
            { "aqua.3+", new ArmorData(name: "№3 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 2, gender: true) },
            { "aqua.4+", new ArmorData(name: "№4 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 3, gender: true) },
            { "aqua.5+", new ArmorData(name: "№5 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 4, gender: true) },
            { "aqua.6+", new ArmorData(name: "№6 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 5, gender: true) },
            { "aqua.7+", new ArmorData(name: "№7 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 6, gender: true) },
            { "aqua.8+", new ArmorData(name: "№8 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 7, gender: true) },
            { "aqua.9+", new ArmorData(name: "№9 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 8, gender: true) },
            { "aqua.10+", new ArmorData(name: "№10 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 9, gender: true) },
            { "aqua.11+", new ArmorData(name: "№11 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 10, gender: true) },
            { "aqua.12+", new ArmorData(name: "№12 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 11, gender: true) },
            { "aqua.13+", new ArmorData(name: "№13 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 11, gender: true) },
            { "aqua.14+", new ArmorData(name: "№14 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 11, gender: true) },    
            { "aqua.15+", new ArmorData(name: "№15 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 12, gender: true) },
            { "aqua.16+", new ArmorData(name: "№16 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 13, gender: true) },
            { "aqua.17+", new ArmorData(name: "№17 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 14, gender: true) },
            { "aqua.18+", new ArmorData(name: "№18 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 15, gender: true) },
            { "aqua.19+", new ArmorData(name: "№19 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 16, gender: true) },
            { "aqua.20+", new ArmorData(name: "№20 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 17, gender: true) },
            { "aqua.21+", new ArmorData(name: "№21 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 18, gender: true) },
            { "aqua.22+", new ArmorData(name: "№22 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 19, gender: true) },
            { "aqua.23+", new ArmorData(name: "№23 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 20, gender: true) },
            { "aqua.24+", new ArmorData(name: "№24 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 21, gender: true) },
            { "aqua.25+", new ArmorData(name: "№25 Light", fractionId: 0, isHeavy: false, drawable: 122, texture: 22, gender: true) },    

            { "aqua.1", new ArmorData(name: "№1", fractionId: 0, isHeavy: false, drawable: 121, texture: 0, gender: true) },
            { "aqua.2", new ArmorData(name: "№2", fractionId: 0, isHeavy: false, drawable: 121, texture: 1, gender: true) },
            { "aqua.3", new ArmorData(name: "№3", fractionId: 0, isHeavy: false, drawable: 121, texture: 2, gender: true) },
            { "aqua.4", new ArmorData(name: "№4", fractionId: 0, isHeavy: false, drawable: 121, texture: 3, gender: true) },
            { "aqua.5", new ArmorData(name: "№5", fractionId: 0, isHeavy: false, drawable: 121, texture: 4, gender: true) },
            { "aqua.6", new ArmorData(name: "№6", fractionId: 0, isHeavy: false, drawable: 121, texture: 5, gender: true) },
            { "aqua.7", new ArmorData(name: "№7", fractionId: 0, isHeavy: false, drawable: 121, texture: 6, gender: true) },
            { "aqua.8", new ArmorData(name: "№8", fractionId: 0, isHeavy: false, drawable: 121, texture: 8, gender: true) },
            { "aqua.9", new ArmorData(name: "№9", fractionId: 0, isHeavy: false, drawable: 121, texture: 9, gender: true) },
            { "aqua.10", new ArmorData(name: "№10", fractionId: 0, isHeavy: false, drawable: 121, texture: 9, gender: true) },
            { "aqua.11", new ArmorData(name: "№11", fractionId: 0, isHeavy: false, drawable: 121, texture: 10, gender: true) },
            { "aqua.12", new ArmorData(name: "№12", fractionId: 0, isHeavy: false, drawable: 121, texture: 11, gender: true) },
            { "aqua.13", new ArmorData(name: "№13", fractionId: 0, isHeavy: false, drawable: 121, texture: 11, gender: true) },
            { "aqua.14", new ArmorData(name: "№14", fractionId: 0, isHeavy: false, drawable: 121, texture: 11, gender: true) },    
            { "aqua.15", new ArmorData(name: "№15", fractionId: 0, isHeavy: false, drawable: 122, texture: 15, gender: true) },
            { "aqua.16", new ArmorData(name: "№16", fractionId: 0, isHeavy: false, drawable: 121, texture: 13, gender: true) },
            { "aqua.17", new ArmorData(name: "№17", fractionId: 0, isHeavy: false, drawable: 121, texture: 14, gender: true) },
            { "aqua.18", new ArmorData(name: "№18", fractionId: 0, isHeavy: false, drawable: 122, texture: 15, gender: true) },
            { "aqua.19", new ArmorData(name: "№19", fractionId: 0, isHeavy: false, drawable: 122, texture: 16, gender: true) },
            { "aqua.20", new ArmorData(name: "№20", fractionId: 0, isHeavy: false, drawable: 122, texture: 17, gender: true) },
            { "aqua.21", new ArmorData(name: "№21", fractionId: 0, isHeavy: false, drawable: 122, texture: 18, gender: true) },
            { "aqua.22", new ArmorData(name: "№22", fractionId: 0, isHeavy: false, drawable: 122, texture: 19, gender: true) },
            { "aqua.23", new ArmorData(name: "№23", fractionId: 0, isHeavy: false, drawable: 122, texture: 20, gender: true) },
            { "aqua.24", new ArmorData(name: "№24", fractionId: 0, isHeavy: false, drawable: 122, texture: 21, gender: true) },
            { "aqua.25", new ArmorData(name: "№25", fractionId: 0, isHeavy: false, drawable: 122, texture: 22, gender: true) },       
            { "neon.1", new ArmorData(name: "Бронежилет №1 Neon", fractionId: 0, isHeavy: false, drawable: 123, texture: 0, gender: true) }, 
            { "neon.2", new ArmorData(name: "Бронежилет №2 Neon", fractionId: 0, isHeavy: false, drawable: 123, texture: 1, gender: true) },                     
        };  

        public static readonly List<ArmorData> ARMOR_FRACTION_TYPES = new List<ArmorData>()
        {
            // lspd
            new ArmorData(name: "", fractionId: 7, isHeavy: false, drawable: 98, texture: 0, gender: true),
            new ArmorData(name: "", fractionId: 7, isHeavy: true, drawable: 98, texture: 0, gender: true),

            // army
            new ArmorData(name: "", fractionId: 14, isHeavy: false, drawable: 98, texture: 4, gender: true),
            new ArmorData(name: "", fractionId: 14, isHeavy: true, drawable: 98, texture: 4, gender: true),

            // sheriff
            new ArmorData(name: "", fractionId: 18, isHeavy: false, drawable: 98, texture: 1, gender: true),
            new ArmorData(name: "", fractionId: 18, isHeavy: true, drawable: 98, texture: 1, gender: true),

            // fib
            new ArmorData(name: "", fractionId: 9, isHeavy: false, drawable: 98, texture: 3, gender: true),
            new ArmorData(name: "", fractionId: 9, isHeavy: true, drawable: 98, texture: 3, gender: true),

            // gov
            new ArmorData(name: "", fractionId: 6, isHeavy: false, drawable: 98, texture: 8, gender: true),
            new ArmorData(name: "", fractionId: 6, isHeavy: true, drawable: 98, texture: 8, gender: true),

            //male standart
            new ArmorData(name: "", fractionId: 0, isHeavy: false, drawable: 10, texture: 1, gender: true),
            new ArmorData(name: "", fractionId: 0, isHeavy: true, drawable: 10, texture: 1, gender: true),
            // the famelies standart  
            new ArmorData(name: "", fractionId: 1, isHeavy: true, drawable: 113, texture: 14, gender: true), // +
            new ArmorData(name: "", fractionId: 1, isHeavy: false, drawable: 113, texture: 14, gender: true),

            // ballas standart
            new ArmorData(name: "", fractionId: 2, isHeavy: true, drawable: 113, texture: 11, gender: true),  // +
            new ArmorData(name: "", fractionId: 2, isHeavy: false, drawable: 113, texture: 11, gender: true),

           // vagos standart
            new ArmorData(name: "", fractionId: 3, isHeavy: true, drawable: 113, texture: 12, gender: true), // +
            new ArmorData(name: "", fractionId: 3, isHeavy: false, drawable: 113, texture: 12, gender: true),

           // LCN standart
            new ArmorData(name: "", fractionId: 10, isHeavy: true, drawable: 23, texture: 8, gender: true),
            new ArmorData(name: "", fractionId: 10, isHeavy: false, drawable: 23, texture: 8, gender: true),

                       // armenia standart
            new ArmorData(name: "", fractionId: 13, isHeavy: true, drawable: 23, texture: 9, gender: true),
            new ArmorData(name: "", fractionId: 13, isHeavy: false, drawable: 23, texture: 9, gender: true),

            // marabunta standart
            new ArmorData(name: "", fractionId: 4, isHeavy: true, drawable: 113, texture: 10, gender: true),
            new ArmorData(name: "", fractionId: 4, isHeavy: false, drawable: 113, texture: 10, gender: true),

            // bloods standart
            new ArmorData(name: "", fractionId: 5, isHeavy: true, drawable: 113, texture: 13, gender: true),
            new ArmorData(name: "", fractionId: 5, isHeavy: false, drawable: 113, texture: 13, gender: true),

            
            // yakudza standart
            new ArmorData(name: "", fractionId: 12, isHeavy: true, drawable: 23, texture: 4, gender: true),
            new ArmorData(name: "", fractionId: 12, isHeavy: false, drawable: 23, texture: 4, gender: true),

            
            //RM standart
            new ArmorData(name: "", fractionId: 11, isHeavy: false, drawable: 23, texture: 8, gender: true),
            new ArmorData(name: "", fractionId: 11, isHeavy: true, drawable: 23, texture: 8, gender: true),


          // fm 

          // lspd
            new ArmorData(name: "", fractionId: 7, isHeavy: false, drawable: 63, texture: 1, gender: false),
            new ArmorData(name: "", fractionId: 7, isHeavy: true, drawable: 63, texture: 1, gender: false),

            // army
            new ArmorData(name: "", fractionId: 14, isHeavy: false, drawable: 65, texture: 2, gender: false),
            new ArmorData(name: "", fractionId: 14, isHeavy: true, drawable: 65, texture: 2, gender: false),

            // sheriff
            new ArmorData(name: "", fractionId: 18, isHeavy: false, drawable: 63, texture: 0, gender: false),
            new ArmorData(name: "", fractionId: 18, isHeavy: true, drawable: 63, texture: 0, gender: false),

            // fib
            new ArmorData(name: "", fractionId: 9, isHeavy: false, drawable: 63, texture: 2, gender: false),
            new ArmorData(name: "", fractionId: 9, isHeavy: true, drawable: 63, texture: 2, gender: false),

            // gov
            new ArmorData(name: "", fractionId: 6, isHeavy: false, drawable: 108, texture: 2, gender: false),
            new ArmorData(name: "", fractionId: 6, isHeavy: true, drawable: 108, texture: 2, gender: false),

            //male standart
            // the famelies standart  
            // none frac (female)
            new ArmorData(name: "", fractionId: 0, isHeavy: false, drawable: 9, texture: 1, gender: false),
            new ArmorData(name: "", fractionId: 0, isHeavy: true, drawable: 9, texture: 1, gender: false),

            new ArmorData(name: "", fractionId: 1, isHeavy: true, drawable: 116, texture: 14, gender: false), // +
            new ArmorData(name: "", fractionId: 1, isHeavy: false, drawable: 116, texture: 14, gender: false),


            // ballas standart
            new ArmorData(name: "", fractionId: 2, isHeavy: true, drawable: 116, texture: 11, gender: false),  // +
            new ArmorData(name: "", fractionId: 2, isHeavy: false, drawable: 116, texture: 11, gender: false),

           // vagos standart
            new ArmorData(name: "", fractionId: 3, isHeavy: true, drawable: 116, texture: 12, gender: false), // +
            new ArmorData(name: "", fractionId: 3, isHeavy: false, drawable: 116, texture: 12, gender: false),

           // LCN standart
            new ArmorData(name: "", fractionId: 10, isHeavy: true, drawable: 9, texture: 0, gender: false),
            new ArmorData(name: "", fractionId: 10, isHeavy: false, drawable: 9, texture: 0, gender: false),

                       // armenia standart
            new ArmorData(name: "", fractionId: 13, isHeavy: true, drawable: 9, texture: 0, gender: false),
            new ArmorData(name: "", fractionId: 13, isHeavy: false, drawable: 9, texture: 0, gender: false),

            // marabunta standart
            new ArmorData(name: "", fractionId: 4, isHeavy: true, drawable: 116, texture: 10, gender: false),
            new ArmorData(name: "", fractionId: 4, isHeavy: false, drawable: 116, texture: 10, gender: false),

            // bloods standart
            new ArmorData(name: "", fractionId: 5, isHeavy: true, drawable: 116, texture: 13, gender: false),
            new ArmorData(name: "", fractionId: 5, isHeavy: false, drawable: 116, texture: 13, gender: false),

            
            // yakudza standart
            new ArmorData(name: "", fractionId: 12, isHeavy: true, drawable: 9, texture: 0, gender: false),
            new ArmorData(name: "", fractionId: 12, isHeavy: false, drawable: 9, texture: 0, gender: false),

            
            //RM standart
            new ArmorData(name: "", fractionId: 11, isHeavy: false, drawable: 9, texture: 0, gender: false),
            new ArmorData(name: "", fractionId: 11, isHeavy: true, drawable: 9, texture: 0, gender: false),


};


        // Минимальный уровень администратора, чтобы пользоваться командой /givearmor
        public static readonly int MIN_ADMIN_LVL_TO_GIVE_ARMOR = 127;

        public static ArmorData GetArmor(string type)
        {
            ARMOR_TYPES.TryGetValue(type, out ArmorData armor);
            return armor;
        }
    }
}
