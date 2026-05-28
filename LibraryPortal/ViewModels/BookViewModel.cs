using System;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;

namespace LibraryPortal.ViewModels
{
    public class BookViewModel
    {
        [Required]
        [StringLength(50)]
        public string Title { get; set; }

        [Required]
        [StringLength(50)]
        public string Author { get; set; }

        [Genre]
        [StringLength(50)]
        public string Genre { get; set; }

        [Required]
        [Range(1400, 2026, ErrorMessage = "Year must be between 1400 and 2026.")]
        public int PublishedYear { get; set; }

        [Required]
        [RegularExpression("^([a-zA-Z0-9 .&'-]+)$", ErrorMessage = "ISBN number nust be '985-1526548795'")]
        public string ISBN { get; set; }
    }
}