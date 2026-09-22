using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Models
{
    public class Librarian
    {
        public int LibrarianId { get; set; }

        [Required]
        [StringLength(100)]
        public string LibrarianName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Qualification { get; set; } = string.Empty;

        [Required]
        public DateTime JoiningDate { get; set; }
    }
}
