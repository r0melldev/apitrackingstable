using System.Text.Json;
using ExpressApiTracking.Utils;
using Serilog;
using StackExchange.Redis;

namespace ExpressApiTracking.Queues.Streams;

public class StreamBase
{
    protected string? Stream;

    private const int ParallelProcessing = 100;

    private string _processingQueue = "processing";

    private RedisValue _position = "0-0";

    private List<string> StreamRead()
    {
        var redis = Redis.GetRedisDatabase();

        _processingQueue = (Stream ?? "") + ".processing";

        var messagesJson = new List<string>();
        var messagesId = new List<RedisValue>();
        StreamEntry[] messages = [];

        try
        {
            messages = redis.StreamRead(Stream, _position, ParallelProcessing);

            if (messages.Length > 0)
                _position = messages.First().Id;

            foreach (var message in messages)
            {
                if (redis.HashExists(_processingQueue, message.Id)) continue;

                messagesId.Add(message.Id);

                redis.HashSet(_processingQueue, [
                    new HashEntry(message.Id, message.Values.FirstOrDefault().ToString())
                ]);

                var payload = message.Values.FirstOrDefault().ToString();
                var sections = payload.Split("message: ");
                if (!string.IsNullOrEmpty(sections[1]))
                    messagesJson.Add(sections[1]);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex.Message);
        }

        if (messages.Length == 0 || messagesId.Count == 0)
        {
            _position = "0-0";
            return messagesJson;
        }

        var deletesList = new List<Task> { redis.StreamDeleteAsync(Stream, messagesId.ToArray()) };
        deletesList.AddRange(messagesId
            .Select(messageId => redis.HashDeleteAsync(_processingQueue, messageId)));

        Task.WaitAll(deletesList.ToArray());

        return messagesJson;
    }

    protected List<T> GetList<T>()
    {
        var registers = new List<T>();
        var registersJson = StreamRead();

        if (registersJson.Count == 0) return registers;

        foreach (var item in registersJson)
        {
            try
            {
                var register = JsonSerializer.Deserialize<T>(item);
                if (register != null)
                    registers.Add(register);
            }
            catch (Exception ex)
            {
                Log.Error("Stream: \'{Stream}\' Line with Error: {Item}", Stream, item);
                Log.Error("Error: {Message}", ex.Message);
            }
        }
        return registers;
    }
}