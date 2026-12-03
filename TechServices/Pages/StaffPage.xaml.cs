using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Interaction logic for StaffPage.xaml
    /// </summary>
    public partial class StaffPage : Page
    {
        public StaffPage()
        {
            InitializeComponent();
        }
        private void show_detail()
        {
            ProfileCard.Visibility = Visibility.Collapsed;
            SaffCard.Visibility = Visibility.Visible;

            TxtName.Text = string.Empty;
            CmbGender.SelectedIndex = -1;
            TxtPhone.Text = string.Empty;
            DpHireDate.Text = string.Empty;
            CmbRole.SelectedIndex = -1;
            TxtSalary.Text = string.Empty;
            CmbStatus.SelectedIndex = -1;
            CmbFilterRole.SelectedIndex = -1;
        }


        private void Add_Click(object sender, RoutedEventArgs e)
        {
            show_detail();

        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            ProfileCard.Visibility = Visibility.Collapsed;
            SaffCard.Visibility = Visibility.Visible;
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            SaffCard.Visibility = Visibility.Collapsed;
            ProfileCard.Visibility = Visibility.Visible;
        }

        private void ToggleStatus_Click(object sender, RoutedEventArgs e)
        {
      
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string searchText = TxtSearch.Text.Trim();
        }

        private void FilterRole_Click(object sender, RoutedEventArgs e)
        {
            string selectedRole = (CmbFilterRole.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(selectedRole) || selectedRole == "الكل")
            {
                return;
            }

            if (selectedRole == "موظف ")
            {

            }

            if (selectedRole == " استقبال")
            {

            }

            if (selectedRole == " محاسب")
            {

            }

            if (selectedRole == "مسؤول عن المخزون ")
            {

            }

            if (selectedRole == "فني ")
            {

            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaffCard.Visibility = Visibility.Collapsed;
        }

        private void CloseForm_Click(object sender, RoutedEventArgs e)
        {
            SaffCard.Visibility = Visibility.Collapsed;
        }

        private void CloseProfile_Click(object sender, RoutedEventArgs e)
        {
            ProfileCard.Visibility = Visibility.Collapsed;
        }
    }
}

