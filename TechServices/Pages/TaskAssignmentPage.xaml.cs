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
    /// Interaction logic for TaskAssignmentPage.xaml
    /// </summary>
    public partial class TaskAssignmentPage : Page
    {
        public TaskAssignmentPage()
        {
            InitializeComponent();
            TaskActionPanel.Visibility = Visibility.Collapsed;
        }

        private void TasksGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }

        private void ShowTaskActionPanel()
        {
            TaskActionPanel.Visibility = Visibility.Visible;
        }

        private void HideTaskActionPanel()
        {
            TaskActionPanel.Visibility = Visibility.Collapsed;
        }

        private void CreateTask_Click(object sender, RoutedEventArgs e)
        {
            ShowTaskActionPanel();
        }

        private void AssignTask_Click(object sender, RoutedEventArgs e)
        {
            ShowTaskActionPanel();
        }

        private void ReassignTask_Click(object sender, RoutedEventArgs e)
        {
            ShowTaskActionPanel();
        }

        private void SaveTask_Click(object sender, RoutedEventArgs e)
        {
            HideTaskActionPanel();
        }

    }
}
