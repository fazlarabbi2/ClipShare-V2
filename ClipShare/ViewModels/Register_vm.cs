using System.ComponentModel.DataAnnotations;

namespace ClipShare.ViewModels;

public class Register_vm
{
    [Required(ErrorMessage = "Email is required")]
    [RegularExpression("^\\w+@[a-zA-Z_]+?\\.[a-zA-Z]{2,6}$", ErrorMessage = "Invalid email format")]
    public string Email { get; set; }

    [Display(Name = "Name (Username)")]
    [Required(ErrorMessage = "Name (Username) is required")]
    [StringLength(15, MinimumLength = 3, ErrorMessage = "Name (Username) must be between 3 and 15 characters")]
    [RegularExpression("^[a-zA-Z0-9_.-]+$",
        ErrorMessage = "Name can contain only letters, numbers, underscore (_), dot (.) and hyphen (-)")]
    public string Name { get; set; }


    [Required(ErrorMessage = "Password is required")]
    [RegularExpression("^(?=.*[A-Za-z])(?=.*\\d)[A-Za-z\\d]{6,15}$",
        ErrorMessage =
            "Password must contain at least one letter, at least one number and be between 6-15 characters in length with no special characters.")]
    public string Password { get; set; }

    [Required(ErrorMessage = "Confirm Password is Required")]
    [Display(Name = "Confirm Password")]
    [Compare("Password", ErrorMessage = "Password and Confirm Password does not match")]
    public string ConfirmPassword { get; set; }
}