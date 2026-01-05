using GTANetworkAPI;
using NeptuneEvo.GUI.GameMenu.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace NeptuneEvo.GUI.GameMenu
{
    public class GameMenuManager : Script
    {
        private static List<IGameMenuApp> _apps = new List<IGameMenuApp>();

        [ServerEvent(Event.ResourceStart)]
        public void OnStart()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            var types = assembly.GetTypes();

            var interfaceTypes = types.Where(t => t.IsClass && t.GetInterfaces().Contains(typeof(IGameMenuApp))).ToList();
            _apps = interfaceTypes.Select(x => (IGameMenuApp)Activator.CreateInstance(x)).ToList();

            _apps.ForEach(x => x.Initialize());
        }
    }
}
