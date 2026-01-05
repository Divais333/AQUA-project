using GTANetworkAPI;
using NeptuneEvo.Handles;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using Newtonsoft.Json;
using Redage.SDK;
using System;

namespace NeptuneEvo.Core
{
    class BasicSync : Script
    {
        private static readonly nLog Log = new nLog("Core.BasicSync");
        [CustomEvent("invisible")]
        public static void SetInvisible(ExtPlayer player, bool toggle)
        {
            try
            {
                var accountData = player.GetAccountData();
                if (accountData == null) 
                    return;

                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;

                 if (characterData.AdminLVL == 0 && accountData.VipLvl != 5 || !characterData.IsAdminAuthenticated) return;
                player.Transparency = (toggle) ? 0 : 255;
                if (toggle)
                {
                    player.SetSharedData("INVISIBLE", true);
                    Trigger.ClientEvent(player, "SetINVISIBLE", true);
                    Sounds.PlayPlayer3d(player, $"sounds/teleportenter.mp3", new SoundData
                    {
                        looped = false,
                        loop = false,
                        fade = 1000, 
                        volume = 0.25
                    });
                }
                else
                {
                    Sounds.PlayPlayer3d(player, $"sounds/teleportexit.mp3", new SoundData
                    {
                        looped = false,
                        loop = false,
                        fade = 1000,
                        volume = 0.25
                    });
                    player.ResetSharedData("INVISIBLE");
                    Trigger.ClientEvent(player, "SetINVISIBLE", false);
                }
                var adminConfig = characterData.ConfigData.AdminOption;
                adminConfig.Invisible = toggle;
            }
            catch (Exception e)
            {
                Log.Write($"SetInvisible Exception: {e.ToString()}");
            }
        }

        public static bool GetInvisible(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return false;

                var adminConfig = characterData.ConfigData.AdminOption;
                return adminConfig.Invisible;
            }
            catch (Exception e)
            {
                Log.Write($"GetInvisible Exception: {e.ToString()}");
                return false;
            }
        }
    }
}
