using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Core;

namespace Marketplace.Pages
{
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
            cmbCategory.ItemsSource = Core.Core.GetCategories();
            cmbCategory.Items.Insert(0, new Categories { Id = 0, Name = "Все категории" });
            cmbCategory.SelectedIndex = 0;
            LoadProducts();
        }

        private void LoadProducts()
        {
            int? catId = (cmbCategory.SelectedItem as Categories)?.Id;
            if (catId == 0) catId = null;
            decimal? min = decimal.TryParse(txtMin.Text, out var m1) ? m1 : (decimal?)null;
            decimal? max = decimal.TryParse(txtMax.Text, out var m2) ? m2 : (decimal?)null;

            lstProducts.ItemsSource = Core.Core.GetProducts(txtSearch.Text, catId, min, max);
        }

        private void Search_Click(object sender, RoutedEventArgs e) => LoadProducts();
        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = ""; cmbCategory.SelectedIndex = 0; txtMin.Text = ""; txtMax.Text = "";
            LoadProducts();
        }

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            NavigationService.Navigate(new ProductDetailsPage(id));
        }
    }
}