using System.Linq;
using System.Windows;

namespace STOSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowHome();
        }

        public void ShowHomeFromPage()
        {
            ShowHome();
        }

        private void ShowHome()
        {
            HomeDashboard.Visibility = Visibility.Visible;
            MainFrame.Visibility = Visibility.Collapsed;
            MainFrame.Content = null;

            LoadDashboardInfo();
        }

        private void ShowPage(object page)
        {
            HomeDashboard.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Content = page;
        }

        private void LoadDashboardInfo()
        {
            using (var db = new AppDbContext())
            {
                int clientsCount = db.Clients.Count();
                int carsCount = db.Cars.Count();
                int employeesCount = db.Employees.Count();
                int ordersCount = db.Orders.Count();

                decimal totalIncome = db.Orders
                    .Select(o => (decimal?)o.TotalPrice)
                    .Sum() ?? 0;

                decimal averageOrder = ordersCount > 0
                    ? totalIncome / ordersCount
                    : 0;

                int activeOrders = db.Orders.Count(o => o.Status == "В роботі");
                int completedOrders = db.Orders.Count(o => o.Status == "Виконано" || o.Status == "Completed");
                int waitingOrders = db.Orders.Count(o => o.Status == "Нове");

                ClientsCountText.Text = clientsCount.ToString();
                CarsCountText.Text = carsCount.ToString();
                EmployeesCountText.Text = employeesCount.ToString();
                OrdersCountCardText.Text = ordersCount.ToString();

                ActiveOrdersText.Text = $"• Активні замовлення: {activeOrders}";
                CompletedOrdersText.Text = $"• Виконані замовлення: {completedOrders}";
                WaitingOrdersText.Text = $"• Очікують виконання: {waitingOrders}";

                TotalIncomeText.Text = $"Загальний дохід: {totalIncome:F2} грн";
                OrdersCountText.Text = $"Кількість замовлень: {ordersCount}";
                AverageOrderText.Text = $"Середній чек: {averageOrder:F2} грн";
            }
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            ShowHome();
        }

        private void ClientsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new ClientsPage());
        }

        private void CarsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new CarsPage());
        }

        private void EmployeesButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new EmployeesPage());
        }

        private void ServicesButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new ServicesPage());
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new OrdersPage());
        }

        private void FinanceButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPage(new FinancePage());
        }
    }
}