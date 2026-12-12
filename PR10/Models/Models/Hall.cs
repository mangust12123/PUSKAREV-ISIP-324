using Cinema.Models;
using System.Collections.Generic;

namespace Cinema.Models
{
    public class Hall
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int Rows { get; set; }
        public int SeatsPerRow { get; set; }
        public double Rating { get; set; }
        public List<Session> Sessions { get; set; } = new List<Session>();
    }
}