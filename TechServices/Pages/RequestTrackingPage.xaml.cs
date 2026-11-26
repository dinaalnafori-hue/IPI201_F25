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
    /// Interaction logic for RequestTrackingPage.xaml
    /// </summary>
    public partial class RequestTrackingPage : Page
    {
        public RequestTrackingPage()
        {
            InitializeComponent();
            ActionPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowActionPanel()
        {
            ActionPanel.Visibility = Visibility.Visible;
        }

        private void RequestsListGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RequestsListGrid.SelectedItem == null)
                return;
        }

        private void EditRequest_Click(object sender, RoutedEventArgs e)
        {
            ShowActionPanel();
        }

        private void AssignTechnician_Click(object sender, RoutedEventArgs e)
        {
            ShowActionPanel();
        }

        private void ChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            ShowActionPanel();
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            ActionPanel.Visibility = Visibility.Collapsed;
        }
    }


}

