using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TechServices.Pages;

namespace TechServices
{
    /// <summary>
    /// Interaction logic for AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            ResetSidebarButtonsStyle();
            ContentFrame.Navigate(new HomePage());
        }

        private void ResetSidebarButtonsStyle()
        {
            var normalTextBrush = Brushes.White;

            foreach (var child in SidebarMenu.Children)
            {
                if (child is Button btn && btn.Tag != null)
                {
                    btn.IsEnabled = true;
                    btn.Opacity = 1.0;
                    btn.Background = Brushes.Transparent;
                    btn.BorderBrush = Brushes.Transparent;
                    btn.BorderThickness = new Thickness(0);
                    btn.Foreground = normalTextBrush;
                }
            }
        }
        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button clickedButton)
                return;
            var normalTextBrush = (Brush?)TryFindResource("MutedTextBrush") ?? Brushes.Gray;
            var activeBgBrush = (Brush)TryFindResource("PrimaryBrush") ?? Brushes.DodgerBlue;
            var activeTextBrush = (Brush)TryFindResource("TxtBrush") ?? Brushes.White;
            string section = (clickedButton.Tag?.ToString() ?? string.Empty).Trim();
            ResetSidebarButtonsStyle();

            if (!string.IsNullOrEmpty(section))
            {
                clickedButton.Background = activeBgBrush;
                clickedButton.Foreground = activeTextBrush;
            }

            Page? targetPage = section switch
            {
                "Home" => new HomePage(),
                "Customer" => new CustomersPage(),
                "Staff" => new StaffPage(),
                "ServiceRequests" => new ServiceRequestsPage(),
                "RequestTracking" => new RequestTrackingPage(),
                "TaskAssignment" => new TaskAssignmentPage(),
                "ServicesPricing" => new ServicesPricingPage(),
                "Invoices" => new InvoicesPage(),
                "Payments" => new PaymentsPage(),
                "Inventory" => new InventoryPage(),
                "Suppliers" => new SuppliersPage(),
                "Purchases" => new PurchasesPage(),
                "Expenses" => new ExpensesPage(),
                "Reports" => new ReportsPage(),
                "Users" => new UsersPage(),
                "AuditLog" => new AuditLogPage(),
                "Notifications" => new NotificationsPage(),
                "Settings" => new SettingsPage(),
                _ => null
            };

            if (targetPage != null)
            {
                ContentFrame.Navigate(targetPage);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "هل أنتِ متأكدة من تسجيل الخروج؟",
                "تأكيد تسجيل الخروج",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}
        
