using Core;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace Marketplace.Pages.Admin
{
    public partial class PickupPointsAdminPage : Page
    {
        public PickupPointsAdminPage() { InitializeComponent(); Load(); }
        private void Load() => dg.ItemsSource = Core.Core.GetPickupPoints();

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAddr.Text)) return;
            Core.Core.AddPickupPoint(txtName.Text, txtAddr.Text);
            txtName.Text = ""; txtAddr.Text = "";
            Load();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var p = Core.Core.Context.PickupPoints.Find(id);
            var win = new Window { Title = "Редактирование ПВЗ", Width = 400, Height = 220, WindowStartupLocation = WindowStartupLocation.CenterScreen };
            var sp = new StackPanel { Margin = new Thickness(15) };
            var tbN = new TextBox { Text = p.Name };
            var tbA = new TextBox { Text = p.Address };
            sp.Children.Add(new TextBlock { Text = "Название:" }); sp.Children.Add(tbN);
            sp.Children.Add(new TextBlock { Text = "Адрес:" }); sp.Children.Add(tbA);
            var btn = new Button { Content = "Сохранить", Margin = new Thickness(0, 10, 0, 0) };
            btn.Click += (s, ev) => { Core.Core.UpdatePickupPoint(id, tbN.Text, tbA.Text); win.Close(); Load(); };
            sp.Children.Add(btn);
            win.Content = sp;
            win.ShowDialog();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить?", "", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Core.Core.DeletePickupPoint((int)((Button)sender).Tag);
                Load();
            }
        }
    }
}