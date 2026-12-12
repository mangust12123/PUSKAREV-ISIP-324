#nullable disable
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using Cinema.Models;
using Cinema.ViewModels;

namespace Cinema.Pages
{
    public partial class MoviePage : Page
    {
        private int _movieId;
        public MoviePage(int movieId) { InitializeComponent(); _movieId = movieId; LoadMovie(); }
        private void LoadMovie()
        {
            using (var context = new AppDbContext())
            {
                var movie = context.Movies.FirstOrDefault(m => m.Id == _movieId);
                if (movie == null) return;
                TitleText.Text = movie.Title; RatingText.Text = "Рейтинг: " + movie.Rating.ToString("F1");
                AgeText.Text = "Возраст: " + movie.AgeRating + "+"; GenreText.Text = movie.Genre;
                DateText.Text = movie.ReleaseDate.ToString("dd.MM.yyyy"); DescText.Text = movie.Description;
                try { PosterImage.Source = new BitmapImage(new Uri(movie.PosterUrl)); } catch { }
                SessionsList.ItemsSource = context.Sessions.Include(s => s.Hall).Where(s => s.MovieId == movie.Id).OrderBy(s => s.DateTime).ToList();
            }
        }
        private void SelectSession_Click(object sender, RoutedEventArgs e)
        {
            if (!AppState.IsLoggedIn) { MessageBox.Show("Нужно войти!"); NavigationService.Navigate(new LoginPage()); return; }
            NavigationService.Navigate(new SessionPage(((Session)(sender as Button).DataContext).Id));
        }
        private void Back_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new MainPage());
    }
}