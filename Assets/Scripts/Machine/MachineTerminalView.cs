using TMPro;
using UnityEngine;

// All geometry and labels are prefab-authored. Bind the loaded operation only.
public class MachineTerminalView : MonoBehaviour
{
    public EndTimer terminal;
    public TMP_Text label;
    public TMP_Text state;
    private MachineTarget operation;

    public void Bind(MachineTarget target)
    {
        operation = target;
        if (label != null)
        {
            label.text = target.feedbackText;
            label.color = target.feedbackColor;
        }
        LateUpdate();
    }

    private void LateUpdate()
    {
        if (operation == null || state == null) return;
        state.text = operation.IsOperating ? $"{operation.TimeRemaining:0.0}s" : operation.IsHovered ? "CRT" : "IN";
        state.color = operation.IsOperating ? operation.workingColor : Color.white;
    }
}
