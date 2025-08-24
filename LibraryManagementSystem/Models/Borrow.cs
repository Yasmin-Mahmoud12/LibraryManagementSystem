using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Borrow
    {
        public int Id { get; set; }

        [DisplayName("Borrow Date")]
        [Required(ErrorMessage = "You must provide the borrow date.")]
        [DataType(DataType.Date)]
        public DateTime BorrowDate { get; set; }

        [DisplayName("Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; } 

        [DisplayName("User")]
        [Required(ErrorMessage = "You must select a user.")]
        [Range(1, int.MaxValue, ErrorMessage = "Select a valid user.")]
        public int UserId { get; set; }
        [ValidateNever]
        public User User { get; set; }

        [DisplayName("Book")]
        [Required(ErrorMessage = "You must select a book.")]
        [Range(1, int.MaxValue, ErrorMessage = "Select a valid book.")]
        public int BookId { get; set; }
        [ValidateNever]
        public Book Book { get; set; }
    }
}
