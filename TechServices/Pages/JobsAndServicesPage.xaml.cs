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
    /// Interaction logic for JobsAndServicesPage.xaml
    /// </summary>
    public partial class JobsAndServicesPage : Page
    {
        public JobsAndServicesPage()
        {
            InitializeComponent();
            ServicesPanel.Visibility = Visibility.Collapsed;
            JobsPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowJobsAndServicesPanel()
        {
            ServicesPanel.Visibility = Visibility.Visible;
            JobsPanel.Visibility = Visibility.Visible;
        }

        private void HideJobsAndServices()
        {
            ServicesPanel.Visibility = Visibility.Collapsed;
            JobsPanel.Visibility = Visibility.Collapsed;
        }

        private void JobsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (JobsGrid.SelectedItem == null)
                return;
        }

        private void ServicesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ServicesGrid.SelectedItem == null)
                return;
        }

        private void AddJob_Click(object sender, RoutedEventArgs e)
        {
            JobsPanel.Visibility = Visibility.Visible;
        }

        private void DeleteOrDisableJob_Click(object sender, RoutedEventArgs e)
        {
            if (JobsGrid.SelectedItem == null)
                return;
        }

        private void SaveJob_Click(object sender, RoutedEventArgs e)
        {
            JobsPanel.Visibility = Visibility.Collapsed;
        }

        private void AddService_Click(object sender, RoutedEventArgs e)
        {
            ServicesPanel.Visibility = Visibility.Visible;
        }

        private void EditPrice_Click(object sender, RoutedEventArgs e)
        {
            ServicesPanel.Visibility = Visibility.Collapsed;
        }

        private void DeleteOrDisableService_Click(object sender, RoutedEventArgs e)
        {
            if (ServicesGrid.SelectedItem == null)
                return;
        }

        private void SaveService_Click(object sender, RoutedEventArgs e)
        {
            ServicesPanel.Visibility = Visibility.Collapsed;
        }

    }
}
