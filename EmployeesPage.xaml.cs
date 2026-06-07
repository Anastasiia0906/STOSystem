using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using STOSystem.Models;

namespace STOSystem
{
    public partial class EmployeesPage : Page
    {
        public EmployeesPage()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees(string searchText = "")
        {
            using (var db = new AppDbContext())
            {
                var query = db.Employees.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string lowerSearch = searchText.ToLower();

                    query = query.Where(e =>
                        e.LastName.ToLower().Contains(lowerSearch) ||
                        e.FirstName.ToLower().Contains(lowerSearch) ||
                        (e.MiddleName != null && e.MiddleName.ToLower().Contains(lowerSearch)) ||
                        e.Position.ToLower().Contains(lowerSearch) ||
                        e.Phone.ToLower().Contains(lowerSearch));
                }

                EmployeesDataGrid.ItemsSource = query.ToList();
            }
        }

        private void ClearFields()
        {
            LastNameTextBox.Clear();
            FirstNameTextBox.Clear();
            MiddleNameTextBox.Clear();
            PositionTextBox.Clear();
            PhoneTextBox.Clear();
            HireDatePicker.SelectedDate = null;
        }

        private void RefreshEmployeesButton_Click(object sender, RoutedEventArgs e)
        {
            LoadEmployees(SearchTextBox.Text);
        }

        private void ToggleAddEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            AddEmployeeGroupBox.Visibility =
                AddEmployeeGroupBox.Visibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        private void CancelAddEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
            AddEmployeeGroupBox.Visibility = Visibility.Collapsed;
        }

        private void AddEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(PositionTextBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneTextBox.Text) ||
                HireDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заповніть обов'язкові поля: Прізвище, Ім'я, Посада, Телефон, Дата прийому.");
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    Employee newEmployee = new Employee
                    {
                        LastName = LastNameTextBox.Text,
                        FirstName = FirstNameTextBox.Text,
                        MiddleName = string.IsNullOrWhiteSpace(MiddleNameTextBox.Text) ? null : MiddleNameTextBox.Text,
                        Position = PositionTextBox.Text,
                        Phone = PhoneTextBox.Text,
                        HireDate = DateTime.SpecifyKind(HireDatePicker.SelectedDate.Value, DateTimeKind.Utc)
                    };

                    db.Employees.Add(newEmployee);
                    db.SaveChanges();
                }

                MessageBox.Show("Працівника успішно додано.");
                ClearFields();
                AddEmployeeGroupBox.Visibility = Visibility.Collapsed;
                LoadEmployees(SearchTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при додаванні працівника:\n" + ex.Message);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadEmployees(SearchTextBox.Text);
        }

        private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            LoadEmployees();
        }
    }
}