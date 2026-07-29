using Evintify.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace Evintify.Models
{
    public class Ticket
    {
        public int id { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; }
        [Required]
        public double Price { get; set; }
        public DateTime PayDate { get; set; }
        [Required]
        public TicketsStates States { get; set; }
        public Event? Event { get; set; }
        public User? User { get; set; }
    }
}
