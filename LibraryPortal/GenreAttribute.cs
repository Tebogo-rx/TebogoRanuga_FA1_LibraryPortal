using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace LibraryPortal
{
    public class GenreAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is string genre)
            {
                if (string.Equals(genre, "Unknown", StringComparison.OrdinalIgnoreCase))
                {
                    return new ValidationResult("Genre cannot be 'Unknown'.");
                }
            }
            return ValidationResult.Success;
        }
    }
}