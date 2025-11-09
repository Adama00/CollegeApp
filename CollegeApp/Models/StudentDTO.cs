using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace CollegeApp.Models
{
    public class StudentDTO
    {
        [ValidateNever]
        public int Id { get; set; }
        [Required(ErrorMessage ="Student must have a name!")]
        [StringLength(8, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 6)]
        public string StudentName { get; set; }
        [EmailAddress(ErrorMessage ="Enter valid email address!")]
        public required string Email { get; set; }
        [Range(10,20)]
        public int Age {  get; set; }
        [Required]
        public string Address { get; set; }
        public string Password {  get; set; }
        [Compare(nameof(Password))]
        public string ConfirmPassword {  get; set; }
    }
}
