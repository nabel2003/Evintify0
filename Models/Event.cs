
using Evintify.Enums;
using System.ComponentModel.DataAnnotations;

namespace Evintify.Models
{
    public class Event
    {
        public int EventId { get; set; }
        [Required]

        public string? Title { get; set; }
        public string? Description { get; set; }
        [Required]

        public TicketType Type { get; set; }
        public int ProviderId { get; set; }
        [Required]
        public string? Location { get; set; }
        public DateTime date { get; set; }
        public int AvilableTickets { get; set; }
        public int TotalTickets { get; set; }
        public double Price { get; set; }

        public User? Provider { get; set; }
        public List<Ticket>? Tickets { get; set; }

    }
}
