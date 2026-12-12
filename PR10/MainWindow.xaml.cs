#nullable disable
using System.Windows;
using PR10.Pages;

namespace PR10
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DbInitializer.Initialize();
            MainFrame.Navigate(new ProductsPage());
        }
    }
}