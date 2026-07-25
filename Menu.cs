namespace WpfRestaurantOdisee
{
    public static class Menu
    {
        private static readonly List<MenuItem> _menuItems = new();

        public static IReadOnlyList<MenuItem> MenuItems => _menuItems;

        public static void AddMenuItem(MenuItem menuItem)
        {
            ArgumentNullException.ThrowIfNull(menuItem);
            _menuItems.Add(menuItem);
        }

        public static void ClearMenu()
        {
            _menuItems.Clear();
        }
    }
}
