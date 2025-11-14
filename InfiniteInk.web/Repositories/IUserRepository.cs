using Microsoft.AspNetCore.Identity;

namespace InfiniteInk.web.Repositories
{
    public interface IUserRepository
    {
       Task<IEnumerable<IdentityUser>> GetAll();
    }
}
