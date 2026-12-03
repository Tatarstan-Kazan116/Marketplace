using System.Windows;
using Core;
using Marketplace.Pages;
using Marketplace.Pages.Admin;

namespace Marketplace
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            lblUser.Text = $"👤 {Core.Core.CurrentUser.Login} ({Core.Core.CurrentUser.Roles.RoleName})";

            if (Core.Core.IsAdmin())
            {
                btnAdminProducts.Visibility = Visibility.Visible;
                btnAdminCategories.Visibility = Visibility.Visible;
                btnAdminPVZ.Visibility = Visibility.Visible;
                btnAdminOrders.Visibility = Visibility.Visible;
                btnAdminReviews.Visibility = Visibility.Visible;
            }
            MainFrame.Navigate(new CatalogPage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Core.Core.CurrentUser = null;
            new LoginWindow().Show();
            this.Close();
        }

        private void GoCatalog(object sender, RoutedEventArgs e) => MainFrame.Navigate(new CatalogPage());
        private void GoFavorites(object sender, RoutedEventArgs e) => MainFrame.Navigate(new FavoritesPage());
        private void GoCart(object sender, RoutedEventArgs e) => MainFrame.Navigate(new CartPage());
        private void GoOrders(object sender, RoutedEventArgs e) => MainFrame.Navigate(new OrderHistoryPage());
        private void GoAdminProducts(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ProductsAdminPage());
        private void GoAdminCategories(object sender, RoutedEventArgs e) => MainFrame.Navigate(new CategoriesAdminPage());
        private void GoAdminPVZ(object sender, RoutedEventArgs e) => MainFrame.Navigate(new PickupPointsAdminPage());
        private void GoAdminOrders(object sender, RoutedEventArgs e) => MainFrame.Navigate(new OrdersAdminPage());
        private void GoAdminReviews(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ReviewsAdminPage());
    }
}