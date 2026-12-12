using Cinema.Models;
using System;
using System.Collections.Generic;

namespace Cinema.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public double Rating { get; set; }
        public string Genre { get; set; } = "";
        public int AgeRating { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string PosterUrl { get; set; } = "";
        public List<Session> Sessions { get; set; } = new List<Session>();
    }
}