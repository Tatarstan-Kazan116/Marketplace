using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Core;

namespace Marketplace.Pages
{
    public partial class ProductDetailsPage : Page
    {
        private int _productId;
        private Products _product;

        public ProductDetailsPage(int productId)
        {
            InitializeComponent();
            _productId = productId;
            LoadProduct();
        }

        private void LoadProduct()
        {
            _product = Core.Core.Context.Products.Find(_productId);
            if (_product == null) { MessageBox.Show("Товар не найден"); return; }

            imgProduct.Source = new ImageSourceConverter().ConvertFromString(_product.ImagePath) as ImageSource;
            lblName.Text = _product.Name;
            lblPrice.Text = $"{_product.Price} ₽";
            lblRating.Text = $"⭐ {Core.Core.GetProductRating(_productId)} / 5";
            lblStock.Text = $"На складе: {_product.StockQuantity} шт.";
            lblPack.Text = _product.PackQuantity > 1 ? $"В упаковке: {_product.PackQuantity} шт." : "";
            lblCategory.Text = $"Категория: {_product.Categories.Name}";
            lblDesc.Text = _product.Description;

            btnFav.Content = Core.Core.IsInFavorites(_productId) ? "❤️ В избранном" : "⭐ В избранное";
            pnlAddReview.Visibility = Core.Core.IsUser() ? Visibility.Visible : Visibility.Collapsed;

            LoadReviews();
        }

        private void LoadReviews()
        {
            pnlReviews.Children.Clear();
            foreach (var r in Core.Core.GetProductReviews(_productId))
            {
                var border = new Border { BorderBrush = new SolidColorBrush(Color.FromRgb(229, 231, 235)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5), Padding = new Thickness(10), Margin = new Thickness(0, 0, 0, 8) };
                var sp = new StackPanel();
                sp.Children.Add(new TextBlock { Text = $"{r.Users.Login}  ⭐ {r.Score}/5  ({r.ReviewDate:dd.MM.yyyy})", FontWeight = FontWeight.FromOpenTypeWeight(700) });
                if (!string.IsNullOrWhiteSpace(r.CommentText))
                    sp.Children.Add(new TextBlock { Text = r.CommentText, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 0) });
                border.Child = sp;
                pnlReviews.Children.Add(border);
            }
            if (!pnlReviews.Children.Cast<UIElement>().Any())
                pnlReviews.Children.Add(new TextBlock { Text = "Пока нет отзывов", Foreground = new SolidColorBrush(Colors.Gray), FontStyle = FontStyles.Italic });
        }

        private void Back_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!Core.Core.IsUser()) { MessageBox.Show("Войдите в систему"); return; }
                int qty = int.TryParse(txtQty.Text, out var q) && q > 0 ? q : 1;
                Core.Core.AddToCart(_productId, qty);
                MessageBox.Show("Добавлено в корзину!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void ToggleFav_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.Core.IsUser()) { MessageBox.Show("Войдите в систему"); return; }
            Core.Core.ToggleFavorite(_productId);
            LoadProduct();
        }

        private void AddReview_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int score = (cmbScore.SelectedItem as ComboBoxItem)?.Content.ToString() switch
                {
                    "1" => 1,
                    "2" => 2,
                    "3" => 3,
                    "4" => 4,
                    "5" => 5,
                    _ => 3
                };
                Core.Core.AddReview(_productId, score, txtReview.Text);
                txtReview.Text = "";
                LoadProduct();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BuyNow_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.Core.IsUser()) { MessageBox.Show("Войдите в систему"); return; }
            NavigationService.Navigate(new CheckoutPage(_productId, int.TryParse(txtQty.Text, out var q) ? q : 1));
        }
    }
}