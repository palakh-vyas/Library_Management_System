using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Models
{
    public class Newspaper
    {
        [Key]
        public int NewspaperId { get; set; }

        [Required]
        public string NewspaperName { get; set; } = string.Empty;

        [Required]
        public string Publisher { get; set; } = string.Empty;

        public DateTime PublishDate { get; set; }

        public decimal Price { get; set; }
    }
}