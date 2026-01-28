using UnityEngine;

public class GlobalAudioController : MonoBehaviour
{
    bool muted = false;
    bool paused = false;

    void Update()
    {
        // Nhấn M để mute / unmute
        if (Input.GetKeyDown(KeyCode.M))
        {
            muted = !muted;
            AudioListener.volume = muted ? 0f : 1f;
        }

        // Nhấn P để pause / resume
        if (Input.GetKeyDown(KeyCode.P))
        {
            paused = !paused;
            AudioListener.pause = paused;
        }
    }
}
