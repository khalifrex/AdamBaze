using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Web.Models
{
    public class EventTypeViewModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Type name is required")]
        [Display(Name = "Type Name")]
        public string TypeName { get; set; } = default!;
        
        [Display(Name = "Description")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }
        
        [Display(Name = "Created At")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Display(Name = "Event Count")]
        public int EventCount { get; set; }
    }
}