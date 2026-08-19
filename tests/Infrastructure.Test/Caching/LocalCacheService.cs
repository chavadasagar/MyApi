using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace Infrastructure.Test.Caching;

public class LocalCacheService : CacheService<MyApi.Infrastructure.Caching.LocalCacheService>
{
    protected override MyApi.Infrastructure.Caching.LocalCacheService CreateCacheService() =>
        new(
            new MemoryCache(new MemoryCacheOptions()),
            NullLogger<MyApi.Infrastructure.Caching.LocalCacheService>.Instance);
}