#nullable disable
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR10.Models;
using PR10.ViewModels;

namespace PR10.Pages
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            using (var context = new AppDbContext())
            {
                ProductsList.ItemsSource = context.Products.ToList();
            }
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var product = button.DataContext as Product;
            CartViewModel.Instance.AddProduct(product);
            MessageBox.Show(product.Name + " добавлен в корзину!");
        }

        private void GoToCart_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CartPage());
        }
    }
}