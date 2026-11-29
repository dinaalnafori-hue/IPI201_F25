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
    /// Interaction logic for InventoryPage.xaml
    /// </summary>
    public partial class InventoryPage : Page
    {
        public InventoryPage()
        {
            InitializeComponent();
            InventoryActionPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowInventoryActionPanel()
        {
            InventoryActionPanel.Visibility = Visibility.Visible;
        }

        private void HideInventoryActionPanel()
        {
            InventoryActionPanel.Visibility = Visibility.Collapsed;
        }

        private void InventoryGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InventoryGrid.SelectedItem == null)
                return;
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            ShowInventoryActionPanel();
        }

        private void EditItem_Click(object sender, RoutedEventArgs e)
        {
            if (InventoryGrid.SelectedItem == null)
                return;

            ShowInventoryActionPanel();
        }

        private void StockMovements_Click(object sender, RoutedEventArgs e)
        {
        }

        private void SaveItem_Click(object sender, RoutedEventArgs e)
        {
            HideInventoryActionPanel();
        }
    }
}
