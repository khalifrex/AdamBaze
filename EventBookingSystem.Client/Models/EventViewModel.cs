using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models
{
    public class EventViewModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Event name is required")]
        [Display(Name = "Event Name")]
        public string EventName { get; set; } = default!;
        
        [Required(ErrorMessage = "Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be greater than or equal to 0")]
        [Display(Name = "Price")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
        
        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be at least 1")]
        [Display(Name = "Capacity")]
        public int Capacity { get; set; }
        
        [Required(ErrorMessage = "Event date is required")]
        [Display(Name = "Event Date")]
        [DataType(DataType.DateTime)]
        public DateTime EventDate { get; set; }
        
        [Display(Name = "Location")]
        public string? Location { get; set; }
        
        [Display(Name = "Description")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }
        
        [Required(ErrorMessage = "Event type is required")]
        [Display(Name = "Event Type")]
        public int EventTypeId { get; set; }
        
        [Display(Name = "Created At")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public EventTypeViewModel? EventType { get; set; }
    }
}
