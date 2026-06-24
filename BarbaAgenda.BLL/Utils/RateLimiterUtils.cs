using Microsoft.Extensions.Caching.Memory;

namespace BarbaAgenda.BLL.Utils;

public class RateLimiterUtils
{
    private readonly IMemoryCache _cache;

    public RateLimiterUtils(IMemoryCache cache)
    {
        _cache = cache;
    }

    public bool PodeAgendar(string ip)
    {
        var key = $"agendamento_publico_{ip}_{DateTime.UtcNow:yyyyMMdd}";

        var count = _cache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1);
            return 0;
        });

        if (count >= 15)
            return false;

        _cache.Set(key, count + 1, TimeSpan.FromDays(1));

        return true;
    }
}