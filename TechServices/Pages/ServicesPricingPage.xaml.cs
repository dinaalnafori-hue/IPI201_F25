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
    /// Interaction logic for ServicesPricingPage.xaml
    /// </summary>
    public partial class ServicesPricingPage : Page
    {
        public ServicesPricingPage()
        {
            InitializeComponent();
            ServiceActionPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowServiceActionPanel()
        {
            ServiceActionPanel.Visibility = Visibility.Visible;
        }

        private void HideServiceActionPanel()
        {
            ServiceActionPanel.Visibility = Visibility.Collapsed;
        }

        private void ServicesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ServicesGrid.SelectedItem == null)
                return;
        }

        private void AddService_Click(object sender, RoutedEventArgs e)
        {
            ShowServiceActionPanel();
        }

        private void EditPrice_Click(object sender, RoutedEventArgs e)
        {
            ShowServiceActionPanel();
        }

        private void DeleteOrDisableService_Click(object sender, RoutedEventArgs e)
        {
            if (ServicesGrid.SelectedItem == null)
                return;
        }

        private void SaveService_Click(object sender, RoutedEventArgs e)
        {
            HideServiceActionPanel();
        }

    }
}
