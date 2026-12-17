using System.Windows;
using System.Windows.Input;

namespace PCBuilder.Pages
{
    public partial class SuccessDialog : Window
    {
        public SuccessDialog()
        {
            InitializeComponent();
            MouseLeftButtonDown += (s, e) => { if (e.ClickCount == 1) DragMove(); };
        }

        private void Ok_Click(object s, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}