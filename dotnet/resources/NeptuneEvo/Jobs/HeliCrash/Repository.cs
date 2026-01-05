using System;
using System.Collections.Generic;
using System.Linq;
using GTANetworkAPI;
using Localization;
using NeptuneEvo.Character;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core;
using NeptuneEvo.Events.HeliCrash.Models;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using NeptuneEvo.Players.Models;
using Newtonsoft.Json;
using Redage.SDK;
using System.Threading.Tasks;
using System.Timers;


namespace NeptuneEvo.Events.HeliCrash
{
    public class Repository
    {
        Vector3 diverzone = new Vector3(-918.9624f, 6696.71f, -37.771896f);
        public static void OnResourceStart()
        {
            /*foreach (var heliCord in Cords)
            {
                NAPI.Object.CreateObject(_heliHash, heliCord.HeliPosition, heliCord.HeliRotation, dimension: 0);
                
                for (var i = 0; i < heliCord.BoxPositions.Length; i++)
                {
                    NAPI.Object.CreateObject(_boxHash, heliCord.BoxPositions[i], heliCord.BoxRotations[i],
                        dimension: 0);
                    
                }
            }*/
       //     Create();

            NAPI.Task.Run(() =>
            {
                try
                {
                    Create(); // Вызов метода Create() каждые 30 минут
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error Create: {ex.Message}");
                }
            });

            StartCreateScheduler();
        }

        private static Timer createTimer;

        public static void StartCreateScheduler()
        {
            // Инициализация таймера с интервалом 30 минут (1800000 миллисекунд)
            createTimer = new Timer(1800000);
            createTimer.Elapsed += OnCreateTimerElapsed;
            createTimer.AutoReset = true;
            createTimer.Enabled = true;

            Console.WriteLine("Create Scheduler started, will run every 30 minutes.");
        }

        private static void OnCreateTimerElapsed(object sender, ElapsedEventArgs e)
        {
            NAPI.Task.Run(() =>
            {
                try
                {
                    Create(); // Вызов метода Create() каждые 30 минут
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при вызове Create: {ex.Message}");
                }
            });
        }
        
      //  private static uint _heliHash = NAPI.Util.GetHashKey("");
        private static uint _boxHash = NAPI.Util.GetHashKey("ex_prop_crate_closed_bc");

        private static int _startBlockHour = 12;
        private static int MaxHealth = 1000;
        public static bool hasSpawned = false; // Добавьте это в начало вашего класса

        
        private static Dictionary<HeliType, int> HeliChances = new Dictionary<HeliType, int>()
        {
            {HeliType.Medical, 60},
            {HeliType.Army, 40}
        };

        private static Dictionary<HeliType, string> HeliDisplayName = new Dictionary<HeliType, string>()
        {
            {HeliType.Medical, "спасательный"},
            {HeliType.Army, "военный"}
        };

        private static List<HeliCords> Cords = new List<HeliCords>()
        {
            new HeliCords("Pacific Bluffs", new Vector3(-924.79504, 6696.0977, -37.22035), new Vector3(-4.92, 12.4, -0.87),
                new Vector3[]
                {
                    new Vector3(-918.9624, 6696.71, -37.771896),
                    new Vector3(-920.61993, 6706.016, -40.0176),
                    new Vector3(-937.1093, 6707.9995, -41.253277),
                    new Vector3(-879.88385, 6798.1846, -51.585495),
                    new Vector3(-874.8428, 6811.8984, -48.267757),
                    new Vector3(-860.6449, 6789.3916, -46.65133),
                    new Vector3(-990.27905, 6516.4316, -37.50034),
                    new Vector3(-997.6089, 6533.751, -33.742466),
                    new Vector3(-981.46497, 6531.152, -34.693485),
                    new Vector3(-816.8623, 6722.072, -40.617916),
                    new Vector3(-840.8206, 6738.4214, -36.98974),
                    new Vector3(-826.082, 6712.8667, -37.32657),
                    new Vector3(-1014.56134, 6885.3228, -152.68846),
                    new Vector3(-1040.8594, 6842.36, -149.7103),
                    new Vector3(-1052.2014, 6855.143, -148.35135),

                    new Vector3(-1090.3602, 6497.721, -33.561546),
                    new Vector3(-1051.6628, 6486.0024, -30.686384),
                    new Vector3(-1055.6528, 6500.8403, -33.446693),

                    new Vector3(-875.12067, 6417.2803, -26.074623),
                    new Vector3(-864.25195, 6437.8833, -22.415802),
                    new Vector3(-882.4705, 6460.723, -16.107288),

                    new Vector3(-914.1272, 6666.6177, -31.558062),
                    new Vector3(-899.3483, 6648.044, -31.13249),
                    new Vector3(-925.1082, 6651.97, -35.63607),
                    // -826.082, 6712.8667, -37.32657
                },
                new Vector3[]
                {
                    new Vector3(12.65, 4.25, -93.45),
                    new Vector3(-12.12, 8.13, -2.49),
                    new Vector3(-11.45, -4.20, 81.36),
                    new Vector3(12.65, 4.25, -93.45),
                    new Vector3(-12.12, 8.13, -2.49),
                    new Vector3(-11.45, -4.20, 81.36),
                    new Vector3(16.74, -11.78, -93.66),
                    new Vector3(4.18, 1.33, 30.52),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                    new Vector3(-4.22, 11.08, 18.37),
                }
            ),
        };
        
        /// <summary>
        /// 
        /// </summary>
        
        private static ExtObject _heliObj;
        private static HeliType _heliType;
        private static HeliCords _heliCords;
        private static List<HeliBox> HeliBoxs = new List<HeliBox>();
        private static List<string> TimersList = new List<string>();
    //    private static string MainTimer = String.Empty;
        
        
        private static HeliType GetRandomHeliType()
        {
            try
            {
                var maxCount = 0;
                foreach (var key in HeliChances.Keys)
                    maxCount += HeliChances[key] * 1000;
                
                var rand = new Random();
                var count = rand.Next(0, maxCount);
                
                
                maxCount = 0;
                foreach (var key in HeliChances.Keys)
                {
                    maxCount += HeliChances[key] * 1000;
                    
                    if (maxCount >= count)
                        return key;

                }
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }

            return HeliType.Medical;
        }
    

        [Command("testsadadfgwwee")]
        public static void StartWorkDiver(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;

            Repository repo = new Repository(); 
            var diverzone = repo.diverzone; 

           // if (!hasSpawned) // Если объекты еще не созданы
         //   {
               // NeptuneEvo.Events.HeliCrash.Repository.Create();
              //  hasSpawned = true; 
         //   }

            foreach (var heliBox in HeliBoxs)
            {
                var position = heliBox.Obj.Position; 
                //Trigger.ClientEvent(player, "createMarkerAndColshape", position.X, position.Y, position.Z);
                Trigger.ClientEvent(player, "createSpriteAtPosition", position.X, position.Y, position.Z);
                Trigger.ClientEvent(player, "createWaypoint", position.X, position.Y);
                Trigger.ClientEvent(player, "client.diverzone.create", diverzone, 300, 1);
            }
        }



        public static void WayPointDiver(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;
    
            foreach (var heliBox in HeliBoxs)
            {
                var position = heliBox.Obj.Position; // Получаем позицию объекта
                // Пример на сервере (C#)
                Trigger.ClientEvent(player, "createWaypoint", position.X, position.Y);    
            }

        }
        private static HeliCords GetRandomHeliCords()
        {
            try
            {
                var rand = new Random();
                return Cords[rand.Next(0, Cords.Count)];
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
            return Cords[0];
        }

        private static DateTime _lastCreateInvocation = DateTime.MinValue;

        public static void Create()
        {
            try
            {


                var i = 0;
                foreach (var heliBox in HeliBoxs)
                {
                    Chars.Repository.RemoveAll($"helicrash_{i + 1}");
                    KeyClamp.ClearKeyClamp(ColShapeEnums.HeliCrash, i + 1);

                    i++;

                   NAPI.Task.Run(() =>
                    {
                        // Ensure we are on the main thread
                        if (heliBox.Obj.Exists)
                        {
                            heliBox.Obj.Delete();
                        }
                    });

                    var shape = heliBox.Shape;
                    NAPI.Task.Run(() => CustomColShape.DeleteColShape(shape));
                }
                HeliBoxs.Clear();

                if (_heliObj != null && _heliObj.Exists)
                {
                    var obj = _heliObj;
                    NAPI.Task.Run(() => obj.Delete());
                }

                foreach (var timer in TimersList)
                    Timers.Stop(timer);

                TimersList.Clear();



                _heliType = GetRandomHeliType();
                _heliCords = GetRandomHeliCords();

           //     Console.WriteLine($"Type box spawn {_heliType}");

                foreach (var foreachPlayer in Character.Repository.GetPlayers())
                {
                    var foreachSessionData = foreachPlayer.GetSessionData();
                    if (foreachSessionData == null) continue;

                
                    Console.WriteLine("Respawn boxxing sadas");
                }

               // MainTimer = String.Empty;

                NAPI.Task.Run(() =>
                {
                    _heliObj = (ExtObject)NAPI.Object.CreateObject(NAPI.Util.GetHashKey("bkr_prop_meth_ammonia"), new Vector3(
                        _heliCords.HeliPosition.X, _heliCords.HeliPosition.Y,
                        _heliCords.HeliPosition.Z - 10), _heliCords.HeliRotation, 0, 0);

                    _heliObj.SetSharedData("HeliCrash", ObjectType.Target);
                    _heliObj.SetSharedData("HeliCrash", ObjectType.StartCrash);
                    _heliObj.SetSharedData("HeliCrash", ObjectType.Explode);

                    if (_heliObj != null && _heliObj.Exists)
                        _heliObj.Delete();

                    _heliObj = null;

                    SpawnObjects();
                });
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }

        public static async void CreateAfterDelay(int delayInMinutes)
        {
            await Task.Delay(TimeSpan.FromMinutes(delayInMinutes));
            Create();
        }


        public static void SpawnObjects()
        {
            try
            {
                var boxRandom = new List<int>();
                for (var i = 0; i < _heliCords.BoxPositions.Length; i++)
                    boxRandom.Add(i);
            
                boxRandom = NewCasino.Horses.Shuffle(boxRandom);
            
                for (var i = 0; i < _heliCords.BoxPositions.Length; i++)
                {
                    CreateItems($"helicrash_{i + 1}", "helicrash", boxRandom[i]);

                    var heliBox = new HeliBox();

                    heliBox.Obj = (ExtObject) NAPI.Object.CreateObject(_boxHash, _heliCords.BoxPositions[i], _heliCords.BoxRotations[i], dimension: 0);
                
                    heliBox.Shape = CustomColShape.CreateCylinderColShape(_heliCords.BoxPositions[i], 4.5f, 5, 0, ColShapeEnums.HeliCrash, i + 1);

                    heliBox.Health = MaxHealth;
                    //
                    
                    HeliBoxs.Add(heliBox);
                    
                }
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }
        private static void CreateItems(string locationName, string location, int index)
        {
            try
            {
               // Console.WriteLine($" {locationName} {location} {index}");
                var rand = new Random();
                if (_heliType == HeliType.Medical)
                {
               //     Console.WriteLine($"{_heliType}");
                }
                if (_heliType == HeliType.Army)
                {
                 //   Console.WriteLine($"{_heliType}");
                }
                {
                    if (index == 0)
                    {
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.BodyArmor, rand.Next(3, 10), $"100_False", false, 100);

                        var ammo = rand.Next(0, 6);
                        /*
                        if (ammo == 0)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Spank, rand.Next(1, 5), "", false, 100);
                        else if (ammo == 1)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Goldbar, rand.Next(1, 10), "", false, 100);
                        else if (ammo == 2)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Pills, rand.Next(1, 2), "", false, 100);
                        else if (ammo == 3)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.SMGAmmo, rand.Next(20, 300), "", false, 100);
                        else if (ammo == 4)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.SniperAmmo, rand.Next(20, 48), "", false, 100);
                        */
                        if (rand.Next(0, 100) >= 97)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.SniperCase, 1, stack: false);

                        if (rand.Next(0, 100) >= 5)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Goldbar, 1, stack: false);   

                        if (rand.Next(0, 100) >= 50)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Pills, 1, stack: false);        
                            
                            
                    }
                    else if (index == 1)
                    {
                        for (var item = 0; item < rand.Next(4, 12); item++)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Goldbar, 1, stack: false);
                        
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.Goldbar, rand.Next(1, 2), WeaponRepository.GetHaliSerial(), false, 100);

                        if (rand.Next(0, 100) >= 97)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Sniperscope, 1, stack: false);

                        if (rand.Next(0, 100) >= 95)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Sniperbarrel, 1, stack: false);   

                        if (rand.Next(0, 100) >= 95)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Clipsniper, 1, stack: false);  

                        if (rand.Next(0, 100) >= 99)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.SniperCase, 1, stack: false);

                        if (rand.Next(0, 100) >= 1)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Goldbar, 1, stack: false);   

                        if (rand.Next(0, 100) >= 70)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Pills, 1, stack: false);  

                        if (rand.Next(0, 100) >= 70)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Spank, 1, stack: false);      

                    }
                    else
                    {
                      //  Chars.Repository.AddNewItem(null, locationName, location, ItemId.Revolver, rand.Next(2, 8), WeaponRepository.GetHaliSerial(), false, 100);
                      //  Chars.Repository.AddNewItem(null, locationName, location, ItemId.MG, rand.Next(1, 3), WeaponRepository.GetHaliSerial(), false, 100);
                     //   Chars.Repository.AddNewItem(null, locationName, location, ItemId.AssaultRifle, rand.Next(3, 5), WeaponRepository.GetHaliSerial(), false, 100);
                    //    Chars.Repository.AddNewItem(null, locationName, location, ItemId.MilitaryRifle, rand.Next(1, 3), WeaponRepository.GetHaliSerial(), false, 100);
                     //   Chars.Repository.AddNewItem(null, locationName, location, ItemId.AssaultShotgun, rand.Next(1, 2), WeaponRepository.GetHaliSerial(), false, 100);
                     Chars.Repository.AddNewItem(null, locationName, location, ItemId.Goldbar, rand.Next(1, 2), WeaponRepository.GetHaliSerial(), false, 100);
 
                        if (rand.Next(0, 100) >= 97)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Sniperscope, 1, stack: false);

                        if (rand.Next(0, 100) >= 95)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Sniperbarrel, 1, stack: false);   

                        if (rand.Next(0, 100) >= 95)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Clipsniper, 1, stack: false);  

                        if (rand.Next(0, 100) >= 97)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.SniperCase, 1, stack: false);

                        if (rand.Next(0, 100) >= 1)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Goldbar, 1, stack: false);   

                        if (rand.Next(0, 100) >= 70)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Pills, 1, stack: false);  

                        if (rand.Next(0, 100) >= 70)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Spank, 1, stack: false);   

                        if (rand.Next(0, 100) >= 70)    
                           Chars.Repository.AddNewItem(null, locationName, location, ItemId.BodyArmor, rand.Next(3, 10), $"100_False", false, 100);       
                    }
                }
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }

                private static void CreateItems1(string locationName, string location, int index)
        {
            try
            {
	            var rand = new Random();

                if (_heliType == HeliType.Medical)
                {

                    if (index == 0)
                    {
                        for (var item = 0; item < rand.Next(5, 20); item++)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.HealthKit, 1, stack: false);   
                    }
                    else if (index == 1)
                    {
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.FlareGun, rand.Next(1, 3), WeaponRepository.GetHaliSerial(), false, 100);
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.Mask, rand.Next(1, 2), "186_0_True", stack: false);
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.Mask, 1, "38_0_True", stack: false);
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.Mask, 1, "46_0_True", stack: false);
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.Mask, 1, "177_0_True", stack: false);
                        
                        if (rand.Next(0, 100) >= 97)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Mask, 1, "36_0_True", stack: false);
                    }
                    else
                    {
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.GasCan, rand.Next(3, 10), stack: false);
                        
                        for (var item = 0; item < rand.Next(0, 3); item++)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Epinephrine, 10, stack: false);   
                    }
                    
                }
                else
                {
                    if (index == 0)
                    {
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.BodyArmor, rand.Next(3, 10), $"100", false, 100);
                        
                        var ammo = rand.Next(0, 6);
                        
                        if (ammo == 0)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.PistolAmmo, rand.Next(20, 100), "", false, 100);
                        else if (ammo == 1)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.RiflesAmmo, rand.Next(20, 250), "", false, 100);
                        else if (ammo == 2)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.ShotgunsAmmo, rand.Next(20, 50), "", false, 100);
                        else if (ammo == 3)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.SMGAmmo, rand.Next(20, 300), "", false, 100);
                        else if (ammo == 4)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.SniperAmmo, rand.Next(20, 48), "", false, 100);
                        
                        if (rand.Next(0, 100) >= 97)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.CarCoupon, 1, "Winky", stack: false);
                            

                    }
                    else if (index == 1)
                    {
                        for (var item = 0; item < rand.Next(4, 12); item++)
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.Material, 170, stack: false);
                        
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.HeavyShotgun, 1, WeaponRepository.GetHaliSerial(), false, 100);
                        
                        if (rand.Next(0, 100) >= 98)    
                            Chars.Repository.AddNewItem(null, locationName, location, ItemId.HeavySniperMk2, 1, WeaponRepository.GetHaliSerial(), false, 100);

                    }
                    else
                    {
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.Revolver, rand.Next(2, 8), WeaponRepository.GetHaliSerial(), false, 100);
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.MG, rand.Next(1, 3), WeaponRepository.GetHaliSerial(), false, 100);
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.AssaultRifle, rand.Next(3, 5), WeaponRepository.GetHaliSerial(), false, 100);
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.MilitaryRifle, rand.Next(1, 3), WeaponRepository.GetHaliSerial(), false, 100);
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.AssaultShotgun, rand.Next(1, 2), WeaponRepository.GetHaliSerial(), false, 100);
                        Chars.Repository.AddNewItem(null, locationName, location, ItemId.MarksmanRifle, rand.Next(1, 2), WeaponRepository.GetHaliSerial(), false, 100);
                    }
                }
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }

        [Interaction(ColShapeEnums.HeliCrash)]
        public void OpenHeliCrash(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) 
                return;
            
            var characterData = player.GetCharacterData();
            if (characterData == null) 
                return;

            Chars.Repository.LoadOtherItemsData(player, "helicrash", index.ToString(), 12);
        }

        [Interaction(ColShapeEnums.HeliCrash, In: true)]
        public void InHeliCrash(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;

                if (HeliBoxs.Count <= index)
                    return;
            
                var heliBox = HeliBoxs [index];

                if (heliBox.Health == 0)
                {
                    CustomColShape.SetColShapesData(player, ColShapeEnums.HeliCrash, index, isAddColShapeData: true); 
                    return;
                }

                var keyClampData = new KeyClampData();

                keyClampData.SetName("heliCrash");
                keyClampData.ColShapesData = new ExtColShapeData(ColShapeEnums.HeliCrash, index, (int) ColShapeData.Error);
                keyClampData.EndCB = End;
                keyClampData.GetHealthCB = GetHealth;
            
                KeyClamp.SetKeyClamp(player, keyClampData);
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }
        
        
        private static void End(ExtPlayer player, int value)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return;
                
                var keyClampData = player.GetKeyClampData();

                if (keyClampData == null) 
                    return;
                
                if (keyClampData.ColShapesData == null)
                    return;
                
                if (HeliBoxs.Count <= keyClampData.ColShapesData.Index)
                    return;
                
                var heliBox = HeliBoxs [keyClampData.ColShapesData.Index];

                heliBox.Health = value;
                Trigger.StopAnimation(player);

                if (heliBox.Health == 0)
                {
                    var hack_chance = new Random().Next(1, 101);

                    if (hack_chance <= 50)
                    {
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter,
                            LangFunc.GetText(LangType.Ru, DataName.SucZamok), 3000);
                            // Пример на сервере (C#)

                        var position = heliBox.Obj.Position;
                        ParticleFx.PlayFXonPos(position, 500f, position.X, position.Y, position.Z, "scr_indep_fireworks",
                            "scr_indep_firework_shotburst", 5000);
                        
                        KeyClamp.ClearKeyClamp(keyClampData.ColShapesData.ColShapeId, keyClampData.ColShapesData.Index, keyClampData.ColShapesData.ListId);
                    }
                    else
                    {
                        heliBox.Health = MaxHealth;
                        Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter,
                            LangFunc.GetText(LangType.Ru, DataName.FailZamok), 3000);
                    }

                //    var armylockpick = Chars.Repository.isItem(player, "inventory", ItemId.ArmyLockpick);
                //    int count = (armylockpick == null) ? 0 : armylockpick.Item.Count;
                //    if (count > 0)
                //        Chars.Repository.Remove(player, $"char_{characterData.UUID}", "inventory", ItemId.ArmyLockpick, 1);
                }
                heliBox.IsHack = null;
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }
        private static (int, int) GetHealth(ExtPlayer player)
        {
            try
            {
                var keyClampData = player.GetKeyClampData();

                if (keyClampData == null) 
                    return (-1, 0);
            
                if (keyClampData.ColShapesData == null)
                    return (-1, 0);
            
                if (HeliBoxs.Count <= keyClampData.ColShapesData.Index)
                    return (-1, 0);
            
                var heliBox = HeliBoxs [keyClampData.ColShapesData.Index];

                if (heliBox.IsHack != null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Уже кто то взламывает", 3000);
                    return (0, 0);
                }
            
               // if (Chars.Repository.isItem(player, "inventory", ItemId.ArmyLockpick) == null)
              //  {
               //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoArmyLockpick), 3000);
              //      return (0, 0);
              //  }
            
                heliBox.IsHack = player;
                Trigger.PlayAnimation(player, "mp_weapons_deal_sting", "crackhead_bag_loop", 39);
            
                return (heliBox.Health, MaxHealth);
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
            return (-1, 0);
        }
        
        [Interaction(ColShapeEnums.HeliCrash, Out: true)]
        public void OutHeliCrash(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;

                ClearBox(player);
                KeyClamp.ClearKeyClamp(player, ColShapeEnums.HeliCrash, index);
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }

        public static void ClearBox(ExtPlayer player)
        {
            try
            {
                if (player == null)
                    return;

                var haliBox = HeliBoxs
                    .FirstOrDefault(h => h.IsHack == player);

                if (haliBox != null)
                    haliBox.IsHack = null;
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }
    }
}