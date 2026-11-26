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
    /// Interaction logic for CustomersPage.xaml
    /// </summary>
    public partial class CustomersPage : Page
    {
        public CustomersPage()
        {
            InitializeComponent();
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            DetailsCard.Visibility = Visibility.Collapsed;
            FormCard.Visibility = Visibility.Visible;

            TxtFullName.Text = string.Empty;
            TxtPhone.Text = string.Empty;
            TxtEmail.Text = string.Empty;
            TxtAddress.Text = string.Empty;
            CmbService.Text = string.Empty;
            TxtNotes.Text = string.Empty;
            CmbFilterRole.SelectedIndex = 0;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            DetailsCard.Visibility = Visibility.Collapsed;
            FormCard.Visibility = Visibility.Visible;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            FormCard.Visibility = Visibility.Collapsed;
            DetailsCard.Visibility = Visibility.Visible;
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string searchText = TxtSearchCustomer.Text.Trim();
        }

        private void FilterRole_Click(object sender, RoutedEventArgs e)
        {
            string selectedStatus = (CmbFilterRole.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(selectedStatus) || selectedStatus == "الكل")
            {
                return;
            }
            if (selectedStatus == "منتهية")
            {

            }
            if (selectedStatus == "قيد الاجراء")
            {

            }
        }

        private void SaveForm_Click(object sender, RoutedEventArgs e)
        {
            FormCard.Visibility = Visibility.Collapsed;
        }

        private void CloseForm_Click(object sender, RoutedEventArgs e)
        {
            FormCard.Visibility = Visibility.Collapsed;
        }

      

        private void CloseDetails_Click(object sender, RoutedEventArgs e)
        {
            DetailsCard.Visibility = Visibility.Collapsed;
        }

       
    }
}
