using System;
using System.Collections.Generic;
using System.Linq;
using GTANetworkAPI;
using Localization;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using NeptuneEvo.Core;
using NeptuneEvo.Fractions.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using NeptuneEvo.Table.Models;
using Newtonsoft.Json;
using Redage.SDK;

namespace NeptuneEvo.Fractions.Table.Clothes
{
    public class Repository
    {
        public static void ClothesLoad(ExtPlayer player)
        {
            if (!player.IsFractionAccess(RankToAccess.ClothesEdit)) return;
            
            var fractionData = player.GetFractionData();
            if (fractionData == null) 
                return;

            var clothesList = new List<List<object>>();
            
            foreach (var fractionSet in FractionClothingSets.FractionSets[(Models.Fractions) fractionData.Id][true])
            {
                if (clothesList.Any(f => Convert.ToBoolean(f[0]) == true && f[1].ToString() == fractionSet.SetName))
                    continue;
                
                var clothes = new List<object>();
                
                clothes.Add(true);
                clothes.Add(fractionSet.SetName);
                clothes.Add(fractionSet.Rank);
                //clothes.Add(fractionSet.ClothingIndex);
                
                clothesList.Add(clothes);
            }

            foreach (var fractionSet in FractionClothingSets.FractionSets[(Models.Fractions) fractionData.Id][false])
            {
                if (clothesList.Any(f => Convert.ToBoolean(f[0]) == false && f[1].ToString() == fractionSet.SetName))
                    continue;
                
                var clothes = new List<object>();

                clothes.Add(false);
                clothes.Add(fractionSet.SetName);
                clothes.Add(fractionSet.Rank);
                //clothes.Add(fractionSet.ClothingIndex);
                
                clothesList.Add(clothes);
            }

            Trigger.ClientEvent(player, "client.frac.main.clothes", JsonConvert.SerializeObject(clothesList));
        }

        public static void ClothesUpdate(ExtPlayer player, string oldName, string newName, int rank, bool gender)
        {
            try
            {
                
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var fractionData = player.GetFractionData();
                if (fractionData == null) 
                    return;

                if (characterData.AdminLVL < 5)
                {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("У вас недостаточно прав"), 3000);
                return;
                }

                if (!player.IsFractionAccess(RankToAccess.ClothesEdit)) return;
                
                if (!FractionClothingSets.FractionMainCloakrooms.ContainsKey(fractionData.Id) && !FractionClothingSets.FractionSecondCloakrooms.ContainsKey(fractionData.Id))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouCantEditForm), 3000);
                    return;
                }

                var fracId = fractionData.Id;
                if (fracId == 0) return;

                newName = Main.BlockSymbols(newName);
                
                if (FractionClothingSets.FractionMainCloakrooms.ContainsKey(fracId) && player.Position.DistanceTo(FractionClothingSets.FractionMainCloakrooms[fracId]) < 10 || FractionClothingSets.FractionSecondCloakrooms.ContainsKey(fracId) && player.Position.DistanceTo(FractionClothingSets.FractionSecondCloakrooms[fracId]) < 10)
                {

                    if (FractionClothingSets.FractionSets.ContainsKey((Models.Fractions)fractionData.Id) &&
                        FractionClothingSets.FractionSets[(Models.Fractions)fractionData.Id].ContainsKey(gender))
                    {
                        if (!oldName.Equals(newName))
                        {
                            var fractionSets =
                                FractionClothingSets.FractionSets[(Models.Fractions)fractionData.Id][gender];
                            
                            if (fractionSets.Any(f => f.SetName.Equals(newName)))
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, gender ? LangFunc.GetText(LangType.Ru, DataName.ThisNameMaleFormUsed) : LangFunc.GetText(LangType.Ru, DataName.ThisNameFemaleFormUsed), 3000);
                                return;
                            }

                            foreach (var fractionSet in fractionSets
                                .Where(f => f.SetName.Equals(oldName)))
                            {
                                fractionSet.SetName = newName;
                                fractionSet.Rank = rank;
                            }
                            
                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucEditFormName), 5000);

                        }
                        
                        sessionData.TempClothingData.NewName = newName;
                        sessionData.TempClothingData.Gender = gender;
                    
                        Trigger.Dimension(player, 10);

                        if (gender != characterData.Gender)
                            player.setSkin((gender) ? PedHash.FreemodeMale01 : PedHash.FreemodeFemale01);

                        FractionClothingSets.SetPlayerFactionClothingSet(player, fracId, newName, gender, isDutySet: false);
                        sessionData.WorkData.OnDuty = false;
                        sessionData.WorkData.OnDutyName = String.Empty;  
                        //player.ClearAccessories();

                        var realClothes = new List<string>();
                        var clothesPriceList = FractionClothingSets.FractionAvailableSets[gender][(Models.Fractions) fracId].ToList();
                        var dataJson = new Dictionary<string, List<List<object>>>();
                        
                        foreach (var components in clothesPriceList)
                        {
                            var name = components.Key.ToString();
                            var clothesData = new List<List<object>>();
                            foreach (var componentData in components.Value)
                            {
                                clothesData.Add(new List<object>
                                {
                                    componentData.DrawableId,
                                    componentData.Textures
                                }); 
                            }

                            dataJson[name] = clothesData;
                            realClothes.Add(name);
                        }
                        
                        Trigger.ClientEvent(player, "client.shop.open", "clothes", characterData.Gender, JsonConvert.SerializeObject(realClothes), JsonConvert.SerializeObject(dataJson), 2);
                        return;
                    }
                }
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFar), 3000);
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }

        private static Dictionary<ClothesComponent, int> ClothesComponentToSlot = new Dictionary<ClothesComponent, int>()
        {
            { ClothesComponent.Hat, 0 },//
            { ClothesComponent.Torsos, 12 },//
            { ClothesComponent.Legs, 9 },//
            { ClothesComponent.Shoes, 13 },//
            { ClothesComponent.Accessories, 4 },//
            { ClothesComponent.BodyArmors, 7 },//
            { ClothesComponent.Tops, 5 },//
            { ClothesComponent.Undershort, 6 },//
            { ClothesComponent.Masks, 1 },//
            { ClothesComponent.Ears, 2 },//
            { ClothesComponent.Watches, 11 },//
            { ClothesComponent.Glasses, 3 },///
            { ClothesComponent.Bugs, 8 },//
            { ClothesComponent.Bracelets, 10 },//
        };

public static void EditClothingSet(ExtPlayer player, string name, int id, int texture)
{
    try
    {
        if (!player.IsFractionAccess(RankToAccess.ClothesEdit)) return;
        Console.WriteLine($"{name} - {id} - {texture}");
        
        var sessionData = player.GetSessionData();
        if (sessionData == null) return;
        
        var characterData = player.GetCharacterData();
        if (characterData == null) return;
        
        var memberFractionData = player.GetFractionMemberData();
        if (memberFractionData == null) return;
        
        var fractionData = Manager.GetFractionData(memberFractionData.Id);
        if (fractionData == null) return;
        
        if (!FractionClothingSets.FractionMainCloakrooms.ContainsKey(fractionData.Id) && !FractionClothingSets.FractionSecondCloakrooms.ContainsKey(fractionData.Id))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouCantEditForm), 3000);
            return;
        }

        int fraction = fractionData.Id;
        if (fraction == 0) return;
        
        if (FractionClothingSets.FractionMainCloakrooms.ContainsKey(fraction) && player.Position.DistanceTo(FractionClothingSets.FractionMainCloakrooms[fraction]) < 10 || FractionClothingSets.FractionSecondCloakrooms.ContainsKey(fraction) && player.Position.DistanceTo(FractionClothingSets.FractionSecondCloakrooms[fraction]) < 10)
        {
            var dictionary = (ClothesComponent)Enum.Parse(typeof(ClothesComponent), name);
            bool gender = sessionData.TempClothingData.Gender;
            string setName = sessionData.TempClothingData.NewName;

            var availableSet = FractionClothingSetsData.AvailableSets
                .FirstOrDefault(f =>
                    f.Gender == Convert.ToByte(gender) && f.Fraction == (Models.Fractions)fractionData.Id && f.Component == dictionary && f.Variation == id && f.Color == texture);

            if (availableSet != null)
            {
                string Data = $"{id}_{texture}_{gender}";

                // Проверяем, нужно ли добавлять _deleteOnDrop
              //  if (/* условие для добавления _deleteOnDrop, если необходимо */)
             //   {
                    Data += "_deleteOnDrop";
              //  }

                int slotId = ClothesComponentToSlot[dictionary];

                if (slotId == -1 || Chars.Repository.isFreeSlots(player, Chars.Repository.AccessoriesInfo[slotId]) != 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantEditThisForm), 3000);
                    return;
                }

                Chars.Repository.ChangeAccessoriesItem(player, slotId, Data);
                
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucEditForm), 8000);
                
                return;
            }
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantEditThisForm), 3000);
            return;
        }
        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFar), 3000);
    }
    catch (Exception e)
    {
        Debugs.Repository.Exception(e);
    }
}
    }
}
    
