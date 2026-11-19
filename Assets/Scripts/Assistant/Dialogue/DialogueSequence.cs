
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewDialogue",
    menuName = "BIY/Dialogue/Sequence"
)]
public class DialogueSequence : ScriptableObject
{
    public List<DialogueLine> lines = new();
}
