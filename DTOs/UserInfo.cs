using Evintify.Enums;
using System.ComponentModel.DataAnnotations;

namespace Evintify.DTOs
{
    public class UserInfo
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public Role Role { get; set; }
        public DateTime CreateAt { get; set; }
        public string? Email { get; set; }
    }
}
