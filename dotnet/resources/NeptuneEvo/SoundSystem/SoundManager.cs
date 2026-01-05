using GTANetworkAPI;
using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using System.Threading;
using System.Linq;
using Redage.SDK;
using NeptuneEvo.Handles;
using NeptuneEvo.Character;
using NeptuneEvo.Fractions;

namespace NeptuneEvo.SoundSystem
{
    public class SoundManager : Script
    {
        private static readonly nLog Log = new nLog("SoundManager");
        private static int _lastId = 0;
        public static Dictionary<string, SoundModel> _sounds = new Dictionary<string, SoundModel>();
        private static Dictionary<ExtPlayer, DateTime> lastCommandUse = new Dictionary<ExtPlayer, DateTime>();

        [CustomEvent("LSPD1")]
        public static void Cmd(ExtPlayer player, bool looped = false)
        {

        var vehicle = player.Vehicle;
        var model = vehicle.Model;

        if (!IsVehicleSupportsMegaphone(model))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
            return;
        }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/LSPD1.mp3", 100, looped);
        }


        public static bool IsVehicleSupportsMegaphone(uint model)
        {
                List<uint> allowedVehicles = new List<uint>
                {
                    NAPI.Util.GetHashKey("brickade"),
                    NAPI.Util.GetHashKey("barracks"),
                    NAPI.Util.GetHashKey("barracks2"),
                    NAPI.Util.GetHashKey("barracks3"),
                    NAPI.Util.GetHashKey("insurgent2"),
                    NAPI.Util.GetHashKey("police"),
                    NAPI.Util.GetHashKey("police2"),
                    NAPI.Util.GetHashKey("police3"),
                    NAPI.Util.GetHashKey("riot"),
                    NAPI.Util.GetHashKey("polsvr"),
                    NAPI.Util.GetHashKey("poltahoe"),
                    NAPI.Util.GetHashKey("polcharger"),
                    NAPI.Util.GetHashKey("poltaurus"),
                    NAPI.Util.GetHashKey("polgallardo"),
                    NAPI.Util.GetHashKey("polexplorer"),
                    NAPI.Util.GetHashKey("sheriff"), 
                    NAPI.Util.GetHashKey("ambulance"),
                    NAPI.Util.GetHashKey("lguard"),
                    NAPI.Util.GetHashKey("pbus"),
                    //new
                    NAPI.Util.GetHashKey("g63k"),
                    NAPI.Util.GetHashKey("Tecnica"),
                    NAPI.Util.GetHashKey("s680guard22"),
                    NAPI.Util.GetHashKey("rrcullinan"),
                    NAPI.Util.GetHashKey("pgt322"),
                    NAPI.Util.GetHashKey("f90custom"),
                    NAPI.Util.GetHashKey("polp1"),
                    NAPI.Util.GetHashKey("polchiron"),
                    NAPI.Util.GetHashKey("polccx"),
                    NAPI.Util.GetHashKey("polamggtr"),
                    NAPI.Util.GetHashKey("g63amg6x6cop"),
                };

            return allowedVehicles.Contains(model);
        }


        [CustomEvent("LSPD2")]
        public static void Cmd1(ExtPlayer player, bool looped = false)
        {

        var vehicle = player.Vehicle;
        var model = vehicle.Model;

        if (!IsVehicleSupportsMegaphone(model))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
            return;
        }
            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/LSPD2.mp3", 100, looped);
        }

        [CustomEvent("LSPD3")]
        public static void Cmd3(ExtPlayer player, bool looped = false)
        {

        var vehicle = player.Vehicle;
        var model = vehicle.Model;

        if (!IsVehicleSupportsMegaphone(model))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
            return;
        }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/LSPD3.mp3", 100, looped);
        }

        [CustomEvent("LSPD4")]
        public static void Cmd4(ExtPlayer player, bool looped = false)
        {

        var vehicle = player.Vehicle;
        var model = vehicle.Model;

        if (!IsVehicleSupportsMegaphone(model))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
            return;
        }    
            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/LSPD4.mp3", 100, looped);
        }

        [CustomEvent("EMS1")]
        public static void Cmd5(ExtPlayer player, bool looped = false)
        {

        var vehicle = player.Vehicle;
        var model = vehicle.Model;

        if (!IsVehicleSupportsMegaphone(model))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
            return;
        }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/EMS.mp3", 100, looped);
        }

        [CustomEvent("FIB1")]
        public static void Cmd6(ExtPlayer player, bool looped = false)
        {

        var vehicle = player.Vehicle;
        var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/FIB.mp3", 100, looped);
        }

        [CustomEvent("FIB2")]
        public static void Cmd7(ExtPlayer player, bool looped = false)
        {
            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/FIB2.mp3", 100, looped);
        }

        [CustomEvent("FIB3")]
        public static void Cmd8(ExtPlayer player, bool looped = false)
        {
            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/FIB3.mp3", 100, looped);
        }

        [CustomEvent("FIB4")]
        public static void Cmd9(ExtPlayer player, bool looped = false)
        {
            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/FIB4.mp3", 100, looped);
        }

        [CustomEvent("GOV1")]
        public static void Cmd10(ExtPlayer player, bool looped = false)
        {
            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/GOV1.mp3", 100, looped);
        }

        [CustomEvent("GOV2")]
        public static void Cmd11(ExtPlayer player, bool looped = false)
        {
            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/GOV2.mp3", 100, looped);
        }

        [CustomEvent("GOV3")]
        public static void Cmd12(ExtPlayer player, bool looped = false)
        {

        var vehicle = player.Vehicle;
        var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/GOV3.mp3", 100, looped);
        }

        [CustomEvent("GOV4")]
        public static void Cmd13(ExtPlayer player, bool looped = false)
        {

            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/GOV4.mp3", 100, looped);
        }

        [CustomEvent("SANG1")]
        public static void Cmd14(ExtPlayer player, bool looped = false)
        {

            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/SANG1.mp3", 100, looped);
        }

        [CustomEvent("SANG2")]
        public static void Cmd15(ExtPlayer player, bool looped = false)
        {
            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/SANG2.mp3", 100, looped);
        }

        [CustomEvent("SANG3")]
        public static void Cmd16(ExtPlayer player, bool looped = false)
        {

            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/SANG3.mp3", 100, looped);
        }

        [CustomEvent("SANG4")]
        public static void Cmd17(ExtPlayer player, bool looped = false)
        {

            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/SANG4.mp3", 100, looped);
        }

        [CustomEvent("LSSD1")]
        public static void Cmd18(ExtPlayer player, bool looped = false)
        {

            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }
            
            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/LSSD1.mp3", 100, looped);
        }

        [CustomEvent("LSSD2")]
        public static void Cmd19(ExtPlayer player, bool looped = false)
        {

            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/LSSD2.mp3", 100, looped);
        }

        [CustomEvent("LSSD3")]
        public static void Cmd20(ExtPlayer player, bool looped = false)
        {

            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/LSSD3.mp3", 100, looped);
        }

        [CustomEvent("LSSD4")]
        public static void Cmd21(ExtPlayer player, bool looped = false)
        {

            var vehicle = player.Vehicle;
            var model = vehicle.Model;

            if (!IsVehicleSupportsMegaphone(model))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Эта машина не поддерживает мегафон", 3000);
                return;
            }

            if (!Police.ProverkaNaTransport(player)) return;

            if (lastCommandUse.ContainsKey(player) && (DateTime.Now - lastCommandUse[player]).TotalSeconds < 10)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Слишком часто", 3000);
                return;
            }

            lastCommandUse[player] = DateTime.Now;
            if (!player.IsInVehicle) return;

            CreateSoundMegafon(player.Vehicle, EntityType.Vehicle, SoundType.VehicleAudio, "./assets/sounds/LSSD4.mp3", 100, looped);
        }

        [ServerEvent(Event.ResourceStart)]
        public static void OnStart()
        {
            try
            {
                /*var thread = new Thread(new ParameterizedThreadStart((obj) =>
                {
                    Timers.Start(1000, () => Interval());
                }));
                thread.IsBackground = true;
                thread.Start();    */
            }
            catch(Exception ex) { Log.Write("OnStart: " + ex.ToString()); }
        }

        [ServerEvent(Event.PlayerConnected)]
        public static void OnJoin(ExtPlayer player)
        {
            try
            {
                Vehicles.VehicleRadioList.Init(player);
                _sounds.ToList().ForEach(sound => InitSound(player, sound.Value));
            }
            catch(Exception ex) { Log.Write("OnJoin: " + ex.ToString()); }
        }

        private static void Interval()
        {
            try
            {
                foreach (var item in _sounds)
                {
                    string id = item.Key;
                    SoundModel audio = item.Value;

                    if (audio.IsPausing) continue;
                    audio.StartOffset += 1000;
                }
            }
            catch (Exception ex) { Log.Write("Interval: " + ex.ToString()); }
        }

        public static void CreateSound(Entity entity, EntityType type, SoundType soundType, string url, int volume, bool isLooped)
        {
            try
            {
                var sound = new SoundModel();
                sound.Id = $"{type.ToString().ToLower()}_{_lastId}";
                sound.Entity = entity;
                sound.EntityType = type;
                sound.Distance = 15;
                sound.Url = url;
                sound.Volume = volume;
                sound.Looped = isLooped;
                sound.StartOffset = 0;
                sound.SoundType = soundType.ToString();
                sound.Start = DateTime.Now;

                _lastId++;

                entity.SetData("sound.id", sound.Id);

                _sounds.TryAdd(sound.Id, sound);
                Trigger.ClientEventForAll("client.soundManager.create3d", entity, JsonConvert.SerializeObject(sound));
            }
            catch(Exception ex) { Log.Write("CreateSound: " + ex.ToString()); }
        }

        public static void CreateSoundMegafon(Entity entity, EntityType type, SoundType soundType, string url, int volume, bool isLooped)
        {
            try
            {
                var sound = new SoundModel();
                sound.Id = $"{type.ToString().ToLower()}_{_lastId}";
                sound.Entity = entity;
                sound.EntityType = type;
                sound.Distance = 150;
                sound.Url = url;
                sound.Volume = volume;
                sound.Looped = isLooped;
                sound.StartOffset = 0;
                sound.SoundType = soundType.ToString();
                sound.Start = DateTime.Now;

                _lastId++;

                entity.SetData("sound.id", sound.Id);

                _sounds.TryAdd(sound.Id, sound);
                Trigger.ClientEventForAll("client.soundManager.create3d", entity, JsonConvert.SerializeObject(sound));
            }
            catch (Exception ex) { Log.Write("CreateSound: " + ex.ToString()); }
        }

        [CustomEvent("server.soundManager.tryStop")]
        public static void Event_TryToStop(ExtPlayer player, string soundId) => DestroySound(soundId);

        public static void DestroySound(string soundId)
        {
            try
            {
                if (!_sounds.TryGetValue(soundId, out var sound)) return;

                if (sound.Entity != null)
                    sound.Entity.ResetData("sound.id");

                Trigger.ClientEventForAll("client.soundManager.stop3d", soundId);
                _sounds.Remove(soundId);
            }
            catch(Exception ex) { Log.Write("DestroySound: " + ex.ToString()); }
        }

        public static void PauseSound(string soundId, bool state)
        {
            try
            {
                if (!_sounds.TryGetValue(soundId, out var sound)) return;

                sound.IsPausing = state;
                Trigger.ClientEventForAll("client.soundManager.pause3d", soundId, state);
            }
            catch(Exception ex) { Log.Write("PauseSound: " + ex.ToString()); }
        }

        public static void SetVolumeSound(string soundId, int volume)
        {
            try
            {
                if (volume < 0 || volume > 100 || !_sounds.TryGetValue(soundId, out var sound)) return;

                sound.Volume = volume;
                Trigger.ClientEventForAll("client.soundManager.volume3d.change", soundId, volume);
            }
            catch(Exception ex) { Log.Write("SetVolumeSound: " + ex.ToString()); }
        }

        public static void SetLooped(string soundId, bool state)
        {
            try
            {
                if (!_sounds.TryGetValue(soundId, out var sound)) return;

                sound.Looped = state;
                Trigger.ClientEventForAll("client.soundManager.loop3d", soundId, state);
            }
            catch (Exception ex) { Log.Write("PauseSound: " + ex.ToString()); }
        }

        public static void InitSound(ExtPlayer player, SoundModel model) => Trigger.ClientEvent(player, "client.soundManager.create3d", model.Entity, JsonConvert.SerializeObject(new SoundModel()
        {
            Distance = model.Distance,
            Entity = model.Entity,
            EntityType = model.EntityType,
            Id = model.Id,
            IsPausing = model.IsPausing,
            Looped = model.Looped,
            SoundType = model.SoundType,   
            StartOffset = (int)Math.Floor((decimal)(DateTime.Now - model.Start).TotalSeconds),
            Url = model.Url,
            Volume = model.Volume,
        }));

        [ServerEvent(Event.EntityDeleted)]
        public static void OnEntityDelete(Entity entity)
        {
            try
            {
                if (!entity.HasData("sound.id")) return;

                string soundId = entity.GetData<string>("sound.id");
                DestroySound(soundId);
            }
            catch (Exception ex) { Log.Write("OnEntityDelete: " + ex.ToString()); }
        }
    }

    public enum SoundType
    {
        Ambient = 1,
        VehicleAudio = 2,
        Ped = 3,
        Animation = 4,
    }
}
