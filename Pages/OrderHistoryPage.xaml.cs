using System.Windows;
using System.Windows.Controls;
using Core;

namespace Marketplace.Pages
{
    public partial class OrderHistoryPage : Page
    {
        public OrderHistoryPage()
        {
            InitializeComponent();
            if (!Core.Core.IsUser()) { MessageBox.Show("Войдите в систему"); return; }
            LoadOrders(true);
        }

        private void LoadOrders(bool newFirst)
        {
            lstOrders.ItemsSource = Core.Core.GetUserOrders(newFirst);
        }

        private void SortNew_Click(object sender, RoutedEventArgs e) => LoadOrders(true);
        private void SortOld_Click(object sender, RoutedEventArgs e) => LoadOrders(false);

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            NavigationService.Navigate(new OrderDetailsPage(id));
        }
    }
}