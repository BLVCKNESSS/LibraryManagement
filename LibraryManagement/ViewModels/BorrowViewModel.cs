using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.ViewModels
{
    public class BorrowViewModel
    {
        [Required]
        public int BookId { get; set; }

        [BindNever]
        public string BookTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Borrower Name")]
        [Display(Name = "Borrower Name")]
        public string BorrowerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Borrower Email Address")]
        [EmailAddress(ErrorMessage = "Please enter a valid Email Address")]
        [Display(Name = "Borrower Email")]
        public string BorrowerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Borrower Phone Number")]
        [Phone(ErrorMessage = "Please enter a valid Phone Number")]
        public string Phone { get; set; } = string.Empty;
    }
}