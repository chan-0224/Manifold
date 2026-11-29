using UnityEngine;

public class WindowToggle : MonoBehaviour
{
    [SerializeField] private GameObject window;

    private void Update()
    {
        if (Time.timeScale == 0f || DialogueManager.Busy) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            window.SetActive(!window.activeSelf);
            if (window.activeSelf) SoundManager.Instance.Play(SoundManager.Instance.open, 0.6f);
            else SoundManager.Instance.Play(SoundManager.Instance.close, 0.6f);
        }

        if (Input.GetKeyDown(KeyCode.Escape) && window.activeSelf && !BuildingWindow.Instance.IsOpen)
        {
            window.SetActive(false);
            PauseMenu.EscFrame = Time.frameCount;
        }
    }
}
