using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace STOSystem
{
    public partial class FinancePage : Page
    {
        public FinancePage()
        {
            InitializeComponent();
            LoadEmployees();
            LoadFinanceData();
        }

        private void LoadEmployees()
        {
            using (var db = new AppDbContext())
            {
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
            }
        }

        private void LoadFinanceData()
        {
            using (var db = new AppDbContext())
            {
                var orders = db.Orders
                    .Include(o => o.Employee)
                    .Include(o => o.Car)
                    .Select(o => new
                    {
                        o.OrderId,

                        EmployeeName = o.Employee.LastName + " " +
                                       o.Employee.FirstName.Substring(0, 1) + "." +
                                       (o.Employee.MiddleName != null && o.Employee.MiddleName.Length > 0
                                           ? o.Employee.MiddleName.Substring(0, 1) + "."
                                           : ""),

                        WorkDone = o.Notes ?? "",

                        CarName = o.Car.Brand + " " +
                                  o.Car.Model + " | " +
                                  o.Car.PlateNumber,

                        TotalPrice = $"{o.TotalPrice:F2}",

                        SalaryPercent = $"{o.Employee.SalaryPercent:F1}",

                        EmployeeSalary = $"{(o.TotalPrice * o.Employee.SalaryPercent / 100):F2}",

                        PaidToEmployee = $"{o.PaidToEmployee:F2}",

                        SalaryDebt = $"{((o.TotalPrice * o.Employee.SalaryPercent / 100) - o.PaidToEmployee):F2}",

                        EndDate = o.EndDate == null
                            ? o.OrderDate.ToShortDateString()
                            : o.EndDate.Value.ToShortDateString()
                    })
                    .ToList();

                FinanceDataGrid.ItemsSource = orders;

                decimal totalIncome = db.Orders
                    .Select(o => (decimal?)o.TotalPrice)
                    .Sum() ?? 0;

                decimal totalSalary = db.Orders
                    .Include(o => o.Employee)
                    .Select(o => (decimal?)(o.TotalPrice * o.Employee.SalaryPercent / 100))
                    .Sum() ?? 0;

                decimal totalPaid = db.Orders
                    .Select(o => (decimal?)o.PaidToEmployee)
                    .Sum() ?? 0;

                decimal netProfit = totalIncome - totalSalary;

                TotalIncomeText.Text = $"{totalIncome:F2} грн";
                TotalSalaryText.Text = $"{totalSalary:F2} грн";
                TotalPaidText.Text = $"{totalPaid:F2} грн";
                NetProfitText.Text = $"{netProfit:F2} грн";
            }
        }

        private void CalculateSalaryForEmployee(int employeeId, decimal percent)
        {
            using (var db = new AppDbContext())
            {
                var employee = db.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);

                if (employee == null)
                {
                    MessageBox.Show("Працівника не знайдено.");
                    return;
                }

                employee.SalaryPercent = percent;

                var orders = db.Orders
                    .Where(o => o.EmployeeId == employeeId)
                    .ToList();

                foreach (var order in orders)
                {
                    order.EmployeeSalary = order.TotalPrice * percent / 100;
                }

                db.SaveChanges();
            }
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Оберіть працівника.");
                return;
            }

            if (!decimal.TryParse(SalaryPercentTextBox.Text, out decimal percent))
            {
                MessageBox.Show("Відсоток має бути числом.");
                return;
            }

            int employeeId = (int)EmployeeComboBox.SelectedValue;

            CalculateSalaryForEmployee(employeeId, percent);

            MessageBox.Show("Розрахунок виконано.");

            LoadEmployees();
            LoadFinanceData();
        }

        private void EmployeeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EmployeeComboBox.SelectedValue == null)
                return;

            int employeeId = (int)EmployeeComboBox.SelectedValue;

            using (var db = new AppDbContext())
            {
                var employee = db.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);

                if (employee != null)
                {
                    SalaryPercentTextBox.Text = employee.SalaryPercent.ToString();
                }
            }
        }

        private void SaveFinanceButton_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Оберіть працівника.");
                return;
            }

            if (!decimal.TryParse(SalaryPercentTextBox.Text, out decimal percent))
            {
                MessageBox.Show("Відсоток має бути числом.");
                return;
            }

            decimal paid = 0;

            if (!string.IsNullOrWhiteSpace(PaidToEmployeeTextBox.Text))
            {
                if (!decimal.TryParse(PaidToEmployeeTextBox.Text, out paid))
                {
                    MessageBox.Show("Сума виданих коштів має бути числом.");
                    return;
                }

                if (paid < 0)
                {
                    MessageBox.Show("Сума виданих коштів не може бути від'ємною.");
                    return;
                }
            }

            int employeeId = (int)EmployeeComboBox.SelectedValue;

            using (var db = new AppDbContext())
            {
                var employee = db.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);

                if (employee == null)
                {
                    MessageBox.Show("Працівника не знайдено.");
                    return;
                }

                employee.SalaryPercent = percent;

                var orders = db.Orders
                    .Where(o => o.EmployeeId == employeeId)
                    .OrderByDescending(o => o.EndDate ?? o.OrderDate)
                    .ToList();

                foreach (var order in orders)
                {
                    order.EmployeeSalary = order.TotalPrice * percent / 100;
                }

                if (paid > 0)
                {
                    decimal totalEarned = orders.Sum(o => o.TotalPrice * percent / 100);
                    decimal alreadyPaid = orders.Sum(o => o.PaidToEmployee);
                    decimal availableToPay = totalEarned - alreadyPaid;

                    if (availableToPay <= 0)
                    {
                        MessageBox.Show(
                            "Працівнику вже видано всю зароблену суму.\n\n" +
                            $"Зароблено: {totalEarned:F2} грн\n" +
                            $"Вже видано: {alreadyPaid:F2} грн\n" +
                            $"Доступно до видачі: 0.00 грн");

                        return;
                    }

                    if (paid > availableToPay)
                    {
                        MessageBox.Show(
                            "Не можна видати більше, ніж працівник заробив.\n\n" +
                            $"Зароблено: {totalEarned:F2} грн\n" +
                            $"Вже видано: {alreadyPaid:F2} грн\n" +
                            $"Доступно до видачі: {availableToPay:F2} грн");

                        return;
                    }

                    var lastOrder = orders.FirstOrDefault();

                    if (lastOrder != null)
                    {
                        lastOrder.PaidToEmployee += paid;
                    }
                }

                db.SaveChanges();
            }

            MessageBox.Show("Фінансові дані збережено.");

            PaidToEmployeeTextBox.Clear();
            LoadEmployees();
            LoadFinanceData();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadEmployees();
            LoadFinanceData();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.ShowHomeFromPage();
            }
        }
    }
}