#nullable disable
using System;
using System.Windows;
using System.Windows.Controls;
using PR10.Models;
using PR10.ViewModels;

namespace PR10.Pages
{
    public partial class CheckoutPage : Page
    {
        public CheckoutPage()
        {
            InitializeComponent();
            OrderItemsList.ItemsSource = CartViewModel.Instance.Items;
            TotalText.Text = CartViewModel.Instance.TotalPrice.ToString("0 ₽");
        }

        private void PlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameBox.Text) ||
                string.IsNullOrWhiteSpace(EmailBox.Text) ||
                string.IsNullOrWhiteSpace(AddressBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            using (var context = new AppDbContext())
            {
                var order = new Order
                {
                    FullName = FullNameBox.Text,
                    Email = EmailBox.Text,
                    Address = AddressBox.Text,
                    TotalPrice = CartViewModel.Instance.TotalPrice,
                    OrderDate = DateTime.Now
                };

                foreach (var item in CartViewModel.Instance.Items)
                {
                    order.Items.Add(new OrderItem
                    {
                        ProductId = item.Product.Id,
                        Quantity = item.Quantity,
                        Price = item.Product.Price
                    });
                }

                context.Orders.Add(order);
                context.SaveChanges();
            }

            CartViewModel.Instance.Clear();
            MessageBox.Show("Заказ успешно оформлен!");
            NavigationService.Navigate(new ProductsPage());
        }
    }
}