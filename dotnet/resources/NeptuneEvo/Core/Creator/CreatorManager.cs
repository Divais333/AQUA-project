using Database;
using GTANetworkAPI;
using Localization;
using NeptuneEvo.Accounts;
using NeptuneEvo.Character;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Core.Creator.Classes;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using NeptuneEvo.Players.Models;
using Newtonsoft.Json;
using Org.BouncyCastle.Bcpg.Sig;
using Redage.SDK;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CreatorClothesData = NeptuneEvo.Core.Creator.Classes.ClothesData;
using ServerClothesData = NeptuneEvo.Chars.ClothesData;
using ServerClothesDict = System.Collections.Concurrent.ConcurrentDictionary<int, NeptuneEvo.Chars.ClothesData>;

namespace NeptuneEvo.Core.Creator
{
    public class CreatorManager
    {
        private static readonly nLog Log = new nLog(nameof(CreatorManager));

        [CustomEvent("server.creator.ready")]
        public static void OnCreate(ExtPlayer player, int slot, string name, string surname, int genderId, int mother, int father, float similarity, 
            float skinSimilarity, int hair, int hairColor1, int hairColor2, int eyeColor, string jsonOverlay, string jsonFaceFeatureParams, string jsonClothes)
        {
            Trigger.SetTask(async () =>
            {
                try
                {
                    var accountData = player.GetAccountData();
                    if (accountData == null)
                        return;

                    var sessionData = player.GetSessionData();
                    if (sessionData == null)
                        return;

                    var isChanging = sessionData.CreatorData.Changed;

                    var custom = player.GetCustomization();
                    var isMale = genderId == 0;

                    var clothesData = JsonConvert.DeserializeObject<Dictionary<string, CreatorClothesData>>(jsonClothes)
                                      ?? new Dictionary<string, CreatorClothesData>();

                    foreach (var requiredSlot in new[] { "tops", "legs", "shoes" })
                    {
                        if (!clothesData.TryGetValue(requiredSlot, out var slotData) || slotData == null || slotData.Drawable < 0)
                        {
                            NAPI.Task.Run(() =>
                            {
                                if (player == null || !player.Exists) return;
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Пожалуйста, выберите {requiredSlot} в редакторе персонажа.", 4000);
                            });
                            return;
                        }
                    }

                    if (!isChanging)
                    {

                        if (accountData.Chars[slot] != -1)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Слот занят!", 3000);
                            return;
                        }

                        int result = await Character.Create.Repository.Create(player, name, surname, isMale);
                        if (result == -1) return;

                        accountData.Chars[slot] = result;
                        Main.Usernames[accountData.Login] = accountData.Chars;

                        if (custom == null)
                            custom = new PlayerCustomization();
                    }

                    if (custom == null)
                        custom = new PlayerCustomization();

                    var characterData = player.GetCharacterData();

                    custom.Gender = characterData.Gender ? 1 : 0;

                    bool genderChanged = !(isChanging && sessionData.CreatorData.IsCreate && characterData.Gender == isMale);

                    characterData.Gender = isMale;

                    custom.Parents.Father = father;
                    custom.Parents.Mother = mother;

                    custom.Parents.Similarity = similarity;
                    custom.Parents.SkinSimilarity = skinSimilarity;

                    var feature_data = JsonConvert.DeserializeObject<float[]>(jsonFaceFeatureParams);
                    custom.Features = feature_data;

                    var overlays = JsonConvert.DeserializeObject<List<OverlayData>>(jsonOverlay);
                    custom.Appearance = overlays.Select(x => new AppearanceItem(x.Index, x.Opacity, x.Color1)).ToArray();

                    custom.Hair.Hair = hair;
                    custom.Hair.Color = hairColor1;
                    custom.Hair.HighlightColor = hairColor2;

                    custom.EyeColor = eyeColor;

                    if (!genderChanged && isChanging)
                        custom.Tattoos = sessionData.CreatorData.Tattoos;

                    player.SetCustomization(custom);

                    NAPI.Task.Run(() =>
                    {
                        Trigger.ClientEvent(player, "client.charStore.Gender", isMale);

                        player.SetDefaultSkin();

                        if (genderChanged)
                        {
                            if (isChanging)
                                Chars.Repository.RemoveAllClothes(player);

                            // Ensure clothes data is initialized before usage
                            Chars.ClothesComponents.EnsureInitialized();

                            if (!Chars.ClothesComponents.ClothesComponentData.TryGetValue(isMale, out var genderComponents))
                            {
                                Log.Write($"OnCreate: Missing ClothesComponentData for gender {isMale}");
                            }
                            else
                            {
                                var equippedSlots = new HashSet<int>();

                                foreach (var item in clothesData)
                                {
                                    if (item.Value == null) continue;
                                    if (item.Value.Drawable == -1) continue;

                                    var slotId = -1;
                                    var clothId = -1;
                                    ServerClothesData clothData = null;

                                    switch (item.Key)
                                    {
                                        case "tops":
                                            if (!genderComponents.TryGetValue(Chars.ClothesComponent.Tops, out var topsDict))
                                            {
                                                Log.Write("OnCreate: Missing Tops data in ClothesComponentData");
                                                continue;
                                            }

                                            if (!TryResolveClothesId(topsDict, item.Value.Drawable, out clothId, out clothData))
                                            {
                                                Log.Write($"OnCreate: Top drawable {item.Value.Drawable} not found for gender {isMale}");
                                                continue;
                                            }

                                            slotId = Chars.ClothesComponents.IsTopDown(clothData) ? 6 : 5;
                                            break;

                                        case "legs":
                                            if (!genderComponents.TryGetValue(Chars.ClothesComponent.Legs, out var legsDict))
                                            {
                                                Log.Write("OnCreate: Missing Legs data in ClothesComponentData");
                                                continue;
                                            }

                                            if (!TryResolveClothesId(legsDict, item.Value.Drawable, out clothId, out clothData))
                                            {
                                                Log.Write($"OnCreate: Leg drawable {item.Value.Drawable} not found for gender {isMale}");
                                                continue;
                                            }

                                            slotId = 9;
                                            break;

                                        case "shoes":
                                            if (!genderComponents.TryGetValue(Chars.ClothesComponent.Shoes, out var shoesDict))
                                            {
                                                Log.Write("OnCreate: Missing Shoes data in ClothesComponentData");
                                                continue;
                                            }

                                            if (!TryResolveClothesId(shoesDict, item.Value.Drawable, out clothId, out clothData))
                                            {
                                                Log.Write($"OnCreate: Shoe drawable {item.Value.Drawable} not found for gender {isMale}");
                                                continue;
                                            }

                                            slotId = 13;
                                            break;

                                        default:
                                            continue;
                                    }

                                    if (slotId == -1 || clothId == -1 || clothData == null)
                                        continue;

                                    var texture = item.Value.Texture;
                                    if (clothData.Textures != null && !clothData.Textures.Contains(texture))
                                        texture = clothData.Textures.Count > 0 ? clothData.Textures[0] : 0;

                                    if (!Chars.Repository.ChangeAccessoriesItem(player, slotId, $"{clothId}_{texture}_{characterData.Gender}"))
                                        continue;

                                    equippedSlots.Add(slotId);
                                }

                                foreach (var slot in equippedSlots)
                                    Chars.Repository.AccessoriesUse(player, slot, true, gender: isMale);

                                if (equippedSlots.Count > 0)
                                    Chars.ClothesComponents.UpdateClothes(player);
                            }
                        }

                        Trigger.ClientEvent(player, "client.creator.close");

                        if (!isChanging)
                        {
                            sessionData.LoggedIn = true;
                            Main.HelloText(player);

                            Trigger.SendToAdmins(1, LangFunc.GetText(LangType.Ru, DataName.NewChar, player.Name, player.Value));

                            Trigger.ClientEvent(player, "client:OnOpenHelpMenu");
                            characterData.SpawnPos = Customization.GetSpawnPos();
                        }
                        else
                            characterData.SpawnPos = new Vector3(-804.9164, -1363.3762, 5.1783442);

                        Main.ClientEvent_Spawn(player, "last");
                    });


                    sessionData.CreatorData = new CreatorData();


                    if (!isChanging)
                    {
                        Customization.InsertCustomization(player);
                    }
                    else
                    {

                        await using var db = new ServerBD("MainDB");//В отдельном потоке

                        await Customization.SaveCharacter(db, player, characterData.UUID, UpdateCreate: true);
                    }
                }
                catch (Exception ex) { Log.Write("OnCreate: " + ex.ToString()); }
            });
        }

        private static bool TryResolveClothesId(ServerClothesDict dict, int variation, out int clothId, out ServerClothesData data)
        {
            if (dict.TryGetValue(variation, out data))
            {
                clothId = variation;
                return true;
            }

            var match = dict.FirstOrDefault(k => k.Value != null && k.Value.Variation == variation);
            if (match.Value != null)
            {
                clothId = match.Key;
                data = match.Value;
                return true;
            }

            clothId = -1;
            data = null;
            return false;
        }
    }
}
