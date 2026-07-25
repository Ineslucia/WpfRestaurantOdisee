namespace WpfRestaurantOdisee
{
    public class Ober : Persoon, IBestellingLogger
    {
        public int WerknemerId { get; set; }

        public Ober(string naam, int werknemerId) : base(naam)
        {
            WerknemerId = werknemerId;
        }

        public string GeefStatusBestelling(Bestelling bestelling)
        {
            return $"Ober {Naam} heeft deze bestelling genoteerd: " +
                   bestelling.MenuItem.Beschrijving;
        }
    }
}
