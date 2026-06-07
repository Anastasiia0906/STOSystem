using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using STOSystem.Models;

namespace STOSystem
{
    public partial class OrdersPage : Page
    {
        private int? editingOrderId = null;

        public OrdersPage()
        {
            InitializeComponent();
            LoadComboBoxes();
            LoadOrders();
        }

        private void LoadComboBoxes()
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

                CarComboBox.ItemsSource = null;
                CarComboBox.SelectedIndex = -1;

                EmployeeComboBox.ItemsSource = db.Employees
                    .Select(e => new
                    {
                        e.EmployeeId,
                        DisplayName = e.LastName + " " +
                                      e.FirstName.Substring(0, 1) + "." +
                                      (e.MiddleName != null && e.MiddleName.Length > 0
                                          ? e.MiddleName.Substring(0, 1) + "."
                                          : "")
                    })
                    .ToList();

                ServiceComboBox.ItemsSource = db.Services
                    .Select(s => new
                    {
                        s.ServiceId,
                        s.ServiceName,
                        s.Price,
                        s.DurationMinutes,
                        DisplayName = s.ServiceName
                    })
                    .ToList();
            }
        }

        private void LoadCarsByClient(int clientId)
        {
            using (var db = new AppDbContext())
            {
                var cars = db.Cars
                    .Where(c => c.ClientId == clientId)
                    .Select(c => new
                    {
                        c.CarId,
                        DisplayName = c.Brand + " " + c.Model + " | " + c.PlateNumber
                    })
                    .ToList();

                CarComboBox.ItemsSource = cars;
                CarComboBox.SelectedIndex = -1;

                if (cars.Count == 0)
                {
                    MessageBox.Show("У цього клієнта немає автомобілів.");
                }
            }
        }

        private void ClientComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClientComboBox.SelectedValue == null)
            {
                CarComboBox.ItemsSource = null;
                CarComboBox.SelectedIndex = -1;
                return;
            }

            int clientId = (int)ClientComboBox.SelectedValue;
            LoadCarsByClient(clientId);
        }

        private void LoadOrders()
        {
            using (var db = new AppDbContext())
            {
                var orders = db.Orders
                    .Include(o => o.Client)
                    .Include(o => o.Car)
                    .Include(o => o.Employee)
                    .Select(o => new
                    {
                        o.OrderId,

                        ClientName = o.Client.LastName + " " +
                                     o.Client.FirstName.Substring(0, 1) + "." +
                                     (o.Client.MiddleName != null && o.Client.MiddleName.Length > 0
                                         ? o.Client.MiddleName.Substring(0, 1) + "."
                                         : ""),

                        CarName = o.Car.Brand + " " + o.Car.Model + " | " + o.Car.PlateNumber,

                        EmployeeName = o.Employee.LastName + " " +
                                       o.Employee.FirstName.Substring(0, 1) + "." +
                                       (o.Employee.MiddleName != null && o.Employee.MiddleName.Length > 0
                                           ? o.Employee.MiddleName.Substring(0, 1) + "."
                                           : ""),

                        TotalPrice = $"{o.TotalPrice:F2}",
                        EmployeeSalary = $"{(o.TotalPrice * o.Employee.SalaryPercent / 100):F2}",
                        o.Notes,
                        o.Status,
                        OrderDate = o.OrderDate.ToShortDateString(),
                        EndDate = o.EndDate == null ? "" : o.EndDate.Value.ToShortDateString()
                    })
                    .ToList();

                OrdersDataGrid.ItemsSource = orders;
            }
        }

        private void ServiceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ServiceComboBox.SelectedItem == null)
                return;

            dynamic selectedService = ServiceComboBox.SelectedItem;

            NotesTextBox.Text = selectedService.ServiceName;
            TotalPriceTextBox.Text = selectedService.Price.ToString();

            if (selectedService.DurationMinutes != null)
            {
                DurationTextBox.Text = selectedService.DurationMinutes.ToString();
            }
            else
            {
                DurationTextBox.Clear();
            }
        }

        private void ClearFields()
        {
            editingOrderId = null;

            ClientComboBox.SelectedIndex = -1;

            CarComboBox.ItemsSource = null;
            CarComboBox.SelectedIndex = -1;

            EmployeeComboBox.SelectedIndex = -1;
            ServiceComboBox.SelectedIndex = -1;

            NotesTextBox.Clear();
            DurationTextBox.Clear();
            TotalPriceTextBox.Clear();

            StatusComboBox.SelectedIndex = -1;
            OrderDatePicker.SelectedDate = null;
            EndDatePicker.SelectedDate = null;

            SaveOrderButton.Content = "Зберегти";
            AddOrderGroupBox.Header = "Нове замовлення";
        }

        private void RefreshOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            LoadComboBoxes();
            LoadOrders();
            ClearFields();
        }

        private void ToggleAddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
            AddOrderGroupBox.Visibility = Visibility.Visible;
        }

        private void CancelAddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
            AddOrderGroupBox.Visibility = Visibility.Collapsed;
        }

        private void EditOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Оберіть замовлення для редагування.");
                return;
            }

            var selected = OrdersDataGrid.SelectedItem;
            var property = selected.GetType().GetProperty("OrderId");

            if (property == null)
            {
                MessageBox.Show("Не вдалося отримати ID замовлення.");
                return;
            }

            int orderId = (int)property.GetValue(selected)!;

            using (var db = new AppDbContext())
            {
                Order? order = db.Orders.FirstOrDefault(o => o.OrderId == orderId);

                if (order == null)
                {
                    MessageBox.Show("Замовлення не знайдено.");
                    return;
                }

                editingOrderId = order.OrderId;

                ClientComboBox.SelectedValue = order.ClientId;
                LoadCarsByClient(order.ClientId);
                CarComboBox.SelectedValue = order.CarId;

                EmployeeComboBox.SelectedValue = order.EmployeeId;

                NotesTextBox.Text = order.Notes;
                TotalPriceTextBox.Text = order.TotalPrice.ToString();
                OrderDatePicker.SelectedDate = order.OrderDate;
                EndDatePicker.SelectedDate = order.EndDate;

                foreach (ComboBoxItem item in StatusComboBox.Items)
                {
                    if (item.Content.ToString() == order.Status)
                    {
                        StatusComboBox.SelectedItem = item;
                        break;
                    }
                }

                SaveOrderButton.Content = "Зберегти зміни";
                AddOrderGroupBox.Header = "Редагування замовлення";
                AddOrderGroupBox.Visibility = Visibility.Visible;
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedValue == null ||
                CarComboBox.SelectedValue == null ||
                EmployeeComboBox.SelectedValue == null ||
                string.IsNullOrWhiteSpace(NotesTextBox.Text) ||
                string.IsNullOrWhiteSpace(TotalPriceTextBox.Text) ||
                StatusComboBox.SelectedItem == null ||
                OrderDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заповніть обов'язкові поля.");
                return;
            }

            if (!decimal.TryParse(TotalPriceTextBox.Text, out decimal totalPrice))
            {
                MessageBox.Show("Сума має бути числом.");
                return;
            }

            int clientId = (int)ClientComboBox.SelectedValue;
            int carId = (int)CarComboBox.SelectedValue;
            int employeeId = (int)EmployeeComboBox.SelectedValue;

            string status = ((ComboBoxItem)StatusComboBox.SelectedItem).Content.ToString()!;

            using (var db = new AppDbContext())
            {
                bool carBelongsToClient = db.Cars.Any(c =>
                    c.CarId == carId &&
                    c.ClientId == clientId);

                if (!carBelongsToClient)
                {
                    MessageBox.Show("Обране авто не належить цьому клієнту.");
                    return;
                }

                Employee? employee = db.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);

                if (employee == null)
                {
                    MessageBox.Show("Працівника не знайдено.");
                    return;
                }

                decimal employeeSalary = totalPrice * employee.SalaryPercent / 100;

                if (editingOrderId == null)
                {
                    Order newOrder = new Order
                    {
                        ClientId = clientId,
                        CarId = carId,
                        EmployeeId = employeeId,
                        TotalPrice = totalPrice,
                        EmployeeSalary = employeeSalary,
                        PaidToEmployee = 0,
                        Notes = NotesTextBox.Text,
                        Status = status,
                        OrderDate = DateTime.SpecifyKind(OrderDatePicker.SelectedDate.Value, DateTimeKind.Utc),
                        EndDate = EndDatePicker.SelectedDate == null
                            ? null
                            : DateTime.SpecifyKind(EndDatePicker.SelectedDate.Value, DateTimeKind.Utc)
                    };

                    db.Orders.Add(newOrder);
                    MessageBox.Show("Замовлення успішно додано.");
                }
                else
                {
                    Order? order = db.Orders.FirstOrDefault(o => o.OrderId == editingOrderId.Value);

                    if (order == null)
                    {
                        MessageBox.Show("Замовлення не знайдено.");
                        return;
                    }

                    order.ClientId = clientId;
                    order.CarId = carId;
                    order.EmployeeId = employeeId;
                    order.TotalPrice = totalPrice;
                    order.EmployeeSalary = employeeSalary;
                    order.Notes = NotesTextBox.Text;
                    order.Status = status;
                    order.OrderDate = DateTime.SpecifyKind(OrderDatePicker.SelectedDate.Value, DateTimeKind.Utc);
                    order.EndDate = EndDatePicker.SelectedDate == null
                        ? null
                        : DateTime.SpecifyKind(EndDatePicker.SelectedDate.Value, DateTimeKind.Utc);

                    MessageBox.Show("Замовлення успішно оновлено.");
                }

                db.SaveChanges();
            }

            ClearFields();
            AddOrderGroupBox.Visibility = Visibility.Collapsed;
            LoadOrders();
        }
    }
}