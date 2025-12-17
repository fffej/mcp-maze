using System.Collections.Concurrent;

namespace MazeMcp.Events;

public class MazeEventBroadcaster : IMazeEventBroadcaster
{
    private readonly ConcurrentBag<EventHandler<MazeEventArgs>> _handlers = new();

    public event EventHandler<MazeEventArgs>? StateChanged
    {
        add { if (value != null) _handlers.Add(value); }
        remove { /* ConcurrentBag doesn't support removal, acceptable for this use case */ }
    }

    public void BroadcastStateChange(MazeEventArgs args)
    {
        foreach (var handler in _handlers)
        {
            try
            {
                handler?.Invoke(this, args);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Event handler error: {ex.Message}");
            }
        }
    }
}
