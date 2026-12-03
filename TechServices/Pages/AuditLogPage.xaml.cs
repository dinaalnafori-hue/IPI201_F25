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
    /// Interaction logic for AuditLogPage.xaml
    /// </summary>
    public partial class AuditLogPage : Page
    {
        public AuditLogPage()
        {
            InitializeComponent();
            LogDetailsPanel.Visibility = Visibility.Collapsed;
        }

        private void btnFilterLogs_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            TxtSearchLog.Clear();
            CmbFilterActionType.SelectedIndex = 0;
            CmbFilterModule.SelectedIndex = 0;
            DpFromDate.SelectedDate = null;
            DpToDate.SelectedDate = null;
        }

        private void btnViewLogDetails_Click(object sender, RoutedEventArgs e)
        {
            LogDetailsPanel.Visibility = Visibility.Visible;
        }

        private void btnSaveForm_Click(object sender, RoutedEventArgs e)
        {
            LogDetailsPanel.Visibility = Visibility.Collapsed;
        }

        private void btnCloseLogDetails_Click(object sender, RoutedEventArgs e)
        {
            LogDetailsPanel.Visibility = Visibility.Collapsed;
        }
    }
}
