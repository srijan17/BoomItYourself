
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class TutorialDirector : MonoBehaviour
{
    [SerializeField] private TutorialVisualStage stage;
    [SerializeField] private AssistantController assistant;
    [SerializeField] private AssistantVoice voice;
    [SerializeField] private TutorialEventHub events;

    [SerializeField] private FirstAssignmentTraining training;

    [Header("Testing")]
    [SerializeField] private TutorialSequence startSequence;

    [Serializable]
    private class StoryRule
    {
        public LevelData afterOrder;
        public bool onFailure;
        public TutorialSignal signal;
        [Min(0)] public int minimumSignals;
        public string requireFlag;
        public string excludeFlag;
        public TutorialSequence sequence;
        public string setFlag;
        public bool onlyOnce = true;
    }

    [Header("Story / first matching rule wins")]
    [SerializeField] private List<StoryRule> stories = new();
    private readonly HashSet<string> flags = new();
    private readonly HashSet<StoryRule> completed = new();
    private Task activePlayback = Task.CompletedTask;
    private bool transitioning;

    public async Task PlayStoryAsync(LevelData order, bool failed, WorkbenchHud hud)
    {
        var rule = stories.Find(r => r.afterOrder == order && r.onFailure == failed &&
            r.sequence && (!r.onlyOnce || !completed.Contains(r)) &&
            (string.IsNullOrWhiteSpace(r.requireFlag) || flags.Contains(r.requireFlag)) &&
            !flags.Contains(r.excludeFlag) && events.Count(r.signal) >= r.minimumSignals);
        if (rule == null || transitioning)
            return;

        transitioning = true;
        hud.overlay.SetActive(false);
        try
        {
            // Give a pending reaction time to release the shared stage.
            Stop();
            await activePlayback;
            if (!this || !isActiveAndEnabled || !hud)
                return;

            if (await RunAsync(rule.sequence, hud))
            {
                completed.Add(rule);
                if (!string.IsNullOrWhiteSpace(rule.setFlag))
                    flags.Add(rule.setFlag);
            }
        }
        finally
        {
            transitioning = false;
        }
    }

    private CancellationTokenSource cancellation;
    public bool IsPlaying { get; private set; }

    // The practical leaves the CRT free to watch the pointer and react to gameplay.
    public FirstAssignmentTraining BeginOrientation(WorkbenchHud hud, LevelLoader loader,
        WireManager wiring, BeginTimer begin, System.Action enterWorkshop)
    {
        if (training == null || startSequence != null || IsPlaying || assistant == null || !assistant.IsAmbient)
            return null;

        training.Initialize(assistant, loader, wiring, begin, hud, enterWorkshop);
        return training;
    }

    private async void Start()
    {
        if (startSequence != null)
            await PlayAsync(startSequence);
    }

    public Task PlayAsync(TutorialSequence sequence)
    {
        if (sequence == null || IsPlaying || transitioning)
            return Task.CompletedTask;

        return activePlayback = RunAsync(sequence, null);
    }

    private async Task<bool> RunAsync(TutorialSequence sequence, WorkbenchHud hud)
    {

        IsPlaying = true;
        cancellation = new CancellationTokenSource();
        var token = cancellation.Token;

        // Snapshot counts before the first instruction.
        var observed = new Dictionary<TutorialSignal, int>();

        foreach (TutorialSignal signal in
                 Enum.GetValues(typeof(TutorialSignal)))
        {
            observed[signal] = events.Count(signal);
        }

        try
        {
            foreach (var step in sequence.steps)
            {
                token.ThrowIfCancellationRequested();
                Debug.Log("Processing step: " + step.type);

                switch (step.type)
                {
                    case TutorialStepType.Message:
                        if (!hud)
                            throw new InvalidOperationException("Message needs a work order story rule.");
                        stage.ShowOverlay(false);
                        await hud.ShowMessageAsync(step, token);
                        break;

                    case TutorialStepType.WaitForEvent when hud != null:
                        throw new InvalidOperationException("Cannot wait for gameplay during a story.");

                    case TutorialStepType.ShowOverlay:
                        stage.ShowOverlay(true);
                        break;

                    case TutorialStepType.HideOverlay:
                        stage.ShowOverlay(false);
                        stage.Clear();
                        break;

                    case TutorialStepType.ShowImage:
                        stage.ShowArt(step.slot, step.image);
                        break;

                    case TutorialStepType.HideImage:
                        stage.HideArt(step.slot);
                        break;

                    case TutorialStepType.ShowAssistant:
                        assistant.Show();
                        break;

                    case TutorialStepType.HideAssistant:
                        assistant.Hide();
                        break;

                    case TutorialStepType.Speak:
                        assistant.Show();
                        assistant.Play(step.expression);
                        await voice.SpeakAsync(step.voice, token);
                        break;

                    case TutorialStepType.WaitForEvent:
                        await events.WaitForAfterAsync(
                            step.waitFor,
                            observed[step.waitFor],
                            token);

                        observed[step.waitFor] =
                            events.Count(step.waitFor);
                        break;

                    case TutorialStepType.WaitSeconds:
                        float end = Time.unscaledTime +
                                    Mathf.Max(0, step.seconds);

                        while (Time.unscaledTime < end)
                        {
                            token.ThrowIfCancellationRequested();
                            await Task.Yield();
                        }
                        break;
                }
            }
            return !token.IsCancellationRequested;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
            return false;
        }
        finally
        {
            if (voice) voice.Stop();
            if (stage)
            {
                stage.Clear();
                stage.ShowOverlay(false);
            }
            if (assistant)
            {
                if (assistant.IsAmbient && isActiveAndEnabled)
                    assistant.Show();
                else
                    assistant.Hide();
            }

            cancellation.Dispose();
            cancellation = null;
            IsPlaying = false;
        }
    }

    public void Stop()
    {
        cancellation?.Cancel();
    }

    private void OnDisable()
    {
        Stop();
    }

    private void OnDestroy()
    {
        Stop();
    }
}
