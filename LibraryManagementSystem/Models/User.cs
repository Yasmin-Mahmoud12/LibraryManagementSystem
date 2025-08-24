using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        [DisplayName("Full Name")]
        [Required(ErrorMessage = "You must provide the user's full name.")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        [MaxLength(50, ErrorMessage = "Name must not exceed 50 characters")]
        public string FullName { get; set; }

        [DisplayName("Email")]
        [Required(ErrorMessage = "You must provide an email.")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [ValidateNever]
        public ICollection<Borrow> Borrows { get; set; }

        [ValidateNever]
        public string? ImagePath { get; set; }

        [DisplayName("User Image")]
        [NotMapped]
        [ValidateNever]
        public IFormFile? ImageFile { get; set; }
    }
}
