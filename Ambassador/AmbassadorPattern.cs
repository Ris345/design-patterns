namespace DesignPatterns.Ambassador;

public interface IOrderService
{
    Task<string> GetOrderAsync(int orderId);
}

public class OrderService : IOrderService
{
    private static int _callCount = 0;

    public async Task<string> GetOrderAsync(int orderId)
    {
        await Task.Delay(50);

        _callCount++;
        if (_callCount < 5)
            throw new HttpRequestException($"503 Service Unavailable (attempt {_callCount})");

        return $"Order #{orderId}: 2x Widget @ $9.99";
    }
}

public class OrderServiceAmbassador : IOrderService
{
    private readonly IOrderService _realService;
    private readonly int _maxRetries;
    private readonly TimeSpan _timeout;

    public OrderServiceAmbassador(IOrderService realService, int maxRetries = 3, int timeoutSeconds = 5)
    {
        _realService = realService;
        _maxRetries  = maxRetries;
        _timeout     = TimeSpan.FromSeconds(timeoutSeconds);
    }

    public async Task<string> GetOrderAsync(int orderId)
    {
        for (int attempt = 1; attempt <= _maxRetries; attempt++)
        {
            try
            {
                Log($"Attempt {attempt} — calling OrderService...");

                using var cts = new CancellationTokenSource(_timeout);

                var task = _realService.GetOrderAsync(orderId);
                if (await Task.WhenAny(task, Task.Delay(_timeout, cts.Token)) != task)
                    throw new TimeoutException($"Request timed out after {_timeout.TotalSeconds}s");

                var result = await task;
                Log($"Success on attempt {attempt}");
                return result;
            }
            catch (TimeoutException ex)
            {
                Log($"Timeout: {ex.Message}");
                if (attempt == _maxRetries) throw;
            }
            catch (HttpRequestException ex)
            {
                Log($"Transient error: {ex.Message}");
                if (attempt == _maxRetries) throw;

                var backoff = TimeSpan.FromMilliseconds(200 * attempt);
                Log($"Backing off {backoff.TotalMilliseconds}ms before retry...");
                await Task.Delay(backoff);
            }
        }

        throw new InvalidOperationException("Unreachable");
    }

    private static void Log(string msg) =>
        Console.WriteLine($"  [Ambassador] {msg}");
}

public class OrderClient
{
    private readonly IOrderService _service;

    public OrderClient(IOrderService service) => _service = service;

    public async Task PrintOrderAsync(int orderId)
    {
        Console.WriteLine($"Client: requesting order {orderId}");
        var order = await _service.GetOrderAsync(orderId);
        Console.WriteLine($"Client: received → {order}");
    }
}

public static class AmbassadorDemo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Ambassador Pattern ===\n");

        var realService = new OrderService();
        var ambassador  = new OrderServiceAmbassador(realService, maxRetries: 5, timeoutSeconds: 5);
        var client      = new OrderClient(ambassador);

        await client.PrintOrderAsync(orderId: 42);

        Console.WriteLine();
    }
}
