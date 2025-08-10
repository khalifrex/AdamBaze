using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.API.Models
{
    public class Event
    {
        public int Id { get; set; }
        [Required]
        public string EventName { get; set; } = default!;
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Capacity { get; set; }
        [Required]
        public DateTime EventDate { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        [Required]
        public int EventTypeId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation property (will be populated by service)
        public EventType? EventType { get; set; }
    }
}