using System.Linq.Expressions;
using DMS.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<TEntity> Set<TEntity>() where TEntity : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IRepository<TEntity> where TEntity : BaseEntity
{
    IQueryable<TEntity> Query(bool asNoTracking = true, bool includeDeleted = false);

    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    void SoftDelete(TEntity entity);

    void HardDelete(TEntity entity);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken = default);
}

public interface ICurrentUserService
{
    int? UserId { get; }

    string? UserName { get; }

    string? Email { get; }

    int? BranchId { get; }

    IReadOnlyList<string> Roles { get; }

    string? IpAddress { get; }

    string? UserAgent { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(string role);
}

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }

    DateOnly Today { get; }
}

public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}

public record TokenPair(string AccessToken, DateTime AccessTokenExpiresUtc, string RefreshToken, DateTime RefreshTokenExpiresUtc, string JwtId);

public interface IJwtTokenService
{
    TokenPair CreateTokens(int userId, string userName, string email, string fullName, int? branchId, IEnumerable<string> roles, IEnumerable<string> permissions, string? userKey = null, string? branchKey = null);

    string GenerateRefreshToken();

    bool TryGetPrincipalFromExpiredToken(string accessToken, out int userId, out string jwtId);
}

public interface IRealtimeNotifier
{
    Task EntityChangedAsync(string entityName, string action, int entityId, object? payload, CancellationToken cancellationToken = default);

    Task NotifyUserAsync(int userId, string method, object payload, CancellationToken cancellationToken = default);

    Task NotifyRoleAsync(string role, string method, object payload, CancellationToken cancellationToken = default);

    Task BroadcastAsync(string method, object payload, CancellationToken cancellationToken = default);
}

public class ErrorLogContext
{
    public string CorrelationId { get; set; } = string.Empty;

    public int StatusCode { get; set; }

    public string? RequestMethod { get; set; }

    public string? RequestPath { get; set; }

    public string? QueryString { get; set; }

    public string? RequestBody { get; set; }
}

public interface IErrorLogService
{
    Task<int> LogAsync(Exception exception, ErrorLogContext context, CancellationToken cancellationToken = default);
}
