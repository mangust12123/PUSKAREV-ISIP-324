#nullable disable
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Cinema.Models;
using Cinema.ViewModels;

namespace Cinema.Pages
{
    public partial class TicketPage : Page
    {
        private int _sessionId, _row, _seat;
        public TicketPage(int sessionId, int row, int seat)
        {
            InitializeComponent();
            _sessionId = sessionId;
            _row = row;
            _seat = seat;
            LoadInfo();
        }

        private void LoadInfo()
        {
            using (var context = new AppDbContext())
            {
                var session = context.Sessions.Include(s => s.Movie).Include(s => s.Hall).FirstOrDefault(s => s.Id == _sessionId);
                if (session == null) return;
                MovieText.Text = session.Movie.Title;
                HallText.Text = "Зал №" + session.Hall.Number;
                DateTimeText.Text = session.DateTime.ToString("dd.MM.yyyy HH:mm");
                var seats = AppState.SelectedSeats.Count > 0 ? AppState.SelectedSeats : new List<string> { _row + "-" + _seat };
                var seatsText = new List<string>();
                decimal total = 0;
                foreach (var s in seats) { var p = s.Split('-'); seatsText.Add("Ряд " + p[0] + ", Место " + p[1]); total += session.Price; }
                SeatText.Text = string.Join("\n", seatsText);
                PriceText.Text = total + " руб (" + seats.Count + " мест)";
            }
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                var session = context.Sessions.FirstOrDefault(s => s.Id == _sessionId);
                var seats = AppState.SelectedSeats.Count > 0 ? AppState.SelectedSeats : new List<string> { _row + "-" + _seat };
                foreach (var s in seats)
                {
                    var p = s.Split('-');
                    context.Tickets.Add(new Ticket { UserId = AppState.CurrentUser.Id, SessionId = _sessionId, Row = int.Parse(p[0]), Seat = int.Parse(p[1]), Price = session.Price });
                }
                context.SaveChanges();
            }
            AppState.SelectedSeats.Clear();
            MessageBox.Show("Билеты оформлены!");
            NavigationService.Navigate(new MainPage());
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new SessionPage(_sessionId));
    }
}