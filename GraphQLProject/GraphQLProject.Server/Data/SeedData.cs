using GraphQLProject.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraphQLProject.Server.Data
{
    public static class SeedData
    {
        public static void Init(CinemaDbContext db)
        {
            if (db.Movies.Any()) return;

            var movie = new Movie { Title = "Matrix" };
            var hall = new Hall { Name = "Hall 1", TotalSeats = 10 };

            db.Add(movie);
            db.Add(hall);

            var session = new Session
            {
                Movie = movie,
                Hall = hall,
                StartTime = DateTime.Now.AddHours(2),
                TicketPrice = 10
            };

            db.Add(session);

            for (int i = 1; i <= 10; i++)
            {
                db.Tickets.Add(new Ticket
                {
                    Session = session,
                    SeatNumber = i,
                    IsSold = i % 2 == 0
                });
            }

            db.SaveChanges();
        }
    }
}
