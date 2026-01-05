var UserMenu = new Vue({
    el: "#playermenu",
    data: {
        Opened: false, //false

        OrleanPoints: '25000',
        CurrentCategory: "null",
        CurrentPage: "null",
        Login: "merumond",
        AdminLVL: '6',
        StaticID: '5',

        AquaCoins: 0,

        Reports: {
            // 154: {
            //     AuthorName: "Serenity Chpokers",
            //     AuthorStaticID: 1,
            //     AuthorID: 487,
            //     ReportID: 154,
            //     CreateTime: "13:57 08.08.2023",
            //     Messages: [
            //         { MessageID: 0, MessageSenderID: 1, Message: "Здравствуйте, последнее время хочу сильно срать, можно воспользоваться вашим ртом для этого дела? Я буду вам очень благодарен, готов вам дать 20$", MessageSenderName: "Serenity Chpokers", Time: "13:57 08.08.2023" }
            //     ],
            //     Status: "opened"
            // }
        },
        //SelectedReport: { AuthorName: "Serenity Chpokers", AuthorStaticID: 8, AuthorID: 14, ReportID: 114, CreateTime: "13:57 08.08.2023", Messages: [{ MessageID: 0, MessageSenderID: 1, Message: "Здравствуйте, последнее время хочу сильно срать, можно воспользоваться вашим ртом для этого дела? Я буду вам очень благодарен, готов вам дать 20$", MessageSenderName: "Serenity Chpokers", Time: "13:57 08.08.2023" }], Status: "taked" },
        SelectedReport: { AuthorName: "undefined", AuthorStaticID: -1, AuthorID: -1, ReportID: -1, CreateTime: "undefined", Messages: [], Status: "undefined" },

        Vehicles: [
            // { 
            //     Model: "e63s",
            //     Milleage: 29,
            //     Number: "A000MP00",
            //     VehName: "Mercedes-Benz E63S"
            // },
            // { 
            //     Model: "e63s",
            //     Milleage: 29,
            //     Number: "A000MP00",
            //     VehName: "Mercedes-Benz E63S"
            // },
            // { 
            //     Model: "e63s",
            //     Milleage: 29,
            //     Number: "A000MP00",
            //     VehName: "Mercedes-Benz E63S"
            // },
        ],

        battlepass: {
			active: false,
			havepass: false,
			style: 0,
			modal: 0,
			giftID: "",
			lvl: 2,
			dayLEFT: 56,
			exp: 1860,
			buyEXP: [0,0,0],
			buyEXPprices: [900,1500,2700],
			timeEXP: 5,
			maxTimeEXP: 75,
			topPlayers: [
				{
					Name: "Adamai_Lewis",
					Lvl: "950",
					StaticId: "222"
				},
			],
			freelvls: {
				1: {
					items: 
					[
						{
							Name: "до 25000$",
							Taken: false,
							Picture: "money2.png", 
							Type: "money",
						}
					],
				},
				5: {
					items: 
					[
						{
							Name: "до 25000$",
							Taken: false,
							Picture: "money2.png", 
							Type: "money",
						}
					],
				},
			},
			premiumlvl: {
				2: {
					items: 
					[
						{
							Name: "до 25000$",
							Taken: true,
							Picture: "money1.png", 
							Type: "money",
						},
						{
							Name: "до 25000$",
							Taken: false,
							Picture: "money1.png", 
							Type: "money",
						},
						{
							Name: "до 25000$",
							Taken: false,
							Picture: "money1.png", 
							Type: "money",
						},
						{
							Name: "до 25000$",
							Taken: false,
							Picture: "money1.png", 
							Type: "money",
						},
					],
				},
				3: {
					items: 
					[
						{
							Name: "до 25000$",
							Taken: true,
							Picture: "money1.png", 
							Type: "money",
						}
					],
				},
			},
			
			quests: [
				{
					ID: 1,
					Name: "Шахтер",
					Description: "Добудьте руды в карьере",
					Progress: 80,
					Max: 80,
					Rewards: 600,
					Complete: false
				},
				{
					ID: 1,
					Name: "Шахтер",
					Description: "Добудьте руды в карьере",
					Progress: 2,
					Max: 2,
					Rewards: 600,
					Complete: true
				},
				{
					ID: 1,
					Name: "Шахтер",
					Description: "Добудьте руды в карьере",
					Progress: 2,
					Max: 80,
					Rewards: 600,
					Complete: false
				},
				{
					ID: 1,
					Name: "Шахтер",
					Description: "Добудьте руды в карьере",
					Progress: 2,
					Max: 80,
					Rewards: 600,
					Complete: false
				},
				{
					ID: 1,
					Name: "Шахтер",
					Description: "Добудьте руды в карьере",
					Progress: 2,
					Max: 80,
					Rewards: 600,
					Complete: false
				},
				{
					ID: 1,
					Name: "Шахтер",
					Description: "Добудьте руды в карьере",
					Progress: 2,
					Max: 80,
					Rewards: 600,
					Complete: false
				},
				{
					ID: 1,
					Name: "Шахтер",
					Description: "Добудьте руды в карьере",
					Progress: 2,
					Max: 80,
					Rewards: 600,
					Complete: false
				},
				{
					ID: 1,
					Name: "Шахтер",
					Description: "Добудьте руды в карьере",
					Progress: 2,
					Max: 80,
					Rewards: 600,
					Complete: false
				},
				{
					ID: 1,
					Name: "Шахтер",
					Description: "Добудьте руды в карьере",
					Progress: 2,
					Max: 80,
					Rewards: 600,
					Complete: false
				},
			],
		},

        PlayerData:{"RegisterDate":"2/29/2024 9:46:10 PM","BankMoney":0,"CashMoney":248992500,"Age":25,"FriendsAmount":0,"House":{"Name":"Нет прописки","Address":"Вайнвуд хиллз, Рокфорд плаза 56"},"Work":{"Name":"Отсутствует","NameRank":"Отсутствует"},"Organization":{"Name":"Los Santos Vagos","NameRank":"El Padre"},"Premium":{"Name":"Игрок","UntilDate":"2/29/2024 9:46:02 PM"},"Level":{"Current":100,"Exp":2,"MaxExp":150},"InGameTime":"NeptuneEvo.Character.Models.TimeInfo","Arrests":0,"Deaths":2,"Kills":59,"Bans":{"Count":0,"InBanTime":0},"Warns":{"Count":0,"Active":0},"MoneyLog":{"Earned":"1500000","Spent":35231},"Skills":{"TruckerLVL":1,"TruckerCount":0}},

        Cars: {
            /*
            "e63s": {
                "Amount": 10000,
                "Desc": "Резвая тачила",
                "Coins": 10000,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/vehicle/e63s.png",
                "Name": "Mercedes-Benz E63S AMG",
                "Model": "e63s"
            },*/
        },


        Tops: {
            555: {
                "Amount": 100,
                "Desc": "Ебейший шмот",
                "Coins": 100,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/tops/555_0.png",
                "Name": "Свитшот Stone Island",
                "Model": 555
            },
        },

        Hed: {
            556: {
                "Amount": 100,
                "Desc": "Ебейший 1",
                "Coins": 100,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/tops/556_0.png",
                "Name": "Свитшот Stone Island",
                "Model": 556
            },
        }, 

        Mask: {
            1: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/361_0.png",
                "Name": "Mask",
                "Model": 1
            },  
            2: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 100,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/361_1.png",
                "Name": "Mask",
                "Model": 2  
            }, 
            3: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 100,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/361_2.png",
                "Name": "Mask",
                "Model": 3      
            },
            4: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 100,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/360_0.png",
                "Name": "Mask",
                "Model": 4        
            },
            5: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 100,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/360_1.png",
                "Name": "Mask",
                "Model": 5        
            },
            6: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/360_7.png",
                "Name": "Mask",
                "Model": 6        
            },   
            7: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/359_0.png",
                "Name": "Mask",
                "Model": 7        
            },     
            8: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/359_1.png",
                "Name": "Mask",
                "Model": 8        
            },   
            9: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/359_2.png",
                "Name": "Mask",
                "Model": 9        
            },  
            10: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/358_0.png",
                "Name": "Mask",
                "Model": 10   
            }, 
            11: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/358_1.png",
                "Name": "Mask",
                "Model": 11  
            },  
            12: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/358_2.png", 
                "Name": "Mask",
                "Model": 12                                            
            },     
            13: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/357_0.png", 
                "Name": "Mask",
                "Model": 13                                            
            },
            14: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/356_0.png", 
                "Name": "Mask",
                "Model": 14                                            
            },
            15: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/356_3.png", 
                "Name": "Mask",
                "Model": 15                                            
            },
            16: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/356_6.png", 
                "Name": "Mask",
                "Model": 16                                            
            },
            17: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/355_0.png", 
                "Name": "Mask",
                "Model": 17                                            
            },     
            18: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/355_1.png", 
                "Name": "Mask",
                "Model": 18                                            
            },
            19: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/355_2.png", 
                "Name": "Mask",
                "Model": 19                                            
            },
            20: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/354_0.png", 
                "Name": "Mask",
                "Model": 20                                            
            },
            21: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/354_1.png", 
                "Name": "Mask",
                "Model": 21                                            
            },
            22: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/353_0.png", 
                "Name": "Mask",
                "Model": 22                                            
            },
            23: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/352_0.png", 
                "Name": "Mask",
                "Model": 23                                            
            },
            24: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/344_0.png", 
                "Name": "Mask",
                "Model": 24                                            
            },
            25: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/344_1.png", 
                "Name": "Mask",
                "Model": 25                                            
            },
            26: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/344_2.png", 
                "Name": "Mask",
                "Model": 26                                            
            },
            27: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/342_0.png", 
                "Name": "Mask",
                "Model": 27                                            
            },   
            28: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/342_1.png", 
                "Name": "Mask",
                "Model": 28                                            
            },             
            29: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/342_2.png", 
                "Name": "Mask",
                "Model": 29                                            
            },
            30: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/340_0.png", 
                "Name": "Mask",
                "Model": 30                                            
            },
            31: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/340_4.png", 
                "Name": "Mask",
                "Model": 31                                            
            },    
            32: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/340_5.png", 
                "Name": "Mask",
                "Model": 32                                            
            },
            33: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/339_0.png", 
                "Name": "Mask",
                "Model": 33                                            
            },
            34: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/339_1.png", 
                "Name": "Mask",
                "Model": 34                                            
            },
            35: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/338_0.png", 
                "Name": "Mask",
                "Model": 35                                            
            }, 
            36: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/338_1.png", 
                "Name": "Mask",
                "Model": 36                                            
            },
            37: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/337_8.png", 
                "Name": "Mask",
                "Model": 37                                            
            },            
            38: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/337_6.png", 
                "Name": "Mask",
                "Model": 38                                            
            },             
            39: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/337_3.png", 
                "Name": "Mask",
                "Model": 39                                            
            },
            40: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/334_0.png", 
                "Name": "Mask",
                "Model": 40                                            
            },
            41: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/334_3.png", 
                "Name": "Mask",
                "Model": 41                                            
            },
            42: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/334_8.png", 
                "Name": "Mask",
                "Model": 42                                            
            },
            43: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/332_0.png", 
                "Name": "Mask",
                "Model": 43                                            
            },  
            44: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/332_4.png", 
                "Name": "Mask",
                "Model": 44                                            
            },
            45: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/332_5.png", 
                "Name": "Mask",
                "Model": 45                                            
            }, 
            46: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/331_7.png", 
                "Name": "Mask",
                "Model": 46                                            
            },
            47: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/332_5.png", 
                "Name": "Mask",
                "Model": 47                                            
            },
            48: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/332_4.png", 
                "Name": "Mask",
                "Model": 48                                            
            },
            49: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/332_0.png", 
                "Name": "Mask",
                "Model": 49                                            
            },
            50: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/331_7.png", 
                "Name": "Mask",
                "Model": 50                                            
            },
            51: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/331_6.png",
                "Name": "Mask",
                "Model": 51                              
            }, 
            52: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/331_3.png", 
                "Name": "Mask",
                "Model": 52                              
            },
            53: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/330_2.png",  
                "Name": "Mask",
                "Model": 53                              
            },
            54: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/330_3.png",  
                "Name": "Mask",
                "Model": 54                              
            },
            55: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/330_1.png",  
                "Name": "Mask",
                "Model": 55                              
            }, 
            56: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/328_3.png",  
                "Name": "Mask",
                "Model": 56                              
            },
            57: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/328_4.png",  
                "Name": "Mask",
                "Model": 57                              
            },     
            58: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/328_5.png",  
                "Name": "Mask",
                "Model": 58                              
            },
            59: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/326_0.png",  
                "Name": "Mask",
                "Model": 59                              
            },
            60: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/326_2.png",  
                "Name": "Mask",
                "Model": 60                              
            },
            61: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/328_5.png",  
                "Name": "Mask",
                "Model": 61                              
            }, 
            62: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/324_0.png",  
                "Name": "Mask",
                "Model": 62                              
            },
            63: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/324_1.png",  
                "Name": "Mask",
                "Model": 63                              
            },  
            64: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/324_7.png",  
                "Name": "Mask",
                "Model": 64                              
            },
            65: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/322_0.png",  
                "Name": "Mask",
                "Model": 65                              
            },   
            66: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/322_11.png",  
                "Name": "Mask",
                "Model": 66                              
            },    
            67: {
                "Amount": 100,
                "Desc": "Donate",
                "Coins": 200,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/masks/322_19.png",  
                "Name": "Mask",
                "Model": 67                              
            },                                                          
        },
        
        Acs: {
            558: {
                "Amount": 100,
                "Desc": "Ебейший 1",
                "Coins": 100,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/tops/558_0.png",
                "Name": "Свитшот Stone Island",
                "Model": 558
            },
        }, 

        Legs: {
            559: {
                "Amount": 100,
                "Desc": "Ебейший 1",
                "Coins": 100,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/tops/559_0.png",
                "Name": "Свитшот Stone Island",
                "Model": 559
            }, 
        }, 
        
        Shoes: {
            560: {
                "Amount": 100,
                "Desc": "Ебейший 1",
                "Coins": 100,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/tops/600_0.png",
                "Name": "Свитшот Stone Island",
                "Model": 560
            }, 
        }, 


        Bag: {
            561: {
                "Amount": 100,
                "Desc": "Ебейший 1",
                "Coins": 100,
                "SVGName": "http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/male/tops/599_0.png",
                "Name": "Свитшот Stone Island",
                "Model": 561
            }, 
        }, 
 
        SharkCards: {
            100: {
                "Amount": 5000000,
                "Desc": "Купите платежную карту «Red». Чтобы получить $5 000 000 игровых долларов на проекте AQUA PROJECT",
                "Coins": 100,
                "SVGName": "Red"
            },
            500: {
                "Amount": 50000000,
                "Desc": "Купите платежную карту «Tiger». Чтобы получить $50 000 000 игровых долларов на проекте AQUA PROJECT",
                "Coins": 500,
                "SVGName": "Tiger"
            },
            2000: {
                "Amount": 200000000,
                "Desc": "Купите платежную карту «Bull». Чтобы получить $200 000 000 игровых долларов на проекте AQUA PROJECT",
                "Coins": 2000,
                "SVGName": "Bull"
            },
            5000: {
                "Amount": 500000000,
                "Desc": "Купите платежную карту «White». Чтобы получить $500 000 000 игровых долларов на проекте AQUA PROJECT",
                "Coins": 5000,
                "SVGName": "GreatWhite"
            },
            10000: {
                "Amount": 1000000000,
                "Desc": "Купите платежную карту «Whale». Чтобы получить $1 000 000 000 игровых долларов на проекте AQUA PROJECT",
                "Coins": 10000,
                "SVGName": "Whale"
            },
            20000: {
                "Amount": 2000000000,
                "Desc": "Купите платежную карту «Megalodon». Чтобы получить $2 000 000 000 игровых долларов на проекте AQUA PROJECT",
                "Coins": 20000,
                "SVGName": "Megalodon"
            },
        },
        PremiumData: {
            bronze: {
                Name: "Бронзовый аккаунт",
                URL: "bronze",
                Coins: 250,
                Desc: "- После смерти вы будете появляться в больнице с 50 HP.<br>- Пособие по безработице $500 / час.<br>- Доход на работах увеличен в 1.2 раза.<br>- Возможность оплачивать налоги<br>на 2 недели вперед."
            },
            silver: {
                Name: "Серебряный аккаунт",
                URL: "silver",
                Coins: 500,
                Desc: "- После смерти вы будете появляться<br>в больнице с 60 HP.<br>- Пособие по безработице $600 / час.<br>- Доход на работах увеличен в 1.3 раза.<br>- Возможность оплачивать налоги<br>на 3 недели вперед."
            },
            gold: {
                Name: "Золотой аккаунт",
                URL: "gold",
                Coins: 750,
                Desc: "- После смерти вы будете появляться<br>в больнице с 75 HP.<br>- Пособие по безработице $800 / час.<br>- Доход на работах увеличен в 1.4 раза.<br>- Возможность оплачивать налоги<br>на 4 недели вперед."
            },
            platinum: {
                Name: "Платинум аккаунт",
                URL: "platinum",
                Coins: 1000,
                Desc: "- После смерти вы будете появляться<br>в больнице с 90 HP.<br>- Пособие по безработице $1200 / час.<br>- Доход на работах увеличен в 1.5 раза.<br>- Возможность оплачивать налоги<br>на 5 недель вперед."
            },
        },
        StartPackets: {
            bronze: {
                Name: "Бронзовый набор",
                URL: "bronze",
                Coins: 500,
                Desc: "- $25 000 наличными<br>- Улучшение до бронзового аккаунта<br>на 30 дней.<br>- Лицензии Drive D.<br>- Телефон в инвентарь"
            },
            silver: {
                Name: "Серебряный набор",
                URL: "silver",
                Coins: 1000,
                Desc: "- $50 000 наличными<br>- Улучшение до серебряного аккаунта<br>на 30 дней.<br>- Лицензии Drive A,D.<br>- Телефон и планшет в инвентарь"
            },
            gold: {
                Name: "Золотой набор",
                URL: "gold",
                Coins: 1500,
                Desc: "- $75 000 наличными<br>- Улучшение до золотого аккаунта<br>на 30 дней.<br>- Лицензии Drive B,D,W.<br>- Телефон и планшет в инвентарь"
            },
            platinum: {
                Name: "Платинум набор",
                URL: "platinum",
                Coins: 2000,
                Desc: "- $100 000 наличными<br>- Улучшение до платинум аккаунта<br>на 30 дней.<br>- Все лицензии, которые есть на сервере.<br>- Телефон и планшет в инвентарь"
            },
        },

        VehiclesData: {
            "e63s": {
                "RealName": "Mercedes-Benz E63s AMG",
                "Mileage": 56564,
            }
        },

        Categories: {
            "personage": [
                "personage.main",
                "personage.stats",
                "personage.skills",
                "personage.vehicles",
                "personage.property"
            ],
            "animations": [],
            "reports": [],
            "donate": [
                "donate.money",
                "donate.cars",
                "donate.cases"
            ],
            "clothesDonate": [
                "donate.head",
                "donate.mask",
                "donate.tops",
                "donate.bag",
                "donate.acs",
                "donate.legs",
                "donate.shoes",
            
            ],
            // "battlepass": [
            //     "battlepass.main",
            //     "battlepass.quests",
            //     "battlepass.gift",
            //     "battlepass.update",
            // ]
        },
        SettingsData: [
            "settings.main",
            "settings.sounds",
            "settings.additional"
        ],

        OtherData1: {
            UUID: 0,
            CreateDate: 0,
            Name: "Nikita",
            Gender: true,
            LVL: 1,
            EXP: 1,
            Vip: "123",
            Status: 0,//Status
            Sim: 0,
            Work: 0,
            Lic: [1,0,0,0,0,0,0,0,0],
        
            Warns: 0,
        
            Money: 0,
        
            Bank: 0,
            BankMoney: 0,
        
            Fraction: 1,
            FractionLVL: 6,
        
            HouseId: 0,
            HouseCash: 0,
            HouseCopiesHour: 0,
            HousePaid: 0,
            HouseType: 0,
            MaxCars: 0,
        
            BizId: 0,
            BizCash: 0,
            BizCopiesHour: 0,
            BizPaid: 0,
        
            Time: {
                TotalTime: 0,
                Day: 0,
                TodayTime: 0,
                Month: 0,
                MonthTime: 0,
                Year: 0,
                YearTime: 0,
            },
        
            Kills: 0,
            Deaths: 0,
            EarnedMoney: 0,
            EatTimes: 0,
            Revived: 0,
            Handshaked: 0,
        
            IsLeader: false,
        
            IsMute: false,
            WeddingName: "Source",
            Licenses: [0, 0, 0, 0, 0, 0, 0, 0, 0],
        
            JobsSkills: [
                {
                    name: "Электрик",
                    max: 15000,
                    nextLevel: 1000,
                    currentLevel: 0,
                    current: 0
                },
                {
                    name: "Газонокосильщик",
                    max: 40000,
                    nextLevel: 1000,
                    currentLevel: 0,
                    current: 0
                },
                {
                    name: "Почтальон",
                    max: 4000,
                    nextLevel: 1000,
                    currentLevel: 0,
                    current: 0
                },
                {
                    name: "Таксист",
                    max: 1000,
                    nextLevel: 5000,
                    currentLevel: 0,
                    current: 0
                },
                {
                    name: "Водитель автобуса",
                    max: 70000,
                    nextLevel: 1000,
                    currentLevel: 0,
                    current: 0
                },
                {
                    name: "Автомеханик",
                    max: 250,
                    nextLevel: 100,
                    currentLevel: 0,
                    current: 0
                },
                {
                    name: "Дальнобойщик",
                    max: 700,
                    nextLevel: 500,
                    currentLevel: 0,
                    current: 0
                },
                {
                    name: "Инкассатор",
                    max: 3000,
                    nextLevel: 1000,
                    currentLevel: 0,
                    current: 0
                }
            ]
        },

        SettingsPage: "settings.main",
        UMGetLanguage,
        SVG: UserMenu_SVG,
        ReportMessage: ""
    },
    components: {
        Navigator
    },
    mounted: function() {
		document.addEventListener('keyup', this.keyUp);
	},

    computed: {
        getClothesDonateList() {
            this.CurrentPage;
            const clothesSettings = this.getClothesDonateByType(this.CurrentPage);

            const result = {};
            for (const clothesId in this.getDonateClothes()) {
                const clothesData = this.getDonateClothes()[clothesId];

                if (clothesData.ItemId == clothesSettings.ItemId && clothesData.Gender == this.OtherData1.Gender) {
                    result[clothesId] = clothesData;
                }
            }

            return result;
        }
    },

    methods: {
        getDonateClothes() {
            return storeJson.clothes_donate;
        },

        getClothesItemPicture(item) {
            const genderType = item.Gender ? 'male' : 'female';
            const clothesSettings = this.getClothesDonateByType(this.CurrentPage);
            const selectedTexture = this.getItemSelectedTexture(item);
            return `http://cdnx.aquapro.fun/cloud/inventoryItems/clothes/${genderType}/${clothesSettings.Type}/${item.Variation}_${item.Textures[selectedTexture]}.png`;
        },

        getItemSelectedTexture(item) {
            if (typeof(item.SelectedTexture) === 'undefined') 
                item.SelectedTexture = 0;
            
            return item.SelectedTexture;
        },

        getClothesDonateByType(type) {
            switch(type) {
                case "donate.mask":
                    return { ItemId: -1, Type: "masks" };

                case "donate.bag":
                    return { ItemId: -5, Type: "bags" };    
                
                case "donate.acs":
                    return { ItemId: -7, Type: "accessories" };
                
                case "donate.head":
                    return { ItemId: -12, Type: "hats" };

                case "donate.tops":
                    return { ItemId: -11, Type: "tops" };     
                   
                case "donate.legs":
                    return { ItemId: -4, Type: "legs" }; 

                case "donate.shoes":
                    return { ItemId: -6, Type: "shoes" };            

                default: 
                    return { ItemId: null, Type: "null" };
            }  
        },

        onClick_buyClothes(item, clothesId) {
            const textureIndex = this.getItemSelectedTexture(item);
            RAGE.Server("server.game_menu.app_donate.clothes.buy", clothesId, item.Textures[textureIndex]);
        },

        onClick_switchClothesTexture(item, type) {
            const textureIndex = this.getItemSelectedTexture(item);
            if (type == 'left') {
                if (textureIndex <= 0) return;
                item.SelectedTexture--;
            }

            if (type == 'right') {
                if (textureIndex >= item.Textures.length - 1) return;
                item.SelectedTexture++;
            }

            this.$forceUpdate();
        },

        keyUp: () => {
			if (UserMenu.Opened) {
				if (event.keyCode == 27) { 
                    if (UserMenu.SelectedReport.Status == "taked") {
						RAGE.Client('client::report:back', UserMenu.SelectedReport.ReportID);
                        UserMenu.SelectedReport = { AuthorName: "undefined", AuthorStaticID: -1, AuthorID: -1, ReportID: -1, CreateTime: "undefined", Messages: [], Status: "undefined" };
					}
					RAGE.Client('client::playermenu:close');
                    RAGE.Client('client::donate:close');
				}
                if (event.keyCode == 13) {
                    if (UserMenu.SelectedReport.AuthorStaticID != -1) {
                        if(UserMenu.ReportMessage == "") return;
                        RAGE.Client('sendmsgtorep', UserMenu.ReportMessage, UserMenu.SelectedReport.ReportID);
                        UserMenu.ReportMessage = "";
                    }
                }
			}
		},
        BuyPrem (coins) {
			RAGE.Client("client::donate:buyPrem", coins);
		},
        BuyShark (coins) {
			RAGE.Client("client::donate:buyShark", coins);
		},
        BuyPacket (coins) {
			RAGE.Client("client::donate:buyPacket", coins);
		},
        BuyCar (model) {
			RAGE.Client("client::donate:buyCar", model);
		},
        OtherData(data) {
            let data1 = JSON.parse (data);
            this.OtherData1 = data1;
        },
        BuyClothes (id) {
			RAGE.Client("client::donate:buyClothes", id);
		},
        Exit() {
            RAGE.Client('client::playermenu:close');
            RAGE.Client('client::donate:close');
        },
        BuyDonate() {
            RAGE.Client('client::donate:open.svelte');
            RAGE.Client('client.donate.open.site.f2');
        },
        SelectCategory(category) {
            if(category == 'reports') this.CurrentPage = 'reports';
            this.CurrentCategory = category;
        },
        getTimeFromMins(mins) {
            let hours = Math.trunc(mins/60);
            let minutes = mins % 60;
            return hours + 'ч. ' + minutes + 'м.';
        },        

        // REPORTS START

        ReportAdd (id, author, authorStaticId, messages, openeddate, status, dId) {
			this.Reports[id] = { AuthorName: author, AuthorStaticID: authorStaticId, AuthorID: dId, ReportID: id, CreateTime: openeddate, Messages: messages, Status: status };
            
			this.$forceUpdate();
			RAGE.Client("loginf", JSON.stringify(this.Reports))
		},
        UpdReport (id, author, authorId, messages, openeddate, status, dId) {
        //    console.log(JSON.stringify(this.Reports[id]));
         //   console.log(JSON.stringify(arguments));

			this.Reports[id].Messages = messages;
			this.Reports[id].Status = status;
            this.Reports[id].AuthorID = dId;

			if (this.Reports[id].ReportID == this.SelectedReport.ReportID) {
				this.SelectedReport.Messages = messages;
				this.SelectedReport.Status = status;
           //     console.log("set messages: " + JSON.stringify(messages));
			}
            
			this.$forceUpdate();
		},
        SelectReport(ReportID) {
            RAGE.Client("cl::report:take", ReportID);
        },
        CloseRep () {
			let reportId = this.SelectedReport.ReportID;
			delete this.Reports[reportId];
			this.SelectedReport = { AuthorName: "undefined", AuthorStaticID: -1, AuthorID: -1, ReportID: -1, CreateTime: "undefined", Messages: [], Status: "undefined" };
			RAGE.Client("client::report:close", reportId);
		},
		SliceReport (id) {
            if (this.Reports[id] == undefined) return;
			if (this.Reports[id].ReportID == this.SelectedReport.ReportID) this.SelectedReport = { AuthorName: "undefined", AuthorStaticID: -1, AuthorID: -1, ReportID: -1, CreateTime: "undefined", Messages: [], Status: "undefined" };
			delete this.Reports[id];
		},
		ReportTake (id) {
			this.SelectedReport = this.Reports[id];
		},
		ReportDelete (id) {
            if (this.Reports[id] == undefined) return;
			if (this.Reports[id].ReportID == this.SelectedReport.ReportID) this.SelectedReport = { AuthorName: "undefined", AuthorStaticID: -1, AuthorID: -1, ReportID: -1, CreateTime: "undefined", Messages: [], Status: "undefined" };
			delete this.Reports[id];
		},

        // REPORTS END

        btnOpenBattlePass: function() {
			//RAGE.Client('client::battlepass:getrequest');
		},
		goPage: function(a) {
			this.page = a;
		},
		gomodal: function(a) {
			this.modal = a;
			this.style = this.pstyle;
		},
        bp_gostyle: function(a) {
			this.battlepass.style = a;
		}, 
		bp_gomodal: function(a) {
			this.battlepass.modal = a;
			if (a == 0) {
				setTimeout(() => {
					this.battlepass.buyEXP = [0,0,0];
					this.battlepass.giftID = "";
				}, 500);
			}
		},
		bp_getmin: function() {
			var min = (this.battlepass.maxTimeEXP - this.battlepass.timeEXP) > 60 ? (this.battlepass.maxTimeEXP - this.battlepass.timeEXP) - parseInt((this.battlepass.maxTimeEXP - this.battlepass.timeEXP) / 60) * 60 : (this.battlepass.maxTimeEXP - this.battlepass.timeEXP);
			if (min <= 9) {
				min = "0" + min;
			}
			return min;
		},
		addToCountExp: function(list, a) {
			if (a == true)
				this.battlepass.buyEXP[list] += 1;
			else {
				if (this.battlepass.buyEXP[list] <= 0) return;
				this.battlepass.buyEXP[list] -= 1;
			}
			this.$forceUpdate();
		},
		bp_open: function(free, prem, qlist, tops, lvl, exp, buyed, timetogiveexp, pricesbuy, daytoend, maxtimeexp) {
			this.battlepass.freelvls = free;
			this.battlepass.premiumlvl = prem;
			this.battlepass.quests = qlist;
			this.battlepass.topPlayers = tops;
			this.battlepass.lvl = lvl;
			this.battlepass.exp = exp;
			this.battlepass.havepass = buyed;
			this.battlepass.timeEXP = timetogiveexp;
			this.battlepass.buyEXPprices = pricesbuy;
			this.battlepass.dayLEFT = daytoend;
			this.battlepass.maxTimeEXP = maxtimeexp;
		},
		bp_buyexp: function() {
			RAGE.Client('client::battlepass:buyexp', this.battlepass.buyEXP[0], this.battlepass.buyEXP[1], this.battlepass.buyEXP[2])
		},
		bp_buypass: function(a) {
			RAGE.Client('client::battlepass:buypass', a);
			this.battlepass.modal = 0;
		},
		bp_giftpass: function() {
			RAGE.Client('client::battlepass:gift', parseInt(this.battlepass.giftID));
		},
		bp_takeitem: function(a,b,c) {
			// if (this.battlepass.lvl < b) return;
			// alert(a + "," + b + "," + c)
			RAGE.Client('client::battlepass:takeitem', a, b, c);
		},

        OpenUserMenu(a, b, c, d, e, f, g, h, i, j, k, l, m, n, o, p, q, r, s, t, u, v) {
            this.PlayerData.BankMoney = a;
            this.PlayerData.CashMoney = b;
            this.PlayerData.RegisterDate = c;
            this.PlayerData.Level.Current = d;
            this.PlayerData.Level.Exp = e;
            this.PlayerData.InGameTime = f;
            this.PlayerData.House.Name = g;
            this.PlayerData.Organization.Name = h;
            this.PlayerData.Organization.NameRank = i;
            this.PlayerData.Work.Name = j;
            this.PlayerData.Work.NameRank = j
            this.PlayerData.Premium.Name = k;
            this.PlayerData.Premium.UntilDate = l;
            this.PlayerData.Warns.Count = s;
            this.PlayerData.Warns.Active = t;
            this.OrleanPoints = m;
            this.Login = n;
            this.PlayerData.Bans.Count = p;
            this.PlayerData.Bans.InBanTime = o;
            this.AdminLVL = q;
            this.StaticID = r;
            this.PlayerData.Warns.Count = s;
            this.PlayerData.Warns.Active = t;
            this.PlayerData.MoneyLog.Earned = u;
            this.PlayerData.MoneyLog.Spent = v;
        },
        Reset() {
            this.CurrentCategory = "null";
            this.CurrentPage = "null";
            this.Opened = false;
            if (this.SelectedReport.Status == "taked") {
                RAGE.Client('client::report:back', this.selectedReport.reportId);
                this.SelectedReport = { AuthorName: "undefined", AuthorStaticID: -1, AuthorID: -1, ReportID: -1, CreateTime: "undefined", Messages: [], Status: "undefined" };
            }
        },
        SelectPage(page) {
            stateadverts = false;
            timeadverts = 30;
            if (page == "donate.cases") {
                RAGE.Client("client.donate.open.cases");
                return;
            }
            if (page == "settings.main") {
                RAGE.Client("client.settings.open");
                return; 
            }
            // RAGE.Client('client::battlepass:getrequest');
            this.CurrentPage = page;
            if(page == "addverts.main") loadadverts();
        }
    }
});

let videourl = "";
/*
function loadadverts(){
    const allvideos = ['92RrENokXzI', 'o-zLktvzIZA', '92RrENokXzI', 'o-zLktvzIZA', '92RrENokXzI', 'o-zLktvzIZA',
    '92RrENokXzI', 'o-zLktvzIZA', 'R8bCMhs-ioA', 'o-zLktvzIZA', '92RrENokXzI', 'o-zLktvzIZA', '92RrENokXzI',
    'o-zLktvzIZA',
    '92RrENokXzI', 'o-zLktvzIZA',
    ];*/
function loadadverts(){
    const allvideos = ['pq9Qpev5qa0'];

    videourl = allvideos[Math.floor(Math.random() * allvideos.length)];
    // 2. This code loads the IFrame Player API code asynchronously.
    var tag = document.createElement('script');

    tag.src = "https://www.youtube.com/iframe_api";
    var firstScriptTag = document.getElementsByTagName('script')[0];
    firstScriptTag.parentNode.insertBefore(tag, firstScriptTag);

    setTimeout(() => {
        onYouTubeIframeAPIReady();
    }, 2000);
}
var player;

    function onYouTubeIframeAPIReady() {
        player = new YT.Player('happes.addverts.player', {
            height: '360',
            width: '640',
            videoId: videourl,
            events: {
                'onStateChange': onPlayerStateChange
            }
        });
    }

    let stateadverts = false;
    let timeadverts = 30;

    function onPlayerStateChange(event) {
        if (event.data === YT.PlayerState.PLAYING) stateadverts = true;
        else stateadverts = false;
    }

    function updateText() {
        if (stateadverts != true) return;
        var textDiv = document.getElementById('happes.addverts.text');
        timeadverts--;
        if (timeadverts > 0) textDiv.innerText = 'Видео проигрывается. Осталось времени: ' + timeadverts + ' секунд';
        else {
            stateadverts = false;
            UserMenu.active = false;
            RAGE.Client("client.addverts.reward", stateadverts, timeadverts);
            textDiv.innerText = 'Вы получили награду';
        }
    }

    setInterval(updateText, 1000);
