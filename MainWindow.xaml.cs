using Microsoft.Win32;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfRestaurantOdisee
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Persoon> _personeel = new List<Persoon>();
        private List<Bestelling> _bestellingen = new List<Bestelling>();

        public MainWindow()
        {
            InitializeComponent();
            // -- niet wijzigen
            InitialiseerPersoneel();
            InitialiseerComponenten();
            // -- niet wijzigen
        }

        // Zie stap 8
        private void InitialiseerPersoneel()
        {
            _personeel.Add(new Ober("Karen", 1));
            _personeel.Add(new Ober("Kristel", 2));
            _personeel.Add(new Ober("Kathleen", 3));
            _personeel.Add(new Kok("Mario"));
            _personeel.Add(new Kok("Luigi"));
        }

        // Zie stap 9
        private void ImporteerMenu(string pad)
        {
            Menu.ClearMenu();
            string[] lijnen = File.ReadAllLines(pad);

            for (int i = 1; i < lijnen.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lijnen[i]))
                    continue;

                string[] velden = lijnen[i].Split(',');
                if (velden.Length != 2)
                    throw new InvalidNumberOfFieldsException(
                        $"Lijn {i + 1} bevat niet het correcte aantal velden (2).");

                if (!double.TryParse(velden[1], NumberStyles.Number,
                                     CultureInfo.InvariantCulture, out double prijs))
                    throw new FormatException(
                        $"De prijs op lijn {i + 1} is geen geldig getal.");

                Menu.AddMenuItem(new MenuItem(velden[0].Trim(), prijs));
            }
        }

        // Zie stap 10
        private void btnImporteerMenu_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialoog = new()
            {
                Title = "Selecteer een menubestand",
                Filter = "CSV-bestanden (*.csv)|*.csv|Alle bestanden (*.*)|*.*"
            };

            if (dialoog.ShowDialog() != true)
                return;

            try
            {
                ImporteerMenu(dialoog.FileName);
                UpdateControlsNaImport();
            }
            catch (Exception ex)
            {
                txbImportExportStatus.Text = ex.Message;
            }
        }

        // Zie stap 11      
        private void ExporteerBestellingen(string pad)
        {
            StringBuilder csv = new();
            csv.AppendLine("Tafelnummer,Klant,Ober,Gerecht,Prijs,Status");

            foreach (Bestelling bestelling in _bestellingen)
            {
                csv.AppendLine(string.Join(",",
                    bestelling.Klant.TafelNummer,
                    CsvVeld(bestelling.Klant.Naam),
                    CsvVeld(bestelling.Ober.Naam),
                    CsvVeld(bestelling.MenuItem.Beschrijving),
                    bestelling.MenuItem.Prijs.ToString(CultureInfo.InvariantCulture),
                    bestelling.Status));
            }

            File.WriteAllText(pad, csv.ToString(), Encoding.UTF8);
        }

        private static string CsvVeld(string waarde)
        {
            if (!waarde.Contains(',') && !waarde.Contains('"') &&
                !waarde.Contains('\n') && !waarde.Contains('\r'))
                return waarde;

            return $"\"{waarde.Replace("\"", "\"\"")}\"";
        }

        // Zie stap 12
        private void btnExporteerShift_Click(object sender, RoutedEventArgs e)
        {
            if (_bestellingen.Count > 0)
            {
                SaveFileDialog dialoog = new()
                {
                    Title = "Exporteer de shift",
                    Filter = "CSV-bestanden (*.csv)|*.csv",
                    FileName = "bestellingen.csv",
                    DefaultExt = ".csv"
                };

                if (dialoog.ShowDialog() == true)
                {
                    try
                    {
                        ExporteerBestellingen(dialoog.FileName);
                        txbImportExportStatus.Text =
                            $"{_bestellingen.Count} bestellingen geëxporteerd";
                    }
                    catch (Exception ex)
                    {
                        txbImportExportStatus.Text = ex.Message;
                    }
                }
            }
            else
            {
                txbImportExportStatus.Text = "Geen bestellingen om te exporteren";
            }
        }

        // ==== de code beneden deze lijn niet wijzigen ==
        // ==== de code beneden deze lijn niet wijzigen ==
        // ==== de code beneden deze lijn niet wijzigen ==

        private void InitialiseerComponenten()
        {

            // button status disabled in begin
            btnVoegBestellingToe.IsEnabled = false;
            btnStatusBijwerken.IsEnabled = false;

            cmbGerecht.IsEnabled = false;

            cmbOber.ItemsSource = _personeel.Where(x => x is Ober).Select(x => x as Ober).ToList();
            cmbOber.SelectedIndex = 0;

            cmbKoks.ItemsSource = _personeel.Where(x => x is Kok).Select(x => x as Kok).ToList();
            cmbKoks.SelectedIndex = 0;

            cmbStatus.ItemsSource = Enum.GetValues(typeof(Status));
            cmbStatus.SelectedIndex = 0;

            lstBestellingen.ItemsSource = _bestellingen;
        }

        private void UpdateControlsNaImport()
        {
            txbImportExportStatus.Text = $"{Menu.MenuItems.Count} gerechten geïmporteerd";
            cmbGerecht.IsEnabled = true;
            cmbGerecht.ItemsSource = Menu.MenuItems;
            cmbGerecht.SelectedIndex = 0;
            btnVoegBestellingToe.IsEnabled = true;
        }

        private void btnVoegBestellingToe_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateOrderForm())
            {
                // bestelling toevoegen
                int tafelNummer = Convert.ToInt32(txtTafelNummer.Text);
                Klant klant = new Klant(txtNaamKlant.Text, tafelNummer);
                Ober ober = (Ober)cmbOber.SelectedItem;
                MenuItem menuItem = (MenuItem)cmbGerecht.SelectedItem;

                Bestelling bestelling = new Bestelling(klant, ober, menuItem);

                _bestellingen.Add(bestelling);

                // Log status bestelling naar links textblock
                IBestellingLogger logger = (IBestellingLogger)ober;
                txtBestellingFeedback.Text = logger.GeefStatusBestelling(bestelling);

                // update lstBestellingen 
                lstBestellingen.ItemsSource = null;
                lstBestellingen.ItemsSource = _bestellingen;
                txtAantalBestellingen.Text = _bestellingen.Count.ToString();
                txtTotaalShift.Text = _bestellingen.Sum(x => x.MenuItem.Prijs).ToString("C");

                txbFormError.Text = String.Empty;
            }
        }


        private bool ValidateOrderForm()
        {
            if (String.IsNullOrWhiteSpace(txtNaamKlant.Text))
            {
                txbFormError.Text = "Gelieve de naam van de klant in te vullen";
                return false;
            }
            try
            {
                int tafelNummer = Convert.ToInt32(txtTafelNummer.Text);
                if (tafelNummer < 1 || tafelNummer > 10)
                {
                    txbFormError.Text = "Tafelnummer moet een getal tussen 1 en 10 zijn";
                    return false;
                }
            }
            catch (Exception)
            {
                txbFormError.Text = "Tafelnummer moet een getal tussen 1 en 10 zijn";
                return false;
            }
            if (cmbOber.SelectedIndex < 0)
            {
                txbFormError.Text = "Gelieve een ober te selecteren";
                return false;
            }
            if (cmbGerecht.SelectedIndex < 0)
            {
                txbFormError.Text = "Gelieve een gerecht te selecteren";
                return false;
            }
            return true;
        }


        private void lstBestellingen_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstBestellingen.SelectedIndex >= 0)
            {
                Bestelling b = (Bestelling)lstBestellingen.SelectedItem;

                txtDetailTafel.Text = b.Klant.TafelNummer.ToString();
                txtDetailKlant.Text = b.Klant.Naam;
                txtDetailGerecht.Text = b.MenuItem.Beschrijving;
                txtDetailOber.Text = b.Ober.Naam;
                txtDetailPrijs.Text = b.MenuItem.Prijs.ToString("C");
                btnStatusBijwerken.IsEnabled = true;
                txtStatusFeedback.Text = String.Empty;
            }
            else
            {
                txtDetailTafel.Text = "-";
                txtDetailKlant.Text = "-";
                txtDetailGerecht.Text = "-";
                txtDetailOber.Text = "-";
                txtDetailPrijs.Text = "-";
                btnStatusBijwerken.IsEnabled = false;
            }

        }

        private void btnStatusBijwerken_Click(object sender, RoutedEventArgs e)
        {
            if (cmbKoks.SelectedIndex > -1 && cmbStatus.SelectedIndex > -1)
            {
                Bestelling bestelling = (Bestelling)lstBestellingen.SelectedItem;
                if (bestelling != null)
                {
                    bestelling.Status = (Status)cmbStatus.SelectedItem;
                    lstBestellingen.ItemsSource = null;
                    lstBestellingen.ItemsSource = _bestellingen;

                    // Log status bestelling naar rechts textblock
                    IBestellingLogger logger = (IBestellingLogger)cmbKoks.SelectedItem;
                    txtStatusFeedback.Text = logger.GeefStatusBestelling(bestelling);

                    cmbKoks.SelectedIndex = -1;
                    cmbStatus.SelectedIndex = -1;
                }
            }
        }



    }
}
