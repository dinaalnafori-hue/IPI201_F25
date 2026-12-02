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
    /// Interaction logic for ExpensesPage.xaml
    /// </summary>
    public partial class ExpensesPage : Page
    {
        public ExpensesPage()
        {
            InitializeComponent();
            ExpenseActionPanel.Visibility = Visibility.Collapsed;
        }
        private void ShowExpenseActionPanel()
        {
            ExpenseActionPanel.Visibility = Visibility.Visible;
        }

        private void HideExpenseActionPanel()
        {
            ExpenseActionPanel.Visibility = Visibility.Collapsed;
        }

        private void FilterExpenses_Changed(object sender, RoutedEventArgs e)
        {

        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ExpensesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ExpensesGrid.SelectedItem == null)
                return;
        }

        private void AddExpense_Click(object sender, RoutedEventArgs e)
        {
            ShowExpenseActionPanel();
        }

        private void EditExpense_Click(object sender, RoutedEventArgs e)
        {
            if (ExpensesGrid.SelectedItem == null)
                return;

            ShowExpenseActionPanel();
        }

        private void SaveExpense_Click(object sender, RoutedEventArgs e)
        {
            HideExpenseActionPanel();
        }
    }
}
