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
    /// Interaction logic for SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
            CompanyInfoViewPanel.Visibility = Visibility.Visible;
            CompanyInfoEditPanel.Visibility = Visibility.Collapsed;
        }

        private void btnEditCompanyInfo_Click(object sender, RoutedEventArgs e)
        {
            TxtCompanyName.Text = txtCompanyName.Text;
            TxtCompanyPhone.Text = txtCompanyPhone.Text;
            TxtCompanyEmail.Text = txtCompanyEmail.Text;
            TxtCompanyAddress.Text = txtCompanyAddress.Text;
            CompanyInfoViewPanel.Visibility = Visibility.Collapsed;
            CompanyInfoEditPanel.Visibility = Visibility.Visible;
        }

        private void btnSaveCompanyInfo_Click(object sender, RoutedEventArgs e)
        {
            txtCompanyName.Text = TxtCompanyName.Text;
            txtCompanyPhone.Text = TxtCompanyPhone.Text;
            txtCompanyEmail.Text = TxtCompanyEmail.Text;
            txtCompanyAddress.Text = TxtCompanyAddress.Text;
            CompanyInfoEditPanel.Visibility = Visibility.Collapsed;
            CompanyInfoViewPanel.Visibility = Visibility.Visible;
        }

        private void btnCancelCompanyInfo_Click(object sender, RoutedEventArgs e)
        {
            CompanyInfoEditPanel.Visibility = Visibility.Collapsed;
            CompanyInfoViewPanel.Visibility = Visibility.Visible;
        }

        private void btnSaveFinanceSettings_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnChangeMyPassword_Click(object sender, RoutedEventArgs e)
        {
            PwdCurrentPassword.Clear();
            PwdNewPassword.Clear();
            PwdConfirmPassword.Clear();
        }

        private void btnSaveNotificationSettings_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
