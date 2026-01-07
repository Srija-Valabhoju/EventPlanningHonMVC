using System.ComponentModel.DataAnnotations;

namespace EventPlanningHonMVC.Models
{
    public class EventModel
    {
        [Key]
        public int EventId { get; set; }
        [Required, StringLength(25)]
        public string? Name { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime? Date { get; set; }
        [Required, StringLength(100)]
        public string? Location { get; set; }
        [Required, StringLength(50)]
        public string? Type { get; set; }
        [Required]
        public decimal? Budget { get; set; }
    }
}
