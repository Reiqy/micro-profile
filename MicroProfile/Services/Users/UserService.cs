namespace MicroProfile.Services.Users;

using MicroProfile.Data;
using MicroProfile.Data.Entities;
using MicroProfile.Models.User;
using Microsoft.EntityFrameworkCore;

public class UserService(AppDbContext _dbContext) : IUserService
{
    public Task<UserDetails?> GetUserInfoAsync(int userId, CancellationToken ct)
    {
        var userInfo = _dbContext.Set<User>()
            .Where(x => x.Id == userId)
            .Select(x => new UserDetails(x.Id, x.Username))
            .FirstOrDefaultAsync(ct);
        return userInfo;
    }
}
