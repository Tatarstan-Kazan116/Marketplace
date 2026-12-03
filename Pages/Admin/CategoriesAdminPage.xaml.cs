using Core;
using Microsoft.Win32;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace Marketplace.Pages.Admin
{
    public partial class CategoriesAdminPage : Page
    {
        public CategoriesAdminPage() { InitializeComponent(); Load(); }
        private void Load() => dg.ItemsSource = Core.Core.GetCategories();

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) return;
            Core.Core.AddCategory(txtName.Text);
            txtName.Text = "";
            Load();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var c = Core.Core.Context.Categories.Find(id);
            var win = new Window { Title = "Редактирование", Width = 350, Height = 180, WindowStartupLocation = WindowStartupLocation.CenterScreen };
            var sp = new StackPanel { Margin = new Thickness(15) };
            var tb = new TextBox { Text = c.Name };
            sp.Children.Add(new TextBlock { Text = "Название:" });
            sp.Children.Add(tb);
            var btn = new Button { Content = "Сохранить", Margin = new Thickness(0, 10, 0, 0) };
            btn.Click += (s, ev) => { Core.Core.UpdateCategory(id, tb.Text); win.Close(); Load(); };
            sp.Children.Add(btn);
            win.Content = sp;
            win.ShowDialog();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить?", "", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Core.Core.DeleteCategory((int)((Button)sender).Tag);
                Load();
            }
        }
    }
}