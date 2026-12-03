using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Core;
using Microsoft.Win32;

namespace Marketplace.Pages.Admin
{
    public partial class ProductsAdminPage : Page
    {
        public ProductsAdminPage()
        {
            InitializeComponent();
            Load();
        }

        private void Load() => dg.ItemsSource = Core.Core.Context.Products.ToList();

        private void Add_Click(object sender, RoutedEventArgs e) => EditProduct(null);
        private void Edit_Click(object sender, RoutedEventArgs e) => EditProduct((int)((Button)sender).Tag);
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить товар?", "", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Core.Core.DeleteProduct((int)((Button)sender).Tag);
                Load();
            }
        }

        private void EditProduct(int? id)
        {
            var p = id.HasValue ? Core.Core.Context.Products.Find(id.Value) : new Products { IsAvailable = true, PackQuantity = 1 };
            var cats = Core.Core.GetCategories();

            var win = new Window { Title = id.HasValue ? "Редактирование" : "Добавление", Width = 450, Height = 550, WindowStartupLocation = WindowStartupLocation.CenterScreen };
            var sp = new StackPanel { Margin = new Thickness(15) };
            var tbName = new TextBox { Text = p.Name };
            var tbPrice = new TextBox { Text = p.Price.ToString() };
            var tbDesc = new TextBox { Text = p.Description ?? "", Height = 80, TextWrapping = TextWrapping.Wrap };
            var cmbCat = new ComboBox { ItemsSource = cats, DisplayMemberPath = "Name", SelectedValuePath = "Id", SelectedValue = p.CategoryId };
            var tbImg = new TextBox { Text = p.ImagePath ?? "" };
            var tbStock = new TextBox { Text = p.StockQuantity.ToString() };
            var tbPack = new TextBox { Text = p.PackQuantity.ToString() };
            var cbAvail = new CheckBox { Content = "Доступен для покупки", IsChecked = p.IsAvailable };

            sp.Children.Add(new TextBlock { Text = "Название:" }); sp.Children.Add(tbName);
            sp.Children.Add(new TextBlock { Text = "Цена:" }); sp.Children.Add(tbPrice);
            sp.Children.Add(new TextBlock { Text = "Описание:" }); sp.Children.Add(tbDesc);
            sp.Children.Add(new TextBlock { Text = "Категория:" }); sp.Children.Add(cmbCat);
            var imgPanel = new DockPanel();
            imgPanel.Children.Add(new Button { Content = "Обзор...", Width = 80, Margin = new Thickness(5, 0, 0, 0) });
            ((Button)imgPanel.Children[0]).Click += (s, ev) =>
            {
                var dlg = new OpenFileDialog { Filter = "Images|*.jpg;*.png;*.jpeg" };
                if (dlg.ShowDialog() == true) tbImg.Text = dlg.FileName;
            };
            imgPanel.Children.Add(tbImg);
            sp.Children.Add(new TextBlock { Text = "Изображение:" }); sp.Children.Add(imgPanel);
            sp.Children.Add(new TextBlock { Text = "Остаток:" }); sp.Children.Add(tbStock);
            sp.Children.Add(new TextBlock { Text = "Штук в упаковке:" }); sp.Children.Add(tbPack);
            sp.Children.Add(cbAvail);

            var btnSave = new Button { Content = "Сохранить", Margin = new Thickness(0, 10, 0, 0) };
            btnSave.Click += (s, ev) =>
            {
                try
                {
                    if (id.HasValue)
                        Core.Core.UpdateProduct(id.Value, tbName.Text, decimal.Parse(tbPrice.Text), tbDesc.Text,
                            (int)cmbCat.SelectedValue, tbImg.Text, int.Parse(tbStock.Text), int.Parse(tbPack.Text), cbAvail.IsChecked == true);
                    else
                        Core.Core.AddProduct(tbName.Text, decimal.Parse(tbPrice.Text), tbDesc.Text,
                            (int)cmbCat.SelectedValue, tbImg.Text, int.Parse(tbStock.Text), int.Parse(tbPack.Text), cbAvail.IsChecked == true);
                    win.Close();
                    Load();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };
            sp.Children.Add(btnSave);
            win.Content = sp;
            win.ShowDialog();
        }
    }
}