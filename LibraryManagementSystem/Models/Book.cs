using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int Id { get; set; }

        [DisplayName("Book Title")]
        [Required(ErrorMessage = "You must provide the book title.")]
        [MinLength(2, ErrorMessage = "Title must be at least 2 characters")]
        [MaxLength(100, ErrorMessage = "Title must not exceed 100 characters")]
        public string Title { get; set; }

        [DisplayName("Author Name")]
        [Required(ErrorMessage = "You must provide the author's name.")]
        [MinLength(2, ErrorMessage = "Author name must be at least 2 characters")]
        [MaxLength(50, ErrorMessage = "Author name must not exceed 50 characters")]
        public string Author { get; set; }

        [DisplayName("Published Year")]
        [Required(ErrorMessage = "You must provide the published year.")]
        [CustomValidation(typeof(Book), nameof(ValidatePublishedYear))]
        public int? PublishedYear { get; set; } 

        [ValidateNever]
        public ICollection<Borrow> Borrows { get; set; }

        // Custom Validation
        public static ValidationResult ValidatePublishedYear(int? year, ValidationContext context)
        {
            if (!year.HasValue)
                return new ValidationResult("You must provide the published year.");

            if (year > DateTime.Now.Year)
                return new ValidationResult("Published year cannot be in the future.");

            if (year < 1500)
                return new ValidationResult("Published year cannot be before 1500.");

            return ValidationResult.Success;
        }
    }
}
