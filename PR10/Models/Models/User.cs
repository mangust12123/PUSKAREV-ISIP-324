using Cinema.Models;
using System.Collections.Generic;

namespace Cinema.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}