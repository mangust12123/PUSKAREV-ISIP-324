using Cinema.Models;
using System;
using System.Collections.Generic;

namespace Cinema.Models
{
    public class Session
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        public int HallId { get; set; }
        public Hall Hall { get; set; }
        public DateTime DateTime { get; set; }
        public decimal Price { get; set; }
        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}