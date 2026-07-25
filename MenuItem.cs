namespace WpfRestaurantOdisee
{
    public class MenuItem
    {
        public string Beschrijving { get; set; }
        public double Prijs { get; set; }

        public MenuItem(string beschrijving, double prijs)
        {
            Beschrijving = beschrijving;
            Prijs = prijs;
        }

        public override string ToString()
        {
            return $"{Beschrijving} - {Prijs:C}";
        }
    }
}
