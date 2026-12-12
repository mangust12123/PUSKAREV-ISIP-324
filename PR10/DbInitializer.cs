using System;
using System.Linq;
using Cinema.Models;

namespace Cinema
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            using (var context = new AppDbContext())
            {
                context.Database.EnsureCreated();

                if (!context.Movies.Any())
                {
                    var halls = new[]
                    {
                        new Hall { Number = 1, Rows = 5, SeatsPerRow = 8, Rating = 4.5 },
                        new Hall { Number = 2, Rows = 6, SeatsPerRow = 10, Rating = 4.8 },
                        new Hall { Number = 3, Rows = 4, SeatsPerRow = 6, Rating = 4.2 },
                        new Hall { Number = 4, Rows = 7, SeatsPerRow = 12, Rating = 4.9 }
                    };
                    context.Halls.AddRange(halls);
                    context.SaveChanges();

                    var movies = new[]
                    {
                        new Movie { Title = "Побег из Шоушенка", Description = "Два заключённых находят утешение в дружбе.", Rating = 9.3, Genre = "Драма", AgeRating = 16, ReleaseDate = new DateTime(1994,9,23), PosterUrl = "/Images/01.jpg" },
                        new Movie { Title = "Крёстный отец", Description = "История итальянской мафиозной семьи Корлеоне.", Rating = 9.2, Genre = "Криминал", AgeRating = 18, ReleaseDate = new DateTime(1972,3,24), PosterUrl = "/Images/02.jpg" },
                        new Movie { Title = "Тёмный рыцарь", Description = "Бэтмен против Джокера в борьбе за душу Готэма.", Rating = 9.0, Genre = "Боевик", AgeRating = 16, ReleaseDate = new DateTime(2008,7,18), PosterUrl = "/Images/03.jpg" },
                        new Movie { Title = "Властелин колец: Возвращение короля", Description = "Финальная битва за Средиземье.", Rating = 9.0, Genre = "Фэнтези", AgeRating = 12, ReleaseDate = new DateTime(2003,12,17), PosterUrl = "/Images/4.jpg" },
                        new Movie { Title = "Начало", Description = "Вор внедряет идею в подсознание через сны.", Rating = 8.8, Genre = "Фантастика", AgeRating = 12, ReleaseDate = new DateTime(2010,7,16), PosterUrl = "/Images/5.jpg" },
                        new Movie { Title = "Бойцовский клуб", Description = "Офисный работник создаёт подпольный бойцовский клуб.", Rating = 8.8, Genre = "Драма", AgeRating = 18, ReleaseDate = new DateTime(1999,10,15), PosterUrl = "/Images/6.jpg" },
                        new Movie { Title = "Матрица", Description = "Хакер узнаёт правду о реальности.", Rating = 8.7, Genre = "Фантастика", AgeRating = 16, ReleaseDate = new DateTime(1999,3,31), PosterUrl = "/Images/7.jpg" },
                        new Movie { Title = "Интерстеллар", Description = "Путешествие через червоточину в поисках нового дома.", Rating = 8.7, Genre = "Фантастика", AgeRating = 12, ReleaseDate = new DateTime(2014,11,7), PosterUrl = "/Images/8.jpg" },
                        new Movie { Title = "Молчание ягнят", Description = "Агент ФБР ищет помощь у каннибала.", Rating = 8.6, Genre = "Триллер", AgeRating = 18, ReleaseDate = new DateTime(1991,2,14), PosterUrl = "/Images/09.jpg" },
                        new Movie { Title = "Дюна: Часть вторая", Description = "Пол Атрейдес объединяется с фременами.", Rating = 8.6, Genre = "Фантастика", AgeRating = 12, ReleaseDate = new DateTime(2024,3,1), PosterUrl = "/Images/010.jpg" }
                    };
                    context.Movies.AddRange(movies);
                    context.SaveChanges();

                    var sessions = new[]
                    {
                        new Session { MovieId = 1, HallId = 1, DateTime = new DateTime(2026,12,15,10,0,0), Price = 350 },
                        new Session { MovieId = 1, HallId = 2, DateTime = new DateTime(2026,12,15,14,0,0), Price = 450 },
                        new Session { MovieId = 2, HallId = 3, DateTime = new DateTime(2026,12,15,19,0,0), Price = 500 },
                        new Session { MovieId = 2, HallId = 4, DateTime = new DateTime(2026,12,16,11,0,0), Price = 400 },
                        new Session { MovieId = 3, HallId = 1, DateTime = new DateTime(2026,12,16,16,0,0), Price = 500 },
                        new Session { MovieId = 3, HallId = 2, DateTime = new DateTime(2026,12,17,12,0,0), Price = 300 },
                        new Session { MovieId = 4, HallId = 3, DateTime = new DateTime(2026,12,17,20,0,0), Price = 550 },
                        new Session { MovieId = 4, HallId = 4, DateTime = new DateTime(2026,12,18,15,0,0), Price = 400 },
                        new Session { MovieId = 5, HallId = 1, DateTime = new DateTime(2026,12,18,18,0,0), Price = 500 },
                        new Session { MovieId = 5, HallId = 2, DateTime = new DateTime(2026,12,19,10,0,0), Price = 350 },
                        new Session { MovieId = 6, HallId = 3, DateTime = new DateTime(2026,12,19,14,0,0), Price = 450 },
                        new Session { MovieId = 6, HallId = 4, DateTime = new DateTime(2026,12,20,19,0,0), Price = 500 },
                        new Session { MovieId = 7, HallId = 1, DateTime = new DateTime(2026,12,20,11,0,0), Price = 400 },
                        new Session { MovieId = 7, HallId = 2, DateTime = new DateTime(2026,12,21,16,0,0), Price = 500 },
                        new Session { MovieId = 8, HallId = 3, DateTime = new DateTime(2026,12,21,12,0,0), Price = 300 },
                        new Session { MovieId = 8, HallId = 4, DateTime = new DateTime(2026,12,22,20,0,0), Price = 550 },
                        new Session { MovieId = 9, HallId = 1, DateTime = new DateTime(2026,12,22,15,0,0), Price = 400 },
                        new Session { MovieId = 9, HallId = 2, DateTime = new DateTime(2026,12,23,18,0,0), Price = 500 },
                        new Session { MovieId = 10, HallId = 3, DateTime = new DateTime(2026,12,23,10,0,0), Price = 350 },
                        new Session { MovieId = 10, HallId = 4, DateTime = new DateTime(2026,12,24,14,0,0), Price = 450 }
                    };
                    context.Sessions.AddRange(sessions);
                    context.SaveChanges();
                }
            }
        }
    }
}