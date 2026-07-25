namespace WpfRestaurantOdisee
{
    public enum Status
    {
        Opgenomen,
        InBereiding,
        Klaar,
        Geserveerd
    }

    public class Bestelling
    {
        public Klant Klant { get; set; }
        public Ober Ober { get; set; }
        public MenuItem MenuItem { get; set; }
        public Status Status { get; set; }

        public Bestelling(Klant klant, Ober ober, MenuItem menuItem)
        {
            Klant = klant;
            Ober = ober;
            MenuItem = menuItem;
            Status = Status.Opgenomen;
        }

        public override string ToString()
        {
            return $"Tafel {Klant.TafelNummer} ({Klant.Naam}) bediend door " +
                   $"{Ober.Naam}: {MenuItem.Beschrijving} - {MenuItem.Prijs:C} - {Status}";
        }
    }
}
