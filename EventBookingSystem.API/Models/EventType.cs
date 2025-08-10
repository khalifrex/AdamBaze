using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.API.Models
{
    public class EventType
    {
        public int Id { get; set; }
        [Required]
        public string TypeName { get; set; } = default!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}