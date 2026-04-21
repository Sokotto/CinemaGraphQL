using GraphQLProject.Data;
using GraphQLProject.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraphQLProject.GraphQL
{
    public class Query
    {
        // 1. Репертуар за период
        public IQueryable<Session> GetSessionsByPeriod(
            [Service] CinemaDbContext db,
            DateTime start,
            DateTime end)
            => db.Sessions.Where(s => s.StartTime >= start && s.StartTime <= end);

        // 2. Свободные места
        public IEnumerable<int> GetFreeSeats(
            [Service] CinemaDbContext db,
            int sessionId)
            => db.Tickets
                .Where(t => t.SessionId == sessionId && !t.IsSold)
                .Select(t => t.SeatNumber);

        // 3. Занятые места
        public IEnumerable<int> GetSoldSeats(
            [Service] CinemaDbContext db,
            int sessionId)
            => db.Tickets
                .Where(t => t.SessionId == sessionId && t.IsSold)
                .Select(t => t.SeatNumber);

        // 4. Фильмы за сутки
        public IQueryable<Movie> GetMoviesByDay(
            [Service] CinemaDbContext db,
            DateTime day)
        {
            var nextDay = day.AddDays(1);
            return db.Sessions
                .Where(s => s.StartTime >= day && s.StartTime < nextDay)
                .Select(s => s.Movie)
                .Distinct();
        }

        // 5. Стоимость проданных билетов (сеанс)
        public decimal GetSoldTicketsAmount(
            [Service] CinemaDbContext db,
            int sessionId)
            => db.Tickets
                .Where(t => t.SessionId == sessionId && t.IsSold)
                .Count() *
               db.Sessions.First(s => s.Id == sessionId).Price;

        // 6. Стоимость непроданных
        public decimal GetUnsoldTicketsAmount(
            [Service] CinemaDbContext db,
            int sessionId)
            => db.Tickets
                .Where(t => t.SessionId == sessionId && !t.IsSold)
                .Count() *
               db.Sessions.First(s => s.Id == sessionId).Price;

        // 7. Выручка за период
        public decimal GetRevenueByPeriod(
            [Service] CinemaDbContext db,
            DateTime start,
            DateTime end)
            => db.Sessions
                .Where(s => s.StartTime >= start && s.StartTime <= end)
                .SelectMany(s => s.Tickets.Where(t => t.IsSold)
                .Select(t => s.Price))
                .Sum();

        // 8. Потери
        public decimal GetLosses(
            [Service] CinemaDbContext db,
            DateTime start,
            DateTime end)
            => db.Sessions
                .Where(s => s.StartTime >= start && s.StartTime <= end)
                .SelectMany(s => s.Tickets.Where(t => !t.IsSold)
                .Select(t => s.Price))
                .Sum();

        // 9. По фильму
        public object GetMovieStats(
            [Service] CinemaDbContext db,
            int movieId)
            => db.Sessions
                .Where(s => s.MovieId == movieId)
                .Select(s => new
                {
                    s.Id,
                    Sold = s.Tickets.Count(t => t.IsSold),
                    Free = s.Tickets.Count(t => !t.IsSold)
                });
    }
}
