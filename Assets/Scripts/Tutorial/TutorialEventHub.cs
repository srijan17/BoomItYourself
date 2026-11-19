
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public enum TutorialSignal
{
    FirstWireConnected,
    WireConnected,
    MapOpened,
    BookOpened,

    SimulationStarted,
    SimulationEnded,
    BombExploded,

    BombTooEarly,
    BombTooLate,
    BombNeverExploded,
    Success,
    OtherFailure
}

public class TutorialEventHub : MonoBehaviour
{
    public event Action<TutorialSignal> Raised;

    private readonly Dictionary<TutorialSignal, int> counts = new();

    public int Count(TutorialSignal signal)
    {
        return counts.TryGetValue(signal, out int count)
            ? count
            : 0;
    }

    public void Raise(TutorialSignal signal)
    {
        Debug.Log($"Raising tutorial signal: {signal}");
        counts[signal] = Count(signal) + 1;
        Raised?.Invoke(signal);
    }

    public async Task WaitForAfterAsync(
        TutorialSignal signal,
        int previousCount,
        CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        if (Count(signal) > previousCount)
            return;

        var completion = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        void Handle(TutorialSignal received)
        {
            if (received == signal)
                completion.TrySetResult(true);
        }

        Raised += Handle;

        try
        {
            // Check again after subscribing.
            if (Count(signal) > previousCount)
                completion.TrySetResult(true);

            using (token.Register(
                () => completion.TrySetCanceled(token)))
            {
                await completion.Task;
            }
        }
        finally
        {
            Raised -= Handle;
        }
    }
}
