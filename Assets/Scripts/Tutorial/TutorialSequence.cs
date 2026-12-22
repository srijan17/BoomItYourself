
using System;
using System.Collections.Generic;
using UnityEngine;

public enum TutorialStepType
{
    ShowOverlay,
    HideOverlay,

    ShowImage,
    HideImage,

    ShowAssistant,
    HideAssistant,

    Speak,
    WaitForEvent,
    WaitSeconds,
    Message
}

[Serializable]
public class TutorialStep
{
    public TutorialStepType type;

    [Header("Audio / Expression")]
    public AudioClip voice;
    public AssistantExpression expression;

    [Header("Illustration")]
    public ArtSlot slot;
    public Sprite image;

    [Header("Work order message")]
    public string sender;
    public string title;
    [TextArea] public string body;
    public string reply;

    [Header("Waiting")]
    public TutorialSignal waitFor;
    [Min(0f)] public float seconds = 1f;
}

[CreateAssetMenu(
    fileName = "TUT_New",
    menuName = "BIY/Tutorial/Sequence"
)]
public class TutorialSequence : ScriptableObject
{
    public List<TutorialStep> steps = new();
}
