namespace MazeMcp.Events;

public interface IMazeEventBroadcaster
{
    event EventHandler<MazeEventArgs>? StateChanged;
    void BroadcastStateChange(MazeEventArgs args);
}
