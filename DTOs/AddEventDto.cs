using Evintify.Enums;
using Evintify.Models;
using System.ComponentModel.DataAnnotations;

namespace Evintify.DTOs
{
    public class AddEventDto
    {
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
        [Range(0, int.MaxValue)]
        public int TotalTickets { get; set; }
    }
}
