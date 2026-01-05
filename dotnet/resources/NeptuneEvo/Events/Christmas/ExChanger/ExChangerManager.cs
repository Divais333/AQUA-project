using NeptuneEvo.Events.Christmas.Shop.Classes;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Handles;
using System.Linq;
using NeptuneEvo.Functions;
using Microsoft.VisualBasic;

namespace NeptuneEvo.Events.Christmas.Shop
{
    public class ExChangerManager
    {
        private static readonly nLog Log = new nLog(nameof(ExChangerManager));
        public static List<ExChangerPlace> Places = new List<ExChangerPlace>();

        public static void OnStart()
        {
            try
            {
                // Черный рынок
                // new ExChangerPlace("Крафт", new Vector3(2457.5823, 4975.6484, 46.81031), 94.29779f, NAPI.Util.GetHashKey("a_m_y_soucent_02"), new List<ExChangeItem>()
                // {
                //     new ExChangeItem(ItemId.Cocaine, 10, new Dictionary<ItemId, int>()
                //     {
                //         { ItemId.Analgetic, 1 }
                //     }),
                //     new ExChangeItem(ItemId.Spank, 1, new Dictionary<ItemId, int>()
                //     {
                //         { ItemId.Analgetic, 1 },
                //         { ItemId.Cocaine, 1 },
                //     }),
                //     new ExChangeItem(ItemId.Analgin, 10, new Dictionary<ItemId, int>()
                //     {
                //         { ItemId.Analgetic, 4 },
                //         { ItemId.Cocaine, 5 },
                //     }),
                //     new ExChangeItem(ItemId.Ibyprofen, 15, new Dictionary<ItemId, int>()
                //     {
                //         { ItemId.Cocaine, 10 },
                //         { ItemId.Analgetic, 8 },
                //     }),
                // });

                

                new ExChangerPlace(
                    "Обменяем ломаное на что-то поинтересней!", 
                    new Vector3(717.5983, -964.20996, 30.395338), 
                    177.38242f, 
                    NAPI.Util.GetHashKey("s_m_y_mime"), 
                    new List<ExChangeItem>()
                    {

                        new ExChangeItem(
                            ItemId.CuponBag, 
                            1, 
                            new Dictionary<ItemId, int>()
                            {
                                { ItemId.Bag, 1 }
                            },
                            "",
                            "" // Пример использования строки, представляющей дату
                        ),


                        new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "200_0"
                        ),

                                                new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "201_0"
                        ),

                                                new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "203_0"
                        ),

                                                new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "204_0"
                        ),

                                                new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "205_0"
                        ),

                                                new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "206_0"
                        ),

                                                new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "207_0"
                        ),

                                                new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "208_0"
                        ),

                                                new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "209_0"
                        ),

                                                new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "210_0"
                        ),

                        new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "211_0"
                        ),

                                                new ExChangeItem(
                        ItemId.Bag,
                        1,
                        new Dictionary<ItemId, int>()
                        {
                            { ItemId.CuponBag, 1 }
                        },
                        "Bag", 
                        "212_0"
                        ),

                    }
                );


            }
            catch(Exception ex) { Log.Write("OnStart: " + ex.ToString()); }
        }

        public static void OnAction(ExtPlayer player, int index)
        {
            try
            {
                var interaction = player.ColShapesData.Find(x => x.ColShapeId == ColShapeEnums.ChristmasEvent_ExChanger);
                if (interaction is null) return;

                var place = Places.ElementAt(interaction.Index);
                if (place is null) return;

                place.Action(player, index);
            }
            catch(Exception ex) { Log.Write("OnAction: " + ex.ToString()); }
        }

        public static void OnInteraction(ExtPlayer player, int index)
        {
            try
            {
                var place = Places.ElementAt(index);
                if (place is null) return;

                place.Interaction(player);
            }
            catch(Exception ex) { Log.Write("OnInteraction: " + ex.ToString()); }
        }
    }
}
