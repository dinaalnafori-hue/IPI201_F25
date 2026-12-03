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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TechServices.Pages
{
    /// <summary>
    /// Interaction logic for NotificationsPage.xaml
    /// </summary>
    public partial class NotificationsPage : Page
    {
        public NotificationsPage()
        {
            InitializeComponent();
            NotificationDetailsPanel.Visibility = Visibility.Collapsed;
        }

        private void btnFilterNotifications_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            NotificationDetailsPanel.Visibility = Visibility.Visible;
        }

        private void btnMarkAsRead_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSaveForm_Click(object sender, RoutedEventArgs e)
        {
            NotificationDetailsPanel.Visibility = Visibility.Collapsed;
        }

        private void btnCloseDetails_Click(object sender, RoutedEventArgs e)
        {
            NotificationDetailsPanel.Visibility = Visibility.Collapsed;
        }
    
}
}
