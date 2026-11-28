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
    /// Interaction logic for ServiceRequestsPage.xaml
    /// </summary>
    public partial class ServiceRequestsPage : Page
    {
        public ServiceRequestsPage()
        {
            InitializeComponent();
        }

        private void AddRequest_Click(object sender, RoutedEventArgs e)
        {
            RequestDetailsCard.Visibility = Visibility.Collapsed;
            AddRequestCard.Visibility = Visibility.Visible;

            TxtRequestNumber.Text = string.Empty;
            TxtCustomerName.Text = string.Empty;
            TxtCustomerPhone.Text = string.Empty;
            TxtCustomerEmail.Text = string.Empty;
            TxtAddress.Text = string.Empty;
            CmbService.SelectedIndex = -1;
            CmbServiceType.SelectedIndex = -1;
            TxtServiceCost.Text = string.Empty;
            DpRequestDate.SelectedDate = null;
            CmbPriority.SelectedIndex = -1;
            CmbStatus.SelectedIndex = -1;
            CmbTechnicianName.SelectedIndex = -1;
        }

        private void OpenDetails_Click(object sender, RoutedEventArgs e)
        {
            AddRequestCard.Visibility = Visibility.Collapsed;
            RequestDetailsCard.Visibility = Visibility.Visible;
        }

        private void SaveRequest_Click(object sender, RoutedEventArgs e)
        {
            AddRequestCard.Visibility = Visibility.Collapsed;
        }

        private void CloseAddCard_Click(object sender, RoutedEventArgs e)
        {
            AddRequestCard.Visibility = Visibility.Collapsed;
        }

        private void CloseDetailsCard_Click(object sender, RoutedEventArgs e)
        {
            RequestDetailsCard.Visibility = Visibility.Collapsed;
        }

        private void FilterRequests_Click(object sender, RoutedEventArgs e)
        {
            string search = TxtSearch.Text.Trim();
            string status = (CmbFilterStatus.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "الكل";
            string priority = (CmbFilterPriority.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "الكل";
            var date = DpFilterDate.SelectedDate;

            if (status != "الكل")
            {
                if (status == "جديد")
                {
                }
                else if (status == "قيد التنفيذ")
                {
                }
                else if (status == "مكتمل")
                {
                }
                else if (status == "ملغي")
                {
                }
            }

            if (priority != "الكل")
            {
                if (priority == "منخفضة")
                {
                }
                else if (priority == "متوسطة")
                {
                }
                else if (priority == "عالية")
                {
                }
                else if (priority == "عاجلة")
                {
                }
            }

            if (date != null)
            {
            }

            if (!string.IsNullOrEmpty(search))
            {
            }

        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = string.Empty;
            CmbFilterStatus.SelectedIndex = 0;
            CmbFilterPriority.SelectedIndex = 0;
            DpFilterDate.SelectedDate = null;
        }








    }
}
