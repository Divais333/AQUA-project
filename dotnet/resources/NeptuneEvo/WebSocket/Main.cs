// using System;
// using WebSocketSharp;
// using WebSocketSharp.Server;
// using Newtonsoft.Json;

// namespace DamageWebSocketServer
// {
//     public class DamageWebSocketServer
//     {
//         private WebSocketServer _server;

//         public DamageWebSocketServer()
//         {
//             _server = new WebSocketServer("ws://0.0.0.0:8080");
//             _server.AddWebSocketService<DamageHandler>("/damage");
//         }

//         public void Start()
//         {
//             try
//             {
//                 _server.Start();
//                 Console.WriteLine("Server started at ws://0.0.0.0:8080");

//                 // Симуляция события повреждения (для теста)
//                 SimulateDamageEvent();
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"Error starting server: {ex.Message}");
//             }
//         }

//         public void Stop()
//         {
//             _server.Stop();
//             Console.WriteLine("Server stopped.");
//         }

//         private void SimulateDamageEvent()
//         {
//             // Имитация данных повреждения
//             var damageInfo = new DamageInfo
//             {
//                 SourceEntity = "Player1",
//                 TargetEntity = "Player2",
//                 Weapon = "Gun",
//                 BoneIndex = 1,
//                 Damage = 50
//             };

//             // Эмулируем отправку данных через WebSocket на все подключенные клиенты
//             var jsonDamageInfo = JsonConvert.SerializeObject(damageInfo);
//             _server.WebSocketServices["/damage"].Sessions.Broadcast(jsonDamageInfo);
//             Console.WriteLine("Simulated damage event sent to all clients.");
//         }
//     }

//     public class DamageHandler : WebSocketBehavior
//     {
//         protected override void OnMessage(MessageEventArgs e)
//         {
//             try
//             {
//                 var damageInfo = JsonConvert.DeserializeObject<DamageInfo>(e.Data);
//                 Console.WriteLine($"Damage received: {damageInfo.Damage} from {damageInfo.SourceEntity}");
//                 // Обработка урона
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"Error processing damage data: {ex.Message}");
//             }
//         }
//     }

//     public class DamageInfo
//     {
//         public string SourceEntity { get; set; }
//         public string TargetEntity { get; set; }
//         public string Weapon { get; set; }
//         public int BoneIndex { get; set; }
//         public int Damage { get; set; }
//     }

//     class Program
//     {
//         static void Main(string[] args)
//         {
//             var server = new DamageWebSocketServer();
//             server.Start();

//             Console.ReadLine();  // Ожидаем ввода, чтобы сервер не завершился
//             server.Stop();
//         }
//     }
// }
