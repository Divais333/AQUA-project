var creator = new Vue({
    el: "#creator",
    data: {
        opened: !true,

        config: customizationConfig,

        panelModal: {
            opened: false,
            type: "",
            name: "",
        },

        modal: {
            opened: false,
            type: "finish",

            finish: {
                country: "usa",
                selectionOpened: false,

                name: "",
                surname: "", 
            }
        },

        "currentStep": "first",
        optionsConfig: {
            "fields": {
                "first": [
                    {
                        "name": "sex",
                        "type": "select",
                        "default": 0,
                        "values": [
                            0, 1
                        ],
                    },
                    {
                        "name": "mother",
                        "type": "button",
                        "elements": 22,
                        "default": 0
                    },
                    {
                        "name": "father",
                        "type": "button",
                        "elements": 24,
                        "default": 0
                    },
                    {
                        "name": "similarity",
                        "type": "range",
                        "default": 0.5,
                        "genderIcons": true,
                        "min": 0,
                        "max": 1,
                        "step": 0.01
                    },
                    {
                        "name": "skinSimilarity",
                        "type": "range",
                        "default": 0.5,
                        "genderIcons": true,
                        "min": 0,
                        "max": 1,
                        "step": 0.01
                    }
                ],
                "second": [
                    {
                        "name": "eyeColor",
                        "type": "select",
                        "default": 1,
                        "values": [
                            1,
                            2,
                            3,
                            4,
                            5,
                            6,
                            7
                        ],
                        "showValue": true
                    },
                    {
                        "name": "eyes",
                        "type": "select",
                        "showValue": true,
                        "values": [
                            -1,
                            -0.5,
                            0,
                            0.5,
                            1
                        ],
                        "tooltips": [
                            {
                            "title": "cef.customization.axisText.eyes.left",
                            "values": [
                                -1,
                                -0.5
                            ]
                            },
                            {
                            "title": "cef.customization.axisText.normal",
                            "values": [
                                -0.5,
                                0.5
                            ]
                            },
                            {
                            "title": "cef.customization.axisText.eyes.right",
                            "values": [
                                0.5,
                                1
                            ]
                            }
                        ],
                        "default": 1,
                        "axisInput": "x",
                        "axisText": {
                            "left": "cef.customization.axisText.eyes.left",
                            "right": "cef.customization.axisText.eyes.right"
                        }
                    },
                    {
                        "name": "lips",
                        "type": "select",
                        "default": 1,
                        "showValue": true,
                        "values": [
                            -1,
                            -0.5,
                            0,
                            0.5,
                            1
                        ],
                        "tooltips": [
                            {
                            "title": "cef.customization.axisText.lips.left",
                            "values": [
                                -1,
                                -0.5
                            ]
                            },
                            {
                            "title": "cef.customization.axisText.normal",
                            "values": [
                                -0.5,
                                0.5
                            ]
                            },
                            {
                            "title": "cef.customization.axisText.lips.right",
                            "values": [
                                0.5,
                                1
                            ]
                            }
                        ],
                        "axisInput": "x",
                        "axisText": {
                            "left": "cef.customization.axisText.lips.left",
                            "right": "cef.customization.axisText.lips.right"
                        }
                    },
                    {
                        "name": "noseSize",
                        "type": "select",
                        "showValue": true,
                        "default": {
                            "x": 0,
                            "y": 0
                        },
                        "values": [
                            {
                            "x": 1,
                            "y": 1
                            },
                            {
                            "x": -1,
                            "y": -1
                            }
                        ],
                        "tooltips": {
                            "x": [
                            {
                                "title": "cef.customization.axisText.noseSize.left",
                                "values": [
                                -1,
                                -0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.normal",
                                "values": [
                                -0.5,
                                0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.noseSize.right",
                                "values": [
                                0.5,
                                1
                                ]
                            }
                            ],
                            "y": [
                            {
                                "title": "cef.customization.axisText.noseSize.bottom",
                                "values": [
                                -1,
                                -0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.normal",
                                "values": [
                                -0.5,
                                0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.noseSize.top",
                                "values": [
                                0.5,
                                1
                                ]
                            }
                            ]
                        },
                        "axisInput": "xy",
                        "axisText": {
                            "left": "cef.customization.axisText.noseSize.left",
                            "right": "cef.customization.axisText.noseSize.right",
                            "top": "cef.customization.axisText.noseSize.top",
                            "bottom": "cef.customization.axisText.noseSize.bottom"
                        }
                    },
                    {
                        "name": "noseLength",
                        "type": "select",
                        "default": 1,
                        "axisInput": "x",
                        "showValue": true,
                        "values": [
                            -1,
                            -0.5,
                            0,
                            0.5,
                            1
                        ],
                        "tooltips": [
                            {
                            "title": "cef.customization.axisText.noseLength.left",
                            "values": [
                                -1,
                                -0.5
                            ]
                            },
                            {
                            "title": "cef.customization.axisText.normal",
                            "values": [
                                -0.5,
                                0.5
                            ]
                            },
                            {
                            "title": "cef.customization.axisText.noseLength.right",
                            "values": [
                                0.5,
                                1
                            ]
                            }
                        ],
                        "axisText": {
                            "left": "cef.customization.axisText.noseLength.left",
                            "right": "cef.customization.axisText.noseLength.right"
                        }
                    },
                    {
                        "name": "noseBridge",
                        "type": "select",
                        "default": 1,
                        "showValue": true,
                        "values": [
                            -1,
                            -0.5,
                            0,
                            0.5,
                            1
                        ],
                        "tooltips": [
                            {
                            "title": "cef.customization.axisText.noseBridge.left",
                                "values": [
                                    -1,
                                    -0.5
                                ]
                            },
                            {
                            "title": "cef.customization.axisText.normal",
                                "values": [
                                    -0.5,
                                    0.5
                                ]
                            },
                            {
                            "title": "cef.customization.axisText.noseBridge.right",
                                "values": [
                                    0.5,
                                    1
                                ]
                            }
                        ],
                        "axisInput": "x",
                        "axisText": {
                            "left": "cef.customization.axisText.noseBridge.left",
                            "right": "cef.customization.axisText.noseBridge.right"
                        }
                    },
                    {
                        "name": "noseTip",
                        "type": "select",
                        "default": {
                            "x": 0,
                            "y": 0
                        },
                        "axisInput": "xy",
                        "showValue": true,
                        "values": [
                            {
                                "x": 1,
                                "y": 1
                            },
                            {
                                "x": -1,
                                "y": -1
                            }
                        ],
                        "tooltips": {
                            "x": [
                            {
                                "title": "cef.customization.axisText.noseTip.left",
                                "values": [
                                -1,
                                -0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.normal",
                                "values": [
                                -0.5,
                                0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.noseTip.right",
                                "values": [
                                0.5,
                                1
                                ]
                            }
                            ],
                            "y": [
                            {
                                "title": "cef.customization.axisText.noseTip.bottom",
                                "values": [
                                -1,
                                -0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.normal",
                                "values": [
                                -0.5,
                                0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.noseTip.top",
                                "values": [
                                0.5,
                                1
                                ]
                            }
                            ]
                        },
                        "axisText": {
                            "left": "cef.customization.axisText.noseTip.left",
                            "right": "cef.customization.axisText.noseTip.right",
                            "top": "cef.customization.axisText.noseTip.top",
                            "bottom": "cef.customization.axisText.noseTip.bottom"
                        }
                    },
                    {
                        "name": "browSize",
                        "type": "select",
                        "showValue": true,
                        "default": {
                            "x": 0,
                            "y": 0
                        },
                        "values": [
                            {
                            "x": 1,
                            "y": 1
                            },
                            {
                            "x": -1,
                            "y": -1
                            }
                        ],
                        "tooltips": {
                            "x": [
                            {
                                "title": "cef.customization.axisText.browSize.left",
                                "values": [
                                -1,
                                -0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.normal",
                                "values": [
                                -0.5,
                                0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.browSize.right",
                                "values": [
                                0.5,
                                1
                                ]
                            }
                            ],
                            "y": [
                            {
                                "title": "cef.customization.axisText.browSize.bottom",
                                "values": [
                                -1,
                                -0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.normal",
                                "values": [
                                -0.5,
                                0.5
                                ]
                            },
                            {
                                "title": "cef.customization.axisText.browSize.top",
                                "values": [
                                0.5,
                                1
                                ]
                            }
                            ]
                        },
                        "axisInput": "xy",
                        "axisText": {
                            "left": "cef.customization.axisText.browSize.left",
                            "right": "cef.customization.axisText.browSize.right",
                            "top": "cef.customization.axisText.browSize.top",
                            "bottom": "cef.customization.axisText.browSize.bottom"
                        }
                    },
                    {
                    "name": "cheekbonesSize",
                    "type": "select",
                    "showValue": true,
                    "default": {
                        "x": 0,
                        "y": 0
                    },
                    "values": [
                        {
                        "x": 1,
                        "y": 1
                        },
                        {
                        "x": -1,
                        "y": -1
                        }
                    ],
                    "tooltips": {
                        "x": [
                        {
                            "title": "cef.customization.axisText.cheekbonesSize.left",
                            "values": [
                            -1,
                            -0.5
                            ]
                        },
                        {
                            "title": "cef.customization.axisText.normal",
                            "values": [
                            -0.5,
                            0.5
                            ]
                        },
                        {
                            "title": "cef.customization.axisText.cheekbonesSize.right",
                            "values": [
                            0.5,
                            1
                            ]
                        }
                        ],
                        "y": [
                        {
                            "title": "cef.customization.axisText.cheekbonesSize.bottom",
                            "values": [
                            -1,
                            -0.5
                            ]
                        },
                        {
                            "title": "cef.customization.axisText.normal",
                            "values": [
                            -0.5,
                            0.5
                            ]
                        },
                        {
                            "title": "cef.customization.axisText.cheekbonesSize.top",
                            "values": [
                            0.5,
                            1
                            ]
                        }
                        ]
                    },
                    "axisInput": "xy",
                    "axisText": {
                        "left": "cef.customization.axisText.cheekbonesSize.left",
                        "right": "cef.customization.axisText.cheekbonesSize.right",
                        "top": "cef.customization.axisText.cheekbonesSize.top",
                        "bottom": "cef.customization.axisText.cheekbonesSize.bottom"
                    }
                    },
                    {
                    "name": "cheekWidth",
                    "type": "select",
                    "default": 1,
                    "showValue": true,
                    "values": [
                        -1,
                        -0.5,
                        0,
                        0.5,
                        1
                    ],
                    "tooltips": [
                        {
                        "title": "cef.customization.axisText.cheekWidth.left",
                        "values": [
                            -1,
                            -0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.normal",
                        "values": [
                            -0.5,
                            0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.cheekWidth.right",
                        "values": [
                            0.5,
                            1
                        ]
                        }
                    ],
                    "axisInput": "x",
                    "axisText": {
                        "left": "cef.customization.axisText.cheekWidth.left",
                        "right": "cef.customization.axisText.cheekWidth.right"
                    }
                    },
                    {
                    "name": "jawSize",
                    "type": "select",
                    "showValue": true,
                    "default": {
                        "x": 0,
                        "y": 0
                    },
                    "values": [
                        {
                        "x": 1,
                        "y": 1
                        },
                        {
                        "x": -1,
                        "y": -1
                        }
                    ],
                    "tooltips": {
                        "x": [
                        {
                            "title": "cef.customization.axisText.jawSize.left",
                            "values": [
                            -1,
                            -0.5
                            ]
                        },
                        {
                            "title": "cef.customization.axisText.normal",
                            "values": [
                            -0.5,
                            0.5
                            ]
                        },
                        {
                            "title": "cef.customization.axisText.jawSize.right",
                            "values": [
                            0.5,
                            1
                            ]
                        }
                        ],
                        "y": [
                        {
                            "title": "cef.customization.axisText.jawSize.bottom",
                            "values": [
                            -1,
                            -0.5
                            ]
                        },
                        {
                            "title": "cef.customization.axisText.normal",
                            "values": [
                            -0.5,
                            0.5
                            ]
                        },
                        {
                            "title": "cef.customization.axisText.jawSize.top",
                            "values": [
                            0.5,
                            1
                            ]
                        }
                        ]
                    },
                    "axisInput": "xy",
                    "axisText": {
                        "left": "cef.customization.axisText.jawSize.left",
                        "right": "cef.customization.axisText.jawSize.right",
                        "top": "cef.customization.axisText.jawSize.top",
                        "bottom": "cef.customization.axisText.jawSize.bottom"
                    }
                    },
                    {
                    "name": "chinLength",
                    "type": "select",
                    "default": 1,
                    "showValue": true,
                    "values": [
                        -1,
                        -0.5,
                        0,
                        0.5,
                        1
                    ],
                    "tooltips": [
                        {
                        "title": "cef.customization.axisText.chinLength.left",
                        "values": [
                            -1,
                            -0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.normal",
                        "values": [
                            -0.5,
                            0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.chinLength.right",
                        "values": [
                            0.5,
                            1
                        ]
                        }
                    ],
                    "axisInput": "x",
                    "axisText": {
                        "left": "cef.customization.axisText.chinLength.left",
                        "right": "cef.customization.axisText.chinLength.right"
                    }
                    },
                    {
                    "name": "chinPosition",
                    "type": "select",
                    "default": 1,
                    "showValue": true,
                    "values": [
                        -1,
                        -0.5,
                        0,
                        0.5,
                        1
                    ],
                    "axisInput": "x",
                    "tooltips": [
                        {
                        "title": "cef.customization.axisText.chinPosition.left",
                        "values": [
                            -1,
                            -0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.normal",
                        "values": [
                            -0.5,
                            0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.chinPosition.right",
                        "values": [
                            0.5,
                            1
                        ]
                        }
                    ],
                    "axisText": {
                        "left": "cef.customization.axisText.chinPosition.left",
                        "right": "cef.customization.axisText.chinPosition.right"
                    }
                    },
                    {
                    "name": "chinWidth",
                    "type": "select",
                    "showValue": true,
                    "values": [
                        -1,
                        -0.5,
                        0,
                        0.5,
                        1
                    ],
                    "default": 1,
                    "axisInput": "x",
                    "tooltips": [
                        {
                        "title": "cef.customization.axisText.chinWidth.left",
                        "values": [
                            -1,
                            -0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.normal",
                        "values": [
                            -0.5,
                            0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.chinWidth.right",
                        "values": [
                            0.5,
                            1
                        ]
                        }
                    ],
                    "axisText": {
                        "left": "cef.customization.axisText.chinWidth.left",
                        "right": "cef.customization.axisText.chinWidth.right"
                    }
                    },
                    {
                    "name": "chinForm",
                    "type": "select",
                    "showValue": true,
                    "values": [
                        -1,
                        -0.5,
                        0,
                        0.5,
                        1
                    ],
                    "default": 1,
                    "axisInput": "x",
                    "tooltips": [
                        {
                        "title": "cef.customization.axisText.jawForm.left",
                        "values": [
                            -1,
                            -0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.normal",
                        "values": [
                            -0.5,
                            0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.jawForm.right",
                        "values": [
                            0.5,
                            1
                        ]
                        }
                    ],
                    "axisText": {
                        "left": "cef.customization.axisText.chinForm.left",
                        "right": "cef.customization.axisText.chinForm.right"
                    }
                    },
                    {
                    "name": "neckWidth",
                    "type": "select",
                    "showValue": true,
                    "values": [
                        -1,
                        -0.5,
                        0,
                        0.5,
                        1
                    ],
                    "default": 1,
                    "axisInput": "x",
                    "tooltips": [
                        {
                        "title": "cef.customization.axisText.neckWidth.left",
                        "values": [
                            -1,
                            -0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.normal",
                        "values": [
                            -0.5,
                            0.5
                        ]
                        },
                        {
                        "title": "cef.customization.axisText.neckWidth.right",
                        "values": [
                            0.5,
                            1
                        ]
                        }
                    ],
                    "axisText": {
                        "left": "cef.customization.axisText.neckWidth.left",
                        "right": "cef.customization.axisText.neckWidth.right"
                    }
                    }
                ],
                "third": [
                    {
                        "name": "hair",
                        "type": "button",
                        "default": 1,
                        "manElements": 36,
                        "womanElements": 37
                    },
                    {
                        "name": "hairMainColor",
                        "type": "color-select",
                        "values": [
                            "#1c1f21",
                            "#272a2c",
                            "#312e2c",
                            "#35261c",
                            "#4b321f",
                            "#5c3b24",
                            "#6d4c35",
                            "#6b503b",
                            "#765c45",
                            "#7f684e",
                            "#99815d",
                            "#a79369",
                            "#af9c70",
                            "#bba063",
                            "#d6b97b",
                            "#dac38e",
                            "#9f7f59",
                            "#845039",
                            "#682b1f",
                            "#61120c",
                            "#640f0a",
                            "#7c140f",
                            "#a02e19",
                            "#b64b28",
                            "#a2502f",
                            "#aa4e2b",
                            "#626262",
                            "#808080",
                            "#aaaaaa",
                            "#c5c5c5",
                            "#463955",
                            "#5a3f6b",
                            "#763c76",
                            "#ed74e3",
                            "#eb4b93",
                            "#f299bc",
                            "#04959e",
                            "#025f86",
                            "#023974",
                            "#3fa16a",
                            "#217c61",
                            "#185c55",
                            "#b6c034",
                            "#70a90b",
                            "#439d13",
                            "#dcb857",
                            "#e5b103",
                            "#e69102",
                            "#f28831",
                            "#fb8057",
                            "#e28b58",
                            "#d1593c",
                            "#ce3120",
                            "#ad0903",
                            "#880302",
                            "#1f1814",
                            "#291f19",
                            "#2e221b",
                            "#37291e",
                            "#2e2218",
                            "#231b15",
                            "#020202",
                            "#706c66",
                            "#9d7a50"
                        ],
                        "default": "#1c1f21"
                    },
                    {
                        "name": "hairAdditionalColor",
                        "type": "color-select",
                        "values": [
                            "#1c1f21",
                            "#272a2c",
                            "#312e2c",
                            "#35261c",
                            "#4b321f",
                            "#5c3b24",
                            "#6d4c35",
                            "#6b503b",
                            "#765c45",
                            "#7f684e",
                            "#99815d",
                            "#a79369",
                            "#af9c70",
                            "#bba063",
                            "#d6b97b",
                            "#dac38e",
                            "#9f7f59",
                            "#845039",
                            "#682b1f",
                            "#61120c",
                            "#640f0a",
                            "#7c140f",
                            "#a02e19",
                            "#b64b28",
                            "#a2502f",
                            "#aa4e2b",
                            "#626262",
                            "#808080",
                            "#aaaaaa",
                            "#c5c5c5",
                            "#463955",
                            "#5a3f6b",
                            "#763c76",
                            "#ed74e3",
                            "#eb4b93",
                            "#f299bc",
                            "#04959e",
                            "#025f86",
                            "#023974",
                            "#3fa16a",
                            "#217c61",
                            "#185c55",
                            "#b6c034",
                            "#70a90b",
                            "#439d13",
                            "#dcb857",
                            "#e5b103",
                            "#e69102",
                            "#f28831",
                            "#fb8057",
                            "#e28b58",
                            "#d1593c",
                            "#ce3120",
                            "#ad0903",
                            "#880302",
                            "#1f1814",
                            "#291f19",
                            "#2e221b",
                            "#37291e",
                            "#2e2218",
                            "#231b15",
                            "#020202",
                            "#706c66",
                            "#9d7a50"
                        ],
                        "default": "#1c1f21"
                    },
                    {
                        "name": "eyebrows",
                        "type": "button",
                        "default": 1,
                        "classes": "section-margin",
                        "elements": 34
                    },
                    {
                        "name": "browOpacity",
                        "type": "range",
                        "default": 1,
                        "min": 0,
                        "max": 1,
                        "step": 0.01
                    },
                    {
                        "name": "browColor",
                        "type": "color-select",
                        "values": [
                            "#1c1f21",
                            "#272a2c",
                            "#312e2c",
                            "#35261c",
                            "#4b321f",
                            "#5c3b24",
                            "#6d4c35",
                            "#6b503b",
                            "#765c45",
                            "#7f684e",
                            "#99815d",
                            "#a79369",
                            "#af9c70",
                            "#bba063",
                            "#d6b97b",
                            "#dac38e",
                            "#9f7f59",
                            "#845039",
                            "#682b1f",
                            "#61120c",
                            "#640f0a",
                            "#7c140f",
                            "#a02e19",
                            "#b64b28",
                            "#a2502f",
                            "#aa4e2b",
                            "#626262",
                            "#808080",
                            "#aaaaaa",
                            "#c5c5c5",
                            "#463955",
                            "#5a3f6b",
                            "#763c76",
                            "#ed74e3",
                            "#eb4b93",
                            "#f299bc",
                            "#04959e",
                            "#025f86",
                            "#023974",
                            "#3fa16a",
                            "#217c61",
                            "#185c55",
                            "#b6c034",
                            "#70a90b",
                            "#439d13",
                            "#dcb857",
                            "#e5b103",
                            "#e69102",
                            "#f28831",
                            "#fb8057",
                            "#e28b58",
                            "#d1593c",
                            "#ce3120",
                            "#ad0903",
                            "#880302",
                            "#1f1814",
                            "#291f19",
                            "#2e221b",
                            "#37291e",
                            "#2e2218",
                            "#231b15",
                            "#020202",
                            "#706c66",
                            "#9d7a50"
                        ],
                        "default": "#1c1f21"
                    },
                    {
                        "name": "beards",
                        "type": "button",
                        "default": -1,
                        "classes": "section-margin",
                        "elements": 29,
                    },
                    {
                        "name": "beardOpacity",
                        "type": "range",
                        "default": 1,
                        "min": 0,
                        "max": 1,
                        "step": 0.01
                    },
                    {
                        "name": "beardColor",
                        "type": "color-select",
                        "values": [
                            "#1c1f21",
                            "#272a2c",
                            "#312e2c",
                            "#35261c",
                            "#4b321f",
                            "#5c3b24",
                            "#6d4c35",
                            "#6b503b",
                            "#765c45",
                            "#7f684e",
                            "#99815d",
                            "#a79369",
                            "#af9c70",
                            "#bba063",
                            "#d6b97b",
                            "#dac38e",
                            "#9f7f59",
                            "#845039",
                            "#682b1f",
                            "#61120c",
                            "#640f0a",
                            "#7c140f",
                            "#a02e19",
                            "#b64b28",
                            "#a2502f",
                            "#aa4e2b",
                            "#626262",
                            "#808080",
                            "#aaaaaa",
                            "#c5c5c5",
                            "#463955",
                            "#5a3f6b",
                            "#763c76",
                            "#ed74e3",
                            "#eb4b93",
                            "#f299bc",
                            "#04959e",
                            "#025f86",
                            "#023974",
                            "#3fa16a",
                            "#217c61",
                            "#185c55",
                            "#b6c034",
                            "#70a90b",
                            "#439d13",
                            "#dcb857",
                            "#e5b103",
                            "#e69102",
                            "#f28831",
                            "#fb8057",
                            "#e28b58",
                            "#d1593c",
                            "#ce3120",
                            "#ad0903",
                            "#880302",
                            "#1f1814",
                            "#291f19",
                            "#2e221b",
                            "#37291e",
                            "#2e2218",
                            "#231b15",
                            "#020202",
                            "#706c66",
                            "#9d7a50"
                        ],
                        "default": "#1c1f21"
                    },
                    {
                        "name": "chestHair",
                        "type": "select",
                        "default": 1,
                        "values": [
                            1,
                            2,
                            3,
                            4,
                            5,
                            6,
                            7,
                            8,
                            9,
                            10,
                            11,
                            12,
                            13,
                            14,
                            15,
                            16,
                            17
                        ],
                        "showValue": true,
                        "classes": "section-margin"
                    },
                    {
                        "name": "chestHairOpacity",
                        "type": "range",
                        "default": 1,
                        "min": 0,
                        "max": 1,
                        "step": 0.01
                    },
                    {
                        "name": "chestHairColor",
                        "type": "color-select",
                        "values": [
                            "#1c1f21",
                            "#272a2c",
                            "#312e2c",
                            "#35261c",
                            "#4b321f",
                            "#5c3b24",
                            "#6d4c35",
                            "#6b503b",
                            "#765c45",
                            "#7f684e",
                            "#99815d",
                            "#a79369",
                            "#af9c70",
                            "#bba063",
                            "#d6b97b",
                            "#dac38e",
                            "#9f7f59",
                            "#845039",
                            "#682b1f",
                            "#61120c",
                            "#640f0a",
                            "#7c140f",
                            "#a02e19",
                            "#b64b28",
                            "#a2502f",
                            "#aa4e2b",
                            "#626262",
                            "#808080",
                            "#aaaaaa",
                            "#c5c5c5",
                            "#463955",
                            "#5a3f6b",
                            "#763c76",
                            "#ed74e3",
                            "#eb4b93",
                            "#f299bc",
                            "#04959e",
                            "#025f86",
                            "#023974",
                            "#3fa16a",
                            "#217c61",
                            "#185c55",
                            "#b6c034",
                            "#70a90b",
                            "#439d13",
                            "#dcb857",
                            "#e5b103",
                            "#e69102",
                            "#f28831",
                            "#fb8057",
                            "#e28b58",
                            "#d1593c",
                            "#ce3120",
                            "#ad0903",
                            "#880302",
                            "#1f1814",
                            "#291f19",
                            "#2e221b",
                            "#37291e",
                            "#2e2218",
                            "#231b15",
                            "#020202",
                            "#706c66",
                            "#9d7a50"
                        ],
                        "default": "#1c1f21"
                    }
                ],
                "fourth": [
                    {
                    "name": "blemishes",
                    "type": "select",
                    "showValue": true,
                    "default": -1,
                    "values": [
                        -1,
                        0,
                        1,
                        2,
                        3,
                        4,
                        5,
                        6,
                        7,
                        8,
                        9,
                        10,
                        11,
                        12,
                        13,
                        14,
                        15,
                        16,
                        17,
                        18,
                        19,
                        20,
                        21,
                        22,
                        23
                    ]
                    },
                    {
                    "name": "blemishesOpacity",
                    "type": "range",
                    "default": 1,
                    "min": 0,
                    "max": 1,
                    "step": 0.01
                    },
                    {
                    "name": "bodyBlemishes",
                    "type": "select",
                    "showValue": true,
                    "default": -1,
                    "classes": "section-margin",
                    "values": [
                        -1,
                        0,
                        1,
                        2,
                        3,
                        4,
                        5,
                        6,
                        7,
                        8,
                        9,
                        10,
                        11
                    ]
                    },
                    {
                    "name": "bodyBlemishesOpacity",
                    "type": "range",
                    "default": 1,
                    "min": 0,
                    "max": 1,
                    "step": 0.01
                    },
                    {
                    "name": "ageing",
                    "type": "select",
                    "showValue": true,
                    "default": -1,
                    "classes": "section-margin",
                    "values": [
                        -1,
                        0,
                        1,
                        2,
                        3,
                        4,
                        5,
                        6,
                        7,
                        8,
                        9,
                        10,
                        11,
                        12,
                        13,
                        14
                    ]
                    },
                    {
                    "name": "molesAndFreckles",
                    "type": "select",
                    "default": -1,
                    "showValue": true,
                    "values": [
                        -1,
                        0,
                        1,
                        2,
                        3,
                        4,
                        5,
                        6,
                        7,
                        8,
                        9,
                        10,
                        11,
                        12,
                        13,
                        14,
                        15,
                        16
                    ]
                    },
                    {
                    "name": "complexion",
                    "type": "select",
                    "showValue": true,
                    "default": -1,
                    "classes": "section-margin",
                    "values": [
                        -1,
                        0,
                        1,
                        2,
                        3,
                        4,
                        5,
                        6,
                        7,
                        8,
                        9,
                        10,
                        11
                    ]
                    },
                    {
                    "name": "complexionOpacity",
                    "type": "range",
                    "default": 1,
                    "min": 0,
                    "max": 1,
                    "step": 0.01
                    },
                    {
                    "name": "sunDamage",
                    "type": "select",
                    "showValue": true,
                    "default": -1,
                    "classes": "section-margin",
                    "values": [
                        -1,
                        0,
                        1,
                        2,
                        3,
                        4,
                        5,
                        6,
                        7,
                        8,
                        9,
                        10
                    ]
                    },
                    {
                    "name": "sunDamageOpacity",
                    "type": "range",
                    "default": 1,
                    "min": 0,
                    "max": 1,
                    "step": 0.01
                    }
                ],
                "fifth": [
                    {
                        "name": "tops",
                        "type": "button",
                        "default": 1,
                        "elements": 3,
                        "classes": "section-margin"
                    },
                    {
                        "name": "legs",
                        "type": "button",
                        "default": 1,
                        "elements": 3
                    },
                    {
                        "name": "shoes",
                        "type": "button",
                        "default": 1,
                        "elements": 3
                    }
                ]
            },

            generator: {
                values: [
                    {
                        label: 'cef.customization.countries.usa',
                        value: 'usa',
                    },
                    {
                        label: 'cef.customization.countries.it',
                        value: 'italy',
                    },
                    {
                        label: 'cef.customization.countries.es',
                        value: 'spain',
                    },
                    {
                        label: 'cef.customization.countries.ja',
                        value: 'japan',
                    },
                    {
                        label: 'cef.customization.countries.fr',
                        value: 'france',
                    },
                ],
                icons: {
                    usa: 'https://flagcdn.com/h20/us.png',
                    italy: 'https://flagcdn.com/h20/it.png',
                    spain: 'https://flagcdn.com/h20/es.png',
                    japan: 'https://flagcdn.com/h20/jp.png',
                    france: 'https://flagcdn.com/h20/fr.png',
                },
            },
        },

        characterInfo: {}
    },

    components: {
        CreatorParameterBlock
    },

    computed: {
        values() {
            return this.optionsConfig.fields[this.currentStep].filter(x => this.characterInfo.sex == 1 ? !['beards', 'beardOpacity', 'beardColor', 'chestHair', 'chestHairOpacity', 'chestHairColor'].includes(x.name) : true);
        }
    },

    beforeMount() {
        const chartacterParameters = {};
        const optinons = Object.keys(this.optionsConfig.fields);

        for (let i = 0; i < optinons.length; i++) {
            const option = this.optionsConfig.fields[optinons[i]]
            for (let a = 0; a < option.length; a++) {
                chartacterParameters[option[a].name] =
                    option[a].default
            }
        }

        this.characterInfo = chartacterParameters
    },
	
	watch: {
		currentStep: function (val) {
			RAGE.Client("client.creator.setStep", val);
		}
	},

    methods: {
        open(name = "", surname = "") {
            this.opened = true;
            this.currentStep = "first";
            this.modal.opened = false;
        },

        close() {
            this.opened = false;
        },

        setStep(step) {
            if (this.panelModal.opened) return;
            this.currentStep = step;
        },

        openPanelModal(name) {
            this.panelModal.opened = true;
            this.panelModal.name = name;
            this.panelModal.type = this.values.find(x => x.name == name).type;
        },

        openModal(type) {
            this.modal.opened = true;
            this.modal.type = type;
        },

        goNext() {
            const keys = Object.keys(this.optionsConfig.fields);
            keys.splice(keys.indexOf('second'), 1);

            const fieldIndex = keys.indexOf(this.currentStep);

            if (fieldIndex == keys.length - 1) {
                this.openModal("finish");
            }
            else {
                this.currentStep = keys[fieldIndex + 1];
            }
        },

        goPrevious() {
            const keys = Object.keys(this.optionsConfig.fields);
            keys.splice(keys.indexOf('second'), 1);

            const fieldIndex = keys.indexOf(this.currentStep);

            if (fieldIndex == 0) return;
            
            this.currentStep = keys[fieldIndex - 1];
        },

        getPhrase(phrase) {
            if (!this.config.phrases.hasOwnProperty(phrase)) return phrase;
            return this.config.phrases[phrase];
        },

        gender() {
            return this.characterInfo.sex
        },

        getParamName(name) {
            switch(name) {
                case "hair":
                    return this.gender() ? 'haircutWoman' : 'haircutMan'
                default:
                    return name;
            }
        },

        getOptionPictureElements(name) {
            const option = this.values.find(x => x.name == name);
            if (option.hasOwnProperty('elements'))
                return option.elements;
            else
                return this.gender() ? option.womanElements : option.manElements;
        },

        getPicture(elementIndex) {
            switch(this.getParamName(this.panelModal.name)) {
                case 'tops':
                case 'legs':
                case 'shoes':
                    return `./src/creator/pictures/clothes/${this.characterInfo.sex}_${this.panelModal.name}_${elementIndex}.png`;
                case "mother":
                    return `./src/creator/pictures/mother/parent_female_${elementIndex - 1}.png`;
                case "father":
                    return `./src/creator/pictures/father/parent_male_${elementIndex - 1}.png`;
                case "haircutWoman":
                    return `./src/creator/pictures/woman_haircut/haircut_${elementIndex}.png`;
                case "haircutMan":
                    return `./src/creator/pictures/man_haircut/haircut_${elementIndex}.png`;
                case "eyebrows":
                    return `./src/creator/pictures/eyebrows/eyebrows_${elementIndex}.png`;
                case "beards":
                    return `./src/creator/pictures/beards/beard_${elementIndex}.png`;
                default: return '';
            }
        },

        updateCharacer(type, val) {
            if (["beards", "eyebrows"].includes(type) && this.characterInfo[type] == val) {
                this.characterInfo[type] = -1;
                val = -1;
            }

            this.characterInfo[type] = val;

            let value = val;
            const paramData = this.values.find(x => x.name == type);
            if (paramData.hasOwnProperty('values'))
                value = paramData.values.indexOf(val);
            
            else if (typeof val === 'object')
                value = JSON.stringify(val);
            
            else {}

            if (typeof val === 'number') {
                if (val == -1)
                    value = 255;
            }

            if (type === 'hair') {
                const disableHair = this.gender() ? 25 : 24
                if (val >= disableHair)
                    value = val + 1;
            }

            console.log(`${type} | ${value}`);
            RAGE.Client("client.creator.update", type, value);
        },

        getRandomElement(array) {
            let random = Math.floor(Math.random()*array.length);
            return array[random];
        },

        onClick_randomName() {
            var languageData = creatorNames[this.modal.finish.country];
            if (languageData == null) return;

            this.modal.finish.name = this.getRandomElement(this.gender() ? languageData.femaleNames : languageData.maleNames);
        },

        onClick_randomSurname() {
            var languageData = creatorNames[this.modal.finish.country];
            if (languageData == null) return;

            this.modal.finish.surname = this.getRandomElement(languageData.surnames);
        },

        startGame() {
            RAGE.Client("client.creator.ready", this.modal.finish.name, this.modal.finish.surname);
        },

        onClick_random() {
            this.values.forEach(element => {
                if (element.name == 'sex') return;

                let val = -1;

                switch(element.type) {
                    case "button":
                        var elements = this.getOptionPictureElements(element.name);
                        val = Math.floor(Math.random()*elements);
                        break;
                    case "range":
                        val = Math.random()*element.max;
                        break;
                    case "color-select":
                    case "select":
                        val = this.getRandomElement(element.values)
                        break;
                    default: return;
                }

                this.updateCharacer(element.name, val);
            });
        },
		
		onClick_cancel() {
			RAGE.Client("client.creator.cancel");
		}
    }
});