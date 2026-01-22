using ClipShare.Core.Entities;
using ClipShare.Core.IRepo;
using ClipShare.DataAccess.Data;

namespace ClipShare.DataAccess.Repo;

public class VideoRepo : BaseRepo<Video>, IVideoRepo
{
    public VideoRepo(Context context) : base(context)
    {
    }
}