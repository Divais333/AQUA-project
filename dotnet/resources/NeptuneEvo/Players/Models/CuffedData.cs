
namespace NeptuneEvo.Players.Models
{
    public class CuffedData
    {
        
        public bool Cuffed { get; set; } = false;
        public bool CuffedByCop { get; set; } = false;
        public bool CuffedByMafia { get; set; } = false;
        public int? CuffedByPlayerId { get; set; } // Объявлено как свойство
    }
}
