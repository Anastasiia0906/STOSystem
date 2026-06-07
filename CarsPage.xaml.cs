using System.Linq;
using System.Windows;
using System.Windows.Controls;
using STOSystem.Models;

namespace STOSystem
{
    public partial class CarsPage : Page
    {
        public CarsPage()
        {
            InitializeComponent();
            LoadClientsToComboBox();
            LoadCars();
        }

        private void LoadClientsToComboBox()
        {
            using (var db = new AppDbContext())
            {
                ClientComboBox.ItemsSource = db.Clients
                    .Select(c => new
                    {
                        c.ClientId,
                        DisplayName = c.LastName + " " +
                                      c.FirstName.Substring(0, 1) + "." +
                                      (c.MiddleName != null && c.MiddleName.Length > 0
                                          ? c.MiddleName.Substring(0, 1) + "."
                                          : "")
                    })
                    .ToList();
            }
        }

        private void LoadCars(string searchText = "")
        {
            using (var db = new AppDbContext())
            {
                var query = db.Cars
                    .Select(c => new
                    {
                        c.CarId,
                        ClientName = c.Client.LastName + " " +
                                     c.Client.FirstName.Substring(0, 1) + "." +
                                     (c.Client.MiddleName != null && c.Client.MiddleName.Length > 0
                                         ? c.Client.MiddleName.Substring(0, 1) + "."
                                         : ""),
                        c.Brand,
                        c.Model,
                        c.ManufactureYear,
                        c.PlateNumber,
                        c.VIN,
                        c.Color
                    });

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string lowerSearch = searchText.ToLower();

                    query = query.Where(c =>
                        c.ClientName.ToLower().Contains(lowerSearch) ||
                        c.Brand.ToLower().Contains(lowerSearch) ||
                        c.Model.ToLower().Contains(lowerSearch) ||
                        c.PlateNumber.ToLower().Contains(lowerSearch) ||
                        c.VIN.ToLower().Contains(lowerSearch) ||
                        (c.Color != null && c.Color.ToLower().Contains(lowerSearch)));
                }

                CarsDataGrid.ItemsSource = query.ToList();
            }
        }

        private void ClearFields()
        {
            ClientComboBox.SelectedIndex = -1;
            BrandTextBox.Clear();
            ModelTextBox.Clear();
            YearTextBox.Clear();
            PlateNumberTextBox.Clear();
            VinTextBox.Clear();
            ColorTextBox.Clear();
        }

        private void RefreshCarsButton_Click(object sender, RoutedEventArgs e)
        {
            LoadClientsToComboBox();
            LoadCars(SearchCarTextBox.Text);
        }

        private void ToggleAddCarButton_Click(object sender, RoutedEventArgs e)
        {
            AddCarGroupBox.Visibility =
                AddCarGroupBox.Visibility == Visibility.Visible
                    ? Visibility.Collapsed
                    : Visibility.Visible;
        }

        private void CancelAddCarButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
            AddCarGroupBox.Visibility = Visibility.Collapsed;
        }

        private void AddCarButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedValue == null ||
                string.IsNullOrWhiteSpace(BrandTextBox.Text) ||
                string.IsNullOrWhiteSpace(ModelTextBox.Text) ||
                string.IsNullOrWhiteSpace(YearTextBox.Text) ||
                string.IsNullOrWhiteSpace(PlateNumberTextBox.Text) ||
                string.IsNullOrWhiteSpace(VinTextBox.Text))
            {
                MessageBox.Show("Заповніть обов'язкові поля: Власник, Марка, Модель, Рік, Номер, VIN.");
                return;
            }

            if (!int.TryParse(YearTextBox.Text, out int year))
            {
                MessageBox.Show("Рік має бути числом.");
                return;
            }

            int clientId = (int)ClientComboBox.SelectedValue;

            using (var db = new AppDbContext())
            {
                Car newCar = new Car
                {
                    ClientId = clientId,
                    Brand = BrandTextBox.Text,
                    Model = ModelTextBox.Text,
                    ManufactureYear = year,
                    PlateNumber = PlateNumberTextBox.Text,
                    VIN = VinTextBox.Text,
                    Color = string.IsNullOrWhiteSpace(ColorTextBox.Text) ? null : ColorTextBox.Text
                };

                db.Cars.Add(newCar);
                db.SaveChanges();
            }

            MessageBox.Show("Авто успішно додано.");
            ClearFields();
            AddCarGroupBox.Visibility = Visibility.Collapsed;
            LoadCars(SearchCarTextBox.Text);
        }

        private void SearchCarTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadCars(SearchCarTextBox.Text);
        }

        private void ClearCarSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchCarTextBox.Clear();
            LoadCars();
        }
    }
}