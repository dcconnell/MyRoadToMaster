namespace MyRoadToMaster.Core.Interfaces.Services;

public interface ILoginCodeService
{
    Task<string> GenerateCodeAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> ValidateCodeAsync(string userId, string code, CancellationToken cancellationToken = default);
}
