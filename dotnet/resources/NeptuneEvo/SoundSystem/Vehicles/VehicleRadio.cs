using GTANetworkAPI;
using LinqToDB.Common;
using NeptuneEvo.Handles;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace NeptuneEvo.SoundSystem.Vehicles
{
    public class VehicleRadio : Script
    {
        private static readonly nLog Log = new nLog("VehicleRadio");

        [CustomEvent("server.vehicleRadio.open")]
        public static void Open(ExtPlayer player)
        {
            try
            {
                Vehicle vehicle = player.Vehicle;
                if (vehicle is null) return;

                if (vehicle.Class == 8 || vehicle.Class == 13 || vehicle.Class == 14 || vehicle.Class == 15 || vehicle.Class == 16 || vehicle.Class == 21)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У данного вида транспорта нет автозвука!", 3000);
                    return;
                }

                if (NAPI.Vehicle.GetVehicleDriver(player.Vehicle) != player)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны сидеть за водительским местом!", 3000);
                    return;
                }

                string soundId = vehicle.HasData("sound.id") ? vehicle.GetData<string>("sound.id") : ""; 
                Trigger.ClientEvent(player, "client.vehicleRadio.open", soundId);
            }
            catch(Exception ex) { Log.Write("Open: " + ex.ToString()); }
        }

        [CustomEvent("server.vehicleRadio.playOrPause")]
        public static void PlayOrPause(ExtPlayer player, string url, bool looped)
        {
            try
            {
                if (!player.IsTimeouted("vehicleRadio.playOrPause", 1) || !player.IsInVehicle || NAPI.Vehicle.GetVehicleDriver(player.Vehicle) != player || String.IsNullOrEmpty(url)) return;

                var sounds = SoundManager._sounds.Values.ToList();
                var currentSound = sounds.Find(x => x.Entity == player.Vehicle);

                if (currentSound is null || currentSound.Url != url)
                {
                    if (!player.IsTimeouted("vehicleRadio.play", 5))
                    {
                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Немного подождите...", 3000);
                        return;
                    }

                    if (currentSound != null && currentSound.Url != url)
                        SoundManager.DestroySound(currentSound.Id);

                    SoundManager.CreateSound(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, url, 100, looped);
                }
                else
                {
                    SoundManager.PauseSound(currentSound.Id, !currentSound.IsPausing);
                }
            }
            catch(Exception ex) { Log.Write("PlayOrPause: " + ex.ToString()); }
        }

        [CustomEvent("server.vehicleRadio.setLooped")]
        public static void SetLooped(ExtPlayer player, string soundId, bool state)
        {
            try
            {
                if (!player.IsTimeouted("vehicleRadio.setLooped", 1) || player.Vehicle is null || NAPI.Vehicle.GetVehicleDriver(player.Vehicle) != player) return;

                SoundManager.SetLooped(soundId, state);
            }
            catch (Exception ex) { Log.Write("SetLooped: " + ex.ToString()); }
        }

        [CustomEvent("server.vehicleRadio.volume.change")]
        public static void ChangeVolume(ExtPlayer player, string soundId, int volume)
        {
            try
            {
                if (!player.IsTimeouted("vehicleRadio.volume", 1) || player.Vehicle is null || NAPI.Vehicle.GetVehicleDriver(player.Vehicle) != player) return;

                SoundManager.SetVolumeSound(soundId, volume);
            }
            catch (Exception ex) { Log.Write("ChangeVolume: " + ex.ToString()); }
        }

        [ServerEvent(Event.VehicleDeath)]
        public static void OnDeathVehicle(Vehicle vehicle)
        {
            try
            {
                string soundId = string.Empty;
                if (vehicle.HasData("sound.id"))
                    soundId = vehicle.GetData<string>("sound.id");

                if (soundId.IsNullOrEmpty()) return;
                SoundManager.DestroySound(soundId);
            }
            catch (Exception ex) { Log.Write("OnDeathVehicle: " + ex.ToString()); }
        }
    }
}
