using StackExchange.Redis;

namespace ExpressApiTracking.Utils;

public static class Redis
{
    private static ConnectionMultiplexer? _redis;

    public static void Initialize()
    {
        try
        {
            var connection = ConnectionMultiplexer.Connect(Environment.GetEnvironmentVariable("REDIS_SERVER") ?? "");
            _redis = connection;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    public static IDatabase GetRedisDatabase()
    {
        if (_redis == null)
            throw new InvalidOperationException("Redis connection not initialized.");

        return _redis.GetDatabase(0);
    }
}
