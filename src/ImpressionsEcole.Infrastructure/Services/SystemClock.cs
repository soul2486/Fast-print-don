using ImpressionsEcole.Application.Abstractions;

namespace ImpressionsEcole.Infrastructure.Services;

internal sealed class SystemClock(TimeProvider time) : IClock
{
    public DateTimeOffset Maintenant => time.GetUtcNow();
}
