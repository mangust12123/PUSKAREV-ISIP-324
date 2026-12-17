using System.Windows;
using PCBuilder.Pages;

namespace PCBuilder
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            using (var ctx = new AppDbContext()) DbInitializer.Initialize(ctx);
            MainFrame.Navigate(new MainPage());
        }
        private void Nav_Main(object s, RoutedEventArgs e) => MainFrame.Navigate(new MainPage());
        private void Nav_Components(object s, RoutedEventArgs e) => MainFrame.Navigate(new ComponentsPage());
        private void Nav_Saved(object s, RoutedEventArgs e) => MainFrame.Navigate(new SavedBuildsPage());
    }
}