using System;
using System.Collections.Generic;
using System.Text;

namespace GraphQLProject.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public int SeatNumber { get; set; }
        public bool IsSold { get; set; }
    }
}
