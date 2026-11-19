
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class AssistantVoice : MonoBehaviour
{
    [SerializeField] private AudioSource source;

    public bool IsSpeaking => source.isPlaying;

    public async Task SpeakAsync(
        AudioClip clip,
        CancellationToken token)
    {
        if (clip == null)
            return;

        token.ThrowIfCancellationRequested();

        source.Stop();
        source.clip = clip;
        source.Play();

        try
        {
            while (source.isPlaying)
            {
                token.ThrowIfCancellationRequested();
                await Task.Yield();
            }
        }
        finally
        {
            if (token.IsCancellationRequested)
                source.Stop();
        }
    }

    public void Stop()
    {
        source.Stop();
    }
}
