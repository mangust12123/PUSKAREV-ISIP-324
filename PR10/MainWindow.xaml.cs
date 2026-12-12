using System.Windows;
using Cinema.Pages;

namespace Cinema
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DbInitializer.Initialize();
            MainFrame.Navigate(new MainPage());
        }
    }
}