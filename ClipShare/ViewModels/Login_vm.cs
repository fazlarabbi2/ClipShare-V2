using System.ComponentModel.DataAnnotations;

namespace ClipShare.ViewModels;

public class Login_vm
{
    public string _userName;

    [Display(Name = "Username or Email")]
    [Required(ErrorMessage = "Username is required")]
    public string UserName
    {
        get => _userName;
        set => _userName = !string.IsNullOrEmpty(value) ? value.ToLower() : null;
    }

    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; }

    public string ReturnUrl { get; set; }
}