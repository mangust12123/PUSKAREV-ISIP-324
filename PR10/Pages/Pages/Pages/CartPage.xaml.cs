#nullable disable
using System.Windows;
using System.Windows.Controls;
using PR10.Models;
using PR10.ViewModels;

namespace PR10.Pages
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            CartList.ItemsSource = CartViewModel.Instance.Items;
            UpdateTotal();
            CartViewModel.Instance.PropertyChanged += (s, e) => UpdateTotal();
        }

        private void UpdateTotal()
        {
            TotalText.Text = CartViewModel.Instance.TotalPrice.ToString("0 ₽");
        }

        // НОВЫЙ МЕТОД: возврат к товарам
        private void BackToProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var cartItem = button.DataContext as CartItem;

            if (cartItem != null)
            {
                CartViewModel.Instance.RemoveProduct(cartItem.Product);
            }
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (CartViewModel.Instance.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }
            NavigationService.Navigate(new CheckoutPage());
        }
    }
}