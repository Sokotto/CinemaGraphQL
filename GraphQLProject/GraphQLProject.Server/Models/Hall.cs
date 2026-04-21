using System;
using System.Collections.Generic;
using System.Text;

namespace GraphQLProject.Server.Models
{
    public class Hall
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TotalSeats { get; set; }
    }
}
