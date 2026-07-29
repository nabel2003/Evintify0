using Evintify.Enums;
using System.ComponentModel.DataAnnotations;

namespace Evintify.DTOs
{
    public class TicketRsponceDto
    {
        public int id { get; set; }
        public int EventId { get; set; }
        public string? EventTitle { get; set; }
        public double price { get; set; }
        public DateTime paydate { get; set; }
        public TicketsStates States { get; set; }


    }
}
