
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

    public async Task PlayAsync(TutorialSequence sequence)
    {
        if (sequence == null || IsPlaying)
            return;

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
        }
        catch (OperationCanceledException)
        {
            // Normal when a tutorial is stopped.
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
        }
        finally
        {
            voice.Stop();
            stage.Clear();
            stage.ShowOverlay(false);
            if (assistant.IsAmbient && isActiveAndEnabled)
                assistant.Show();
            else
                assistant.Hide();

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
