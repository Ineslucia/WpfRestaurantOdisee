using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfRestaurantOdisee
{
    public class Klant : Persoon
    {
        public int TafelNummer { get; set; }

        public Klant(string naam, int tafelNummer) : base(naam)
        {
            TafelNummer = tafelNummer;
        }

        public override string ToString()
        {
            return $"{Naam}-{TafelNummer}";
        }
    }
}
