namespace MicroProfile.Services.Users;

using MicroProfile.Data;
using MicroProfile.Data.Entities;
using MicroProfile.Models.User;
using Microsoft.EntityFrameworkCore;

public class UserService(AppDbContext _dbContext) : IUserService
{
    public Task<UserInfoDto?> GetUserInfoAsync(string username, CancellationToken ct)
    {
        var userInfo = _dbContext.Set<User>()
            .Where(x => x.Username == username)
            .Select(x => new UserInfoDto(x.Username))
            .FirstOrDefaultAsync(ct);
        return userInfo;
    }
}
