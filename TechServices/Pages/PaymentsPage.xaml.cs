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
    /// Interaction logic for PaymentsPage.xaml
    /// </summary>
    public partial class PaymentsPage : Page
    {
        public PaymentsPage()
        {
            InitializeComponent();
            PaymentActionPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowPaymentActionPanel()
        {
            PaymentActionPanel.Visibility = Visibility.Visible;
        }

        private void HidePaymentActionPanel()
        {
            PaymentActionPanel.Visibility = Visibility.Collapsed;
        }

        private void PaymentsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PaymentsGrid.SelectedItem == null)
                return;
        }

        private void RecordPayment_Click(object sender, RoutedEventArgs e)
        {
            ShowPaymentActionPanel();
        }

        private void ViewPaymentDetails_Click(object sender, RoutedEventArgs e)
        {
            ShowPaymentActionPanel();
        }

        private void SavePayment_Click(object sender, RoutedEventArgs e)
        {
            HidePaymentActionPanel();
        }
    }
}
