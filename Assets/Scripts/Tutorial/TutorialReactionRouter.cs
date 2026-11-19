
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TutorialReactionRule
{
    public TutorialSignal trigger;
    public TutorialSequence sequence;
    public bool onlyOnce;

    // Important reactions can ignore the normal cooldown.
    public bool important;
}

public class TutorialReactionRouter : MonoBehaviour
{
    [SerializeField] private TutorialEventHub events;
    [SerializeField] private TutorialDirector director;

    [Header("Triggered Reactions")]
    [SerializeField] private List<TutorialReactionRule> rules = new();

    [Header("Idle Reactions")]
    [SerializeField] private List<TutorialSequence> idleSequences = new();
    [SerializeField] private float minIdleSeconds = 30f;
    [SerializeField] private float maxIdleSeconds = 50f;

    [Header("Pacing")]
    [SerializeField] private float reactionCooldown = 12f;

    private readonly HashSet<int> usedRules = new();

    private float nextIdleTime;
    private float lastReactionTime = -1000f;

    private bool simulationRunning;
    private bool wasDirectorPlaying;

    private TutorialSequence pendingImportant;
    private int pendingRuleIndex = -1;
    private float pendingExpiry;

    private void OnEnable()
    {
        events.Raised += OnSignal;
        ScheduleIdle();
    }

    private void OnDisable()
    {
        events.Raised -= OnSignal;
    }

    private void OnSignal(TutorialSignal signal)
    {
        Debug.Log("Received signal: " + signal);
        if (signal == TutorialSignal.SimulationStarted)
            simulationRunning = true;

        if (signal == TutorialSignal.SimulationEnded)
            simulationRunning = false;

        // Meaningful gameplay restarts the idle timer.
        ScheduleIdle();

        var eligible = new List<int>();

        for (int i = 0; i < rules.Count; i++)
        {
            var rule = rules[i];
            if (rule.trigger != signal || rule.sequence == null)
{              
                    continue;
}
                if (rule.onlyOnce && usedRules.Contains(i))
                continue;
            eligible.Add(i);
        }

        if (eligible.Count == 0)
            return;

        // Multiple rules for the same event become random variants.
        int index = eligible[UnityEngine.Random.Range(
            0, eligible.Count)];

        var selected = rules[index];
        Debug.Log("Selected rule: " + selected.trigger + " with sequence: " + selected.sequence);
        if (!selected.important &&
            Time.unscaledTime - lastReactionTime < reactionCooldown)
        {
            return;
        }

        if (director.IsPlaying)
        {
            // Preserve one recent important reaction.
            // Do not interrupt an active tutorial.
            if (selected.important)
            {
                pendingImportant = selected.sequence;
                pendingRuleIndex = index;
                pendingExpiry = Time.unscaledTime + 8f;
            }

            return;
        }

        Debug.Log("Launching sequence: " + selected.sequence + " for rule index: " + index);
        Launch(selected.sequence, index);
    }

    private void Update()
    {
        if (director.IsPlaying)
        {
            wasDirectorPlaying = true;
            return;
        }

        if (wasDirectorPlaying)
        {
            wasDirectorPlaying = false;
            ScheduleIdle();
        }

        if (pendingImportant != null)
        {
            var sequence = pendingImportant;
            int index = pendingRuleIndex;
            bool valid = Time.unscaledTime <= pendingExpiry;

            pendingImportant = null;
            pendingRuleIndex = -1;

            if (valid)
                Launch(sequence, index);

            return;
        }

        if (simulationRunning ||
            Time.unscaledTime < nextIdleTime)
        {
            return;
        }

        if (idleSequences.Count > 0 &&
            Time.unscaledTime - lastReactionTime >= reactionCooldown)
        {
            var sequence = idleSequences[UnityEngine.Random.Range(
                0, idleSequences.Count)];

            Launch(sequence, -1);
        }
        else
        {
            ScheduleIdle();
        }
    }

    private void Launch(TutorialSequence sequence, int ruleIndex)
    {
        if (sequence == null)
            return;

        if (ruleIndex >= 0 && rules[ruleIndex].onlyOnce)
            usedRules.Add(ruleIndex);

        lastReactionTime = Time.unscaledTime;
        ScheduleIdle();
        Debug.Log("Launching sequence: " + sequence + " for rule index: " + ruleIndex);
        // PlayAsync handles its own errors and cancellation.
        _ = director.PlayAsync(sequence);
    }

    private void ScheduleIdle()
    {
        nextIdleTime = Time.unscaledTime +
            UnityEngine.Random.Range(
                minIdleSeconds,
                Mathf.Max(minIdleSeconds, maxIdleSeconds));
    }
}
