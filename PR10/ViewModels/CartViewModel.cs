#nullable disable
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using PR10.Models;

namespace PR10.ViewModels
{
    public class CartItem : INotifyPropertyChanged
    {
        public Product Product { get; set; }

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(nameof(Quantity)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class CartViewModel : INotifyPropertyChanged
    {
        public static CartViewModel Instance { get; } = new CartViewModel();

        public ObservableCollection<CartItem> Items { get; } = new ObservableCollection<CartItem>();

        public decimal TotalPrice
        {
            get
            {
                decimal total = 0;
                foreach (var item in Items)
                    total += item.Product.Price * item.Quantity;
                return total;
            }
        }

        public void AddProduct(Product product)
        {
            var existing = Items.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existing != null)
                existing.Quantity++;
            else
                Items.Add(new CartItem { Product = product, Quantity = 1 });
            OnPropertyChanged(nameof(TotalPrice));
        }

        
        public void RemoveProduct(Product product)
        {
            var item = Items.FirstOrDefault(i => i.Product.Id == product.Id);
            if (item != null)
            {
                Items.Remove(item);
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        public void Clear()
        {
            Items.Clear();
            OnPropertyChanged(nameof(TotalPrice));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}