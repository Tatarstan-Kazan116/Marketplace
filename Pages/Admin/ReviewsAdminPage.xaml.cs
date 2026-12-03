using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Core;

namespace Marketplace.Pages.Admin
{
    public partial class ReviewsAdminPage : Page
    {
        public ReviewsAdminPage() { InitializeComponent(); Load(); }
        private void Load() => dg.ItemsSource = Core.Core.Context.Reviews.ToList();

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить отзыв?", "", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Core.Core.DeleteReview((int)((Button)sender).Tag);
                Load();
            }
        }
    }
}