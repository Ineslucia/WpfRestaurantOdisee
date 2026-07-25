namespace WpfRestaurantOdisee
{
    public class Kok : Persoon, IBestellingLogger
    {
        public Kok(string naam) : base(naam)
        {
        }

        public string GeefStatusBestelling(Bestelling bestelling)
        {
            return $"Kok {Naam} heeft {bestelling.MenuItem.Beschrijving} aangepast: " +
                   bestelling.Status;
        }
    }
}
