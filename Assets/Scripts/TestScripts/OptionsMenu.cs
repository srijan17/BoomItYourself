using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// This prefab owns its canvas. The host scene supplies the EventSystem.
public sealed class OptionsMenu : MonoBehaviour
{
    private const string MuteKey = "BIY.Muted";
    [SerializeField] private TMP_Text soundLabel;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySound()
    {
        AudioListener.volume = PlayerPrefs.GetInt(MuteKey, 0) == 1 ? 0f : 1f;
    }

    public void Open() => gameObject.SetActive(true);
    public void Close() => gameObject.SetActive(false);

    private void OnEnable() => RefreshLabel();

    private void LateUpdate()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }

    public void ToggleSound()
    {
        PlayerPrefs.SetInt(MuteKey, AudioListener.volume > 0 ? 1 : 0);
        PlayerPrefs.Save();
        ApplySound();
        RefreshLabel();
    }

    private void RefreshLabel() => soundLabel.text = AudioListener.volume > 0 ? "MUTE AUDIO" : "UNMUTE AUDIO";

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
