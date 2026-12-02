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
    /// Interaction logic for UsersPage.xaml
    /// </summary>
    public partial class UsersPage : Page
    {
        public UsersPage()
        {
            InitializeComponent();
            UserFormPanel.Visibility = Visibility.Collapsed;
            ResetPasswordPanel.Visibility = Visibility.Collapsed;
            StatusPanel.Visibility = Visibility.Collapsed;
        }

        private void btnSearchUsers_Click(object sender, RoutedEventArgs e)
        {
           
        }
       
        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            ResetPasswordPanel.Visibility = Visibility.Collapsed;
            StatusPanel.Visibility = Visibility.Collapsed;
            UserFormPanel.Visibility = Visibility.Visible;
        }

        private void btnEditUser_Click(object sender, RoutedEventArgs e)
        {
            ResetPasswordPanel.Visibility = Visibility.Collapsed;
            StatusPanel.Visibility = Visibility.Collapsed;
            UserFormPanel.Visibility = Visibility.Visible;
        }

        private void btnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            UserFormPanel.Visibility = Visibility.Collapsed;
            StatusPanel.Visibility = Visibility.Collapsed;
            PwdOldPassword.Clear();
            PwdNewPassword.Clear();
            PwdConfirmPassword.Clear();
            ResetPasswordPanel.Visibility = Visibility.Visible;
        }

        private void btnToggleUserStatus_Click(object sender, RoutedEventArgs e)
        {
            UserFormPanel.Visibility = Visibility.Collapsed;
            ResetPasswordPanel.Visibility = Visibility.Collapsed;
            CmbCurrentStatus.SelectedIndex = -1;
            CmbNewStatus.SelectedIndex = -1;
            StatusPanel.Visibility = Visibility.Visible;
        }

        private void btnSaveUser_Click(object sender, RoutedEventArgs e)
        {
            UserFormPanel.Visibility = Visibility.Collapsed;
        }

        private void btnCancelUserForm_Click(object sender, RoutedEventArgs e)
        {
            UserFormPanel.Visibility = Visibility.Collapsed;
        }

        private void btnSavepass_Click(object sender, RoutedEventArgs e)
        {
            ResetPasswordPanel.Visibility = Visibility.Collapsed;
        }

        private void btnCancelpassForm_Click(object sender, RoutedEventArgs e)
        {
            ResetPasswordPanel.Visibility = Visibility.Collapsed;
        }
        private void btnSaveStatus_Click(object sender, RoutedEventArgs e)
        {
            StatusPanel.Visibility = Visibility.Collapsed;
        }

        private void btnCancelStatus_Click(object sender, RoutedEventArgs e)
        {
            StatusPanel.Visibility = Visibility.Collapsed;
        }
    }
}
