using ClipShare.Core.Entities;
using ClipShare.Core.IRepo;
using ClipShare.DataAccess.Data;

namespace ClipShare.DataAccess.Repo;

public class CategoryRepo : BaseRepo<Category>, ICategoryRepo
{
    public CategoryRepo(Context context) : base(context)
    {
    }
}