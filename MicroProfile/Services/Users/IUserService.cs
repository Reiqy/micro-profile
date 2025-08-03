namespace MicroProfile.Services.Users;

using MicroProfile.Models.User;
using System.Threading.Tasks;

public interface IUserService
{
    Task<UserDetails?> GetUserInfoAsync(int userId, CancellationToken ct);
}