using Microsoft.Extensions.Diagnostics.HealthChecks;
using Template.Infrastructure.Persistence;

namespace Template.Infrastructure.HealthChecks;

/// <summary>
/// Health Check для проверки состояния базы данных.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class DatabaseHealthCheck(ApplicationDbContext dbContext): IHealthCheck
{
    private readonly ApplicationDbContext _dbContext = Guard.Against.Null(dbContext);

    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Простая проверка доступности БД
            bool canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken).ConfigureAwait(false);

            if (canConnect)
            {
                return HealthCheckResult.Healthy("База данных доступна.");
            }

            return HealthCheckResult.Unhealthy("База данных недоступна.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Ошибка при проверке базы данных.", ex);
        }
    }
}
