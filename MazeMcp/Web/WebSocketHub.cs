using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using MazeMcp.Events;

namespace MazeMcp.Web;

public class WebSocketHub : IDisposable
{
    private readonly ConcurrentDictionary<string, WebSocket> _connections = new();
    private readonly MazeState _state;
    private bool _disposed;

    public WebSocketHub(MazeState state)
    {
        _state = state;
        _state.EventBroadcaster.StateChanged += OnMazeStateChanged;
    }

    public async Task HandleConnectionAsync(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = 400;
            return;
        }

        var webSocket = await context.WebSockets.AcceptWebSocketAsync();
        var connectionId = Guid.NewGuid().ToString();

        _connections.TryAdd(connectionId, webSocket);

        try
        {
            await SendInitialState(webSocket);

            var buffer = new byte[1024 * 4];
            while (webSocket.State == WebSocketState.Open)
            {
                var result = await webSocket.ReceiveAsync(
                    new ArraySegment<byte>(buffer),
                    CancellationToken.None
                );

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Closing",
                        CancellationToken.None
                    );
                }
            }
        }
        finally
        {
            _connections.TryRemove(connectionId, out _);
            webSocket.Dispose();
        }
    }

    private async Task SendInitialState(WebSocket webSocket)
    {
        var initialState = MazeStateSerializer.SerializeFullState(_state);
        await SendMessageAsync(webSocket, initialState);
    }

    private void OnMazeStateChanged(object? sender, MazeEventArgs e)
    {
        var message = MazeStateSerializer.SerializeUpdate(e);
        Task.Run(async () => await BroadcastToAll(message));
    }

    private async Task BroadcastToAll(string message)
    {
        var tasks = _connections.Values
            .Where(ws => ws.State == WebSocketState.Open)
            .Select(ws => SendMessageAsync(ws, message));

        await Task.WhenAll(tasks);
    }

    private async Task SendMessageAsync(WebSocket webSocket, string message)
    {
        var messageBytes = Encoding.UTF8.GetBytes(message);
        await webSocket.SendAsync(
            new ArraySegment<byte>(messageBytes),
            WebSocketMessageType.Text,
            true,
            CancellationToken.None
        );
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _state.EventBroadcaster.StateChanged -= OnMazeStateChanged;

            foreach (var ws in _connections.Values)
            {
                ws.Dispose();
            }
            _connections.Clear();

            _disposed = true;
        }
    }
}
