#nullable disable
using Cinema.Models;
using Cinema.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Cinema.Pages
{
    public partial class SessionPage : Page
    {
        private int _sessionId;
        private Session _session;
        private List<Button> _selectedSeats = new List<Button>();
        private const int MAX_SEATS = 4;

        public SessionPage(int sessionId)
        {
            InitializeComponent();
            _sessionId = sessionId;
            LoadSession();
        }

        private void LoadSession()
        {
            using (var context = new AppDbContext())
            {
                _session = context.Sessions.Include(s => s.Movie).Include(s => s.Hall).FirstOrDefault(s => s.Id == _sessionId);
                if (_session == null) return;
                SessionInfo.Text = _session.Movie.Title + " | " + _session.DateTime.ToString("dd.MM.yyyy HH:mm");
                HallInfo.Text = "Зал №" + _session.Hall.Number + " | Рейтинг: " + _session.Hall.Rating.ToString("F1") + " | Цена: " + _session.Price + " руб за место";
                var taken = context.Tickets.Where(t => t.SessionId == _sessionId).Select(t => new { t.Row, t.Seat }).ToList();
                SeatsPanel.Children.Clear();
                for (int r = 1; r <= _session.Hall.Rows; r++)
                {
                    var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 5, 0, 5) };
                    row.Children.Add(new TextBlock { Text = r.ToString(), Width = 30, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(Color.FromRgb(0xAA, 0xAA, 0xAA)), FontSize = 14, Margin = new Thickness(0, 0, 10, 0) });
                    for (int s = 1; s <= _session.Hall.SeatsPerRow; s++)
                    {
                        int rr = r, ss = s;
                        bool isTaken = taken.Any(t => t.Row == rr && t.Seat == ss);
                        var btn = new Button { Content = s.ToString(), Width = 40, Height = 40, Margin = new Thickness(3), Tag = rr + "-" + ss, FontSize = 14, FontWeight = FontWeights.Bold, IsEnabled = !isTaken, Cursor = isTaken ? Cursors.No : Cursors.Hand, Template = Circle() };
                        if (isTaken) { btn.Background = new SolidColorBrush(Color.FromRgb(0xE0, 0xE0, 0xE0)); btn.Foreground = new SolidColorBrush(Color.FromRgb(0x99, 0x99, 0x99)); btn.ToolTip = "Занято"; }
                        else { btn.Background = new SolidColorBrush(Color.FromRgb(0x28, 0xA7, 0x45)); btn.Foreground = Brushes.White; btn.Click += Seat_Click; }
                        row.Children.Add(btn);
                    }
                    row.Children.Add(new TextBlock { Text = r.ToString(), Width = 30, TextAlignment = TextAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(Color.FromRgb(0xAA, 0xAA, 0xAA)), FontSize = 14, Margin = new Thickness(10, 0, 0, 0) });
                    SeatsPanel.Children.Add(row);
                }
            }
        }

        private ControlTemplate Circle()
        {
            var t = new ControlTemplate(typeof(Button));
            var b = new FrameworkElementFactory(typeof(Border));
            b.SetValue(Border.NameProperty, "b"); b.SetValue(Border.WidthProperty, 40.0); b.SetValue(Border.HeightProperty, 40.0);
            b.SetValue(Border.CornerRadiusProperty, new CornerRadius(20)); b.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty)); b.SetValue(Border.BorderThicknessProperty, new Thickness(0));
            var x = new FrameworkElementFactory(typeof(TextBlock));
            x.SetValue(TextBlock.TextProperty, new TemplateBindingExtension(Button.ContentProperty)); x.SetValue(TextBlock.FontSizeProperty, 14.0); x.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
            x.SetValue(TextBlock.ForegroundProperty, new TemplateBindingExtension(Button.ForegroundProperty)); x.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center); x.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            b.AppendChild(x); t.VisualTree = b; return t;
        }

        private void Seat_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (_selectedSeats.Contains(btn)) { _selectedSeats.Remove(btn); btn.Background = new SolidColorBrush(Color.FromRgb(0x28, 0xA7, 0x45)); btn.Foreground = Brushes.White; }
            else { if (_selectedSeats.Count >= MAX_SEATS) { MessageBox.Show("Не более " + MAX_SEATS + " мест!"); return; } _selectedSeats.Add(btn); btn.Background = new SolidColorBrush(Color.FromRgb(0x17, 0xA2, 0xB8)); btn.Foreground = Brushes.White; }
            UpdateInfo();
        }

        private void UpdateInfo()
        {
            if (_selectedSeats.Count == 0) { SelectedInfo.Text = "Места не выбраны"; TotalPriceText.Text = ""; return; }
            var info = new List<string>(); decimal total = 0;
            foreach (var btn in _selectedSeats) { var p = btn.Tag.ToString().Split('-'); info.Add("Ряд " + p[0] + ", Место " + p[1]); total += _session.Price; }
            SelectedInfo.Text = string.Join("  |  ", info); TotalPriceText.Text = "Итого: " + total + " руб (" + _selectedSeats.Count + " мест)";
        }

        private void ClearSelection_Click(object sender, RoutedEventArgs e)
        {
            foreach (var btn in _selectedSeats) { btn.Background = new SolidColorBrush(Color.FromRgb(0x28, 0xA7, 0x45)); btn.Foreground = Brushes.White; }
            _selectedSeats.Clear(); UpdateInfo();
        }

        private void BuyTicket_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSeats.Count == 0) { MessageBox.Show("Выберите место!"); return; }
            AppState.SelectedSeats.Clear();
            foreach (var btn in _selectedSeats) AppState.SelectedSeats.Add(btn.Tag.ToString());
            var p = _selectedSeats[0].Tag.ToString().Split('-');
            NavigationService.Navigate(new TicketPage(_session.Id, int.Parse(p[0]), int.Parse(p[1])));
        }

        private void Back_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new MoviePage(_session.MovieId));
    }
}