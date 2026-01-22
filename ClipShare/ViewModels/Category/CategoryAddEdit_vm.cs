using System.ComponentModel.DataAnnotations;

namespace ClipShare.ViewModels.Category;

public class CategoryAddEdit_vm
{
    public int Id { get; set; }

    [Required] public string Name { get; set; }
}