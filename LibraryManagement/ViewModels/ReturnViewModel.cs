using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.ViewModels
{
    public class ReturnViewModel
    {
        [Required]
        public int BorrowRecordId { get; set; }

        [BindNever]
        public string BookTitle { get; set; } = string.Empty;

        [BindNever]
        public string BorrowerName { get; set; } = string.Empty;

        [BindNever]
        public DateTime BorrowDate { get; set; }
    }
}