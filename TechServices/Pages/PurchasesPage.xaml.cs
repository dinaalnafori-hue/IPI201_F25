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
    /// Interaction logic for PurchasesPage.xaml
    /// </summary>
    public partial class PurchasesPage : Page
    {
        public PurchasesPage()
        {
            InitializeComponent();
            PurchaseActionPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowPurchaseActionPanel()
        {
            PurchaseActionPanel.Visibility = Visibility.Visible;
        }

        private void HidePurchaseActionPanel()
        {
            PurchaseActionPanel.Visibility = Visibility.Collapsed;
        }

        private void PurchasesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PurchasesGrid.SelectedItem == null)
                return;
        }

        private void CreatePurchase_Click(object sender, RoutedEventArgs e)
        {
            ShowPurchaseActionPanel();
        }

        private void ViewPurchaseDetails_Click(object sender, RoutedEventArgs e)
        {
            ShowPurchaseActionPanel();
        }

        private void SavePurchase_Click(object sender, RoutedEventArgs e)
        {
            HidePurchaseActionPanel();
        }
    }
}
