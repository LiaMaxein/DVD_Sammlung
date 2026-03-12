using System.Collections.ObjectModel;

namespace DVD_Sammlung.Models
{
    public class Schauspieler
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Rolle { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Name} als {Rolle}";
        }
    }
}