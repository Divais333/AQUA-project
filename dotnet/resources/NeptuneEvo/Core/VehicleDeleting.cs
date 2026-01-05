using GTANetworkAPI;
using NeptuneEvo.Character;
using NeptuneEvo.Fractions;
using NeptuneEvo.Handles;
using NeptuneEvo.Houses;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.VehicleData.LocalData.Models;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NeptuneEvo.Core
{
    public class VehicleDeleting : Script
    {
        #region Author
        // По поводу заказа
        // Discord / Telegramm - @merumond

        // Эти и другие системы можно купить в дискорде https://discord.gg/aCkVrm9TRe

        // Created by

        // ███╗░░░███╗███████╗██████╗░██╗░░░██╗███╗░░░███╗░█████╗░███╗░░██╗██████╗░
        // ████╗░████║██╔════╝██╔══██╗██║░░░██║████╗░████║██╔══██╗████╗░██║██╔══██╗
        // ██╔████╔██║█████╗░░██████╔╝██║░░░██║██╔████╔██║██║░░██║██╔██╗██║██║░░██║
        // ██║╚██╔╝██║██╔══╝░░██╔══██╗██║░░░██║██║╚██╔╝██║██║░░██║██║╚████║██║░░██║
        // ██║░╚═╝░██║███████╗██║░░██║╚██████╔╝██║░╚═╝░██║╚█████╔╝██║░╚███║██████╔╝
        // ╚═╝░░░░░╚═╝╚══════╝╚═╝░░╚═╝░╚═════╝░╚═╝░░░░░╚═╝░╚════╝░╚═╝░░╚══╝╚═════╝░
        #endregion

        private static readonly nLog Log = new nLog("VehicleDeleting");

        private static DateTime _lastDeleting = DateTime.Now;
        private static bool _isAlertSended = false;

        // Таймер удаления авто в минутах
        private static readonly int _timerInterval = 60;

        // За сколько минут предупредить игроков
        private static readonly int _alertTime = 1;

        // дистанция удаления
        private static readonly int _deletingDistance = 30;

        [ServerEvent(Event.ResourceStart)]
        public void OnStart()
        {
            try
            {
                // VehicleDeleting Timer deactivated - vehicles will not be auto-cleared every 30 minutes
                // Timers.Start(1000, () => Worker(), true);
                Log.Write("VehicleDeleting Timer disabled - vehicles will not be auto-cleared");
            }
            catch(Exception ex) { Log.Write("OnStart: " + ex.ToString()); }
        }

        [ServerEvent(Event.PlayerEnterVehicle)]
        public void OnEnterVehicle(ExtPlayer player, ExtVehicle vehicle, sbyte seat)
        {
            try
            {
                VehicleSeat vehicleSeat = (VehicleSeat)seat;
                if (vehicleSeat == VehicleSeat.Driver)
                {
                    if (player.HasData("_last.vehicle"))
                    {
                        var lastPlayerVehicle = player.GetData<ExtVehicle>("_last.vehicle");
                        if (lastPlayerVehicle != null && lastPlayerVehicle.HasData("_last.driver") && lastPlayerVehicle != vehicle)
                        {
                            var lastPlayerVehicleLastDriver = lastPlayerVehicle.GetData<ExtPlayer>("_last.driver");
                            if (lastPlayerVehicleLastDriver != null && lastPlayerVehicleLastDriver != player)
                                lastPlayerVehicleLastDriver.ResetData("_last.vehicle");

                            lastPlayerVehicle.ResetData("_last.driver");
                        }
                    }

                    player.SetData("_last.vehicle", vehicle);
                    vehicle.SetData("_last.driver", player);
                }
            }
            catch(Exception ex) { Log.Write("OnEnterVehicle: " + ex.ToString()); }
        }

        [Command("deleteallvehfrommap")]
        public static void Command_DeleteAllVehicles(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                var characterData = player.GetCharacterData();
                if (characterData.AdminLVL < 9) return;

                _lastDeleting = DateTime.Now.AddMinutes(_alertTime);
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Скоро все авто будут удалены!", 3000);
            }
            catch(Exception ex) { Log.Write("Command_DeleteAllVehicles: " + ex.ToString()); }
        }

        public static void Worker()
        {
            // Worker method disabled - no automatic vehicle clearing
            return;
            
            try
            {
                if (_lastDeleting > DateTime.Now)
                {
//                    Console.WriteLine("test 1");
                    if (_isAlertSended) return;

                    TimeSpan difference = _lastDeleting - DateTime.Now;
                    if (difference.Minutes < _alertTime)
                    {
                        NAPI.Chat.SendChatMessageToAll($"~o~[SERVER] Через {_alertTime} минуту с карты будут очищены все неактивные авто!");
                        _isAlertSended = true;
                    }
                }
                else
                {
                    _lastDeleting = DateTime.Now.AddMinutes(_timerInterval);
                    _isAlertSended = false;

                    var vehiclesPool = RAGE.Entities.Vehicles.All
                    .OfType<ExtVehicle>()
                    .ToList();
                    foreach (var vehicle in vehiclesPool)
                    {
                        if (vehicle.Dimension != 0) continue;

                        var occupants = NAPI.Vehicle.GetVehicleOccupants(vehicle).Cast<ExtPlayer>().ToList();
                        if (occupants.Count == 0)
                        {
                            if (vehicle.HasData("_last.driver"))
                            {
                                ExtPlayer lastDriver = vehicle.GetData<ExtPlayer>("_last.driver");
//                                Console.WriteLine($"{lastDriver.Position.DistanceTo(vehicle.Position)} | {lastDriver.CharacterData.ExteriorPos.DistanceTo(vehicle.Position)}");

                                if (lastDriver != null 
                                    && lastDriver.IsCharacterData() 
                                    && (lastDriver.Position.DistanceTo(vehicle.Position) < _deletingDistance || lastDriver.CharacterData.ExteriorPos.DistanceTo(vehicle.Position) < _deletingDistance)
                                ) continue;
                            }

                            DeleteVehicle(vehicle);
 //                           Console.WriteLine("Delete: " + vehicle.NumberPlate);
                        }
                    }

                    NAPI.Chat.SendChatMessageToAll($"~o~[SERVER] Все неактивные авто были удалены с карты!");
                }
            }
            catch(Exception ex) { Log.Write("Worker: " + ex.ToString()); }
        }

        public static void DeleteVehicle(ExtVehicle vehicle)
        {
            try
            {
                var vehicleLocalData = vehicle.GetVehicleLocalData();
                if (vehicleLocalData is null) 
                {
                    Log.Write($"[VehicleDeleting] Vehicle {vehicle?.NumberPlate} has no local data - skipping");
                    return;
                }

                Log.Write($"[VehicleDeleting] Processing vehicle {vehicleLocalData.NumberPlate} with access {vehicleLocalData.Access}");

                switch(vehicleLocalData.Access)
                {                    
                    case VehicleAccess.Organization:
                        var organizationData = Organizations.Manager.GetOrganizationData(vehicleLocalData.Fraction);
                        var orgVehicleData = organizationData.Vehicles.TryGetValue(vehicleLocalData.NumberPlate, out var vehicleData);
                        VehicleStreaming.DeleteVehicle(vehicle);
                        Organizations.Manager.SpawnOrganizationCar(vehicleLocalData.Fraction, vehicleLocalData.NumberPlate, vehicleData);
                        return;
                    case VehicleAccess.Fraction:
                        Configs.RespawnFractionCar(vehicle);
                        return;
                    case VehicleAccess.Admin:
                        // Admin vehicles should always be completely deleted
                        Log.Write($"[VehicleDeleting] Admin vehicle {vehicleLocalData.NumberPlate} completely deleted");
                        VehicleStreaming.DeleteVehicle(vehicle);
                        return;
                    case VehicleAccess.Personal:
                        var _vehicleData = VehicleManager.GetVehicleToNumber(vehicleLocalData.NumberPlate);
                        
                        // Check if vehicle has an owner (player-owned) or is admin-spawned (no owner)
                        if (_vehicleData != null && !string.IsNullOrEmpty(_vehicleData.Holder))
                        {
                            // Vehicle has an owner - try to move to garage
                            var house = HouseManager.GetHouse(_vehicleData.Holder);
                            if (house != null)
                            {
                                var garage = house.GetGarageData();
                                if (garage != null)
                                {
                                    // Move to garage - garage.SpawnCar will handle the respawn
                                    garage.DeleteCar(vehicleLocalData.NumberPlate, true);
                                    garage.SpawnCar(vehicleLocalData.NumberPlate);
                                    Log.Write($"[VehicleDeleting] Owned vehicle {vehicleLocalData.NumberPlate} moved to garage for owner {_vehicleData.Holder}");
                                    return; // Don't call VehicleStreaming.DeleteVehicle - garage handles it
                                }
                                else
                                {
                                    Log.Write($"[VehicleDeleting] Owned vehicle {vehicleLocalData.NumberPlate} deleted (no garage available)");
                                }
                            }
                            else
                            {
                                Log.Write($"[VehicleDeleting] Owned vehicle {vehicleLocalData.NumberPlate} deleted (no house found)");
                            }
                        }
                        else
                        {
                            // Vehicle has no owner or no database entry - completely delete it
                            Log.Write($"[VehicleDeleting] Admin-spawned vehicle {vehicleLocalData.NumberPlate} completely deleted (no owner)");
                        }
                        
                        // Only delete vehicles that couldn't be moved to garage or have no owner
                        VehicleStreaming.DeleteVehicle(vehicle);
                        return;
                    default:
                        VehicleStreaming.DeleteVehicle(vehicle);
                        return;
                }
            }
            catch(Exception ex) { Log.Write("DeleteVehicle: " + ex.ToString()); }
        } 
    }
}
