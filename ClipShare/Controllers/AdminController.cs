using System.Linq;
using System.Threading.Tasks;
using ClipShare.Core.Entities;
using ClipShare.Utility;
using ClipShare.ViewModels;
using ClipShare.ViewModels.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClipShare.Controllers;

[Authorize(Roles = $"{SD.AdminRole}")]
public class AdminController : CoreController
{
    // GET
    public IActionResult Category()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddEditCategory(CategoryAddEdit_vm model)
    {
        if (ModelState.IsValid)
        {
            if (model.Id == 0)
            {
                UnitOfWork.CategoryRepo.Add(new Category { Name = model.Name });
                await UnitOfWork.CompleteAsync();
                return Json(new ApiResponse(201, "Created", "New Category was added successfully."));
            }

            var category = await UnitOfWork.CategoryRepo.GetByIdAsync(model.Id);
            if (category == null) return Json(new ApiResponse(404, "Category not found."));

            var oldName = category.Name;
            category.Name = model.Name;

            await UnitOfWork.CompleteAsync();
            return Json(new ApiResponse(200, "Edited", $"Category of {oldName} has been renamed to {model.Name}"));
        }

        return Json(new ApiResponse(400, "Name is required."));
    }

    #region API Endpoints

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await UnitOfWork.CategoryRepo.GetAllAsync();
        var toReturn = categories.Select(x => new CategoryAddEdit_vm
        {
            Id = x.Id,
            Name = x.Name
        });

        return Json(new ApiResponse(200, result: toReturn));
    }

    #endregion
}