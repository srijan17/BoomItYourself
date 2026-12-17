using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class OpeningMenu : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("lightingImprove");
    }
}
