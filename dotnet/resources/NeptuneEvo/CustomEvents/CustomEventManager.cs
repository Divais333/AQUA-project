using System;
using System.Collections.Generic;
using System.Linq;
using GTANetworkAPI;
using System.Reflection;
using System.Collections.Concurrent;
using Redage.SDK;
using NeptuneEvo.CustomEvents.Methods;
using NeptuneEvo.Functions;
using NeptuneEvo.CustomEvents.Data;
using NeptuneEvo.Handles;
using Newtonsoft.Json;

namespace NeptuneEvo
{
    public class CustomEventManager : Script
    {
        private static readonly nLog _logger = new nLog(nameof(CustomEventManager));
        private static ConcurrentDictionary<string, EventParser> Events = new ConcurrentDictionary<string, EventParser>();
        private const string eventCallback = "atb_lox";

        private static string secretCode = "";

        public static void Initialize()
        {
            try {
                secretCode = GenerateSecretCode();

                var assembly = AppDomain.CurrentDomain.GetAssemblies().SelectMany(x => x.GetTypes());
                var methods = assembly.SelectMany(type => type
                    .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic)
                   .Where(m => m.GetCustomAttribute<CustomEventAttribute>(false) != null));


                foreach (MethodInfo method in methods)
                {
                    var cmdAttribute = method.GetCustomAttribute<CustomEventAttribute>();
                    if (Events.ContainsKey(cmdAttribute.EventName))
                    {
                        _logger.Write($"Ивент {cmdAttribute.EventName} уже объявлен");
                        continue;
                    }
                    if (cmdAttribute is CustomEventAttribute && !Events.ContainsKey(cmdAttribute.EventName))
                    {
                        var fastInvokeHandler = new FastMethodInvoker().GetMethodInvoker(method);
                        var methodData = new CustomEventAttributeData(method, fastInvokeHandler);

                        if (AddInstanceIfRequired(method, methodData))
                        {
                            EventParser eventParser = new EventParser()
                            {
                                MethodData = methodData,
                                Parameters = method.GetParameters(),
                            };
                            Events.TryAdd(cmdAttribute.EventName, eventParser);
                        }
                    }
                }

                _logger.Write($"Загруженно {Events.Count} ивентов");
                _logger.Write($"Секретный ключ шифрации: {secretCode}");
            }
            catch(Exception ex) { _logger.Write("EventHandler: " + ex.ToString()); }
        }

        private static bool AddInstanceIfRequired(MethodInfo method, CustomEventAttributeData methodData)
        {
            if (method.IsStatic) return true;

            var instance = GetMethodInstance(method);
            if (instance is null) return false;
            methodData.Instance = instance;
            return true;
        }

        private static string GenerateSecretCode()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[12];

            for (int i = 0; i < stringChars.Length; i++)
                stringChars[i] = chars[new Random().Next(chars.Length)];

            var finalString = new string(stringChars);
            return finalString;
        }

        private static bool IsValidEvent(string clientCode) => secretCode == clientCode;
        public static string GetSecretCode() => secretCode;
        public static string GetCallbackCode() => eventCallback;

        private static Dictionary<Type, object> _instancesPerClass = new Dictionary<Type, object>();        
        private static object GetMethodInstance(MethodInfo method)
        {
            var classType = method.DeclaringType;
            if (_instancesPerClass.TryGetValue(classType, out var instance))
                return instance;

            instance = Activator.CreateInstance(classType);
            if (instance is null) return null;
            _instancesPerClass[classType] = instance;
            return instance;
        }

        [RemoteEvent(eventCallback)]
        public void CallLocal(ExtPlayer player, params object[] arguments)
        {
            try
            {
                string eventName = arguments[0].ToString();
                string clientCode = arguments[1].ToString();

                if (!IsValidEvent(clientCode))
                {
                    _logger.Write($"Detected invalid code: {player.Name} ({player.Value})");
                    player.Kick("Прервано соединение с сервером");
                    return;
                }

                if (!Events.TryGetValue(eventName, out EventParser eventParser)) return;

                object[] objects = new object[arguments.Length - 1];
                for(int i = 2; i < arguments.Length; i++)
                    objects[i-2] = arguments[i];

                eventParser.Execute(player, objects);
            }
            catch (Exception ex) { _logger.Write("CallLocal: " + ex.ToString()); }
        }
    }
}
