using System.Windows;

namespace PCBuilder.Pages
{
    public partial class SaveDialog : Window
    {
        public string BuildName => TxtName.Text;
        public string AuthorName => TxtAuthor.Text;
        public SaveDialog(double total)
        {
            InitializeComponent();
            TxtName.Text = $"Сборка {total:N0} ₽";
        }
        private void Ok(object s, RoutedEventArgs e) => DialogResult = true;
        private void Cancel(object s, RoutedEventArgs e) => DialogResult = false;
    }
}