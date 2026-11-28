using System.IO.Packaging;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TechServices
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void ShowPassword_Changed(object sender, RoutedEventArgs e)
        {
            if (chkShowPassword.IsChecked == true)
            {
                PasswordInputVisible.Text = PasswordInput.Password;
                PasswordInputVisible.Visibility = Visibility.Visible;
                PasswordInput.Visibility = Visibility.Collapsed;
            }
            else
            {
                PasswordInput.Password = PasswordInputVisible.Text;
                PasswordInput.Visibility = Visibility.Visible;
                PasswordInputVisible.Visibility = Visibility.Collapsed;
            }
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string pass = chkShowPassword.IsChecked == true ? PasswordInputVisible.Text : PasswordInput.Password;

            ErrorText.Visibility = Visibility.Collapsed;
            if (string.IsNullOrWhiteSpace(UsernameBox.Text))
            {
                ErrorText.Visibility = Visibility.Visible;
                ErrorText.Text=("أدخل اسم المستخدم");
                return;
            }

            if (string.IsNullOrWhiteSpace(pass))
            {
                ErrorText.Visibility = Visibility.Visible;
                ErrorText.Text=("أدخل كلمة السر");
                return;
            }

            if (RoleBox.SelectedItem == null)
            {
                ErrorText.Visibility = Visibility.Visible;
                ErrorText.Text=("اختر نوع الحساب");
                return;
            }

            ComboBoxItem? selectedRole = RoleBox.SelectedItem as ComboBoxItem;

            if (selectedRole == null)
            {
                MessageBox.Show("اختر نوع الحساب");
                return;
            }

            string role = selectedRole.Tag?.ToString() ?? "";

            switch (role)
            {
                case "Admin":
                    new AdminWindow().Show();
                    break;

                case "Receptionist":
                    new ReceptionistWindow().Show();
                    break;

                case "Storage Officer":
                    new StorageOfficerWindow().Show();
                    break;

                case "Technician":
                    new TechnicianWindow().Show();
                    break;

                case "Customer":
                    new CustomerWindow().Show();
                    break;

                case "Accountant":
                    new AccountantWindow().Show();
                    break;
            }

            this.Close();
        }
        private void CreateAccount_Click(object sender, RoutedEventArgs e)
        {
            CreateCustomerAccountWindow registerWindow = new CreateCustomerAccountWindow();
            registerWindow.Owner = this;
            registerWindow.Show();
            this.Hide();
        }
        private void BtnDatabase_Click(object sender,RoutedEventArgs e)
        {
            DatabaseConnectionWindow connectionWindow = new DatabaseConnectionWindow();
            connectionWindow.ShowDialog();
        }
    }

        
    }
