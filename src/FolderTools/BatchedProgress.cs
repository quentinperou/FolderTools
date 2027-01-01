using System.Collections.Concurrent;
using System.Windows.Threading;

namespace FolderTools;

/// <summary>
/// Hands the reports of a background operation to the UI thread in batches, every 100 ms: <see cref="Progress{T}"/>
/// posts each one, which floods the window when thousands of files go by. Made and disposed on the UI thread;
/// disposing hands the last reports.
/// </summary>
internal sealed class BatchedProgress<T> : IProgress<T>, IDisposable
{
    private readonly ConcurrentQueue<T> _reports = new();
    private readonly Action<IReadOnlyList<T>> _handle;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(100) };

    public BatchedProgress(Action<IReadOnlyList<T>> handle)
    {
        _handle = handle;
        _timer.Tick += (_, _) => Flush();
        _timer.Start();
    }

    public void Report(T value) => _reports.Enqueue(value);

    public void Dispose()
    {
        _timer.Stop();
        Flush();
    }

    private void Flush()
    {
        var batch = new List<T>();
        while (_reports.TryDequeue(out var report))
            batch.Add(report);
        if (batch.Count > 0)
            _handle(batch);
    }
}
