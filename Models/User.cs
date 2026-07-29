using Evintify.Enums;
using System.ComponentModel.DataAnnotations;

namespace Evintify.Models
{
    public class User
    {
        public int id { get; set; }
       
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Password { get; set; }
        [Required]
        public Role Role { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.Now;
        [Required]
        public string? Email { get; set; }

        public List<Event>? Events { get; set; }
        public List<Ticket>? Tickets { get; set; }
    }
}
