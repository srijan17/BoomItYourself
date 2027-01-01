using System.Text;
using TMPro;
using UnityEngine;

// Scene-authored recipe monitor. Layout, font, frame and static hint live in the scene;
// this component only binds the current recipe text and state values.
public class MachineRecipeView : MonoBehaviour
{
    public TMP_Text title;
    public TMP_Text steps;
    public TMP_Text status;
    public TMP_Text hint;

    [TextArea] public string wiringTip = "Wire inputs in order from RUN.\nChain candles to add delays.\nReuse inputs for repeats.";
    public string hoverTip = "Hover an input to see its steps.";

    private MachineRoot machine;
    private readonly StringBuilder builder = new StringBuilder(512);
    private string lastTitle, lastSteps, lastStatus, lastHint;

    public void Show(MachineRoot root)
    {
        machine = root;
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);
        Refresh(true);
    }

    public void Hide()
    {
        machine = null;
        if (gameObject.activeSelf)
            gameObject.SetActive(false);
    }

    private void Update()
    {
        if (machine != null)
            Refresh(false);
    }

    private void Refresh(bool force)
    {
        if (machine == null || machine.recipe == null)
        {
            if (title != null) SetText(title, "RECIPE / unavailable", ref lastTitle, force);
            if (steps != null) SetText(steps, "No recipe assigned.", ref lastSteps, force);
            if (status != null) SetText(status, "INSPECT MACHINE ROOT", ref lastStatus, force);
            return;
        }

        var recipe = machine.recipe;
        if (title != null)
            SetText(title, recipe.recipeName.ToUpperInvariant(), ref lastTitle, force);

        bool sharedWait = recipe.steps.Length > 1;
        for (int i = 1; i < recipe.steps.Length; i++)
            sharedWait &= recipe.steps[i] != null && recipe.steps[1] != null &&
                recipe.steps[i].minDelay == recipe.steps[1].minDelay &&
                recipe.steps[i].maxDelay == recipe.steps[1].maxDelay;
        MachineTarget hovered = null;
        foreach (var operation in machine.operations)
            if (operation != null && operation.IsHovered) { hovered = operation; break; }

        if (hint != null && recipe.steps.Length > 0 && recipe.steps[0] != null)
        {
            var first = recipe.steps[0];
            string rules = $"<b>START</b><pos=27%>{first.minDelay:0.#}-{first.maxDelay:0.#}s after RUN\n";
            rules += "<b>WORK</b><pos=27%>Time listed per step\n";
            if (sharedWait)
                rules += $"<b>WAIT</b><pos=27%>{recipe.steps[1].minDelay:0.#}-{recipe.steps[1].maxDelay:0.#}s after work\n";
            rules += "<color=#FFF4D8>" + wiringTip + "</color>";
            SetText(hint, rules, ref lastHint, force);
        }

        if (steps != null)
        {
            builder.Clear();
            for (int i = 0; i < recipe.steps.Length; i++)
            {
                var step = recipe.steps[i];
                if (step == null) continue;
                bool done = i < machine.CompletedSteps;
                bool current = i == machine.CompletedSteps;
                bool failed = current && machine.HasResult;
                string mark = done ? "OK" : failed ? "X" : current ? ">" : "";
                var target = machine.FindOperation(step.stepId);
                string input = InputName(step);
                if (target != null && !done && !failed)
                {
                    Color tint = target.IsOperating ? target.workingColor : target.feedbackColor;
                    input = $"<color=#{ColorUtility.ToHtmlStringRGB(tint)}>{input}</color>";
                }
                string line = $"{mark}<pos=15%>{i + 1}.<pos=28%>{input}<pos=84%>{step.duration:0.#}s";
                if (!sharedWait && i > 0)
                    line += $"\n    Wait {step.minDelay:0.#}-{step.maxDelay:0.#}s after finish";
                bool match = hovered != null && hovered.operationId == step.stepId;
                if (i > 0) builder.Append('\n');
                string color = failed ? "#FF9984" : done ? "#87D8B5" :
                    current ? "#FFCA75" : "#FFF4D8";
                builder.Append("<color=").Append(color).Append(">");
                if (match) builder.Append("<u>");
                if (current || match) builder.Append("<b>");
                builder.Append(line);
                if (current || match) builder.Append("</b>");
                if (match) builder.Append("</u>");
                builder.Append("</color>");
            }
            SetText(steps, builder.ToString(), ref lastSteps, force);
        }

        if (status != null)
        {
            string text;
            if (machine.HasResult)
            {
                text = machine.LastOutcome == MachineOutcome.Success
                    ? $"<color=#87D8B5><b>APPROVED</b></color>   {machine.CompletedSteps}/{recipe.steps.Length}\nFinished in {machine.Elapsed:0.0}s"
                    : $"<color=#FF9984><b>REJECTED</b></color>   Step {machine.CompletedSteps + 1}\n" + machine.LastDetail;
            }
            else if (machine.IsRunning)
            {
                if (machine.ActiveOperation != null)
                    text = $"<b>WORKING   {machine.ActiveOperation.feedbackText}</b>\n{machine.ActiveOperation.TimeRemaining:0.0}s left on this step";
                else
                {
                    var next = recipe.steps[Mathf.Min(machine.CompletedSteps, recipe.steps.Length - 1)];
                    float since = machine.TimeSinceLastStep;
                    string name = InputName(next);
                    text = since < next.minDelay
                        ? $"<b>WAIT   {(next.minDelay - since):0.0}s</b>\nNext input   {name}"
                        : since <= next.maxDelay
                            ? $"<color=#87D8B5><b>SEND   {name}</b></color>\nWindow closes in {(next.maxDelay - since):0.0}s"
                            : $"<color=#FF9984><b>MISSED   {name}</b></color>\nReset to adjust your wiring";
                }
            }
            else
            {
                text = $"<b>{recipe.steps.Length} STEPS</b>";
                if (recipe.attemptTimeout > 0f) text += $"    /    <b>{recipe.attemptTimeout:0.#}s LIMIT</b>";
                text += "\n" + (hovered == null ? hoverTip : $"{hovered.feedbackText}   {hovered.description}");
                text += "\nPress RUN to send one pulse.";
            }
            if (machine.IsRunning && recipe.attemptTimeout > 0f)
                text += $"\n{machine.CompletedSteps}/{recipe.steps.Length} done    /    {Mathf.Max(0, recipe.attemptTimeout - machine.Elapsed):0.0}s left";
            SetText(status, machine.HasResult ? text : "<size=115%>" + text + "</size>", ref lastStatus, force);
        }
    }

    private string InputName(MachineStepDefinition step)
    {
        var target = machine.FindOperation(step.stepId);
        return target != null && !string.IsNullOrWhiteSpace(target.feedbackText)
            ? target.feedbackText : machine.DisplayStep(step).ToUpperInvariant();
    }

    private static void SetText(TMP_Text label, string value, ref string cache, bool force)
    {
        if (!force && cache == value) return;
        cache = value;
        label.text = value;
    }
}
