using System.ComponentModel.DataAnnotations;

namespace BasicStudyPet.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a nickname.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Nickname must be between 3 and 30 characters.")]
        public string Nickname { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{6,}$",
            ErrorMessage = "Password must have at least 6 characters, with an uppercase letter, a lowercase letter, a number and a special character.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The passwords do not match.")]

        public string ConfirmedPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a profile picture.")]
        public string ProfilePicture { get; set; } = "";
    }
}