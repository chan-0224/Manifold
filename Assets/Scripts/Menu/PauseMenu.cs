using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static int EscFrame = -1;

    [SerializeField] private GameObject panel;

    private bool paused;

    private void Start()
    {
        panel.SetActive(false);
    }

    private void LateUpdate()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (EscFrame == Time.frameCount) return;
        if (DialogueManager.Busy) return;

        if (paused) Resume();
        else Pause();
    }

    private void Pause()
    {
        paused = true;
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        paused = false;
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ToTitle()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Title");
    }
}
