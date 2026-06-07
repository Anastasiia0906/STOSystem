using System.Linq;
using System.Windows;
using System.Windows.Controls;
using STOSystem.Models;

namespace STOSystem
{
    public partial class ClientsPage : Page
    {
        public ClientsPage()
        {
            InitializeComponent();
            LoadClients();
            HideClientCars();
        }

        private void LoadClients(string searchText = "")
        {
            using (var db = new AppDbContext())
            {
                var query = db.Clients.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string lowerSearch = searchText.ToLower();

                    query = query.Where(c =>
                        c.LastName.ToLower().Contains(lowerSearch) ||
                        c.FirstName.ToLower().Contains(lowerSearch) ||
                        (c.MiddleName != null && c.MiddleName.ToLower().Contains(lowerSearch)) ||
                        c.Phone.ToLower().Contains(lowerSearch) ||
                        (c.Email != null && c.Email.ToLower().Contains(lowerSearch)));
                }

                ClientsDataGrid.ItemsSource = query.ToList();
            }
        }

        private void HideClientCars()
        {
            ClientCarsDataGrid.ItemsSource = null;
            ClientCarsHeader.Visibility = Visibility.Collapsed;
            ClientCarsBorder.Visibility = Visibility.Collapsed;
        }

        private void ClearFields()
        {
            LastNameTextBox.Clear();
            FirstNameTextBox.Clear();
            MiddleNameTextBox.Clear();
            PhoneTextBox.Clear();
            EmailTextBox.Clear();
            AddressTextBox.Clear();
        }

        private void RefreshClientsButton_Click(object sender, RoutedEventArgs e)
        {
            LoadClients(SearchTextBox.Text);
            HideClientCars();
        }

        private void ToggleAddClientButton_Click(object sender, RoutedEventArgs e)
        {
            AddClientGroupBox.Visibility =
                AddClientGroupBox.Visibility == Visibility.Visible
                    ? Visibility.Collapsed
                    : Visibility.Visible;
        }

        private void CancelAddClientButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
            AddClientGroupBox.Visibility = Visibility.Collapsed;
        }

        private void AddClientButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Заповніть обов'язкові поля: Прізвище, Ім'я, Телефон.");
                return;
            }

            using (var db = new AppDbContext())
            {
                Client newClient = new Client
                {
                    LastName = LastNameTextBox.Text,
                    FirstName = FirstNameTextBox.Text,
                    MiddleName = string.IsNullOrWhiteSpace(MiddleNameTextBox.Text) ? null : MiddleNameTextBox.Text,
                    Phone = PhoneTextBox.Text,
                    Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text,
                    Address = string.IsNullOrWhiteSpace(AddressTextBox.Text) ? null : AddressTextBox.Text
                };

                db.Clients.Add(newClient);
                db.SaveChanges();
            }

            MessageBox.Show("Клієнта успішно додано.");
            ClearFields();
            AddClientGroupBox.Visibility = Visibility.Collapsed;
            LoadClients(SearchTextBox.Text);
            HideClientCars();
        }

        private void ShowCarsButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is Client selectedClient)
            {
                using (var db = new AppDbContext())
                {
                    var cars = db.Cars
                        .Where(c => c.ClientId == selectedClient.ClientId)
                        .ToList();

                    ClientCarsDataGrid.ItemsSource = cars;
                    ClientCarsTitle.Text =
                        $"Автомобілі клієнта: {selectedClient.LastName} {selectedClient.FirstName}";

                    ClientCarsHeader.Visibility = Visibility.Visible;
                    ClientCarsBorder.Visibility = Visibility.Visible;

                    if (cars.Count == 0)
                    {
                        MessageBox.Show("У цього клієнта поки немає автомобілів.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Оберіть клієнта.");
            }
        }

        private void CloseCarsButton_Click(object sender, RoutedEventArgs e)
        {
            HideClientCars();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadClients(SearchTextBox.Text);
            HideClientCars();
        }

        private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            LoadClients();
            HideClientCars();
        }
    }
}