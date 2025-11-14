using InfiniteInk.web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InfiniteInk.web.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AuthDbContext authDbContext;

        public UserRepository(AuthDbContext authDbContext)
        {
            this.authDbContext = authDbContext;
        }
        public async Task<IEnumerable<IdentityUser>> GetAll()
        {
            var users= await authDbContext.Users.ToListAsync();
            var superAdminUser = await authDbContext.Users.
                FirstOrDefaultAsync(x => x.Email == "superadmin@infiniteink.com");
            if (superAdminUser != null)
            {
                authDbContext.Users.Remove(superAdminUser);
            }
            return users;
        }
    }
}
