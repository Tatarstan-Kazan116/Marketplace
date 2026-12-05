using System.Windows;
using System.Windows.Controls;
using Core;

namespace Marketplace.Pages
{
    public partial class FavoritesPage : Page
    {
        public FavoritesPage()
        {
            InitializeComponent();
            if (!Core.IsUser()) { MessageBox.Show("Войдите в систему"); return; }
            Load();
        }

        private void Load() => lstFav.ItemsSource = Core.GetUserFavorites();

        private void ToCart_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            Core.MoveFavoriteToCart(id);
            Load();
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            Core.ToggleFavorite(id);
            Load();
        }
    }
}