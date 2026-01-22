using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClipShare.ViewModels.Channel;

public class ChannelAddEdit_vm
{
    [Required]
    [Display(Name = "Channel Name")]
    [RegularExpression("^[a-zA-Z]{3,15}$",
        ErrorMessage = "Name must be between 3 and 15 characters long and can only contain letters (A-Z, a-z).")]
    public string Name { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 20, ErrorMessage = "About must be at least {2} and maximum {1} characters.")]
    [Display(Name = "About your Channel")]
    public string About { get; set; }

    public List<Modelerror_vm> Errors { get; set; } = new();
}