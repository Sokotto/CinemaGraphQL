using GraphQLProject.Server.Data;
using GraphQLProject.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraphQLProject.Server.GraphQL
{
    public class Query
    {
        // 1. Репертуар
        public IQueryable<Session> GetSessions(
            [Service] CinemaDbContext db,
            DateTime from,
            DateTime to)
        {
            return db.Sessions.Where(s => s.StartTime >= from && s.StartTime <= to);
        }

        // Свободные места
        public IEnumerable<int> GetFreeSeats(int sessionId, [Service] CinemaDbContext db)
        {
            return db.Tickets
                .Where(t => t.SessionId == sessionId && !t.IsSold)
                .Select(t => t.SeatNumber);
        }

        // Занятые места
        public IEnumerable<int> GetBusySeats(int sessionId, [Service] CinemaDbContext db)
        {
            return db.Tickets
                .Where(t => t.SessionId == sessionId && t.IsSold)
                .Select(t => t.SeatNumber);
        }

        // Фильмы за сутки
        public IEnumerable<Movie> GetMoviesByDay(DateTime date, [Service] CinemaDbContext db)
        {
            return db.Sessions
                .Where(s => s.StartTime.Date == date.Date)
                .Select(s => s.Movie)
                .Distinct();
        }

        // Стоимость проданных билетов
        public decimal GetSoldTicketsSum(int sessionId, [Service] CinemaDbContext db)
        {
            var session = db.Sessions.Find(sessionId);
            var sold = db.Tickets.Count(t => t.SessionId == sessionId && t.IsSold);
            return sold * session.TicketPrice;
        }

        // Стоимость непроданных
        public decimal GetUnsoldTicketsSum(int sessionId, [Service] CinemaDbContext db)
        {
            var session = db.Sessions.Find(sessionId);
            var unsold = db.Tickets.Count(t => t.SessionId == sessionId && !t.IsSold);
            return unsold * session.TicketPrice;
        }

        // За период
        public decimal GetSoldForPeriod(DateTime from, DateTime to, [Service] CinemaDbContext db)
        {
            var sessions = db.Sessions.Where(s => s.StartTime >= from && s.StartTime <= to);

            return sessions.Sum(s =>
                db.Tickets.Count(t => t.SessionId == s.Id && t.IsSold) * s.TicketPrice);
        }

        // Потери
        public decimal GetLosses(DateTime from, DateTime to, [Service] CinemaDbContext db)
        {
            var sessions = db.Sessions.Where(s => s.StartTime >= from && s.StartTime <= to);

            return sessions.Sum(s =>
                db.Tickets.Count(t => t.SessionId == s.Id && !t.IsSold) * s.TicketPrice);
        }

        // Для фильма
        public decimal GetMovieRevenue(int movieId, [Service] CinemaDbContext db)
        {
            var sessions = db.Sessions.Where(s => s.MovieId == movieId);

            return sessions.Sum(s =>
                db.Tickets.Count(t => t.SessionId == s.Id && t.IsSold) * s.TicketPrice);
        }
    }
}
