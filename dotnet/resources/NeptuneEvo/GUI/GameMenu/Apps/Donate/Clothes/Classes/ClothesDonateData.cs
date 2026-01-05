using NeptuneEvo.Chars.Models;
using NeptuneEvo.GUI.GameMenu.Apps.Donate.Clothes.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.GUI.GameMenu.Apps.Donate.Clothes.Classes
{
    public class ClothesDonateData
    {
        public ClothesDonateRarity Rarity { get; set; }
        public string RarityName { get
            {
                return Rarity.ToString();
            }
        }
        public ItemId ItemId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Variation { get; set; }
        public List<int> Textures { get; set; } = new List<int>();
        public bool Gender {  get; set; }
        public long Price { get; set; }
    }
}
