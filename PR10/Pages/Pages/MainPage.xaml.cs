#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Cinema.Models;
using Cinema.ViewModels;

namespace Cinema.Pages
{
    public partial class MainPage : Page
    {
        private List<Movie> _allMovies;
        private string _currentMode = "Now";
        private string _currentGenre = "";

        public MainPage() { InitializeComponent(); LoadMovies(); UpdateAuthButtons(); }
        private void LoadMovies() { using (var c = new AppDbContext()) _allMovies = c.Movies.ToList(); ApplyFilters(); TopList.ItemsSource = _allMovies.OrderByDescending(m => m.Rating).Take(5).ToList(); }
        private void ApplyFilters()
        {
            var movies = _allMovies.AsEnumerable(); DateTime now = DateTime.Now;
            switch (_currentMode)
            {
                case "Now": TitleText.Text = "В прокате"; using (var ctx = new AppDbContext()) { var ids = ctx.Sessions.Select(s => s.MovieId).Distinct().ToList(); movies = movies.Where(m => ids.Contains(m.Id)); } break;
                case "Soon": TitleText.Text = "Скоро в прокате"; movies = movies.Where(m => m.ReleaseDate > now); break;
                case "Week": TitleText.Text = "На этой неделе"; using (var ctx = new AppDbContext()) { var ws = now.Date; var we = ws.AddDays(7); var ids = ctx.Sessions.Where(s => s.DateTime >= ws && s.DateTime < we).Select(s => s.MovieId).Distinct().ToList(); movies = movies.Where(m => ids.Contains(m.Id)); } break;
                case "Top": TitleText.Text = "Топ 25"; movies = movies.OrderByDescending(m => m.Rating).Take(25); break;
                case "Genre": TitleText.Text = "Жанры: " + (string.IsNullOrEmpty(_currentGenre) ? "все" : _currentGenre); if (!string.IsNullOrEmpty(_currentGenre)) movies = movies.Where(m => m.Genre == _currentGenre); break;
            }
            string search = SearchBox?.Text?.ToLower() ?? ""; if (!string.IsNullOrEmpty(search)) movies = movies.Where(m => m.Title.ToLower().Contains(search));
            if (SortCombo?.SelectedIndex == 0) movies = movies.OrderBy(m => m.Title); else if (SortCombo?.SelectedIndex == 1) movies = movies.OrderByDescending(m => m.Rating);
            MoviesList.ItemsSource = movies.ToList();
        }
        private void Menu_Click(object sender, RoutedEventArgs e) { var btn = sender as Button; _currentMode = btn.Tag.ToString(); _currentGenre = ""; Highlight(btn); if (_currentMode == "Genre") ShowGenres(); else { GenresPanel.Visibility = Visibility.Collapsed; GenresPanel.Children.Clear(); } ApplyFilters(); }
        private void Highlight(Button active) { foreach (var c in MenuPanel.Children) if (c is Button b && b.Tag != null) b.Background = b == active ? new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x50)) : Brushes.Transparent; }
        private void ShowGenres()
        {
            GenresPanel.Children.Clear();
            var all = new Button { Content = "Все жанры", Padding = new Thickness(10, 5, 10, 5), Margin = new Thickness(0, 2, 0, 2), Background = new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x50)), Foreground = Brushes.White, BorderThickness = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Tag = "" }; all.Click += Genre_Click; GenresPanel.Children.Add(all);
            foreach (var g in _allMovies.Select(m => m.Genre).Distinct().OrderBy(g => g)) { var gb = new Button { Content = g, Padding = new Thickness(10, 5, 10, 5), Margin = new Thickness(0, 2, 0, 2), Background = Brushes.Transparent, Foreground = Brushes.White, BorderThickness = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Tag = g }; gb.Click += Genre_Click; GenresPanel.Children.Add(gb); }
            GenresPanel.Visibility = Visibility.Visible;
        }
        private void Genre_Click(object sender, RoutedEventArgs e) { _currentGenre = (sender as Button).Tag.ToString(); ApplyFilters(); }
        private void Search_Changed(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void Sort_Changed(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void Movie_Click(object sender, MouseButtonEventArgs e) => NavigationService.Navigate(new MoviePage(((Movie)((Border)sender).DataContext).Id));
        private void Login_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new LoginPage());
        private void Logout_Click(object sender, RoutedEventArgs e) { AppState.Logout(); UpdateAuthButtons(); MessageBox.Show("Вы вышли"); }
        private void Profile_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new ProfilePage());
        private void UpdateAuthButtons() { if (AppState.IsLoggedIn) { LoginBtn.Visibility = Visibility.Collapsed; LogoutBtn.Visibility = Visibility.Visible; ProfileBtn.Visibility = Visibility.Visible; } else { LoginBtn.Visibility = Visibility.Visible; LogoutBtn.Visibility = Visibility.Collapsed; ProfileBtn.Visibility = Visibility.Collapsed; } }
    }
}