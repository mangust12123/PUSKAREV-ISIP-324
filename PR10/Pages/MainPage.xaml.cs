using System.Windows.Controls;
namespace PCBuilder.Pages
{
    public partial class MainPage : Page
    {
        public MainPage() => InitializeComponent();
        private void Go(object s, System.Windows.RoutedEventArgs e) =>
            NavigationService?.Navigate(new ComponentsPage());
    }
}