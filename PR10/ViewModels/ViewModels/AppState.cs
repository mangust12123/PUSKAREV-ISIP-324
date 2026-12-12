using System.Collections.Generic;
using Cinema.Models;

namespace Cinema.ViewModels
{
    public static class AppState
    {
        public static User CurrentUser { get; set; }
        public static bool IsLoggedIn => CurrentUser != null;
        public static void Login(User user) { CurrentUser = user; }
        public static void Logout() { CurrentUser = null; }

        public static List<string> SelectedSeats { get; set; } = new List<string>();
    }
}