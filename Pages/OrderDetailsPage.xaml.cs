using Core;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Marketplace.Pages
{
    public partial class OrderDetailsPage : Page
    {
        public OrderDetailsPage(int orderId)
        {
            InitializeComponent();
            var order = Core.Core.Context.Orders.Find(orderId);
            if (order == null) return;

            lblHeader.Text = $"Заказ №{order.Id}";
            lblDate.Text = $"Дата: {order.OrderDate:dd.MM.yyyy HH:mm}";
            lblStatus.Text = $"Статус: {order.Status}";
            lblDelivery.Text = order.DeliveryType == "Pickup"
                ? $"Самовывоз: {order.PickupPoints?.Name} ({order.PickupPoints?.Address})"
                : $"Доставка: {order.DeliveryAddress}";
            lstItems.ItemsSource = order.OrderItems;
            lblTotal.Text = $"{order.TotalSum} ₽";
        }

        private void Back_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}