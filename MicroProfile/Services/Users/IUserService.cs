namespace MicroProfile.Services.Users;

using MicroProfile.Models.User;
using System.Threading.Tasks;

public interface IUserService
{
    Task<UserInfoDto?> GetUserInfoAsync(string username, CancellationToken ct);
}