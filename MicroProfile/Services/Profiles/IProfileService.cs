namespace MicroProfile.Services.Profiles;

using MicroProfile.Models.Crud;
using MicroProfile.Models.Profile;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public interface IProfileService
{
    public Task<CrudOperationResult> CreateProfileAsync(ProfileCreateCommand command, CancellationToken ct);

    public Task<CrudOperationResult> DeleteProfileAsync(ProfileDeleteCommand command, CancellationToken ct);

    public Task<ProfileDetails?> GetProfileAsync(string slug, int? userId, CancellationToken ct);

    public Task<List<ProfileDetails>> GetProfilesAsync(int? userId, CancellationToken ct);
}