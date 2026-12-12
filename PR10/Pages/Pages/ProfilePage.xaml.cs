#nullable disable
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Cinema.ViewModels;

namespace Cinema.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage() { InitializeComponent(); LoadProfile(); }
        private void LoadProfile()
        {
            if (!AppState.IsLoggedIn) { MessageBox.Show("Нужно войти!"); NavigationService.Navigate(new LoginPage()); return; }
            var user = AppState.CurrentUser;
            FullNameText.Text = user.FullName; EmailText.Text = user.Email; LoginText.Text = user.Login;
            using (var context = new AppDbContext())
            {
                TicketsList.ItemsSource = context.Tickets.Include(t => t.Session).ThenInclude(s => s.Movie).Include(t => t.Session).ThenInclude(s => s.Hall).Where(t => t.UserId == user.Id).OrderByDescending(t => t.Session.DateTime).ToList();
            }
        }
        private void Back_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new MainPage());
    }
}