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
    /// Interaction logic for SuppliersPage.xaml
    /// </summary>
    public partial class SuppliersPage : Page
    {
        public SuppliersPage()
        {
            InitializeComponent();
            SupplierActionPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowSupplierActionPanel()
        {
            SupplierActionPanel.Visibility = Visibility.Visible;
        }

        private void HideSupplierActionPanel()
        {
            SupplierActionPanel.Visibility = Visibility.Collapsed;
        }

        private void SuppliersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SuppliersGrid.SelectedItem == null)
                return;
        }

        private void AddSupplier_Click(object sender, RoutedEventArgs e)
        {
            ShowSupplierActionPanel();
        }

        private void EditSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (SuppliersGrid.SelectedItem == null)
                return;

            ShowSupplierActionPanel();
        }

        private void ViewSupplierPurchases_Click(object sender, RoutedEventArgs e)
        {
            if (SuppliersGrid.SelectedItem == null)
                return;
        }

        private void SaveSupplier_Click(object sender, RoutedEventArgs e)
        {
            HideSupplierActionPanel();
        }
    }
}
