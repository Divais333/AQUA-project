using GTANetworkAPI;
using NeptuneEvo.Handles;
using System;
using System.Collections.Generic;
using NeptuneEvo.Core;
using Redage.SDK;
using System.Linq;
using Localization;
using NeptuneEvo.Functions;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Jobs.Models;
using NeptuneEvo.Quests;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.Fractions.Player;
using System.Threading.Tasks;

namespace NeptuneEvo.Jobs
{
    class Diver : Script
    {
        private static int PedSecretaryId = 0;
        private static Vector3 DiverPed = new Vector3(-911.4685, 6138.306, 5.399228);

        private static Vector3 RBShopClothes = new Vector3(-724.2681, -381.2858, 34.91542);

        private static Vector3 JobJoinDiver = new Vector3(-547.59344, -196.82394, 38.087154);
        private static Vector3 DiverPedSeller = new Vector3(-1226.3523, -1437.4159, 4.334331);

        private static Vector3 AnimationEvents = new Vector3(2487.1104, 3761.0872, 42.249676);

        private static Vector3 BackpackEvents = new Vector3(717.5983, -964.20996, 30.395338);

        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
     //   NeptuneEvo.Events.HeliCrash.Repository.Create();
        PedSystem.Repository.CreateQuest("ig_old_man2", new Vector3(-911.4685, 6138.306, 5.399228), 8.153606f, title: "~y~NPC~w~ Дайвер\n", colShapeEnums: ColShapeEnums.DiverNpc);
        Main.CreateBlip(new Main.BlipData(729, "Дайвер", DiverPed, 4, true));
        Main.CreateBlip(new Main.BlipData(729, "Обменщик", DiverPedSeller, 4, true));

       // Main.CreateBlip(new Main.BlipData(855, "Ивент", AnimationEvents, 81, false, 1.2f));

     //   PedSystem.Repository.CreateQuest("s_m_y_mime", AnimationEvents, 54.36266f, title: "~y~NPC~w~ Ивентовый персонаж\n", colShapeEnums: ColShapeEnums.AnimationEvents);

        //Main.CreateBlip(new Main.BlipData(676, "Обменяй свой рюкзак", BackpackEvents, 81, false, 1.2f));

        //PedSystem.Repository.CreateQuest("s_m_y_mime", BackpackEvents, 177.38242f, title: "~y~NPC~w~ Поставщик рюкзаков\n", colShapeEnums: ColShapeEnums.BackpackEvents);
        
        PedSystem.Repository.CreateQuest("ig_old_man2", new Vector3(-1225.4298, -1439.9204, 4.3373294), -160.0668f, title: "~y~NPC~w~ Обменщик\nОбменяет ваше барахло на что-то интересное", colShapeEnums: ColShapeEnums.DiverNpcSeller);

        PedSystem.Repository.CreateQuest("ig_old_man2", new Vector3(-1267.1138, -1458.4384, 4.4521503), -58.72203f, title: "~y~NPC~w~ Обменщик\nОбменяет вашу рыбку на что-то интересное", colShapeEnums: ColShapeEnums.FishNpcSeller);
        }
    
        [Interaction(ColShapeEnums.DiverNpc)]
        public static void OpenDiverNpc(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;


             if (PedSecretaryId == index)
             {
                 player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_diver", 0, 0, false, DateTime.Now));
                 Trigger.ClientEvent(player, "client.quest.open", index, "npc_diver", 0, 0, 0);
             }
             else
             {   
                 var fractionData = player.GetFractionData();
                 player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_diver", 0, 0, false, DateTime.Now));
                 Trigger.ClientEvent(player, "client.quest.open", index, "npc_diver", 0, 0, 0);
                 return;
             }
        }

        [Interaction(ColShapeEnums.DiverNpcSeller)]
        public static void OpenDiverNpcSeller(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;


            if (PedSecretaryId == index)
            {
                player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_diver_seller", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_diver_seller", 0, 0, 0);
            }
            else
            {   
                var fractionData = player.GetFractionData();
                player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_diver_seller", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_diver_seller", 0, 0, 0);
                return;
            }
        } 

        [Interaction(ColShapeEnums.FishNpcSeller)]
        public static void OpenFishSeller(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;


            if (PedSecretaryId == index)
            {
                player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_fish_seller", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_fish_seller", 0, 0, 0);
            }
            else
            {   
                var fractionData = player.GetFractionData();
                player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_fish_seller", 0, 0, false, DateTime.Now));
                Trigger.ClientEvent(player, "client.quest.open", index, "npc_fish_seller", 0, 0, 0);
                return;
            }
        }

        // [Interaction(ColShapeEnums.AnimationEvents)]
        // public static void OpenAnimationEvents(ExtPlayer player, int index)
        // {
        //     var sessionData = player.GetSessionData();
        //     if (sessionData == null) return;


        //     if (PedSecretaryId == index)
        //     {
        //         player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_animation_events", 0, 0, false, DateTime.Now));
        //         Trigger.ClientEvent(player, "client.quest.open", index, "npc_animation_events", 0, 0, 0);
        //     }
        //     else
        //     {   
        //         var fractionData = player.GetFractionData();
        //         player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_animation_events", 0, 0, false, DateTime.Now));
        //         Trigger.ClientEvent(player, "client.quest.open", index, "npc_animation_events", 0, 0, 0);
        //         return;
        //     }
        // }

        //         [Interaction(ColShapeEnums.BackpackEvents)]
        // public static void OpenBackpackEvents(ExtPlayer player, int index)
        // {
        //     var sessionData = player.GetSessionData();
        //     if (sessionData == null) return;


        //     if (PedSecretaryId == index)
        //     {
        //         player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_backpack_events", 0, 0, false, DateTime.Now));
        //         Trigger.ClientEvent(player, "client.quest.open", index, "npc_backpack_events", 0, 0, 0);
        //     }
        //     else
        //     {   
        //         var fractionData = player.GetFractionData();
        //         player.SelectQuest(new NeptuneEvo.Quests.Models.PlayerQuestModel("npc_backpack_events", 0, 0, false, DateTime.Now));
        //         Trigger.ClientEvent(player, "client.quest.open", index, "npc_backpack_events", 0, 0, 0);
        //         return;
        //     }
        // }
    
        public static void StartWorkDiver(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;

            bool gender = characterData.Gender;
                    //Customization.ApplyCharacter(player);
                    //ClothesComponents.ClearClothes(player, gender);
            if (gender)
            {
                        //ClothesComponents.SetSpecialClothes(player, 1, 52, 0);
                        NeptuneEvo.Chars.ClothesComponents.SetSpecialClothes(player, 4, 77, 10);
                        NeptuneEvo.Chars.ClothesComponents.SetSpecialClothes(player, 11, 178, 10);
                        NeptuneEvo.Chars.ClothesComponents.SetSpecialClothes(player, 6, 67, 0);
                        NeptuneEvo.Chars.ClothesComponents.SetSpecialClothes(player, 3, 17, 0);
            }
            else
            {
                        //ClothesComponents.SetSpecialClothes(player, 1, 52, 0);
                        NeptuneEvo.Chars.ClothesComponents.SetSpecialClothes(player, 4, 77, 10);
                        NeptuneEvo.Chars.ClothesComponents.SetSpecialClothes(player, 11, 178, 10);
                        NeptuneEvo.Chars.ClothesComponents.SetSpecialClothes(player, 6, 67, 0);
                        NeptuneEvo.Chars.ClothesComponents.SetSpecialClothes(player, 3, 17, 0);
            }
            Chars.Repository.LoadAccessories(player);
            Commands.CMD_setClothes(player, 8, 151, 0);
        //    sessionData.InCpMode = true;
            //Chars.Repository.LoadAccessories(player);
            NeptuneEvo.Events.HeliCrash.Repository.StartWorkDiver(player);
            Trigger.ClientEvent(player, "startdiving");
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("Можете арендовать судно что бы добратся до ящиков."), 5000);
            //Trigger.ClientEvent(player, "createWaypoint", ArendaTrailer.X, ArendaTrailer.Y);
        }

        public static async void ChangeBalonDiver(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;

            var gender = characterData.Gender;
            if (characterData.Gender)
            {
                Commands.CMD_setClothes(player, 8, 123, 7);
            }
            else
            {
                Commands.CMD_setClothes(player, 8, 123, 7);
            }

           // Commands.CMD_setClothes(player, 8, 0, 0); 
            // Задержка в 3 секунды
            await Task.Delay(2000);

            if (characterData.Gender)
            {
                Commands.CMD_setClothes(player, 8, 151, 0);
            }
            else
            {
                Commands.CMD_setClothes(player, 8, 151, 0);
            }

            Trigger.ClientEvent(player, "startdiving");
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("Вы успешно поменяли балон с воздухом"), 5000);
        }
/*
        [Command("deleteobject")]
        public static void testa213213313(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;

            NeptuneEvo.Events.HeliCrash.Repository.Create();
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("Отправтесь к дайверу, что бы взять гидрокостюм и начать работу"), 5000);
          //  Trigger.ClientEvent(player, "createWaypoint", DiverPed.X, DiverPed.Y);
        }
        */
        public static void DiverSellerTake(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;
            
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("На карте появился маршрут до точки назначения"), 7000);
            Trigger.ClientEvent(player, "createWaypoint", JobJoinDiver.X, JobJoinDiver.Y);   
        }

        public static void DiverTake(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;
                
            Customization.ApplyCharacter(player);
            Commands.CMD_setClothes(player, 8, 151, 1111);

            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("На карте появился маршрут до точки назначения"), 7000);
            Trigger.ClientEvent(player, "createWaypoint", DiverPedSeller.X, DiverPedSeller.Y);   
        }
        
        [CustomEvent("server.waypoint.rb.clothes")]
        public static void WaypointoRB(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;

            Trigger.ClientEvent(player, "createWaypoint", RBShopClothes.X, RBShopClothes.Y);
        }
        
    

        public static void JoinJobDiver(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;
            
           // NeptuneEvo.Events.HeliCrash.Repository.JoinJobDiver(player);
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("Отправтесь к дайверу, что бы взять гидрокостюм и начать работу"), 5000);
          //  Trigger.ClientEvent(player, "createWaypoint", DiverPed.X, DiverPed.Y);
        }

    }
}
