namespace DesignPatterns.Sidecar;

public interface ISidecar
{
    Task StartAsync(CancellationToken ct);
    string Name { get; }
}

public class AppServer
{
    private readonly List<ISidecar> _sidecars = new();

    public void Attach(ISidecar sidecar) => _sidecars.Add(sidecar);

    public async Task RunAsync(CancellationTokenSource cts)
    {
        var sidecarTasks = _sidecars.Select(s => s.StartAsync(cts.Token)).ToList();

        Console.WriteLine("[App] Server started, processing requests...");

        for (int i = 1; i <= 4; i++)
        {
            Console.WriteLine($"[App] Handling request #{i}");
            await Task.Delay(500);
        }

        Console.WriteLine("[App] Done.");

        cts.Cancel();

        await Task.WhenAll(sidecarTasks);
    }
}

public class LoggingSidecar : ISidecar
{
    public string Name => "Logging";

    public async Task StartAsync(CancellationToken ct)
    {
        Console.WriteLine($"[{Name} Sidecar] Started");

        while (!ct.IsCancellationRequested)
        {
            await Task.Delay(700, ct).ContinueWith(_ => { });
            if (!ct.IsCancellationRequested)
                Console.WriteLine($"[{Name} Sidecar] Log flush at {DateTime.UtcNow:HH:mm:ss}");
        }

        Console.WriteLine($"[{Name} Sidecar] Stopped.");
    }
}

public class HealthSidecar : ISidecar
{
    public string Name => "Health";

    public async Task StartAsync(CancellationToken ct)
    {
        Console.WriteLine($"[{Name} Sidecar] Started");

        int check = 0;
        while (!ct.IsCancellationRequested)
        {
            await Task.Delay(600, ct).ContinueWith(_ => { });
            if (!ct.IsCancellationRequested)
                Console.WriteLine($"[{Name} Sidecar] Check #{++check} — OK");
        }

        Console.WriteLine($"[{Name} Sidecar] Stopped.");
    }
}

public static class SidecarDemo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Sidecar Pattern ===\n");

        using var cts = new CancellationTokenSource();

        var app = new AppServer();
        app.Attach(new LoggingSidecar());
        app.Attach(new HealthSidecar());

        await app.RunAsync(cts);

        Console.WriteLine();
    }
}
