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
    /// Interaction logic for InvoicesPage.xaml
    /// </summary>
    public partial class InvoicesPage : Page
    {
        public InvoicesPage()
        {
            InitializeComponent();
            InvoiceActionPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowInvoiceActionPanel()
        {
            InvoiceActionPanel.Visibility = Visibility.Visible;
        }

        private void HideInvoiceActionPanel()
        {
            InvoiceActionPanel.Visibility = Visibility.Collapsed;
        }

        private void InvoicesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InvoicesGrid.SelectedItem == null)
                return;
        }

        private void CreateInvoice_Click(object sender, RoutedEventArgs e)
        {
            ShowInvoiceActionPanel();
        }

        private void ViewOrPrintInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (InvoicesGrid.SelectedItem == null)
                return;
        }

        private void SaveInvoice_Click(object sender, RoutedEventArgs e)
        {
            HideInvoiceActionPanel();
        }
    }
}
