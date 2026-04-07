using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using MyRoadToMaster.Core.Interfaces.Services;
using MyRoadToMaster.Core.Models.Entities;
using MyRoadToMaster.Infrastructure.Data;

namespace MyRoadToMaster.Infrastructure.Services;

public class LoginCodeService(AppDbContext context) : ILoginCodeService
{
    private const int CodeLength = 6;
    private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(10);

    public async Task<string> GenerateCodeAsync(string userId, CancellationToken cancellationToken = default)
    {
        // Invalidate any existing unused codes for this user
        await context.LoginCodes
            .Where(c => c.UserId == userId && !c.IsUsed && c.ExpiresAt > DateTime.UtcNow)
            .ExecuteUpdateAsync(c => c.SetProperty(x => x.IsUsed, true), cancellationToken);

        var code = GenerateNumericCode();

        var loginCode = new LoginCode
        {
            UserId = userId,
            Code = code,
            ExpiresAt = DateTime.UtcNow.Add(CodeLifetime),
            IsUsed = false
        };

        context.LoginCodes.Add(loginCode);
        await context.SaveChangesAsync(cancellationToken);

        return code;
    }

    public async Task<bool> ValidateCodeAsync(string userId, string code, CancellationToken cancellationToken = default)
    {
        var loginCode = await context.LoginCodes
            .Where(c => c.UserId == userId && c.Code == code && !c.IsUsed && c.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (loginCode is null)
            return false;

        loginCode.IsUsed = true;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string GenerateNumericCode()
    {
        return RandomNumberGenerator.GetInt32(0, (int)Math.Pow(10, CodeLength))
            .ToString().PadLeft(CodeLength, '0');
    }
}
