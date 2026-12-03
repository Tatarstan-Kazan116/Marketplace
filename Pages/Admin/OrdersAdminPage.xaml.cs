using System.Windows;
using System.Windows.Controls;
using Core;

namespace Marketplace.Pages.Admin
{
    public partial class OrdersAdminPage : Page
    {
        public string[] Statuses => Core.Core.OrderStatuses;
        public OrdersAdminPage() { InitializeComponent(); Load(); }
        private void Load() => dg.ItemsSource = Core.Core.GetAllOrders();

        private void Status_Changed(object sender, SelectionChangedEventArgs e)
        {
            var cmb = sender as ComboBox;
            if (cmb?.Tag == null || cmb.SelectedItem == null) return;
            int id = (int)cmb.Tag;
            Core.Core.UpdateOrderStatus(id, cmb.SelectedItem.ToString());
        }

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            NavigationService.Navigate(new OrderDetailsPage(id));
        }
    }
}