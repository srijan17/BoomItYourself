using System;
using UnityEngine;

// Session progress belongs to the runtime HUD. Each attempt resolves a fresh board.
public sealed class FirstAssignmentTraining : MonoBehaviour
{
    private enum Step { Welcome, Controls, Move, Connect, FinishCircuit, Run, Watch, Complete, Hidden }
    private Step step;
    private AssistantController assistant;
    private LevelLoader loader;
    private WireManager wiring;
    private BeginTimer begin;
    private WorkbenchHud hud;
    private TrainingCard card;
    private Action enterWorkshop;
    private BombTarget bomb;
    private bool moved;
    private bool finished;
    private bool readyAtRun;

    public void Initialize(AssistantController manager, LevelLoader levels, WireManager wires,
        BeginTimer plunger, WorkbenchHud view, Action enter)
    {
        assistant = manager;
        loader = levels;
        wiring = wires;
        begin = plunger;
        hud = view;
        enterWorkshop = enter;
        card = new TrainingCard(hud, Next, Skip);
        wiring.Moved += OnMoved;
        wiring.Edited += OnEdited;
        assistant.ApproveTrainingStep();
        card.Briefing("01   /   EMPLOYEE ORIENTATION", "Welcome to Evil Inc.",
            "I'm your HR manager. You're our new engineering intern. Adventurers keep raiding our dungeons. Your job is to stop them.",
            "Watch the hero on the monitor. Time the blast for the moment they reach the bomb.", "CONTROLS");
    }

    private void Next()
    {
        if (step == Step.Welcome)
        {
            step = Step.Controls;
            assistant.Play(AssistantExpression.LookAround);
            card.Briefing("02   /   WORKBENCH CONTROLS", "Your first work order",
                "Scroll between the monitor and desk. Left-click a device to pick it up. Move the mouse and click again to place it.",
                "Click a blue output, then a red input. Right-click to cancel or remove a wire. RUN starts the hero and your circuit.", "BEGIN TRAINING");
        }
        else if (step == Step.Controls)
            Enter();
    }

    private void Enter()
    {
        card.Hide();
        step = Step.Hidden;
        var enter = enterWorkshop;
        enterWorkshop = null;
        enter?.Invoke();
    }

    private void Skip()
    {
        finished = true;
        Enter();
        Unbind();
    }

    private void LateUpdate()
    {
        if (step != Step.Hidden && step != Step.Watch && assistant != null)
            card.SetPortrait(assistant.Portrait);
    }

    public void LevelReady()
    {
        if (assistant != null)
            assistant.ResetAttention();
        Unbind();
        readyAtRun = false;
        // Only the first work order supplies the candle assessment.
        if (loader.currentLevelIndex != 0)
            finished = true;
        if (finished)
            return;

        bomb = loader.levelParent.GetComponentInChildren<BombTarget>();
        if (bomb == null)
        {
            Debug.LogWarning("Skipping training because the first assignment has no bomb target.", this);
            Skip();
            return;
        }
        bomb.Detonated += OnDetonated;
        RefreshPrompt();
    }

    private void OnMoved(Transform root)
    {
        if (!finished && !moved && step == Step.Move && root.IsChildOf(loader.timerRoot.transform))
        {
            moved = true;
            RefreshPrompt();
        }
    }

    private void OnEdited(WireManager.Edit edit)
    {
        if (!finished && moved && step != Step.Hidden && edit != WireManager.Edit.Placed)
            RefreshPrompt();
    }

    private Step BoardStep()
    {
        if (!moved)
            return Step.Move;

        // Inspect only committed player wires. Both links must use the same candle.
        var wires = FindObjectsByType<WireConnection>(FindObjectsSortMode.None);
        bool connected = false;
        foreach (var input in wires)
        {
            if (!TryLink(input, out var source, out var candle) || source != begin ||
                !candle.transform.IsChildOf(loader.timerRoot.transform))
                continue;

            connected = true;
            foreach (var output in wires)
                if (TryLink(output, out var from, out var to) && from == candle &&
                    to is EndTimer end && end.Target == bomb && end.eventType == SimulationEventType.Explode)
                    return Step.Run;
        }
        return connected ? Step.FinishCircuit : Step.Connect;
    }

    private static bool TryLink(WireConnection wire, out ITimerNode source, out ITimerNode target)
    {
        source = target = null;
        if (!wire.isDestructable || !wire.HasTimerBinding || wire.StartNode == null || wire.EndNode == null)
            return false;
        var from = wire.StartNode.GetComponent<TimerPort>();
        var to = wire.EndNode.GetComponent<TimerPort>();
        if (from == null || to == null || from.PortType != TimerPortType.Complete ||
            to.PortType != TimerPortType.Start)
            return false;
        source = from.Timer;
        target = to.Timer;
        return source != null && target != null;
    }

    private void RefreshPrompt()
    {
        if (step == Step.Watch || step == Step.Complete || hud.overlay.activeSelf)
            return;
        var next = BoardStep();
        if (assistant != null && step != Step.Hidden && (int)next > (int)step)
            assistant.ApproveTrainingStep();
        step = next;
        switch (step)
        {
            case Step.Move:
                card.Prompt("01   MOVE A NODE", "Scroll to the desk. Click a candle's body, move it, then click to place it.");
                break;
            case Step.Connect:
                card.Prompt("02   CONNECT TWO NODES", "Nicely placed. Click the plunger's blue output, then any candle's red input.");
                break;
            case Step.FinishCircuit:
                card.Prompt("03   FINISH THE CIRCUIT", "The candle sends a signal when it burns out. Connect its blue output to the bomb control's red input.");
                break;
            case Step.Run:
                card.Prompt("04   RUN THE SIMULATION", "Click RUN. Watch the monitor to see when the bomb goes off.");
                break;
        }
    }

    public void SimulationStarted()
    {
        if (finished || step == Step.Watch)
            return;
        readyAtRun = BoardStep() == Step.Run;
        step = Step.Watch;
        card.Hide();
    }

    public void SetReading(bool reading)
    {
        if (step == Step.Hidden || step == Step.Welcome || step == Step.Controls)
            return;
        if (reading)
            card.Hide();
        else if (step == Step.Complete)
            ShowCompletion();
        else
            RefreshPrompt();
    }

    private void OnDetonated()
    {
        if (step != Step.Watch || !readyAtRun || finished)
            return;
        finished = true;
        step = Step.Complete;
        if (hud.toolbar.activeSelf)
            ShowCompletion();
    }

    private void ShowCompletion()
    {
        card.Prompt("TRAINING COMPLETE", "That's a blast, intern. Now let's see how you timed it.", false);
    }

    public void ShowResult(bool won)
    {
        if (step == Step.Complete)
            hud.message.text = won
                ? "Training complete. Perfect timing, intern. HR approves."
                : "Training complete! The bomb went off. Try matching the blast to the hero's arrival.";
        else if (!finished && !won)
            hud.message.text = "The hero escaped. Retry to continue your practical.";
        Unbind();
    }

    private void Unbind()
    {
        if (bomb != null)
            bomb.Detonated -= OnDetonated;
        bomb = null;
        step = Step.Hidden;
        card.Hide();
    }

    private void OnDestroy()
    {
        if (wiring != null)
        {
            wiring.Moved -= OnMoved;
            wiring.Edited -= OnEdited;
        }
        if (bomb != null)
            bomb.Detonated -= OnDetonated;
    }
}
