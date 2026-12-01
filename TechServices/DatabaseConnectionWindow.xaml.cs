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
using System.Windows.Shapes;
using TechServices.SQL_Connection;
using System.Data.SqlClient;

namespace TechServices
{
    /// <summary>
    /// Interaction logic for DatabaseConnectionWindow.xaml
    /// </summary>
    public partial class DatabaseConnectionWindow : Window
    {
        public DatabaseConnectionWindow()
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

        private void CreateDatabase_Click(object sender, RoutedEventArgs e)
        {
            string server = txtServer.Text;
            string db = txtDb.Text;
            string username = txtUsername.Text;
            string pass = PasswordInput.Password;
            DatabaseInitializer din = new DatabaseInitializer();
            Connection.Connect(server, username, pass);
            if (din.CreateFullStructure(server, db, username, pass))
            {
                MessageBox.Show("Create Database is sucssful");
            }

            else 
            {
                MessageBox.Show("Create Database is failed"); 
            }
           

        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
            this.Close();
        }
    }
}