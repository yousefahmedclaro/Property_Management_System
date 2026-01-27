using System;

namespace Claro.Application.Common
{
    public interface ICacheableQuery
    {
        bool IsNotCache => false;
        string CacheKey { get; }
        DateTimeOffset? CacheTime => null;
    }
}
