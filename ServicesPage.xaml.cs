using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using STOSystem.Models;

namespace STOSystem
{
    public partial class ServicesPage : Page
    {
        private int? editingServiceId = null;

        public ServicesPage()
        {
            InitializeComponent();
            LoadServices();
        }

        private void LoadServices(string searchText = "")
        {
            using (var db = new AppDbContext())
            {
                var query = db.Services.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string lowerSearch = searchText.ToLower();

                    query = query.Where(s =>
                        s.ServiceName.ToLower().Contains(lowerSearch) ||
                        (s.Description != null && s.Description.ToLower().Contains(lowerSearch)));
                }

                ServicesDataGrid.ItemsSource = query.ToList();
            }
        }

        private void ClearFields()
        {
            editingServiceId = null;

            ServiceNameTextBox.Clear();
            DescriptionTextBox.Clear();
            PriceTextBox.Clear();
            DurationTextBox.Clear();

            AddServiceGroupBox.Visibility = Visibility.Collapsed;
            AddServiceButton.Content = "Зберегти";
        }

        private void RefreshServicesButton_Click(object sender, RoutedEventArgs e)
        {
            LoadServices(SearchTextBox.Text);
        }

        private void ToggleAddServiceButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
            AddServiceGroupBox.Visibility = Visibility.Visible;
        }

        private void EditServiceButton_Click(object sender, RoutedEventArgs e)
        {
            if (ServicesDataGrid.SelectedItem is not Service selectedService)
            {
                MessageBox.Show("Оберіть послугу для редагування.");
                return;
            }

            editingServiceId = selectedService.ServiceId;

            ServiceNameTextBox.Text = selectedService.ServiceName;
            DescriptionTextBox.Text = selectedService.Description;
            PriceTextBox.Text = selectedService.Price.ToString();
            DurationTextBox.Text = selectedService.DurationMinutes?.ToString();

            AddServiceButton.Content = "Зберегти зміни";
            AddServiceGroupBox.Visibility = Visibility.Visible;
        }

        private void CancelAddServiceButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void AddServiceButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ServiceNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(PriceTextBox.Text))
            {
                MessageBox.Show("Заповніть обов'язкові поля: Назва послуги та Ціна.");
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out decimal price))
            {
                MessageBox.Show("Ціна має бути числом. Наприклад: 1200 або 1200,50.");
                return;
            }

            int? duration = null;

            if (!string.IsNullOrWhiteSpace(DurationTextBox.Text))
            {
                if (!int.TryParse(DurationTextBox.Text, out int parsedDuration))
                {
                    MessageBox.Show("Тривалість має бути цілим числом у хвилинах.");
                    return;
                }

                duration = parsedDuration;
            }

            using (var db = new AppDbContext())
            {
                if (editingServiceId == null)
                {
                    Service newService = new Service
                    {
                        ServiceName = ServiceNameTextBox.Text,
                        Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text,
                        Price = price,
                        DurationMinutes = duration
                    };

                    db.Services.Add(newService);
                    MessageBox.Show("Послугу успішно додано.");
                }
                else
                {
                    Service? service = db.Services.FirstOrDefault(s => s.ServiceId == editingServiceId.Value);

                    if (service == null)
                    {
                        MessageBox.Show("Послугу не знайдено.");
                        return;
                    }

                    service.ServiceName = ServiceNameTextBox.Text;
                    service.Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text;
                    service.Price = price;
                    service.DurationMinutes = duration;

                    MessageBox.Show("Послугу успішно оновлено.");
                }

                db.SaveChanges();
            }

            ClearFields();
            LoadServices(SearchTextBox.Text);
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadServices(SearchTextBox.Text);
        }

        private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            LoadServices();
        }
    }
}