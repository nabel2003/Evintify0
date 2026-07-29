using Evintify.Enums;
using Evintify.Models;
using System.ComponentModel.DataAnnotations;

namespace Evintify.DTOs
{
    public class GetEventDto
    {

        public int EventId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TicketType Type { get; set; }
        public string? Location { get; set; }
        public DateTime date { get; set; }
        public int AvilableTickets { get; set; }
        public string providerName { get; set; }
    }
}
