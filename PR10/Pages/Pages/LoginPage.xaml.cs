#nullable disable
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Cinema.Models;
using Cinema.ViewModels;

namespace Cinema.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage() { InitializeComponent(); }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password)) { MessageBox.Show("Введите логин и пароль!"); return; }
            using (var context = new AppDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
                if (user != null) { AppState.Login(user); MessageBox.Show("Добро пожаловать, " + user.FullName + "!"); NavigationService.Navigate(new MainPage()); }
                else MessageBox.Show("Неверный логин или пароль!");
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;
            string fullName = FullNameBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email)) { MessageBox.Show("Заполните все поля!"); return; }
            using (var context = new AppDbContext())
            {
                if (context.Users.Any(u => u.Login == login)) { MessageBox.Show("Логин занят!"); return; }
                var user = new User { Login = login, Password = password, FullName = fullName, Email = email };
                context.Users.Add(user); context.SaveChanges();
                AppState.Login(user); MessageBox.Show("Регистрация успешна!"); NavigationService.Navigate(new MainPage());
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new MainPage());
    }
}