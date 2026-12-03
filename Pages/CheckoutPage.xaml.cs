using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Core;

namespace Marketplace.Pages
{
    public partial class CheckoutPage : Page
    {
        private int? _buyNowProductId;
        private int _buyNowQty;

        public CheckoutPage() { InitializeComponent(); Init(); }
        public CheckoutPage(int productId, int qty)
        {
            _buyNowProductId = productId; _buyNowQty = qty;
            InitializeComponent(); Init();
        }

        private void Init()
        {
            if (!Core.Core.IsUser()) { MessageBox.Show("Войдите в систему"); return; }
            cmbPVZ.ItemsSource = Core.Core.GetPickupPoints();
            if (cmbPVZ.Items.Count > 0) cmbPVZ.SelectedIndex = 0;

            decimal total = _buyNowProductId.HasValue
                ? Core.Core.Context.Products.Find(_buyNowProductId.Value).Price * _buyNowQty
                : Core.Core.GetCartTotal();
            lblTotal.Text = $"Сумма: {total} ₽";

            if (total < 600)
            {
                rbDelivery.IsEnabled = false;
                rbDelivery.Content = "Доставка (недоступна при сумме < 600 ₽)";
            }

            rbPickup.Checked += (s, e) => { pnlPickup.Visibility = Visibility.Visible; pnlDelivery.Visibility = Visibility.Collapsed; };
            rbDelivery.Checked += (s, e) => { pnlPickup.Visibility = Visibility.Collapsed; pnlDelivery.Visibility = Visibility.Visible; };
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string deliveryType = rbPickup.IsChecked == true ? "Pickup" : "Delivery";
                int? pvzId = rbPickup.IsChecked == true ? (cmbPVZ.SelectedItem as PickupPoints)?.Id : null;
                string address = rbDelivery.IsChecked == true ? txtAddress.Text : null;

                Orders order;
                if (_buyNowProductId.HasValue)
                    order = Core.Core.BuyNow(_buyNowProductId.Value, _buyNowQty, deliveryType, pvzId, address);
                else
                    order = Core.Core.Checkout(deliveryType, pvzId, address);

                MessageBox.Show($"Заказ №{order.Id} успешно оформлен!\nСумма: {order.TotalSum} ₽");
                NavigationService.GoBack();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}