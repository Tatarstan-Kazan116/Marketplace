using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Core;

namespace Marketplace.Pages
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            if (!Core.Core.IsUser()) { MessageBox.Show("Войдите в систему"); return; }
            LoadCart();
        }

        private void LoadCart()
        {
            var cart = Core.Core.GetUserCart();
            lstCart.ItemsSource = cart.CartItems.ToList();
            lblTotal.Text = $"{Core.Core.GetCartTotal()} ₽";
        }

        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var item = Core.Core.Context.CartItems.Find(id);
            Core.Core.UpdateCartItem(id, item.Quantity + 1);
            LoadCart();
        }

        private void Minus_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var item = Core.Core.Context.CartItems.Find(id);
            Core.Core.UpdateCartItem(id, item.Quantity - 1);
            LoadCart();
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            Core.Core.RemoveCartItem(id);
            LoadCart();
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (Core.Core.GetCartTotal() == 0) { MessageBox.Show("Корзина пуста"); return; }
            NavigationService.Navigate(new CheckoutPage());
        }
    }
}