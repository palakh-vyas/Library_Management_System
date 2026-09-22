using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Models
{
    public class Magazine
    {
        public int MagazineId { get; set; }


        [Required(ErrorMessage = "Magazine name is required")]
        public string? Title { get; set; }


        [Required(ErrorMessage = "Publisher name is required")]
        public string? Publisher { get; set; }


        [Required(ErrorMessage = "Issue number is required")]
        public int IssueNumber { get; set; }


        [DataType(DataType.Date)]
        public DateTime PublishedDate { get; set; }
    }
}
